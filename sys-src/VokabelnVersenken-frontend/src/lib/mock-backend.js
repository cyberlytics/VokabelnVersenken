/**
 * lib/mock-backend.js
 *
 * Entwicklungs-Mock: simuliert das Backend komplett im Browser, damit die
 * Spielphase (abwechselnde Züge) ohne laufenden Server getestet werden kann.
 * `installMockBackend()` ersetzt window.fetch und beantwortet alle /api-Aufrufe
 * aus einem In-Memory-Spielzustand inkl. einfachem Zufallsgegner.
 *
 * Aktivierung: `?mock=1` an die URL hängen oder mit VITE_MOCK=1 bauen (siehe main.js).
 * Antwortformat ist identisch zum echten Backend ({ status, payload }), damit
 * dieselben Frontend-Wrapper (callApi / game-logic.js) unverändert funktionieren.
 *
 * Sobald das echte Backend (B1–B3: /GetTurn, /EndTurn, Turn-Wechsel) steht,
 * wird der Mock einfach nicht mehr aktiviert.
 */

import { isFleetDefeated } from './game-logic.js';

const ME = 0;
const ENEMY = 1;
const BOARD = 10;

// Simulierte "Denkzeit" des Bots, damit der Wartezustand (Gegner am Zug) sichtbar ist.
const ENEMY_DELAY_MS = 1200;

// Schiffslängen je Backend-ShipType (PatrolBoat=0 … Carrier=4).
const SHIP_LENGTHS = [2, 3, 3, 4, 5];

// Kleine Vokabel-Liste; answers[0] ist – wie im Backend – immer die richtige.
const VOCAB = [
    { question: 'Haus', answers: ['House', 'Mouse', 'Horse'] },
    { question: 'Baum', answers: ['Tree', 'Car', 'Train'] },
    { question: 'Katze', answers: ['Cat', 'Dog', 'Cow'] },
    { question: 'Wasser', answers: ['Water', 'Fire', 'Earth'] },
    { question: 'Schiff', answers: ['Ship', 'Plane', 'Bus'] },
];

let state = freshState();

function freshState() {
    return {
        myShips: [],                    // aus AddShip übernommene eigene Schiffe
        enemyShips: [],                 // zufällig platzierte Gegnerflotte
        myShots: new Array(100).fill(0),    // meine Sicht aufs Gegnerbrett (FieldStatus)
        enemyShots: new Array(100).fill(0), // Schüsse des Gegners auf mein Brett
        currentTurn: null,              // 0=ich, 1=Gegner, null=noch nicht gestartet
        winner: null,
        status: 3,                      // Running
        enemyReadyAt: 0,                // Zeitpunkt (ms), ab dem der Bot seinen Zug ausführt
    };
}

/* ── Battleship-Hilfen ─────────────────────────────────────────────────────── */

/** Belegte Felder eines Schiffs als {x,y}-Liste. */
function shipCells({ type, x, y, orientation }) {
    const cells = [];
    for (let i = 0; i < SHIP_LENGTHS[type]; i += 1) {
        cells.push(orientation === 'h' ? { x: x + i, y } : { x, y: y + i });
    }
    return cells;
}

/**
 * Markiert Treffer im shots-Array (Shot→Hit) und versenkte Schiffe (alle Felder
 * auf type+3) – entspricht der Backend-Logik Player.CheckForHits.
 */
function applyHits(shots, ships) {
    for (const ship of ships) {
        const cells = shipCells(ship);
        let hitCount = 0;
        for (const c of cells) {
            const i = c.y * BOARD + c.x;
            if (shots[i] === 1) { shots[i] = 2; hitCount += 1; }       // Shot -> Hit
            else if (shots[i] >= 2) hitCount += 1;                      // bereits Hit/Sunken
        }
        if (hitCount === cells.length) {
            for (const c of cells) shots[c.y * BOARD + c.x] = ship.type + 3; // versenkt
        }
    }
}

/** Platziert die Gegnerflotte zufällig, ohne Überlappung/Berührung. */
function placeEnemyShips() {
    state.enemyShips = [];
    const blocked = new Set();
    for (let type = SHIP_LENGTHS.length - 1; type >= 0; type -= 1) { // große Schiffe zuerst
        const len = SHIP_LENGTHS[type];
        for (let tries = 0; tries < 500; tries += 1) {
            const orientation = Math.random() < 0.5 ? 'h' : 'v';
            const x = Math.floor(Math.random() * (orientation === 'h' ? BOARD - len + 1 : BOARD));
            const y = Math.floor(Math.random() * (orientation === 'v' ? BOARD - len + 1 : BOARD));
            const cells = shipCells({ type, x, y, orientation });
            if (cells.every(c => !blocked.has(`${c.x},${c.y}`))) {
                state.enemyShips.push({ type, x, y, orientation });
                for (const c of cells) {
                    for (let dx = -1; dx <= 1; dx += 1) {
                        for (let dy = -1; dy <= 1; dy += 1) blocked.add(`${c.x + dx},${c.y + dy}`);
                    }
                }
                break;
            }
        }
    }
}

/** Gegnerzug: schießt beim Poll auf ein zufälliges freies Feld und gibt den Zug zurück. */
function enemyMoveIfDue() {
    if (state.currentTurn !== ENEMY || state.winner !== null) return;
    if (Date.now() < state.enemyReadyAt) return; // Bot "denkt" noch -> Wartezustand bleibt sichtbar
    const free = [];
    for (let i = 0; i < 100; i += 1) if (state.enemyShots[i] === 0) free.push(i);
    if (free.length === 0) return;
    state.enemyShots[free[Math.floor(Math.random() * free.length)]] = 1; // Shot
    applyHits(state.enemyShots, state.myShips);
    if (isFleetDefeated(state.enemyShots)) { state.winner = ENEMY; state.status = 4; }
    else state.currentTurn = ME;
}

/* ── Endpunkt-Handler ──────────────────────────────────────────────────────── */

const ok = (payload) => ({ status: 'success', payload });
const err = (code, message) => ({ status: 'error', payload: { code, ErrorMessage: message } });

function handle(path, p) {
    switch (path) {
        case '/CreateGame':
        case '/PlayGame':
        case '/JoinGame':
            state = freshState(); // direkt "Running", damit die Lobby ohne Warten weitergeht
            return ok({ user_id: ME, game_id: 0, status: '3' });

        case '/GetGame':
            return ok({
                game_id: 0, status: state.status,
                playerA: { id: ME, name: 'Du' }, playerB: { id: ENEMY, name: 'Bot' },
            });

        case '/GetVocabularyQuestion': {
            const v = VOCAB[Math.floor(Math.random() * VOCAB.length)];
            return ok({ user_id: ME, game_id: 0, question: v.question, answers: v.answers });
        }

        case '/AddShip':
            state.myShips.push({ type: Number(p.type), x: Number(p.x), y: Number(p.y), orientation: p.orientation });
            return ok({ game_id: 0, player_id: ME, ship: { ...p } });

        case '/ConfirmPlacement':
            placeEnemyShips();
            state.currentTurn = ME; // ich (PlayerA) beginne
            return ok({ game_id: 0, player_id: ME, game_status: 3 });

        case '/Shoot': {
            const x = Number(p.x), y = Number(p.y), i = y * BOARD + x;
            if (state.currentTurn !== ME) return err('ERROR_NOT_YOUR_TURN', 'Du bist nicht am Zug.');
            if (state.myShots[i] !== 0) return err('ERROR_INVALID_COORDINATES', 'Feld wurde bereits beschossen.');
            state.myShots[i] = 1;
            applyHits(state.myShots, state.enemyShips);
            if (isFleetDefeated(state.myShots)) { state.winner = ME; state.status = 4; }
            else { state.currentTurn = ENEMY; state.enemyReadyAt = Date.now() + ENEMY_DELAY_MS; }
            return ok({ user_id: ME, game_id: 0, turn: 0, board: state.myShots });
        }

        case '/GetTurn':
            enemyMoveIfDue(); // Gegner zieht "lazy" beim Polling
            return ok({ current_turn: state.currentTurn, status: state.status, winner: state.winner });

        case '/GetEnemyShots':
            return ok({ user_id: ME, game_id: 0, enemy_shots: state.enemyShots });

        case '/EndTurn':
            if (state.winner === null) { state.currentTurn = ENEMY; state.enemyReadyAt = Date.now() + ENEMY_DELAY_MS; }
            return ok({ current_turn: state.currentTurn });

        default:
            return err('ERROR_MOCK', `Mock kennt den Endpunkt ${path} nicht.`);
    }
}

/* ── Installation ──────────────────────────────────────────────────────────── */

/** Ersetzt window.fetch, sodass alle /api-Aufrufe lokal simuliert werden. */
export function installMockBackend() {
    const realFetch = typeof window !== 'undefined' && window.fetch ? window.fetch.bind(window) : null;

    window.fetch = async (input) => {
        const raw = typeof input === 'string' ? input : input?.url ?? '';
        const url = new URL(raw, window.location.origin);
        if (!url.pathname.startsWith('/api/')) {
            if (realFetch) return realFetch(input); // nicht-API-Anfragen normal durchlassen
            throw new Error(`Mock: unerwartete Anfrage ${url.pathname}`);
        }
        const path = url.pathname.replace(/^\/api/, '');
        const params = Object.fromEntries(url.searchParams.entries());
        const body = handle(path, params);
        return { ok: true, status: 200, json: async () => body };
    };

    console.info('[mock-backend] aktiv – API-Aufrufe werden lokal simuliert (Gegner = Zufalls-Bot).');
}
