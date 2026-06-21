/**
 * lib/game-logic.js
 *
 * Reine, testbare Logik der Spielphase (abwechselnde Züge) von
 * "Vokabeln Versenken". Wie vocab-logic.js / placement-logic.js bewusst frei
 * von Svelte/DOM: Board-Auswertung und Koordinaten sind pure Funktionen,
 * Netzwerkzugriffe nutzen ein injizierbares fetchImpl (Tests mocken fetch).
 *
 * Genutzte Backend-Endpunkte:
 *   GET /Shoot?gameId&playerId&turn&x&y     -> { board: int[100] }              (meine Treffer aufs Gegnerbrett)
 *   GET /GetEnemyShots?gameId&playerId&turn  -> { enemy_shots: int[100] }        (Schüsse des Gegners auf mich)
 *   GET /GetTurn?gameId                      -> { current_turn, status, winner } (wer ist am Zug)
 *   GET /EndTurn?gameId&playerId             -> { current_turn }                 (Zug ohne Schuss abgeben)
 *
 * Board-Kodierung (FieldStatus im Backend, Player.cs):
 *   0 Water | 1 Shot (Wasser) | 2 Hit | 3..7 versenkt (PatrolBoat..Carrier)
 */

import { COLS, ROWS, SHIPS } from './placement-logic.js';
import { hasValidPlayer } from './vocab-logic.js';

/** Kantenlänge des quadratischen Bretts (10); Backend-Index = y * BOARD_SIZE + x. */
export const BOARD_SIZE = COLS.length;

/** Schiffsfelder einer Flotte gesamt (5+4+3+3+2 = 17) – Schwelle für Sieg/Niederlage. */
export const TOTAL_SHIP_CELLS = SHIPS.reduce((sum, ship) => sum + ship.size, 0);

/** Feldzustände wie im Backend (FieldStatus). Werte ab SUNK_MIN kodieren den Schiffstyp. */
export const FIELD = {
    WATER: 0,
    SHOT: 1,
    HIT: 2,
    SUNK_MIN: 3,
};

/* ── Koordinaten: Feld-Key ("A1".."J10") <-> Backend-Index (0-basiert) ─────── */

/** Feld-Key -> 0-basierte Koordinaten { x, y } (für /Shoot). */
export function keyToXY(key) {
    return { x: COLS.indexOf(key[0]), y: Number(key.slice(1)) - 1 };
}

/** 0-basierte Koordinaten -> Backend-Array-Index. */
export function xyToIndex(x, y, boardSize = BOARD_SIZE) {
    return y * boardSize + x;
}

/** Backend-Array-Index -> Feld-Key ("A1".."J10"). */
export function indexToKey(index, boardSize = BOARD_SIZE) {
    return `${COLS[index % boardSize]}${ROWS[Math.floor(index / boardSize)]}`;
}

/* ── Board-Auswertung ──────────────────────────────────────────────────────── */

/** Feldwert -> UI-Status "miss" | "hit" | "sunk"; null für unbeschossenes Wasser. */
export function classifyField(value) {
    if (value === FIELD.SHOT) return 'miss';
    if (value === FIELD.HIT) return 'hit';
    if (value >= FIELD.SUNK_MIN) return 'sunk';
    return null;
}

/** Backend-Board (int[100]) -> Key->Status-Map; unbeschossene Felder entfallen. */
export function parseBoard(board, boardSize = BOARD_SIZE) {
    const result = {};
    if (!Array.isArray(board)) return result;
    board.forEach((value, index) => {
        const status = classifyField(value);
        if (status) result[indexToKey(index, boardSize)] = status;
    });
    return result;
}

/** /Shoot-Ergebnis: meine Treffer auf dem gegnerischen Brett. */
export function parseShotBoard(board) {
    return parseBoard(board);
}

/** /GetEnemyShots-Ergebnis: Treffer des Gegners auf meinem eigenen Brett. */
export function parseEnemyShots(enemyShots) {
    return parseBoard(enemyShots);
}

/** True, wenn alle Schiffsfelder einer Flotte versenkt sind (Spielende). */
export function isFleetDefeated(board, totalShipCells = TOTAL_SHIP_CELLS) {
    if (!Array.isArray(board)) return false;
    const sunk = board.filter(value => value >= FIELD.SUNK_MIN).length;
    return sunk >= totalShipCells;
}

/**
 * Versenkte Schiffstypen aus einem Board ableiten: versenkte Felder tragen den Wert
 * (ShipType + 3). Liefert ein Set der betroffenen ShipType-Werte (0..4).
 */
export function sunkShipTypes(board) {
    const types = new Set();
    if (!Array.isArray(board)) return types;
    for (const value of board) {
        if (value >= FIELD.SUNK_MIN) types.add(value - FIELD.SUNK_MIN);
    }
    return types;
}

/** Schiffsname -> Backend-ShipType (PatrolBoat=0, Submarine=1, Destroyer=2, Battleship=3, Carrier=4). */
export function mapShipNameToType(name) {
    return name === 'Carrier' ? 4
        : name === 'Battleship' ? 3
        : name === 'Destroyer' ? 2
        : name === 'Submarine' ? 1
        : name === 'Patrol Boat' ? 0
        : 0;
}

/* ── API-Wrapper (liefern { ok, payload } bzw. { ok, error }) ──────────────── */

/** Origin, gegen den relative API-Basen (z. B. "/api") aufgelöst werden. */
function defaultOrigin() {
    return typeof window !== 'undefined' && window.location
        ? window.location.origin
        : 'http://localhost';
}

/** Globales fetch, sofern vorhanden (in Tests wird fetchImpl injiziert). */
function defaultFetchImpl() {
    return typeof fetch !== 'undefined' ? fetch : undefined;
}

/** Fehlermeldung aus einem Error-Payload lesen (beide Schreibweisen) mit Fallback. */
function extractError(payload) {
    return payload?.ErrorMessage || payload?.errorMessage || 'Aktion fehlgeschlagen.';
}

/**
 * GET-Anfrage ausführen und das Ergebnis vereinheitlichen:
 *   Erfolg: { ok: true, payload }   Fehler: { ok: false, error }
 * Wirft nicht – Netzwerkfehler werden abgefangen.
 */
async function requestJson(endpoint, params, fetchImpl, origin) {
    try {
        const url = new URL(endpoint, origin);
        Object.keys(params).forEach(key => url.searchParams.append(key, params[key]));
        const response = await fetchImpl(url.toString());
        const data = await response.json();
        if (data.status === 'error') {
            return { ok: false, error: extractError(data.payload) };
        }
        return { ok: true, payload: data.payload };
    } catch (err) {
        return { ok: false, error: `Verbindungsfehler: ${err.message}` };
    }
}

/** Schuss auf das Gegnerbrett (x, y 0-basiert). payload.board = int[100]. */
export async function shoot({
    apiBaseUrl = '/api',
    playerData,
    turn = 0,
    x,
    y,
    fetchImpl = defaultFetchImpl(),
    origin = defaultOrigin(),
} = {}) {
    if (!hasValidPlayer(playerData)) return { ok: false, error: 'Keine Spieldaten vorhanden.' };
    return requestJson(`${apiBaseUrl}/Shoot`, {
        gameId: playerData.game_id,
        playerId: playerData.user_id,
        turn,
        x,
        y,
    }, fetchImpl, origin);
}

/** Schüsse des Gegners auf das eigene Brett. payload.enemy_shots = int[100]. */
export async function fetchEnemyShots({
    apiBaseUrl = '/api',
    playerData,
    turn = 0,
    fetchImpl = defaultFetchImpl(),
    origin = defaultOrigin(),
} = {}) {
    if (!hasValidPlayer(playerData)) return { ok: false, error: 'Keine Spieldaten vorhanden.' };
    return requestJson(`${apiBaseUrl}/GetEnemyShots`, {
        gameId: playerData.game_id,
        playerId: playerData.user_id,
        turn,
    }, fetchImpl, origin);
}

/** Aktueller Zug-Besitz. payload = { current_turn, status, winner }. */
export async function fetchTurn({
    apiBaseUrl = '/api',
    playerData,
    fetchImpl = defaultFetchImpl(),
    origin = defaultOrigin(),
} = {}) {
    if (!hasValidPlayer(playerData)) return { ok: false, error: 'Keine Spieldaten vorhanden.' };
    return requestJson(`${apiBaseUrl}/GetTurn`, {
        gameId: playerData.game_id,
    }, fetchImpl, origin);
}

/** Zug ohne Schuss an den Gegner abgeben (z. B. nach falscher Vokabelantwort). */
export async function endTurn({
    apiBaseUrl = '/api',
    playerData,
    fetchImpl = defaultFetchImpl(),
    origin = defaultOrigin(),
} = {}) {
    if (!hasValidPlayer(playerData)) return { ok: false, error: 'Keine Spieldaten vorhanden.' };
    return requestJson(`${apiBaseUrl}/EndTurn`, {
        gameId: playerData.game_id,
        playerId: playerData.user_id,
    }, fetchImpl, origin);
}
