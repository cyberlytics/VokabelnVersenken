<script>
  import { createEventDispatcher, onDestroy } from 'svelte';
  import { fetchVocabQuestion } from './lib/vocab-logic.js';
  import {
    shoot, fetchEnemyShots, fetchTurn, endTurn,
    parseShotBoard, parseEnemyShots, isFleetDefeated, sunkShipTypes,
    keyToXY, mapShipNameToType,
  } from './lib/game-logic.js';
  // Reine Platzierungslogik (Battleship-Regeln) – einzige Quelle der Wahrheit,
  // separat getestet in tests/placement.test.js. Diese Komponente hält nur den
  // reaktiven Zustand und reicht ihn (ownCells, placedShips) an die Funktionen durch.
  import {
    COLS, ROWS, SHIPS,
    computeCandidatePositions,
    getPlacementError as placementErrorPure,
    isShipPlaced as isShipNamePlaced,
    nextUnplacedIndex,
  } from './lib/placement-logic.js';
  export let playerData = null;

  let cells = {};
  let ownCells = {};
  COLS.forEach(c => ROWS.forEach(r => { cells[c+r] = 'empty'; ownCells[c+r] = 'empty'; }));

  let placementPhase = true;
  let orientation = 'horizontal';
  let selectedShipIdx = 0;
  let placedShips = [];
  let hoverKey = null;
  let dragShip = null;
  let activeListIndex = null;

  // Zustandsgebundene Wrapper um die reine lib-Logik: kein eigenes Regelwissen,
  // sie setzen nur ownCells/placedShips ein und mappen die Komponenten-Indexsemantik
  // (ignorePlacedIndex bzw. SHIPS-Index) auf die parameterbasierte lib-API.
  function getPlacementError(positions, ignorePlacedIndex = null) {
    const ignore = ignorePlacedIndex != null ? placedShips[ignorePlacedIndex].positions : [];
    return placementErrorPure(positions, ownCells, ignore);
  }

  function canPlacePositions(positions, ignorePlacedIndex = null) {
    return getPlacementError(positions, ignorePlacedIndex) === null;
  }

  function isShipPlaced(index) {
    return isShipNamePlaced(placedShips, SHIPS[index].name);
  }

  function nextUnplacedIdx() {
    return nextUnplacedIndex(placedShips, SHIPS);
  }

  // Aktuelle Vokabelfrage vom Backend (GET /GetVocabularyQuestion via lib/vocab-logic.js).
  let vocab = null;         // geladene Frage {question, options, correct} oder null
  let vocabLoading = false; // true, solange die Anfrage läuft
  let vocabError = '';      // Backend-/Verbindungsfehler für die Anzeige

  let selectedAnswer = null;
  let canShoot = false;
  let feedback = '';
  let placementFeedback = `Platziere ${SHIPS[0].name} (${SHIPS[0].size}) auf deinem Feld.`;

  // Spielphase: Zustandsmaschine + Synchronisation über das Backend (B1–B3).
  let turnPhase = 'waiting';   // 'waiting' | 'myTurn' | 'gameOver' (erst nach der Platzierung relevant)
  let ownShotOverlay = {};     // Schüsse des Gegners auf mein Brett: key -> 'miss'|'hit'|'sunk'
  let gameResult = null;       // 'won' | 'lost'
  let turnCounter = 0;         // lokaler Zähler für den turn-Parameter der API
  let turnPollId = null;       // setInterval-Handle des Zug-Pollings
  let pollInFlight = false;    // verhindert überlappende pollTurn-Aufrufe
  let enemySunkTypes = new Set(); // versenkte Schiffstypen des Gegners (aus /Shoot board)
  let ownSunkTypes = new Set();   // versenkte eigene Schiffstypen (aus /GetEnemyShots)
  let revealTimer = null;         // kurze Pause, um das eigene Schussergebnis zu zeigen

  const dispatch = createEventDispatcher();
  let timerSeconds = 20;
  const interval = setInterval(() => {
    if (turnPhase === 'myTurn' && timerSeconds > 0) timerSeconds--;
  }, 1000);

  // Handle global key presses while placing ships.
  // Toggles `orientation` between horizontal/vertical when the user
  // presses the 'o' key during the placement phase.
  function handleGlobalKeyDown(event) {
    if (!placementPhase) return;
    if (event.key?.toLowerCase() === 'o') {
      event.preventDefault();
      orientation = orientation === 'horizontal' ? 'vertical' : 'horizontal';
    }
  }

  onDestroy(() => {
    clearInterval(interval);
    clearTimeout(revealTimer);
    stopTurnPolling();
    window.removeEventListener('keydown', handleGlobalKeyDown);
  });

  import { onMount } from 'svelte';
  onMount(() => {
    window.addEventListener('keydown', handleGlobalKeyDown);
  });

  // Frontend API helper (same pattern as in App.svelte)
  const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? '/api';

  async function callApi(endpoint, params = {}) {
    try {
      const url = new URL(`${API_BASE_URL}${endpoint}`, window.location.origin);
      Object.keys(params).forEach(key => url.searchParams.append(key, params[key]));
      const response = await fetch(url.toString());
      const data = await response.json();
      if (data.status === 'error') {
        placementFeedback = data.payload?.ErrorMessage || data.payload?.errorMessage || 'Ein Fehler ist aufgetreten.';
        return null;
      }
      return data.payload;
    } catch (err) {
      placementFeedback = `Verbindungsfehler: ${err.message}`;
      return null;
    }
  }

  // mapShipNameToType wird aus lib/game-logic.js importiert (siehe oben).

  // Welches Brett wird gezeigt? Eigenes Brett beim Platzieren/Warten (und bei Niederlage),
  // gegnerisches Brett, wenn ich am Zug bin (bzw. bei Sieg).
  $: showOwnBoard = placementPhase || turnPhase === 'waiting' || (turnPhase === 'gameOver' && gameResult === 'lost');
  $: timerLabel = (!placementPhase && turnPhase === 'myTurn')
    ? '0:' + String(timerSeconds).padStart(2, '0')
    : '--';
  $: statusLabel = placementPhase ? 'Schiffe platzieren'
    : turnPhase === 'myTurn' ? 'Du bist am Zug'
    : turnPhase === 'gameOver' ? (gameResult === 'won' ? 'Gewonnen' : 'Verloren')
    : 'Gegner ist am Zug';

  // Flotten-Anzeige in der Spielphase: gegnerische + eigene Flotte mit versenkten Schiffen.
  $: fleets = [
    { title: 'Gegnerische Flotte', sunkTypes: enemySunkTypes },
    { title: 'Meine Flotte', sunkTypes: ownSunkTypes },
  ];
  $: allShipsPlaced = placedShips.length >= SHIPS.length;
  // Reaktives Set der platzierten Schiffsnamen, damit das Template (class:ship-placed
  // etc.) bei Änderungen von placedShips zuverlässig aktualisiert wird.
  $: placedNames = new Set(placedShips.map(p => p.name));
  $: activeListIndex = dragShip
    ? SHIPS.findIndex(s => s.name === dragShip.ship.name)
    : (placementPhase && !allShipsPlaced ? selectedShipIdx : null);
  // Kein aktives Schiff (und damit keine Hover-Vorschau), wenn alle platziert sind
  // und nichts zum Verschieben „in der Hand" ist.
  $: currentShip = dragShip ? dragShip.ship : (allShipsPlaced ? null : SHIPS[selectedShipIdx]);
  $: gameOverShots = Object.values(cells).filter(value => value === 'miss' || value === 'hit' || value === 'sunk');
  $: gameOverShotCount = gameOverShots.length;
  $: gameOverHitCount = gameOverShots.filter(value => value === 'hit' || value === 'sunk').length;
  $: gameOverMissCount = gameOverShots.filter(value => value === 'miss').length;
  $: gameOverAccuracy = gameOverShotCount > 0 ? Math.round(gameOverHitCount * 100 / gameOverShotCount) : 0;
  $: gameOverShipCount = enemySunkTypes.size;
  $: gameOverTitle = gameResult === 'won' ? 'Du hast gewonnen!' : 'Du hast verloren.';
  $: gameOverDescription = gameResult === 'won'
    ? 'Glückwunsch – alle gegnerischen Schiffe wurden versenkt.'
    : 'Schade, deine Flotte ist untergegangen.';
  $: previewPositions = placementPhase && hoverKey && currentShip
      ? computeCandidatePositions(hoverKey, currentShip.size, orientation)
      : [];
  $: previewValid = placementPhase && previewPositions.length > 0 && canPlacePositions(previewPositions, dragShip?.placedIndex);

  function findPlacedShipIndex(key) {
    return placedShips.findIndex(ship => ship.positions.includes(key));
  }

  // Find the index of the placed ship that occupies `key`, or -1 if none.

  function beginDrag(event, key) {
    const placedIndex = findPlacedShipIndex(key);
    if (placedIndex === -1) return;
    dragShip = { placedIndex, ship: placedShips[placedIndex] };
    event.dataTransfer?.setData('text/plain', key);
    event.dataTransfer?.setData('application/x-ship', String(placedIndex));
    event.dataTransfer.effectAllowed = 'move';
    placementFeedback = `Du hast ${placedShips[placedIndex].name} in der Hand. Ziehe es auf ein neues Feld.`;
  }

  // Begin dragging an already placed ship: set drag state and attach
  // the ship index to the drag event so it can be moved on drop.

  function handleDragOver(event, key) {
    if (!placementPhase || !dragShip) return;
    event.preventDefault();
    hoverKey = key;
  }

  // Handle dragover on a cell during ship dragging and update hover state.

  function handleDrop(event, key) {
    event.preventDefault();
    if (!placementPhase || !dragShip) return;
    const positions = computeCandidatePositions(key, dragShip.ship.size, orientation);
    const dropError = getPlacementError(positions, dragShip.placedIndex);
    if (dropError) {
      placementFeedback = dropError;
      return;
    }
    movePlacedShip(dragShip.placedIndex, positions);
  }

  // Drop handler for repositioning a dragged ship. Validates the new
  // placement and updates the ship positions if valid.

  function handleDragEnd() {
    if (!placementPhase) return;
    dragShip = null;
    hoverKey = null;
  }

  // Clean up drag state when a drag operation ends.

  function movePlacedShip(index, positions) {
    const ship = placedShips[index];
    ship.positions.forEach(key => { ownCells[key] = 'empty'; });
    positions.forEach(key => { ownCells[key] = 'ship'; });
    placedShips = placedShips.map((s, i) => i === index
      ? { ...s, positions, orientation }
      : s);
    ownCells = { ...ownCells };
    dragShip = null;
    hoverKey = null;
    placementFeedback = `${ship.name} wurde verschoben.`;
  }

  // Move an already placed ship to `positions`: update `ownCells` and
  // the `placedShips` array, and reset drag/hover UI state.

  function selectShipForMove(shipsIdx) {
    if (!placementPhase) return;
    const placedIndex = placedShips.findIndex(p => p.name === SHIPS[shipsIdx].name);
    if (placedIndex === -1) return;
    dragShip = { placedIndex, ship: placedShips[placedIndex] };
    placementFeedback = `Wähle ein neues Startfeld für ${SHIPS[shipsIdx].name}.`;
  }

  function selectShipForPlacement(shipsIdx) {
    if (!placementPhase || allShipsPlaced) return;
    if (isShipPlaced(shipsIdx)) return;
    selectedShipIdx = shipsIdx;
    dragShip = null;
    placementFeedback = `Platziere ${SHIPS[shipsIdx].name} (${SHIPS[shipsIdx].size}).`;
  }

  function placeShip(startKey) {
    if (allShipsPlaced) return;
    const positions = computeCandidatePositions(startKey, currentShip.size, orientation);
    const placementError = getPlacementError(positions);
    if (placementError) {
      placementFeedback = placementError;
      return;
    }

    positions.forEach(key => { ownCells[key] = 'ship'; });
    ownCells = { ...ownCells };
    placedShips = [...placedShips, { ...currentShip, orientation, positions }];
    hoverKey = null;

    const next = nextUnplacedIdx();
    if (next === -1) {
      placementFeedback = 'Alle Schiffe sind platziert. Drücke „Spiel starten”.';
    } else {
      selectedShipIdx = next;
      placementFeedback = `Platziere ${SHIPS[next].name} (${SHIPS[next].size}).`;
    }
  }

  // Place the currently active ship starting at `startKey` if the
  // computed positions are valid. Updates `ownCells` and advances the
  // ship index, adjusting the placement feedback message.

  // Klick auf ein Spielfeld: in der Platzierungsphase ein „in der Hand"
  // gehaltenes Schiff (per Liste oder Drag gewählt) an die neue Position
  // verschieben, sonst das aktuelle Schiff platzieren; in der Spielphase schießen.
  function handleCellClick(key) {
    if (placementPhase) {
      if (dragShip) {
        const positions = computeCandidatePositions(key, dragShip.ship.size, orientation);
        const moveError = getPlacementError(positions, dragShip.placedIndex);
        if (moveError) {
          placementFeedback = moveError;
          return;
        }
        movePlacedShip(dragShip.placedIndex, positions);
        return;
      }
      placeShip(key);
      return;
    }
    if (turnPhase === 'myTurn') handleShot(key);
  }

  function resetPlacement() {
    ownCells = {};
    COLS.forEach(c => ROWS.forEach(r => { ownCells[c+r] = 'empty'; }));
    placedShips = [];
    selectedShipIdx = 0;
    orientation = 'horizontal';
    hoverKey = null;
    dragShip = null;
    placementFeedback = `Platziere ${SHIPS[0].name} (${SHIPS[0].size}) auf deinem Feld.`;
  }

  // Reset placement state to the initial empty board and clear placed ships.

  function finishPlacement() {
    if (!allShipsPlaced) return;
    // Send all placed ships to backend (one AddShip call per ship), then confirm placement
    (async () => {
      if (!playerData || playerData.game_id == null || playerData.user_id == null) {
        placementFeedback = 'Spieler- oder Spielinformationen fehlen.';
        return;
      }

      const gameId = Number(playerData.game_id);
      const playerId = Number(playerData.user_id);

      // send each ship via AddShip
      for (const s of placedShips) {
        const start = s.positions[0];
        const col = start[0];
        const row = Number(start.slice(1));
        const x = COLS.indexOf(col);
        const y = row - 1; // backend uses 0-based coordinates
        const type = mapShipNameToType(s.name);
        const orientChar = (s.orientation === 'horizontal' ? 'h' : 'v');

        const res = await callApi('/AddShip', { gameId, playerId, type, x, y, orientation: orientChar });
        if (!res) {
          // placementFeedback is set inside callApi on error
          return;
        }
      }

      // confirm placement
      const confirmRes = await callApi('/ConfirmPlacement', { gameId, playerId });
      if (!confirmRes) return;

      placementPhase = false;
      feedback = 'Warte auf den Gegner …';
      turnPhase = 'waiting';
      startTurnPolling(); // pollt /GetTurn, bis ich am Zug bin (lädt dann die Vokabelfrage)
    })();
  }

  function clearHover() {
    hoverKey = null;
  }

  // Clear any hover preview state for ship placement.

  // Holt die nächste Vokabelfrage vom Backend (lib/vocab-logic.js mischt die Antworten
  // und liefert den Index der richtigen mit), setzt den Antwortzustand zurück und
  // schaltet zwischen den UI-Zuständen vocabLoading / vocab / vocabError um.
  async function loadVocab() {
    vocabLoading = true;
    vocabError = '';
    selectedAnswer = null;
    const result = await fetchVocabQuestion({ apiBaseUrl: API_BASE_URL, playerData });
    vocabLoading = false;
    if (result.ok) {
      vocab = result.vocab;
    } else {
      vocab = null;
      vocabError = result.error;
    }
  }

  async function handleAnswer(index) {
    if (turnPhase !== 'myTurn') return;
    if (selectedAnswer !== null) return;
    if (!vocab) return; // ohne geladene Frage ist keine Auswahl möglich
    selectedAnswer = index;

    if (index === vocab.correct) {
      canShoot = true;
      feedback = 'Richtig – du darfst schießen!';
    } else {
      // Falsche Antwort: Zug ohne Schuss an den Gegner abgeben (B3) und auf ihn warten.
      feedback = 'Falsch – Gegner ist am Zug.';
      canShoot = false;
      await endTurn({ apiBaseUrl: API_BASE_URL, playerData });
      turnCounter += 1;
      turnPhase = 'waiting';
      startTurnPolling();
    }
  }

  // Handle the player's answer selection for the current vocab question.
  // If the answer is correct, allow a shot (`canShoot = true`). If
  // incorrect, immediately end the turn (no shot) and start polling
  // for the opponent's move.

  async function handleShot(key) {
    if (turnPhase !== 'myTurn' || !canShoot) return;
    if (cells[key] !== 'empty') return;

    const { x, y } = keyToXY(key);
    const res = await shoot({ apiBaseUrl: API_BASE_URL, playerData, turn: turnCounter, x, y });
    if (!res.ok) { feedback = res.error; return; }

    // board = meine aktualisierte Sicht aufs Gegnerbrett (miss/hit/sunk).
    cells = { ...cells, ...parseShotBoard(res.payload.board) };
    enemySunkTypes = sunkShipTypes(res.payload.board);
    canShoot = false;
    selectedAnswer = null;
    turnCounter += 1;

    if (isFleetDefeated(res.payload.board)) { endGame('won'); return; }

    // Schussergebnis ~1 s auf dem Gegnerbrett zeigen, bevor zum eigenen Brett gewechselt wird.
    feedback = 'Schuss abgegeben …';
    clearTimeout(revealTimer);
    revealTimer = setTimeout(() => {
      feedback = 'Gegner ist am Zug.';
      turnPhase = 'waiting';
      startTurnPolling(); // erst jetzt auf den Gegnerzug warten
    }, 1000);
  }

  // Execute a shot at `key` when allowed. Calls the `shoot` helper,
  // updates the local view of the enemy board, records sunk ship
  // types, checks for victory, and then switches to polling for the
  // opponent after briefly showing the shot result.

  // Pollt /GetTurn (wer ist dran) + /GetEnemyShots (eigenes Brett), bis ich wieder
  // am Zug bin oder das Spiel endet. Startet nach jedem eigenen Zugende.
  function startTurnPolling() {
    stopTurnPolling();
    turnPollId = setInterval(pollTurn, 1500);
    pollTurn(); // sofort, nicht erst nach 1,5 s
  }

  function stopTurnPolling() {
    if (turnPollId) { clearInterval(turnPollId); turnPollId = null; }
  }

  async function pollTurn() {
    if (turnPhase !== 'waiting' || pollInFlight) return;
    pollInFlight = true;
    try {
      // 1. Eigenes Brett aus den Gegner-Schüssen aktualisieren + eigene Niederlage erkennen.
      const shotsRes = await fetchEnemyShots({ apiBaseUrl: API_BASE_URL, playerData, turn: turnCounter });
      if (shotsRes.ok) {
        ownShotOverlay = parseEnemyShots(shotsRes.payload.enemy_shots);
        ownSunkTypes = sunkShipTypes(shotsRes.payload.enemy_shots);
        if (isFleetDefeated(shotsRes.payload.enemy_shots)) { endGame('lost'); return; }
      }
      // 2. Zug-Besitz / Sieger abfragen (B1).
      const turnRes = await fetchTurn({ apiBaseUrl: API_BASE_URL, playerData });
      if (!turnRes.ok) return; // Endpunkt evtl. noch nicht verfügbar -> weiter pollen
      const { current_turn, winner } = turnRes.payload;
      if (winner !== null && winner !== undefined) {
        endGame(Number(winner) === Number(playerData.user_id) ? 'won' : 'lost');
        return;
      }
      if (Number(current_turn) === Number(playerData.user_id)) {
        stopTurnPolling();
        turnPhase = 'myTurn';
        timerSeconds = 20; // Zug-Timer neu starten
        feedback = '';
        await loadVocab(); // Vokabelfrage für meinen Zug laden
      }
    } finally {
      pollInFlight = false;
    }
  }

  function endGame(result) {
    stopTurnPolling();
    gameResult = result;
    turnPhase = 'gameOver';
    canShoot = false;
    feedback = result === 'won'
      ? 'Gewonnen! Alle gegnerischen Schiffe versenkt.'
      : 'Verloren – deine Flotte ist versenkt.';
  }

  // Finalize the game with `result` either 'won' or 'lost'. Stops
  // polling, sets the game-over state and displays appropriate
  // feedback to the user.

  function optionClass(index) {
    // neutral, solange keine Frage geladen ist oder noch nicht geantwortet wurde
    if (!vocab || selectedAnswer === null) return 'opt';
    if (index === vocab.correct) return 'opt correct';
    if (index === selectedAnswer) return 'opt wrong';
    return 'opt';
  }

  // Compute the CSS class for an answer option button based on whether
  // the question has been answered and whether this option is correct
  // or was chosen by the player.

  function handleBack() {
    dispatch('back');
  }

  // Notify the parent component that the user wants to go back to the
  // main menu by dispatching a 'back' event.
</script>

<!-- ── Markup ──────────────────────────────────────────────────────────── -->
<div class="game" class:playing={!placementPhase}>

  <!-- Status-Leiste -->
  <header class="status-bar">
    <button class="back-btn" on:click={handleBack}>Back</button>
    <span class="badge-turn">{statusLabel}</span>
    <span class="timer">
      <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor"
           stroke-width="2" aria-hidden="true">
        <circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/>
      </svg>
      {timerLabel}
    </span>
  </header>

  <!-- Hauptlayout -->
  <div class="layout">

    <!-- Spielfeld links -->
    <section class="board-section" aria-label={showOwnBoard ? 'Eigenes Spielfeld' : 'Gegnerisches Spielfeld'}>
      <h2 class="board-label">{showOwnBoard ? 'Dein Spielfeld' : 'Das Spielfeld meines Gegners'}</h2>
      <div class="board-wrap" on:mouseleave={clearHover}>
        <div class="board-grid">
          <div class="hdr"></div>
          {#each COLS as col}
            <div class="hdr">{col}</div>
          {/each}
          {#each ROWS as row}
            <div class="hdr row-hdr">{row}</div>
            {#each COLS as col}
              {@const key = col + row}
              <button
                class="cell"
                class:own-ship={showOwnBoard && ownCells[key] === 'ship'}
                class:preview={placementPhase && previewPositions.includes(key) && previewValid}
                class:invalid={placementPhase && previewPositions.includes(key) && !previewValid}
                draggable={placementPhase && ownCells[key] === 'ship'}
                disabled={placementPhase
                  ? false
                  : turnPhase === 'myTurn' ? (cells[key] !== 'empty' || !canShoot) : true}
                on:mouseenter={() => hoverKey = key}
                on:dragstart={(event) => beginDrag(event, key)}
                on:dragover={(event) => handleDragOver(event, key)}
                on:drop={(event) => handleDrop(event, key)}
                on:dragend={handleDragEnd}
                on:click={() => handleCellClick(key)}
                aria-label={`Feld ${key}`}>
                {#if showOwnBoard}
                  {#if ownCells[key] === 'ship'}
                    <span class="ship-block"></span>
                  {/if}
                  {#if !placementPhase}
                    {#if ownShotOverlay[key] === 'miss'}
                      <span class="dot"></span>
                    {:else if ownShotOverlay[key] === 'hit'}
                      <span class="cross">✕</span>
                    {:else if ownShotOverlay[key] === 'sunk'}
                      <span class="cross cross-sunk">✕</span>
                    {/if}
                  {/if}
                {:else}
                  {#if cells[key] === 'miss'}
                    <span class="dot"></span>
                  {:else if cells[key] === 'hit'}
                    <span class="cross">✕</span>
                  {:else if cells[key] === 'sunk'}
                    <span class="cross cross-sunk">✕</span>
                  {/if}
                {/if}
              </button>
            {/each}
          {/each}
        </div>
      </div>
    </section>

    <!-- Rechtes Panel -->
    <aside class="right-panel" class:right-panel-play={!placementPhase}>
      {#if placementPhase}
        <div class="card placement-card">
          <p class="vocab-prompt">{placementFeedback}</p>
          <div class="placement-actions">
            <button class="opt" title="Oder drücke die O-Taste" on:click={() => orientation = orientation === 'horizontal' ? 'vertical' : 'horizontal'}>
              Orientierung: {orientation === 'horizontal' ? 'Horizontal' : 'Vertikal'}
            </button>
            <button class="opt" on:click={resetPlacement}>Zurücksetzen</button>
          </div>
          {#if allShipsPlaced}
            <button class="start-btn" on:click={finishPlacement}>Spiel starten</button>
          {/if}
        </div>

        <div class="card ships-card">
          <h3 class="ships-title">Deine Flotte</h3>
          {#each SHIPS as ship, index}
            {@const placed = placedNames.has(ship.name)}
            <div
              class="ship-row"
              class:ship-placed={placed}
              class:ship-active={index === activeListIndex}
              on:click={() => placed ? selectShipForMove(index) : selectShipForPlacement(index)}
            >
              <span class="ship-name">{ship.name}</span>
              <div class="ship-visual">
                {#each { length: ship.size } as _}
                  <div class="ship-cell" class:placed={placed}></div>
                {/each}
              </div>
              <span class="ship-status">{placed ? 'platziert' : 'offen'}</span>
            </div>
          {/each}
        </div>
      {:else if turnPhase === 'gameOver'}
        <div class="card game-over-card">
          <div class="game-over-header">
            <div class="game-over-icon" class:won={gameResult === 'won'} class:lost={gameResult === 'lost'}>
              {gameResult === 'won' ? '🏆' : '💀'}
            </div>
            <div>
              <h2 class="game-over-title">{gameOverTitle}</h2>
              <p class="game-over-text">{gameOverDescription}</p>
            </div>
          </div>

          <div class="game-over-stats">
            <div class="stat-row"><span>Runden</span><strong>{turnCounter}</strong></div>
            <div class="stat-row"><span>Schüsse</span><strong>{gameOverShotCount}</strong></div>
            <div class="stat-row"><span>Treffer</span><strong>{gameOverHitCount}</strong></div>
            <div class="stat-row"><span>Trefferquote</span><strong>{gameOverAccuracy}%</strong></div>
            <div class="stat-row"><span>Versenkte Schiffe</span><strong>{gameOverShipCount}/{SHIPS.length}</strong></div>
          </div>

          <div class="game-over-actions">
            <button class="start-btn" on:click={handleBack}>Zurück zum Hauptmenü</button>
          </div>
        </div>
      {:else}
        <div class="card vocab-card">
          {#if vocabLoading}
            <p class="vocab-prompt">Lade Vokabel…</p>
          {:else if vocabError}
            <p class="vocab-prompt">{vocabError}</p>
            <button class="opt" on:click={loadVocab}>Erneut versuchen</button>
          {:else if vocab}
            <p class="vocab-prompt">{vocab.question}</p>
            <div class="options">
              {#each vocab.options as opt, i}
                <button
                  class={optionClass(i)}
                  disabled={selectedAnswer !== null}
                  on:click={() => handleAnswer(i)}>
                  <span class="opt-key">{String.fromCharCode(65+i)}</span>
                  {opt}
                </button>
              {/each}
            </div>
          {/if}
          {#if feedback}
            <p class="feedback" class:feedback-good={canShoot} class:feedback-bad={!canShoot && selectedAnswer !== null}>
              {feedback}
            </p>
          {/if}
        </div>

        <div class="fleet-column">
          {#each fleets as fleet}
            <div class="card ships-card">
              <h3 class="ships-title">{fleet.title}</h3>
              {#each SHIPS as ship}
                {@const sunk = fleet.sunkTypes.has(mapShipNameToType(ship.name))}
                <div class="ship-row" class:ship-sunk={sunk}>
                  <span class="ship-name">{ship.name}</span>
                  <div class="ship-visual">
                    {#each { length: ship.size } as _}
                      <div class="ship-cell"></div>
                    {/each}
                  </div>
                  <span class="ship-status">{sunk ? 'versenkt' : 'aktiv'}</span>
                </div>
              {/each}
            </div>
          {/each}
        </div>
      {/if}
    </aside>
  </div>
</div>

<!-- ── Styles ──────────────────────────────────────────────────────────── -->
<style>
  /* Design: nautische Tiefe – marineblaues Brett, klare Karten */
  :global(*) { box-sizing: border-box; margin: 0; padding: 0; }

  .game {
    --right-scale: 1;
    font-family: 'DM Sans', system-ui, sans-serif;
    display: flex;
    flex-direction: column;
    gap: 0.65rem;
    padding: 0.75rem;
    min-height: 100dvh;
    height: 100dvh;
    overflow: hidden;
    background: #0f1923;
    color: #e8edf2;
  }

  @media (min-width: 900px) {
    .game { --right-scale: 1.2; }
  }
  @media (min-width: 1200px) {
    .game { --right-scale: 1.4; }
  }
  @media (min-width: 1500px) {
    .game { --right-scale: 1.7; }
  }
  @media (min-width: 1800px) {
    .game { --right-scale: 2; }
  }

  /* Status-Leiste */
  .status-bar {
    display: grid;
    grid-template-columns: 1fr auto 1fr;
    align-items: center;
    padding: 0.38rem 0.85rem;
    background: #1a2a38;
    border-radius: 10px;
    border: 1px solid #2a3d50;
    gap: 0.5rem;
  }
  .back-btn {
    justify-self: start;
    background: #0b5fff;
    color: #fff;
    border: none;
    padding: 0.4rem 0.8rem;
    border-radius: 6px;
    cursor: pointer;
    font: inherit;
  }
  .back-btn:hover { opacity: 0.9; }
  .badge-turn {
    justify-self: center;
    font-size: 12px;
    font-weight: 500;
    color: #5bc8f5;
    background: rgba(91,200,245,0.12);
    padding: 2px 10px;
    border-radius: 99px;
    letter-spacing: 0.01em;
  }
  .timer {
    justify-self: end;
    display: flex;
    align-items: center;
    gap: 5px;
    font-size: 12px;
    color: #7a9bb5;
  }

  /* Layout */
  .layout {
    display: grid;
    grid-template-columns: minmax(0, 1fr) minmax(calc(240px * var(--right-scale)), calc(260px * var(--right-scale)));
    gap: 0.6rem;
    min-height: 0;
    flex: 1;
  }

  /* Spielphase: breiteres rechtes Panel, damit Vokabel + Flotten nebeneinander passen. */
  .playing .layout {
    grid-template-columns: minmax(0, 1fr) minmax(calc(380px * var(--right-scale)), calc(460px * var(--right-scale)));
  }

  /* Spielfeld */
  .board-section { display: flex; flex-direction: column; gap: 0.35rem; min-height: 0; }
  .board-label {
    font-size: 10px;
    text-transform: uppercase;
    letter-spacing: 0.07em;
    color: #5a7a90;
    font-weight: 500;
  }
  .board-wrap {
    background: #0d4a8a;
    border-radius: 12px;
    padding: 0.4rem;
    border: 1px solid #1a5fa8;
    width: min(100%, 74vh, 78vmin);
  }
  .board-grid {
    display: grid;
    grid-template-columns: 14px repeat(10, minmax(0, 1fr));
    gap: 1.5px;
  }
  .hdr {
    font-size: 9px;
    color: rgba(255,255,255,0.4);
    display: flex;
    align-items: center;
    justify-content: center;
    font-weight: 500;
    height: 14px;
  }
  .row-hdr { height: auto; }

  .cell {
    aspect-ratio: 1;
    border-radius: 3px;
    border: none;
    cursor: pointer;
    position: relative;
    display: flex;
    align-items: center;
    justify-content: center;
    transition: background 0.12s, transform 0.08s;
    font-size: 9px;
    background: rgba(255,255,255,0.10);
    color: white;
  }
  .cell:not([disabled]):hover { background: rgba(255,255,255,0.22); transform: scale(1.08); }
  .cell[disabled] { cursor: default; }

  .cell-miss { background: rgba(255,255,255,0.06) !important; }
  .dot {
    position: absolute;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
    width: 35%;
    height: 35%;
    background: rgba(255,255,255,0.3);
    border-radius: 50%;
  }
  .cell-hit  { background: #c0392b !important; }
  .cross {
    position: absolute;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
    font-size: 11px;
    line-height: 1;
    color: #fff;
  }
  .cross-sunk { color: #e74c3c; font-weight: 700; } /* versenktes Schiff: rotes X */
  .cell-sunk { background: #7b1e1e !important; }
  .own-ship { background: rgba(46,204,113,0.25); }
  .preview { background: rgba(91,200,245,0.35); }
  .invalid { background: rgba(192,57,43,0.35); }
  .ship-block {
    position: absolute;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
    width: 60%;
    height: 60%;
    border-radius: 3px;
    background: rgba(46,204,113,0.75);
  }

  /* Karten */
  .card {
    background: #1a2a38;
    border: 1px solid #2a3d50;
    border-radius: calc(12px * var(--right-scale));
    padding: calc(0.72rem * var(--right-scale)) calc(0.82rem * var(--right-scale));
  }
  .right-panel {
    display: flex;
    flex-direction: column;
    gap: calc(0.45rem * var(--right-scale));
    min-height: 0;
  }

  /* Spielphase: Vokabel-Karte und Flotten-Spalte (Gegnerisch + Eigen) nebeneinander. */
  .right-panel-play {
    flex-direction: row;
    align-items: flex-start;
    flex-wrap: wrap;
  }
  .right-panel-play .vocab-card { flex: 1 1 200px; }
  .fleet-column {
    display: flex;
    flex-direction: column;
    gap: calc(0.45rem * var(--right-scale));
    flex: 1 1 calc(190px * var(--right-scale));
    min-width: 0;
  }

  /* Vokabel */
  .vocab-card {}
  .vocab-prompt {
    font-size: calc(12px * var(--right-scale));
    color: #7a9bb5;
    margin-bottom: calc(0.6rem * var(--right-scale));
  }
  .options { display: flex; flex-direction: column; gap: calc(0.35rem * var(--right-scale)); }

  .opt {
    display: flex;
    align-items: center;
    gap: calc(9px * var(--right-scale));
    padding: calc(0.45rem * var(--right-scale)) calc(0.75rem * var(--right-scale));
    border-radius: calc(8px * var(--right-scale));
    border: 1px solid #2a3d50;
    background: #102030;
    color: #c8d8e8;
    font-size: calc(13px * var(--right-scale));
    cursor: pointer;
    text-align: left;
    transition: background 0.1s, border-color 0.1s;
    font-family: inherit;
  }
  .opt:not([disabled]):hover { background: #1d3347; border-color: #3a5d78; }
  .opt[disabled] { cursor: default; }

  .start-btn {
    width: 100%;
    margin-top: calc(0.75rem * var(--right-scale));
    background: linear-gradient(135deg, #3c8dff, #0b5fff);
    color: #fff;
    border: none;
    padding: calc(0.85rem * var(--right-scale)) calc(1rem * var(--right-scale));
    border-radius: calc(14px * var(--right-scale));
    box-shadow: 0 14px 30px rgba(11,95,255,0.22);
    font-size: calc(14px * var(--right-scale));
    font-weight: 700;
    letter-spacing: 0.02em;
    cursor: pointer;
    transition: transform 0.16s ease, box-shadow 0.16s ease, opacity 0.16s ease;
  }
  .start-btn:hover {
    transform: translateY(-1px);
    box-shadow: 0 18px 32px rgba(11,95,255,0.28);
    opacity: 0.98;
  }
  .start-btn:disabled {
    background: rgba(255,255,255,0.08);
    color: rgba(255,255,255,0.55);
    cursor: not-allowed;
    box-shadow: none;
  }

  .opt-key {
    width: calc(22px * var(--right-scale));
    height: calc(22px * var(--right-scale));
    border-radius: 50%;
    border: 1px solid #2a3d50;
    display: flex;
    align-items: center;
    justify-content: center;
    font-size: calc(11px * var(--right-scale));
    color: #5a7a90;
    flex-shrink: 0;
  }

  .opt.correct { background: rgba(39,174,96,0.15); border-color: #27ae60; color: #2ecc71; }
  .opt.correct .opt-key { border-color: #27ae60; color: #2ecc71; }
  .opt.wrong   { background: rgba(192,57,43,0.15); border-color: #c0392b; color: #e74c3c; }
  .opt.wrong .opt-key   { border-color: #c0392b; color: #e74c3c; }

  .feedback {
    margin-top: calc(0.55rem * var(--right-scale));
    padding: calc(0.4rem * var(--right-scale)) calc(0.75rem * var(--right-scale));
    border-radius: calc(8px * var(--right-scale));
    font-size: calc(12px * var(--right-scale));
    font-weight: 500;
    text-align: center;
    background: #102030;
    color: #7a9bb5;
  }
  .feedback-good { background: rgba(39,174,96,0.12); color: #2ecc71; }
  .feedback-bad  { background: rgba(192,57,43,0.12); color: #e74c3c; }

  /* Schiffe */
  .ships-title {
    font-size: calc(10px * var(--right-scale));
    text-transform: uppercase;
    letter-spacing: 0.07em;
    color: #5a7a90;
    font-weight: 500;
    margin-bottom: calc(0.55rem * var(--right-scale));
  }
  .ship-row {
    display: flex;
    align-items: center;
    gap: calc(6px * var(--right-scale));
    margin-bottom: calc(0.4rem * var(--right-scale));
    position: relative;
    padding: calc(0.35rem * var(--right-scale)) calc(0.45rem * var(--right-scale));
    border-radius: calc(10px * var(--right-scale));
    cursor: pointer;
    transition: background 0.16s ease, transform 0.16s ease;
  }
  .ship-row:hover { background: rgba(255,255,255,0.06); transform: translateY(-0.5px); }
  .ship-row:last-child { margin-bottom: 0; }
  .ship-active {
    background: rgba(11,95,255,0.18);
    border: 1px solid rgba(91,200,245,0.45);
  }
  .ship-sunk .ship-name,
  .ship-sunk .ship-status { color: #c0392b; }
  .ship-sunk .ship-status { font-style: italic; }

  .ship-name {
    font-size: calc(10px * var(--right-scale));
    color: #7a9bb5;
    width: calc(54px * var(--right-scale));
    flex-shrink: 0;
    margin-right: calc(2px * var(--right-scale));
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
  }
  .ship-visual {
    display: flex;
    gap: calc(2px * var(--right-scale));
    align-items: center;
    justify-content: center;
    flex: 1 1 auto;
    min-width: 0;
  }
  .ship-cell {
    width: calc(10px * var(--right-scale));
    height: calc(10px * var(--right-scale));
    flex: 0 0 auto;
    border-radius: calc(2px * var(--right-scale));
    background: #378add;
    transition: background 0.2s;
  }

  .game-over-card {
    display: flex;
    flex-direction: column;
    gap: calc(0.8rem * var(--right-scale));
    text-align: center;
  }
  .game-over-header {
    display: flex;
    align-items: center;
    gap: calc(0.9rem * var(--right-scale));
    justify-content: center;
    flex-wrap: wrap;
  }
  .game-over-icon {
    width: calc(70px * var(--right-scale));
    height: calc(70px * var(--right-scale));
    display: grid;
    place-items: center;
    border-radius: 50%;
    border: 1px solid rgba(255,255,255,0.12);
    font-size: calc(32px * var(--right-scale));
    background: rgba(255,255,255,0.06);
  }
  .game-over-icon.won { background: rgba(46,204,113,0.15); border-color: rgba(46,204,113,0.35); }
  .game-over-icon.lost { background: rgba(192,57,43,0.15); border-color: rgba(192,57,43,0.35); }
  .game-over-title {
    font-size: calc(18px * var(--right-scale));
    margin: 0;
    color: #ffffff;
  }
  .game-over-text {
    margin: 0;
    color: #9db0c5;
    font-size: calc(13px * var(--right-scale));
  }
  .game-over-stats {
    display: grid;
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: calc(0.7rem * var(--right-scale));
  }
  .stat-row {
    padding: calc(0.75rem * var(--right-scale));
    border-radius: calc(10px * var(--right-scale));
    background: rgba(255,255,255,0.04);
    display: flex;
    justify-content: space-between;
    align-items: center;
    font-size: calc(13px * var(--right-scale));
    color: #c8d8e8;
  }
  .stat-row strong {
    font-size: calc(14px * var(--right-scale));
    color: #ffffff;
  }
  .game-over-actions {
    display: grid;
    gap: calc(0.6rem * var(--right-scale));
  }
  .hit-cell { background: #c0392b; }
  .ship-sunk .ship-cell { background: #e74c3c; }
  .ship-status {
    font-size: calc(10px * var(--right-scale));
    color: #5a7a90;
    width: calc(44px * var(--right-scale));
    text-align: right;
    flex-shrink: 0;
    margin-left: auto;
  }

  /* Responsiv */
  @media (max-width: 640px) {
    .game { height: auto; min-height: 100dvh; overflow: auto; }
    .layout { grid-template-columns: 1fr; }
    .board-wrap { width: 100%; }
    .right-panel { flex-direction: row; flex-wrap: wrap; }
    .vocab-card, .ships-card { flex: 1 1 260px; }
  }
</style>
