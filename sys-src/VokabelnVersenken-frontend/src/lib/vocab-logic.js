/**
 * lib/vocab-logic.js
 *
 * Reine, testbare Logik rund um die Vokabelfragen und deren Anbindung an das
 * Backend (`GET /GetVocabularyQuestion`). Die Svelte-Komponente
 * (`game-view.svelte`) nutzt diese Funktionen, damit die Tests den echten
 * Code abdecken und keine Kopie testen.
 *
 * Backend-Antwortformat (Erfolg):
 *   { "status": "success",
 *     "payload": { user_id, game_id, question, answers: [richtig, falsch1, falsch2] } }
 * Wichtig: answers[0] ist IMMER die richtige Antwort.
 */

/** Ermittelt den Origin, gegen den relative API-Basen (z. B. "/api") aufgelöst werden. */
function defaultOrigin() {
    return typeof window !== 'undefined' && window.location
        ? window.location.origin
        : 'http://localhost';
}

/**
 * Baut die URL für die Vokabelabfrage.
 * @param {string} apiBaseUrl  z. B. "/api" oder "http://localhost:5148"
 * @param {{game_id:(number|string), user_id:(number|string)}} playerData
 * @param {string} [origin]    Basis für relative URLs (Default: window.location.origin)
 * @returns {string} absolute URL inkl. Query-Parameter
 */
export function buildVocabUrl(apiBaseUrl, playerData, origin = defaultOrigin()) {
    const url = new URL(`${apiBaseUrl}/GetVocabularyQuestion`, origin);
    url.searchParams.append('gameId', playerData.game_id);
    url.searchParams.append('playerId', playerData.user_id);
    return url.toString();
}

/** Prüft, ob genügend Spieldaten für eine Abfrage vorliegen. */
export function hasValidPlayer(playerData) {
    return !!(playerData && playerData.game_id != null && playerData.user_id != null);
}

/**
 * Fisher-Yates-Shuffle. Gibt ein NEUES Array zurück (mutiert die Eingabe nicht).
 */
export function defaultShuffle(arr) {
    const copy = [...arr];
    for (let i = copy.length - 1; i > 0; i -= 1) {
        const j = Math.floor(Math.random() * (i + 1));
        [copy[i], copy[j]] = [copy[j], copy[i]];
    }
    return copy;
}

/**
 * Wandelt ein erfolgreiches Payload in das von der UI genutzte vocab-Objekt um.
 * answers[0] ist die richtige Antwort; die Reihenfolge wird gemischt und der
 * Index der richtigen Antwort nach dem Mischen zurückgegeben.
 *
 * @param {{question:string, answers:string[]}} payload
 * @param {(arr:any[])=>any[]} [shuffle]  injizierbar für deterministische Tests
 * @returns {{question:string, options:string[], correct:number}}
 */
export function mapVocabPayload(payload, shuffle = defaultShuffle) {
    const opts = shuffle(payload.answers.map((text, i) => ({ text, correct: i === 0 })));
    return {
        question: `Übersetze „${payload.question}“ ins Englische:`,
        options: opts.map(o => o.text),
        correct: opts.findIndex(o => o.correct),
    };
}

/** Liest die Fehlermeldung aus einem Error-Payload (verschiedene Schreibweisen). */
export function extractErrorMessage(payload) {
    return payload?.ErrorMessage
        || payload?.errorMessage
        || 'Vokabel konnte nicht geladen werden.';
}

/**
 * Lädt eine Vokabelfrage vom Backend (die "Verbindung").
 * Wirft nicht, sondern gibt ein Ergebnisobjekt zurück:
 *   Erfolg:  { ok: true,  vocab: {question, options, correct} }
 *   Fehler:  { ok: false, error: "<Meldung>" }
 *
 * @param {object}   opts
 * @param {string}   [opts.apiBaseUrl="/api"]
 * @param {object}   opts.playerData              { game_id, user_id }
 * @param {Function} [opts.fetchImpl=fetch]       injizierbar für Tests
 * @param {string}   [opts.origin]                Basis für relative URLs
 * @param {Function} [opts.shuffle=defaultShuffle]
 */
export async function fetchVocabQuestion({
    apiBaseUrl = '/api',
    playerData,
    fetchImpl = (typeof fetch !== 'undefined' ? fetch : undefined),
    origin = defaultOrigin(),
    shuffle = defaultShuffle,
} = {}) {
    if (!hasValidPlayer(playerData)) {
        return { ok: false, error: 'Keine Spieldaten vorhanden.' };
    }

    try {
        const url = buildVocabUrl(apiBaseUrl, playerData, origin);
        const response = await fetchImpl(url);
        const data = await response.json();

        if (data.status === 'error') {
            return { ok: false, error: extractErrorMessage(data.payload) };
        }

        return { ok: true, vocab: mapVocabPayload(data.payload, shuffle) };
    } catch (err) {
        return { ok: false, error: `Verbindungsfehler: ${err.message}` };
    }
}
