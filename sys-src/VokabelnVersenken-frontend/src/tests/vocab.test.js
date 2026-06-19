/**
 * tests/vocab.test.js
 *
 * Testsuite für die Vokabel-Logik (lib/vocab-logic.js), die die echten
 * Backend-Vokabeln (GET /GetVocabularyQuestion) lädt und für die Anzeige
 * in game-view.svelte aufbereitet. Ersetzt die früheren "Baum"-Mockdaten.
 *
 * Ausführen:
 *   npx vitest run          (einmalig)
 *   npx vitest              (watch mode)
 */

import { describe, it, expect } from 'vitest';
import {
    buildVocabUrl,
    hasValidPlayer,
    defaultShuffle,
    mapVocabPayload,
    extractErrorMessage,
    fetchVocabQuestion,
} from '../lib/vocab-logic.js';

// Deterministische Shuffles für reproduzierbare Tests.
const identity = (arr) => [...arr];
const reverse = (arr) => [...arr].reverse();

const ORIGIN = 'http://localhost:5148';


// Baut die Abfrage-URL: korrekter Pfad + gameId/playerId als Query-Parameter.
describe('buildVocabUrl', () => {
    it('hängt gameId und playerId als Query-Parameter an', () => {
        const url = buildVocabUrl('/api', { game_id: 7, user_id: 3 }, ORIGIN);
        const parsed = new URL(url);
        expect(parsed.pathname).toBe('/api/GetVocabularyQuestion');
        expect(parsed.searchParams.get('gameId')).toBe('7');
        expect(parsed.searchParams.get('playerId')).toBe('3');
    });

    it('löst relative Basis (/api) gegen den Origin auf', () => {
        const url = buildVocabUrl('/api', { game_id: 0, user_id: 0 }, ORIGIN);
        expect(url.startsWith('http://localhost:5148/api/GetVocabularyQuestion')).toBe(true);
    });
});


// Prüft, ob game_id und user_id vorliegen (0 ist gültig) – sonst keine Abfrage.
describe('hasValidPlayer', () => {
    it('true wenn game_id und user_id vorhanden sind (auch 0)', () => {
        expect(hasValidPlayer({ game_id: 0, user_id: 0 })).toBe(true);
        expect(hasValidPlayer({ game_id: 5, user_id: 2 })).toBe(true);
    });

    it('false bei null/undefined oder fehlenden Feldern', () => {
        expect(hasValidPlayer(null)).toBe(false);
        expect(hasValidPlayer(undefined)).toBe(false);
        expect(hasValidPlayer({})).toBe(false);
        expect(hasValidPlayer({ game_id: 1 })).toBe(false);
        expect(hasValidPlayer({ user_id: 1 })).toBe(false);
    });
});


// Fisher-Yates-Shuffle: liefert ein neues Array, ohne die Eingabe zu verändern.
describe('defaultShuffle', () => {
    it('mutiert das Eingabe-Array nicht', () => {
        const input = ['a', 'b', 'c'];
        const out = defaultShuffle(input);
        expect(input).toEqual(['a', 'b', 'c']);
        expect(out).not.toBe(input);
    });

    it('behält alle Elemente (nur Reihenfolge ändert sich)', () => {
        const input = ['a', 'b', 'c', 'd'];
        const out = defaultShuffle(input);
        expect([...out].sort()).toEqual([...input].sort());
        expect(out).toHaveLength(input.length);
    });
});


// Wandelt das Backend-Payload in das UI-Objekt {question, options, correct} um und
// führt beim Mischen den Index der richtigen Antwort korrekt mit (Kern der Anzeige).
describe('mapVocabPayload', () => {
    // Backend liefert answers[0] IMMER als richtige Antwort.
    const payload = { question: 'Baum', answers: ['Tree', 'Car', 'Train'] };

    it('formatiert die Frage als Übersetzungsaufforderung', () => {
        const vocab = mapVocabPayload(payload, identity);
        expect(vocab.question).toContain('Baum');
        expect(vocab.question.startsWith('Übersetze')).toBe(true);
        expect(vocab.question.endsWith('ins Englische:')).toBe(true);
    });

    it('correct zeigt nach identischem Shuffle auf Index 0', () => {
        const vocab = mapVocabPayload(payload, identity);
        expect(vocab.options).toEqual(['Tree', 'Car', 'Train']);
        expect(vocab.correct).toBe(0);
        expect(vocab.options[vocab.correct]).toBe('Tree');
    });

    it('correct folgt der richtigen Antwort durch das Mischen', () => {
        const vocab = mapVocabPayload(payload, reverse);
        expect(vocab.options).toEqual(['Train', 'Car', 'Tree']);
        expect(vocab.correct).toBe(2);
        // Egal wie gemischt wird: an correct steht stets answers[0].
        expect(vocab.options[vocab.correct]).toBe('Tree');
    });

    it('liefert genau so viele Optionen wie Antworten', () => {
        const vocab = mapVocabPayload(payload, identity);
        expect(vocab.options).toHaveLength(payload.answers.length);
    });
});


// Liest die Fehlermeldung aus dem Error-Payload (beide Schreibweisen) mit Fallback.
describe('extractErrorMessage', () => {
    it('liest ErrorMessage (Backend-Schreibweise)', () => {
        expect(extractErrorMessage({ ErrorMessage: 'Kaputt' })).toBe('Kaputt');
    });

    it('liest alternativ errorMessage', () => {
        expect(extractErrorMessage({ errorMessage: 'Auch kaputt' })).toBe('Auch kaputt');
    });

    it('fällt auf Standardmeldung zurück', () => {
        expect(extractErrorMessage(null)).toBe('Vokabel konnte nicht geladen werden.');
        expect(extractErrorMessage({})).toBe('Vokabel konnte nicht geladen werden.');
    });
});


// End-to-End der Lade-Logik mit gemocktem fetch: Erfolg, Backend-Fehler und
// Netzwerkfehler werden zu einem einheitlichen {ok, vocab|error}-Ergebnis.
describe('fetchVocabQuestion', () => {
    // fetch-Mock: liefert eine feste JSON-Antwort und hält die aufgerufene URL fest.
    function mockFetch(jsonBody, captured = {}) {
        return async (url) => {
            captured.url = url;
            return { json: async () => jsonBody };
        };
    }

    it('gibt Fehler zurück, wenn keine Spieldaten vorliegen', async () => {
        const res = await fetchVocabQuestion({ playerData: null });
        expect(res.ok).toBe(false);
        expect(res.error).toBe('Keine Spieldaten vorhanden.');
    });

    it('Erfolg: liefert ein aufbereitetes vocab-Objekt', async () => {
        const fetchImpl = mockFetch({
            status: 'success',
            payload: { user_id: 3, game_id: 7, question: 'Baum', answers: ['Tree', 'Car', 'Train'] },
        });
        const res = await fetchVocabQuestion({
            apiBaseUrl: '/api',
            playerData: { game_id: 7, user_id: 3 },
            fetchImpl,
            origin: ORIGIN,
            shuffle: identity,
        });
        expect(res.ok).toBe(true);
        expect(res.vocab.options).toEqual(['Tree', 'Car', 'Train']);
        expect(res.vocab.correct).toBe(0);
        expect(res.vocab.question).toContain('Baum');
    });

    it('Erfolg: ruft die korrekte URL mit gameId/playerId auf', async () => {
        const captured = {};
        const fetchImpl = mockFetch({
            status: 'success',
            payload: { question: 'Haus', answers: ['House', 'Mouse', 'Horse'] },
        }, captured);
        await fetchVocabQuestion({
            apiBaseUrl: '/api',
            playerData: { game_id: 1, user_id: 2 },
            fetchImpl,
            origin: ORIGIN,
            shuffle: identity,
        });
        const parsed = new URL(captured.url);
        expect(parsed.searchParams.get('gameId')).toBe('1');
        expect(parsed.searchParams.get('playerId')).toBe('2');
    });

    it('Backend-Fehler: gibt ok:false mit der Backend-Meldung zurück', async () => {
        const fetchImpl = mockFetch({
            status: 'error',
            payload: { ErrorMessage: 'No vocabulary found.' },
        });
        const res = await fetchVocabQuestion({
            playerData: { game_id: 1, user_id: 1 },
            fetchImpl,
            origin: ORIGIN,
        });
        expect(res.ok).toBe(false);
        expect(res.error).toBe('No vocabulary found.');
    });

    it('Netzwerkfehler: fängt Exceptions ab und meldet Verbindungsfehler', async () => {
        const fetchImpl = async () => { throw new Error('offline'); };
        const res = await fetchVocabQuestion({
            playerData: { game_id: 1, user_id: 1 },
            fetchImpl,
            origin: ORIGIN,
        });
        expect(res.ok).toBe(false);
        expect(res.error).toContain('Verbindungsfehler');
        expect(res.error).toContain('offline');
    });
});
