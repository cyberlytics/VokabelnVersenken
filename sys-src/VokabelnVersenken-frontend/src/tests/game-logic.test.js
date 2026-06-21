/**
 * tests/game-logic.test.js
 *
 * Testsuite für die Spiel-/Zuglogik (lib/game-logic.js): Koordinaten-Mapping,
 * Board-Auswertung und die Backend-Wrapper (Shoot, GetEnemyShots, GetTurn,
 * EndTurn) mit gemocktem fetch. Deckt denselben echten Code ab, den
 * game-view.svelte in der Spielphase nutzt.
 *
 * Ausführen:
 *   npx vitest run          (einmalig)
 *   npx vitest              (watch mode)
 */

import { describe, it, expect } from 'vitest';
import {
    keyToXY,
    xyToIndex,
    indexToKey,
    classifyField,
    parseShotBoard,
    parseEnemyShots,
    isFleetDefeated,
    sunkShipTypes,
    mapShipNameToType,
    shoot,
    fetchEnemyShots,
    fetchTurn,
    endTurn,
    FIELD,
} from '../lib/game-logic.js';

const ORIGIN = 'http://localhost:5148';
const PLAYER = { game_id: 7, user_id: 3 };

// fetch-Mock: liefert eine feste JSON-Antwort und hält die aufgerufene URL fest.
function mockFetch(jsonBody, captured = {}) {
    return async (url) => {
        captured.url = url;
        return { json: async () => jsonBody };
    };
}


// Feld-Key -> 0-basierte Backend-Koordinaten; Eckfelder als Randfälle.
describe('keyToXY', () => {
    it('mappt die vier Eckfelder korrekt', () => {
        expect(keyToXY('A1')).toEqual({ x: 0, y: 0 });
        expect(keyToXY('J1')).toEqual({ x: 9, y: 0 });
        expect(keyToXY('A10')).toEqual({ x: 0, y: 9 });
        expect(keyToXY('J10')).toEqual({ x: 9, y: 9 });
    });
});


// Array-Index -> Feld-Key (Umkehrung); inkl. Zeilenumbruch von J1 zu A2.
describe('indexToKey', () => {
    it('mappt Index auf den Feld-Key', () => {
        expect(indexToKey(0)).toBe('A1');
        expect(indexToKey(9)).toBe('J1');
        expect(indexToKey(10)).toBe('A2');
        expect(indexToKey(99)).toBe('J10');
    });
});


// Roundtrip key -> {x,y} -> index -> key muss stabil bleiben (konsistente Mappings).
describe('Koordinaten-Roundtrip', () => {
    it('key -> xy -> index -> key bleibt unverändert', () => {
        for (const key of ['A1', 'C4', 'E7', 'J10']) {
            const { x, y } = keyToXY(key);
            expect(indexToKey(xyToIndex(x, y))).toBe(key);
        }
    });
});


// Backend-Feldwert -> UI-Status; Wasser (0) ergibt null, 3..7 sind "sunk".
describe('classifyField', () => {
    it('übersetzt alle Feldzustände', () => {
        expect(classifyField(FIELD.WATER)).toBeNull();
        expect(classifyField(FIELD.SHOT)).toBe('miss');
        expect(classifyField(FIELD.HIT)).toBe('hit');
        expect(classifyField(3)).toBe('sunk'); // SunkenPatrolBoat
        expect(classifyField(7)).toBe('sunk'); // SunkenCarrier
    });
});


// Board (int[100]) -> Key->Status-Map; nur beschossene Felder, unabhängig vom Brett.
describe('parseShotBoard / parseEnemyShots', () => {
    it('wandelt nur beschossene Felder in die Status-Map', () => {
        const board = Array(100).fill(0);
        board[0] = 1;   // A1 -> miss
        board[11] = 2;  // B2 -> hit
        board[99] = 5;  // J10 -> sunk
        expect(parseShotBoard(board)).toEqual({ A1: 'miss', B2: 'hit', J10: 'sunk' });
    });

    it('parseEnemyShots verhält sich identisch (eigenes Brett)', () => {
        const shots = Array(100).fill(0);
        shots[10] = 1;  // A2 -> miss
        expect(parseEnemyShots(shots)).toEqual({ A2: 'miss' });
    });

    it('leeres oder ungültiges Board ergibt eine leere Map', () => {
        expect(parseShotBoard(Array(100).fill(0))).toEqual({});
        expect(parseShotBoard(null)).toEqual({});
        expect(parseShotBoard(undefined)).toEqual({});
    });
});


// Spielende: erst true, wenn alle 17 Schiffsfelder als versenkt (>=3) markiert sind.
describe('isFleetDefeated', () => {
    it('false, solange weniger als 17 Felder versenkt sind', () => {
        const board = Array(100).fill(0);
        for (let i = 0; i < 16; i++) board[i] = 3;
        board[20] = FIELD.HIT; // Treffer zählt nicht als versenkt
        expect(isFleetDefeated(board)).toBe(false);
    });

    it('true bei 17 versenkten Feldern (auch gemischte Schiffstypen 3..7)', () => {
        const board = Array(100).fill(0);
        const sunk = [3, 4, 5, 6, 7];
        for (let i = 0; i < 17; i++) board[i] = sunk[i % sunk.length];
        expect(isFleetDefeated(board)).toBe(true);
    });

    it('false bei ungültigem Board', () => {
        expect(isFleetDefeated(null)).toBe(false);
    });
});


// Versenkte Schiffstypen aus dem Board ableiten (Wert 3..7 -> ShipType 0..4).
describe('sunkShipTypes', () => {
    it('liefert die Typen versenkter Schiffe', () => {
        const board = Array(100).fill(0);
        board[0] = 3;  // SunkenPatrolBoat -> Typ 0
        board[5] = 7;  // SunkenCarrier   -> Typ 4
        expect([...sunkShipTypes(board)].sort()).toEqual([0, 4]);
    });

    it('leeres oder ungültiges Board -> leeres Set', () => {
        expect(sunkShipTypes(Array(100).fill(0)).size).toBe(0);
        expect(sunkShipTypes(null).size).toBe(0);
    });
});


// Schiffsname -> Backend-ShipType-Enum (für AddShip / Auswertung der Sunken-Werte).
describe('mapShipNameToType', () => {
    it('mappt alle Schiffstypen', () => {
        expect(mapShipNameToType('Patrol Boat')).toBe(0);
        expect(mapShipNameToType('Submarine')).toBe(1);
        expect(mapShipNameToType('Destroyer')).toBe(2);
        expect(mapShipNameToType('Battleship')).toBe(3);
        expect(mapShipNameToType('Carrier')).toBe(4);
    });
});


// /Shoot: korrekte URL + Parameter, Backend-Fehler, Netzwerkfehler, fehlende Spieldaten.
describe('shoot', () => {
    it('Erfolg: liefert board und ruft /Shoot mit allen Parametern', async () => {
        const captured = {};
        const fetchImpl = mockFetch({ status: 'success', payload: { board: Array(100).fill(0) } }, captured);
        const res = await shoot({ playerData: PLAYER, turn: 2, x: 4, y: 5, fetchImpl, origin: ORIGIN });
        expect(res.ok).toBe(true);
        expect(res.payload.board).toHaveLength(100);
        const url = new URL(captured.url);
        expect(url.pathname).toBe('/api/Shoot');
        expect(url.searchParams.get('gameId')).toBe('7');
        expect(url.searchParams.get('playerId')).toBe('3');
        expect(url.searchParams.get('x')).toBe('4');
        expect(url.searchParams.get('y')).toBe('5');
        expect(url.searchParams.get('turn')).toBe('2');
    });

    it('Backend-Fehler: ok=false mit der Backend-Meldung', async () => {
        const fetchImpl = mockFetch({ status: 'error', payload: { ErrorMessage: 'Nicht dein Zug.' } });
        const res = await shoot({ playerData: PLAYER, x: 0, y: 0, fetchImpl, origin: ORIGIN });
        expect(res.ok).toBe(false);
        expect(res.error).toBe('Nicht dein Zug.');
    });

    it('Netzwerkfehler: ok=false mit Verbindungsfehler', async () => {
        const fetchImpl = async () => { throw new Error('offline'); };
        const res = await shoot({ playerData: PLAYER, x: 0, y: 0, fetchImpl, origin: ORIGIN });
        expect(res.ok).toBe(false);
        expect(res.error).toContain('offline');
    });

    it('ohne Spieldaten: ok=false, ohne fetch aufzurufen', async () => {
        const res = await shoot({ playerData: null, x: 0, y: 0 });
        expect(res.ok).toBe(false);
        expect(res.error).toBe('Keine Spieldaten vorhanden.');
    });
});


// /GetEnemyShots: korrekte URL + enemy_shots, Backend-Fehler.
describe('fetchEnemyShots', () => {
    it('Erfolg: liefert enemy_shots und ruft die korrekte URL', async () => {
        const captured = {};
        const fetchImpl = mockFetch({ status: 'success', payload: { enemy_shots: Array(100).fill(0) } }, captured);
        const res = await fetchEnemyShots({ playerData: PLAYER, turn: 1, fetchImpl, origin: ORIGIN });
        expect(res.ok).toBe(true);
        expect(res.payload.enemy_shots).toHaveLength(100);
        const url = new URL(captured.url);
        expect(url.pathname).toBe('/api/GetEnemyShots');
        expect(url.searchParams.get('gameId')).toBe('7');
        expect(url.searchParams.get('playerId')).toBe('3');
    });

    it('Backend-Fehler: ok=false', async () => {
        const fetchImpl = mockFetch({ status: 'error', payload: { ErrorMessage: 'Spiel nicht gefunden.' } });
        const res = await fetchEnemyShots({ playerData: PLAYER, fetchImpl, origin: ORIGIN });
        expect(res.ok).toBe(false);
        expect(res.error).toBe('Spiel nicht gefunden.');
    });
});


// /GetTurn: nur gameId (kein playerId), liefert current_turn/status/winner.
describe('fetchTurn', () => {
    it('Erfolg: ruft /GetTurn nur mit gameId und liefert den Zustand', async () => {
        const captured = {};
        const fetchImpl = mockFetch({ status: 'success', payload: { current_turn: 3, status: 3, winner: null } }, captured);
        const res = await fetchTurn({ playerData: PLAYER, fetchImpl, origin: ORIGIN });
        expect(res.ok).toBe(true);
        expect(res.payload.current_turn).toBe(3);
        const url = new URL(captured.url);
        expect(url.pathname).toBe('/api/GetTurn');
        expect(url.searchParams.get('gameId')).toBe('7');
        expect(url.searchParams.has('playerId')).toBe(false);
    });

    it('Netzwerkfehler: ok=false', async () => {
        const fetchImpl = async () => { throw new Error('timeout'); };
        const res = await fetchTurn({ playerData: PLAYER, fetchImpl, origin: ORIGIN });
        expect(res.ok).toBe(false);
        expect(res.error).toContain('timeout');
    });
});


// /EndTurn: gameId + playerId; Zug ohne Schuss abgeben (falsche Vokabelantwort).
describe('endTurn', () => {
    it('Erfolg: ruft /EndTurn mit gameId und playerId', async () => {
        const captured = {};
        const fetchImpl = mockFetch({ status: 'success', payload: { current_turn: 4 } }, captured);
        const res = await endTurn({ playerData: PLAYER, fetchImpl, origin: ORIGIN });
        expect(res.ok).toBe(true);
        expect(res.payload.current_turn).toBe(4);
        const url = new URL(captured.url);
        expect(url.pathname).toBe('/api/EndTurn');
        expect(url.searchParams.get('gameId')).toBe('7');
        expect(url.searchParams.get('playerId')).toBe('3');
    });

    it('ohne Spieldaten: ok=false, ohne fetch aufzurufen', async () => {
        const res = await endTurn({ playerData: {} });
        expect(res.ok).toBe(false);
        expect(res.error).toBe('Keine Spieldaten vorhanden.');
    });
});
