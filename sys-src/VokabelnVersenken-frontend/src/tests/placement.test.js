/**
 * tests/placement.test.js
 *
 * Vollständige Testsuite für die Schiffsplatzierungslogik von
 * "Vokabeln Versenken" (Battleship-Variante).
 *
 * Ausführen:
 *   npx vitest run          (einmalig)
 *   npx vitest              (watch mode)
 */

import { describe, it, expect, beforeEach } from 'vitest';
import {
    COLS, ROWS, SHIPS,
    createEmptyGrid,
    getNeighbors,
    computeCandidatePositions,
    canPlacePositions,
    getPlacementError,
    placeShip,
    movePlacedShip,
    isShipPlaced,
    nextUnplacedIndex,
} from '../lib/placement-logic.js';

// ─── Hilfsfunktion ───────────────────────────────────────────────────────────

/**
 * Platziert alle fünf Schiffe nacheinander auf einem leeren Feld
 * an festen, regelkonformen Positionen und gibt den Endzustand zurück.
 * Dient als Basis für Integrationstests.
 *
 * Layout (H = horizontal, V = vertikal):
 *   Carrier      A1–E1  (H)
 *   Battleship   A3–D3  (H)
 *   Destroyer    A5–A7  (V)
 *   Submarine    C5–C7  (V)
 *   Patrol Boat  E5–E6  (V)
 */
function placeAllShips() {
    let grid = createEmptyGrid();
    const placed = [];

    const plan = [
        { ship: SHIPS[0], start: 'A1', orientation: 'horizontal' },
        { ship: SHIPS[1], start: 'A3', orientation: 'horizontal' },
        { ship: SHIPS[2], start: 'A5', orientation: 'vertical' },
        { ship: SHIPS[3], start: 'C5', orientation: 'vertical' },
        { ship: SHIPS[4], start: 'E5', orientation: 'vertical' },
    ];

    for (const { ship, start, orientation } of plan) {
        const positions = computeCandidatePositions(start, ship.size, orientation);
        const result = placeShip(grid, positions, { ...ship, orientation });
        grid = result.ownCells;
        placed.push(result.placedShip);
    }

    return { grid, placedShips: placed };
}


// ─── Tests ───────────────────────────────────────────────────────────────────

describe('createEmptyGrid', () => {
    it('erstellt genau 100 Felder', () => {
        const grid = createEmptyGrid();
        expect(Object.keys(grid)).toHaveLength(100);
    });

    it('jedes Feld ist initial "empty"', () => {
        const grid = createEmptyGrid();
        for (const val of Object.values(grid)) {
            expect(val).toBe('empty');
        }
    });

    it('enthält Felder von A1 bis J10', () => {
        const grid = createEmptyGrid();
        expect(grid['A1']).toBeDefined();
        expect(grid['J10']).toBeDefined();
        expect(grid['E5']).toBeDefined();
    });
});


describe('getNeighbors', () => {
    it('Ecke A1 hat genau 3 Nachbarn', () => {
        expect(getNeighbors('A1')).toHaveLength(3);
    });

    it('Randfeld A5 hat genau 5 Nachbarn', () => {
        expect(getNeighbors('A5')).toHaveLength(5);
    });

    it('Mittelfeld E5 hat genau 8 Nachbarn', () => {
        expect(getNeighbors('E5')).toHaveLength(8);
    });

    it('Nachbarn enthalten keine Felder außerhalb des Spielfelds', () => {
        const allKeys = new Set(
            COLS.flatMap(c => ROWS.map(r => `${c}${r}`))
        );
        for (const col of COLS) {
            for (const row of ROWS) {
                for (const neighbor of getNeighbors(`${col}${row}`)) {
                    expect(allKeys.has(neighbor)).toBe(true);
                }
            }
        }
    });

    it('gibt keine doppelten Nachbarn zurück', () => {
        const neighbors = getNeighbors('F6');
        expect(neighbors).toHaveLength(new Set(neighbors).size);
    });
});


describe('computeCandidatePositions', () => {
    it('horizontale Platzierung: A1, Länge 3 → [A1, B1, C1]', () => {
        expect(computeCandidatePositions('A1', 3, 'horizontal')).toEqual(['A1', 'B1', 'C1']);
    });

    it('vertikale Platzierung: A1, Länge 3 → [A1, A2, A3]', () => {
        expect(computeCandidatePositions('A1', 3, 'vertical')).toEqual(['A1', 'A2', 'A3']);
    });

    it('horizontaler Überlauf über rechten Rand gibt []', () => {
        // H1 + 4 Felder → I1, J1, ??? (kein K)
        expect(computeCandidatePositions('H1', 4, 'horizontal')).toEqual([]);
    });

    it('vertikaler Überlauf über unteren Rand gibt []', () => {
        expect(computeCandidatePositions('A9', 3, 'vertical')).toEqual([]);
    });

    it('einzelnes Feld (Länge 1) gibt genau dieses Feld zurück', () => {
        expect(computeCandidatePositions('D5', 1, 'horizontal')).toEqual(['D5']);
        expect(computeCandidatePositions('D5', 1, 'vertical')).toEqual(['D5']);
    });

    it('Carrier (Länge 5) horizontal ab F1 → [F1,G1,H1,I1,J1]', () => {
        expect(computeCandidatePositions('F1', 5, 'horizontal')).toEqual(['F1', 'G1', 'H1', 'I1', 'J1']);
    });

    it('Carrier (Länge 5) horizontal ab G1 → [] (Überlauf)', () => {
        expect(computeCandidatePositions('G1', 5, 'horizontal')).toEqual([]);
    });

    it('gibt immer genau `size` Felder zurück (falls kein Überlauf)', () => {
        for (const ship of SHIPS) {
            const positions = computeCandidatePositions('A1', ship.size, 'horizontal');
            expect(positions).toHaveLength(ship.size);
        }
    });
});


describe('canPlacePositions', () => {
    let grid;
    beforeEach(() => { grid = createEmptyGrid(); });

    it('leeres Feld: jede gültige Position ist erlaubt', () => {
        const positions = computeCandidatePositions('D4', 3, 'horizontal');
        expect(canPlacePositions(positions, grid)).toBe(true);
    });

    it('gibt false zurück bei leerer Positions-Liste', () => {
        expect(canPlacePositions([], grid)).toBe(false);
    });

    it('gibt false zurück wenn Kandidat auf belegtem Feld liegt', () => {
        grid['D4'] = 'ship';
        const positions = ['D3', 'D4', 'D5'];
        expect(canPlacePositions(positions, grid)).toBe(false);
    });

    it('gibt false bei direkt benachbarten Schiffen zurück (orthogonal)', () => {
        // Schiff auf E5, E6, E7 → neues Schiff auf F5, F6, F7 wäre direkt daneben
        ['E5', 'E6', 'E7'].forEach(k => { grid[k] = 'ship'; });
        const candidate = computeCandidatePositions('F5', 3, 'vertical');
        expect(canPlacePositions(candidate, grid)).toBe(false);
    });

    it('gibt false bei diagonal berührenden Schiffen zurück', () => {
        grid['E5'] = 'ship'; // einzelnes Schiff
        // D4 ist diagonal zu E5 → Schiff ab D4 vertikal würde D4 belegen
        const candidate = ['D4', 'D5'];
        expect(canPlacePositions(candidate, grid)).toBe(false);
    });

    it('lässt Schiff mit einem Feld Abstand zu (orthogonal)', () => {
        ['E5', 'E6', 'E7'].forEach(k => { grid[k] = 'ship'; });
        // G5–G7 hat zwei Felder Abstand zu E → erlaubt
        const candidate = computeCandidatePositions('G5', 3, 'vertical');
        expect(canPlacePositions(candidate, grid)).toBe(true);
    });

    it('ignoriert ignorierte Felder beim Verschieben', () => {
        // Schiff auf E5, E6, E7 – dieses Schiff soll verschoben werden
        ['E5', 'E6', 'E7'].forEach(k => { grid[k] = 'ship'; });
        // Neue Position direkt daneben F5–F7 wäre normalerweise ungültig,
        // aber da das alte Schiff ignoriert wird, ist es gültig
        const candidate = computeCandidatePositions('F5', 3, 'vertical');
        expect(canPlacePositions(candidate, grid, ['E5', 'E6', 'E7'])).toBe(true);
    });
});


describe('getPlacementError', () => {
    let grid;
    beforeEach(() => { grid = createEmptyGrid(); });

    it('gültige Platzierung auf leerem Feld → null', () => {
        const positions = computeCandidatePositions('D4', 3, 'horizontal');
        expect(getPlacementError(positions, grid)).toBeNull();
    });

    it('leere Positions-Liste → Spielfeld-Meldung', () => {
        expect(getPlacementError([], grid)).toBe('Das Schiff ragt über das Spielfeld hinaus.');
    });

    it('über den Rand hinaus (computeCandidatePositions liefert []) → Spielfeld-Meldung', () => {
        const positions = computeCandidatePositions('G1', 5, 'horizontal');
        expect(getPlacementError(positions, grid)).toBe('Das Schiff ragt über das Spielfeld hinaus.');
    });

    it('Feld bereits belegt → Belegt-Meldung', () => {
        grid['D4'] = 'ship';
        expect(getPlacementError(['D3', 'D4', 'D5'], grid)).toBe('Hier liegt bereits ein anderes Schiff.');
    });

    it('berührt ein anderes Schiff orthogonal → Berühren-Meldung', () => {
        ['E5', 'E6', 'E7'].forEach(k => { grid[k] = 'ship'; });
        const candidate = computeCandidatePositions('F5', 3, 'vertical');
        expect(getPlacementError(candidate, grid)).toBe('Schiffe dürfen sich nicht berühren.');
    });

    it('berührt ein anderes Schiff diagonal → Berühren-Meldung', () => {
        grid['E5'] = 'ship';
        expect(getPlacementError(['D4', 'D5'], grid)).toBe('Schiffe dürfen sich nicht berühren.');
    });

    it('ignorierte Felder beim Verschieben → null', () => {
        ['E5', 'E6', 'E7'].forEach(k => { grid[k] = 'ship'; });
        const candidate = computeCandidatePositions('F5', 3, 'vertical');
        expect(getPlacementError(candidate, grid, ['E5', 'E6', 'E7'])).toBeNull();
    });

    it('ist konsistent mit canPlacePositions (null ⇔ true)', () => {
        ['E5', 'E6', 'E7'].forEach(k => { grid[k] = 'ship'; });
        const ok = computeCandidatePositions('G5', 3, 'vertical');   // 2 Felder Abstand → gültig
        const bad = computeCandidatePositions('F5', 3, 'vertical');  // direkt daneben → ungültig
        expect(getPlacementError(ok, grid) === null).toBe(canPlacePositions(ok, grid));
        expect(getPlacementError(bad, grid) === null).toBe(canPlacePositions(bad, grid));
    });
});


describe('placeShip', () => {
    let grid;
    beforeEach(() => { grid = createEmptyGrid(); });

    it('setzt die Felder auf "ship"', () => {
        const positions = computeCandidatePositions('B2', 3, 'horizontal');
        const { ownCells } = placeShip(grid, positions, { ...SHIPS[2], orientation: 'horizontal' });
        positions.forEach(k => expect(ownCells[k]).toBe('ship'));
    });

    it('gibt ein neues Grid-Objekt zurück (keine Mutation)', () => {
        const positions = computeCandidatePositions('B2', 3, 'horizontal');
        const { ownCells } = placeShip(grid, positions, { ...SHIPS[2], orientation: 'horizontal' });
        expect(ownCells).not.toBe(grid);
        expect(grid['B2']).toBe('empty'); // Original unverändert
    });

    it('gibt das placedShip-Objekt mit Positions-Array zurück', () => {
        const positions = computeCandidatePositions('C3', 4, 'horizontal');
        const { placedShip } = placeShip(grid, positions, { ...SHIPS[1], orientation: 'horizontal' });
        expect(placedShip.positions).toEqual(positions);
        expect(placedShip.name).toBe('Battleship');
        expect(placedShip.size).toBe(4);
    });

    it('wirft bei ungültiger Position einen Fehler', () => {
        grid['B2'] = 'ship'; // Konflikt
        const positions = ['A2', 'B2', 'C2'];
        expect(() => placeShip(grid, positions, SHIPS[2])).toThrow('Ungültige Platzierung');
    });

    it('belässt nicht-belegte Felder auf "empty"', () => {
        const positions = computeCandidatePositions('A1', 2, 'horizontal');
        const { ownCells } = placeShip(grid, positions, { ...SHIPS[4], orientation: 'horizontal' });
        expect(ownCells['C1']).toBe('empty');
        expect(ownCells['A2']).toBe('empty');
    });
});


describe('movePlacedShip', () => {
    it('räumt alte Felder und belegt neue', () => {
        let grid = createEmptyGrid();
        const positions = ['A1', 'B1', 'C1'];
        const { ownCells: g1, placedShip } = placeShip(grid, positions, { ...SHIPS[2], orientation: 'horizontal' });
        const placedShips = [placedShip];

        const newPositions = ['A3', 'B3', 'C3'];
        const { ownCells: g2 } = movePlacedShip(g1, placedShips, 0, newPositions, 'horizontal');

        // Alte Felder leer
        positions.forEach(k => expect(g2[k]).toBe('empty'));
        // Neue Felder belegt
        newPositions.forEach(k => expect(g2[k]).toBe('ship'));
    });

    it('aktualisiert das placedShips-Array korrekt', () => {
        let grid = createEmptyGrid();
        const positions = ['A1', 'B1'];
        const { ownCells: g1, placedShip } = placeShip(grid, positions, { ...SHIPS[4], orientation: 'horizontal' });
        const placedShips = [placedShip];

        const newPositions = ['H8', 'H9'];
        const { placedShips: updated } = movePlacedShip(g1, placedShips, 0, newPositions, 'vertical');

        expect(updated[0].positions).toEqual(newPositions);
        expect(updated[0].orientation).toBe('vertical');
    });

    it('wirft wenn neue Position ungültig ist', () => {
        let grid = createEmptyGrid();
        const posA = ['A1', 'B1'];
        const posB = ['D1', 'E1'];
        const { ownCells: g1, placedShip: s1 } = placeShip(grid, posA, { ...SHIPS[4], orientation: 'horizontal' });
        const { ownCells: g2, placedShip: s2 } = placeShip(g1, posB, { ...SHIPS[4], orientation: 'horizontal' });
        const placedShips = [s1, s2];

        // Schiff 1 direkt neben Schiff 2 → ungültig
        expect(() => movePlacedShip(g2, placedShips, 0, ['C1', 'D1'], 'horizontal'))
            .toThrow('Ungültige neue Position');
    });
});


describe('Vollständige Flotte platzieren (Integrationstest)', () => {
    it('platziert alle 5 Schiffe ohne Fehler', () => {
        expect(() => placeAllShips()).not.toThrow();
    });

    it('liefert genau 5 platzierte Schiffe', () => {
        const { placedShips } = placeAllShips();
        expect(placedShips).toHaveLength(5);
    });

    it('jedes Schiff hat die korrekte Anzahl Felder', () => {
        const { placedShips } = placeAllShips();
        for (const ship of placedShips) {
            expect(ship.positions).toHaveLength(ship.size);
        }
    });

    it('kein Feld wird von zwei Schiffen belegt', () => {
        const { placedShips } = placeAllShips();
        const allPositions = placedShips.flatMap(s => s.positions);
        const unique = new Set(allPositions);
        expect(unique.size).toBe(allPositions.length);
    });

    it('belegte Felder im Grid sind korrekt als "ship" markiert', () => {
        const { grid, placedShips } = placeAllShips();
        const allPositions = placedShips.flatMap(s => s.positions);
        allPositions.forEach(k => expect(grid[k]).toBe('ship'));
    });

    it('nicht belegte Felder bleiben "empty"', () => {
        const { grid, placedShips } = placeAllShips();
        const shipSet = new Set(placedShips.flatMap(s => s.positions));
        const total = COLS.length * ROWS.length;
        const emptyCount = Object.values(grid).filter(v => v === 'empty').length;
        expect(emptyCount).toBe(total - shipSet.size);
    });

    it('kein Schiff berührt ein anderes (inkl. diagonal)', () => {
        const { grid, placedShips } = placeAllShips();
        for (const ship of placedShips) {
            for (const pos of ship.positions) {
                const shipSet = new Set(placedShips.flatMap(s => s.positions));
                for (const neighbor of getNeighbors(pos)) {
                    if (!ship.positions.includes(neighbor)) {
                        expect(grid[neighbor]).not.toBe('ship');
                    }
                }
            }
        }
    });

    it('Schiffsnamen entsprechen der SHIPS-Reihenfolge', () => {
        const { placedShips } = placeAllShips();
        SHIPS.forEach((ship, i) => {
            expect(placedShips[i].name).toBe(ship.name);
        });
    });

    it('Gesamtzahl belegter Felder = 5+4+3+3+2 = 17', () => {
        const { grid } = placeAllShips();
        const shipCells = Object.values(grid).filter(v => v === 'ship').length;
        expect(shipCells).toBe(17);
    });

    it('Schiff kann nach vollständiger Platzierung verschoben werden', () => {
        const { grid, placedShips } = placeAllShips();

        // Patrol Boat (Index 4) von E5–E6 nach H1–H2 verschieben
        const newPositions = ['H1', 'H2'];
        const { placedShips: updated } = movePlacedShip(
            grid, placedShips, 4, newPositions, 'vertical'
        );
        expect(updated[4].positions).toEqual(newPositions);
    });
});


describe('isShipPlaced', () => {
    it('leere Flotte: kein Schiff ist platziert', () => {
        expect(isShipPlaced([], 'Carrier')).toBe(false);
    });

    it('erkennt platzierte Schiffe am Namen', () => {
        const placed = [{ name: 'Carrier' }, { name: 'Destroyer' }];
        expect(isShipPlaced(placed, 'Carrier')).toBe(true);
        expect(isShipPlaced(placed, 'Destroyer')).toBe(true);
    });

    it('noch nicht platzierte Schiffe ergeben false', () => {
        const placed = [{ name: 'Carrier' }];
        expect(isShipPlaced(placed, 'Battleship')).toBe(false);
    });
});


describe('nextUnplacedIndex', () => {
    it('leere Flotte → 0 (erstes Schiff der Liste)', () => {
        expect(nextUnplacedIndex([])).toBe(0);
    });

    it('liefert den ersten offenen Index, auch bei freier Reihenfolge', () => {
        // Carrier (0) und Destroyer (2) platziert, Battleship (1) noch offen
        const placed = [{ name: 'Carrier' }, { name: 'Destroyer' }];
        expect(nextUnplacedIndex(placed)).toBe(1);
    });

    it('überspringt zusammenhängend platzierte Schiffe am Anfang', () => {
        const placed = [{ name: 'Carrier' }, { name: 'Battleship' }];
        expect(nextUnplacedIndex(placed)).toBe(2); // Destroyer
    });

    it('alle Schiffe platziert → -1', () => {
        const placed = SHIPS.map(s => ({ name: s.name }));
        expect(nextUnplacedIndex(placed)).toBe(-1);
    });
});