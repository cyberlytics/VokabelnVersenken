/**
 * lib/placement-logic.js
 *
 * Reine, testbare Logik der Schiffsplatzierung (Battleship-Regeln) von
 * "Vokabeln Versenken". Bewusst frei von Svelte-/DOM-Abhängigkeiten: alle
 * Funktionen arbeiten auf einem einfachen Grid-Objekt ({ "A1": "empty"|"ship", … }).
 *
 * Die Komponente game-view.svelte enthält die gleiche Logik integriert in ihren
 * reaktiven Zustand; dieses Modul spiegelt sie als pure Funktionen für die Tests.
 */

export const COLS = ['A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J'];
export const ROWS = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];

export const SHIPS = [
    { name: 'Carrier', size: 5 },
    { name: 'Battleship', size: 4 },
    { name: 'Destroyer', size: 3 },
    { name: 'Submarine', size: 3 },
    { name: 'Patrol Boat', size: 2 },
];

/** Erzeugt ein leeres 10×10-Grid; jedes Feld ist "empty". */
export function createEmptyGrid() {
    const grid = {};
    COLS.forEach(c => ROWS.forEach(r => { grid[`${c}${r}`] = 'empty'; }));
    return grid;
}

/** Liefert alle (bis zu 8) orthogonalen und diagonalen Nachbarn eines Feldes. */
export function getNeighbors(key) {
    const col = key[0];
    const row = Number(key.slice(1));
    const colIndex = COLS.indexOf(col);
    const result = [];

    for (let dc = -1; dc <= 1; dc += 1) {
        for (let dr = -1; dr <= 1; dr += 1) {
            if (dc === 0 && dr === 0) continue;
            const nc = COLS[colIndex + dc];
            const nr = row + dr;
            if (nc && nr >= 1 && nr <= ROWS.length) {
                result.push(`${nc}${nr}`);
            }
        }
    }

    return result;
}

/**
 * Berechnet die Felder, die ein Schiff der Länge `size` ab `startKey` in der
 * gegebenen Orientierung belegen würde. Gibt [] zurück, wenn es über den Rand
 * hinausragt.
 */
export function computeCandidatePositions(startKey, size, orientation) {
    const col = startKey[0];
    const row = Number(startKey.slice(1));
    const startIndex = COLS.indexOf(col);
    const positions = [];

    for (let i = 0; i < size; i += 1) {
        const c = orientation === 'horizontal' ? COLS[startIndex + i] : col;
        const r = orientation === 'vertical' ? row + i : row;
        if (!c || r < 1 || r > ROWS.length) return [];
        positions.push(`${c}${r}`);
    }

    return positions;
}

/**
 * Liefert die konkrete Fehlermeldung, warum ein Schiff nicht auf den gegebenen
 * Positionen platziert werden darf – oder null, wenn die Platzierung gültig ist.
 * Spiegelt getPlacementError aus game-view.svelte (identische Meldungen).
 *
 * @param {string[]} positions
 * @param {Record<string,string>} grid
 * @param {string[]} [ignorePositions]  Felder, die beim Verschieben ignoriert
 *                                      werden (das zu bewegende Schiff selbst).
 * @returns {string|null}
 */
export function getPlacementError(positions, grid, ignorePositions = []) {
    if (!positions.length) return 'Das Schiff ragt über das Spielfeld hinaus.';
    const candidateSet = new Set(positions);
    const ignore = new Set(ignorePositions);

    for (const key of positions) {
        if (grid[key] !== 'empty' && !ignore.has(key)) {
            return 'Hier liegt bereits ein anderes Schiff.';
        }
        for (const neighbor of getNeighbors(key)) {
            if (!candidateSet.has(neighbor) && !ignore.has(neighbor) && grid[neighbor] === 'ship') {
                return 'Schiffe dürfen sich nicht berühren.';
            }
        }
    }

    return null;
}

/**
 * Prüft, ob ein Schiff auf den gegebenen Positionen platziert werden darf:
 * keine Überschneidung mit belegten Feldern und kein Berühren (inkl. diagonal)
 * anderer Schiffe. Dünner Wrapper um getPlacementError.
 *
 * @param {string[]} positions
 * @param {Record<string,string>} grid
 * @param {string[]} [ignorePositions]  Felder, die beim Verschieben ignoriert
 *                                      werden (das zu bewegende Schiff selbst).
 */
export function canPlacePositions(positions, grid, ignorePositions = []) {
    return getPlacementError(positions, grid, ignorePositions) === null;
}

/**
 * Platziert ein Schiff. Gibt ein neues Grid (ohne Mutation des Originals) und
 * das platzierte Schiff zurück. Wirft bei ungültiger Position.
 *
 * @returns {{ownCells: Record<string,string>, placedShip: object}}
 */
export function placeShip(grid, positions, ship) {
    if (!canPlacePositions(positions, grid)) {
        throw new Error('Ungültige Platzierung. Schiffe dürfen sich nicht berühren.');
    }

    const ownCells = { ...grid };
    positions.forEach(key => { ownCells[key] = 'ship'; });
    const placedShip = { ...ship, positions };

    return { ownCells, placedShip };
}

/**
 * Verschiebt ein bereits platziertes Schiff an neue Positionen. Gibt ein neues
 * Grid und ein aktualisiertes placedShips-Array zurück. Wirft bei ungültiger
 * Zielposition.
 *
 * @returns {{ownCells: Record<string,string>, placedShips: object[]}}
 */
export function movePlacedShip(grid, placedShips, index, newPositions, orientation) {
    const ship = placedShips[index];

    if (!canPlacePositions(newPositions, grid, ship.positions)) {
        throw new Error('Ungültige neue Position. Schiffe dürfen sich nicht berühren.');
    }

    const ownCells = { ...grid };
    ship.positions.forEach(key => { ownCells[key] = 'empty'; });
    newPositions.forEach(key => { ownCells[key] = 'ship'; });

    const updated = placedShips.map((s, i) => i === index
        ? { ...s, positions: newPositions, orientation }
        : s);

    return { ownCells, placedShips: updated };
}

/**
 * Prüft, ob ein Schiff mit dem gegebenen Namen bereits platziert wurde.
 * Spiegelt isShipPlaced aus game-view.svelte (freie Platzierungsreihenfolge).
 *
 * @param {{name:string}[]} placedShips
 * @param {string} shipName
 */
export function isShipPlaced(placedShips, shipName) {
    return placedShips.some(s => s.name === shipName);
}

/**
 * Index des nächsten noch nicht platzierten Schiffs in der Flottenliste `ships`
 * oder -1, wenn bereits alle platziert sind. Da Schiffe in beliebiger Reihenfolge
 * gesetzt werden können, ist das nicht zwingend placedShips.length.
 * Spiegelt nextUnplacedIdx aus game-view.svelte.
 *
 * @param {{name:string}[]} placedShips
 * @param {{name:string}[]} [ships]
 */
export function nextUnplacedIndex(placedShips, ships = SHIPS) {
    return ships.findIndex(s => !isShipPlaced(placedShips, s.name));
}
