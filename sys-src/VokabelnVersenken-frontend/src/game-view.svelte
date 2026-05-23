<script>
  // ── State ──────────────────────────────────────────────────────────────
  const COLS = ['A','B','C','D','E','F','G','H','I','J'];
  const ROWS  = [1,2,3,4,5,6,7,8,9,10];

  // Spielfeld-Status: 'empty' | 'miss' | 'hit' | 'sunk'
  let cells = {};
  COLS.forEach(c => ROWS.forEach(r => { cells[c+r] = 'empty'; }));

  // Vokabelfrage (später vom Backend befüllen)
  let vocab = {
    question: 'Übersetze "Baum" ins Englische:',
    options:  ['Car', 'Tree', 'Train'],
    correct:  1,            // Index der richtigen Antwort
  };

  let selectedAnswer = null;   // null | index
  let canShoot        = false;
  let feedback        = '';    // status message

  // Gegnerische Flotte (vom Backend befüllen)
  let ships = [
    { name: 'Carrier',      size: 5, hits: 0 },
    { name: 'Battleship',   size: 4, hits: 0 },
    { name: 'Destroyer',    size: 3, hits: 3 },  // versenkt
    { name: 'Submarine',    size: 3, hits: 0 },
    { name: 'Patrol Boat',  size: 2, hits: 0 },
  ];

  // Timer (wird später serverseitig getrieben)
  import { onDestroy } from 'svelte';
  let timerSeconds = 20;
  const interval = setInterval(() => {
    if (timerSeconds > 0) timerSeconds--;
  }, 1000);
  onDestroy(() => clearInterval(interval));

  // ── Helpers ────────────────────────────────────────────────────────────
  $: timerLabel = '0:' + String(timerSeconds).padStart(2, '0');

  function shipSunk(s) { return s.hits >= s.size; }

  // ── Event Handlers ─────────────────────────────────────────────────────
  function handleAnswer(index) {
    if (selectedAnswer !== null) return;
    selectedAnswer = index;

    if (index === vocab.correct) {
      canShoot = true;
      feedback = 'Richtig – du darfst schießen!';
    } else {
      feedback = 'Falsch – Gegner ist am Zug.';
      // TODO: Zug weitergeben (WebSocket/Backend)
    }
  }

  function handleShot(key) {
    if (!canShoot) return;
    if (cells[key] !== 'empty') return;

    // TODO: Echte Trefferlogik kommt vom Backend
    const isHit = Math.random() > 0.5;
    cells[key] = isHit ? 'hit' : 'miss';
    cells = { ...cells };   // Reaktivität erzwingen

    canShoot      = false;
    selectedAnswer = null;
    feedback       = isHit ? 'Treffer! Gegner ist am Zug.' : 'Wasser! Gegner ist am Zug.';
    timerSeconds   = 20;
    // TODO: Zug weitergeben
  }

  function optionClass(index) {
    if (selectedAnswer === null) return 'opt';
    if (index === vocab.correct)  return 'opt correct';
    if (index === selectedAnswer) return 'opt wrong';
    return 'opt';
  }
</script>

<!-- ── Markup ──────────────────────────────────────────────────────────── -->
<div class="game">

  <!-- Status-Leiste -->
  <header class="status-bar">
    <span class="badge-turn">Du bist am Zug</span>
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
    <section class="board-section" aria-label="Gegnerisches Spielfeld">
      <h2 class="board-label">Das Spielfeld meines Gegners</h2>
      <div class="board-wrap">
        <div class="board-grid">
          <!-- Leere Ecke -->
          <div class="hdr"></div>
          <!-- Spalten-Header -->
          {#each COLS as col}
            <div class="hdr">{col}</div>
          {/each}
          <!-- Reihen -->
          {#each ROWS as row}
            <div class="hdr row-hdr">{row}</div>
            {#each COLS as col}
              {@const key = col + row}
              <!-- svelte-ignore a11y-click-events-have-key-events -->
              <button
                class="cell cell-{cells[key]}"
                disabled={cells[key] !== 'empty' || !canShoot}
                on:click={() => handleShot(key)}
                aria-label="Feld {key}"
              >
                {#if cells[key] === 'miss'}
                  <span class="dot"></span>
                {:else if cells[key] === 'hit'}
                  <span class="cross">✕</span>
                {/if}
              </button>
            {/each}
          {/each}
        </div>
      </div>
    </section>

    <!-- Rechtes Panel -->
    <aside class="right-panel">

      <!-- Vokabel-Karte -->
      <div class="card vocab-card">
        <p class="vocab-prompt">{vocab.question}</p>
        <div class="options">
          {#each vocab.options as opt, i}
            <button
              class={optionClass(i)}
              disabled={selectedAnswer !== null}
              on:click={() => handleAnswer(i)}
            >
              <span class="opt-key">{String.fromCharCode(65+i)}</span>
              {opt}
            </button>
          {/each}
        </div>
        {#if feedback}
          <p class="feedback" class:feedback-good={canShoot} class:feedback-bad={!canShoot && selectedAnswer !== null}>
            {feedback}
          </p>
        {/if}
      </div>

      <!-- Flotten-Übersicht -->
      <div class="card ships-card">
        <h3 class="ships-title">Gegnerische Flotte</h3>
        {#each ships as ship}
          <div class="ship-row" class:ship-sunk={shipSunk(ship)}>
            <span class="ship-name">{ship.name}</span>
            <div class="ship-visual">
              {#each { length: ship.size } as _, i}
                <div class="ship-cell" class:hit-cell={i < ship.hits}></div>
              {/each}
            </div>
            <span class="ship-status">{shipSunk(ship) ? 'versenkt' : 'aktiv'}</span>
          </div>
        {/each}
      </div>

    </aside>
  </div>
</div>

<!-- ── Styles ──────────────────────────────────────────────────────────── -->
<style>
  /* Design: nautische Tiefe – marineblaues Brett, klare Karten */
  :global(*) { box-sizing: border-box; margin: 0; padding: 0; }

  .game {
    font-family: 'DM Sans', system-ui, sans-serif;
    display: flex;
    flex-direction: column;
    gap: 0.875rem;
    padding: 1rem;
    min-height: 100vh;
    background: #0f1923;
    color: #e8edf2;
  }

  /* Status-Leiste */
  .status-bar {
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding: 0.55rem 1rem;
    background: #1a2a38;
    border-radius: 10px;
    border: 1px solid #2a3d50;
  }
  .badge-turn {
    font-size: 13px;
    font-weight: 500;
    color: #5bc8f5;
    background: rgba(91,200,245,0.12);
    padding: 3px 12px;
    border-radius: 99px;
    letter-spacing: 0.01em;
  }
  .timer {
    display: flex;
    align-items: center;
    gap: 5px;
    font-size: 13px;
    color: #7a9bb5;
  }

  /* Layout */
  .layout {
    display: grid;
    grid-template-columns: 1fr 260px;
    gap: 1rem;
  }

  /* Spielfeld */
  .board-section { display: flex; flex-direction: column; gap: 0.5rem; }
  .board-label {
    font-size: 11px;
    text-transform: uppercase;
    letter-spacing: 0.07em;
    color: #5a7a90;
    font-weight: 500;
  }
  .board-wrap {
    background: #0d4a8a;
    border-radius: 12px;
    padding: 0.75rem;
    border: 1px solid #1a5fa8;
  }
  .board-grid {
    display: grid;
    grid-template-columns: 18px repeat(10, 1fr);
    gap: 3px;
  }
  .hdr {
    font-size: 10px;
    color: rgba(255,255,255,0.4);
    display: flex;
    align-items: center;
    justify-content: center;
    font-weight: 500;
    height: 18px;
  }
  .row-hdr { height: auto; }

  .cell {
    aspect-ratio: 1;
    border-radius: 4px;
    border: none;
    cursor: pointer;
    display: flex;
    align-items: center;
    justify-content: center;
    transition: background 0.12s, transform 0.08s;
    font-size: 10px;
    background: rgba(255,255,255,0.10);
    color: white;
  }
  .cell:not([disabled]):hover { background: rgba(255,255,255,0.22); transform: scale(1.08); }
  .cell[disabled] { cursor: default; }

  .cell-miss { background: rgba(255,255,255,0.06) !important; }
  .dot {
    width: 35%;
    height: 35%;
    background: rgba(255,255,255,0.3);
    border-radius: 50%;
    display: block;
  }
  .cell-hit  { background: #c0392b !important; }
  .cross { font-size: 11px; color: #fff; }
  .cell-sunk { background: #7b1e1e !important; }

  /* Karten */
  .card {
    background: #1a2a38;
    border: 1px solid #2a3d50;
    border-radius: 12px;
    padding: 1rem 1.125rem;
  }
  .right-panel { display: flex; flex-direction: column; gap: 0.75rem; }

  /* Vokabel */
  .vocab-card {}
  .vocab-prompt { font-size: 13px; color: #7a9bb5; margin-bottom: 0.75rem; }
  .options { display: flex; flex-direction: column; gap: 0.45rem; }

  .opt {
    display: flex;
    align-items: center;
    gap: 9px;
    padding: 0.55rem 0.875rem;
    border-radius: 8px;
    border: 1px solid #2a3d50;
    background: #102030;
    color: #c8d8e8;
    font-size: 14px;
    cursor: pointer;
    text-align: left;
    transition: background 0.1s, border-color 0.1s;
    font-family: inherit;
  }
  .opt:not([disabled]):hover { background: #1d3347; border-color: #3a5d78; }
  .opt[disabled] { cursor: default; }

  .opt-key {
    width: 22px;
    height: 22px;
    border-radius: 50%;
    border: 1px solid #2a3d50;
    display: flex;
    align-items: center;
    justify-content: center;
    font-size: 11px;
    color: #5a7a90;
    flex-shrink: 0;
  }

  .opt.correct { background: rgba(39,174,96,0.15); border-color: #27ae60; color: #2ecc71; }
  .opt.correct .opt-key { border-color: #27ae60; color: #2ecc71; }
  .opt.wrong   { background: rgba(192,57,43,0.15); border-color: #c0392b; color: #e74c3c; }
  .opt.wrong .opt-key   { border-color: #c0392b; color: #e74c3c; }

  .feedback {
    margin-top: 0.75rem;
    padding: 0.45rem 0.875rem;
    border-radius: 8px;
    font-size: 13px;
    font-weight: 500;
    text-align: center;
    background: #102030;
    color: #7a9bb5;
  }
  .feedback-good { background: rgba(39,174,96,0.12); color: #2ecc71; }
  .feedback-bad  { background: rgba(192,57,43,0.12); color: #e74c3c; }

  /* Schiffe */
  .ships-title {
    font-size: 11px;
    text-transform: uppercase;
    letter-spacing: 0.07em;
    color: #5a7a90;
    font-weight: 500;
    margin-bottom: 0.75rem;
  }
  .ship-row {
    display: flex;
    align-items: center;
    gap: 8px;
    margin-bottom: 0.55rem;
  }
  .ship-row:last-child { margin-bottom: 0; }
  .ship-sunk .ship-name,
  .ship-sunk .ship-status { color: #c0392b; }
  .ship-sunk .ship-status { font-style: italic; }

  .ship-name { font-size: 11px; color: #7a9bb5; width: 76px; flex-shrink: 0; }
  .ship-visual { display: flex; gap: 2px; flex: 1; }
  .ship-cell {
    height: 12px;
    flex: 1;
    border-radius: 2px;
    background: #378add;
    transition: background 0.2s;
  }
  .hit-cell { background: #c0392b; }
  .ship-sunk .ship-cell { background: #7b1e1e; }
  .ship-status { font-size: 11px; color: #5a7a90; width: 52px; text-align: right; flex-shrink: 0; }

  /* Responsiv */
  @media (max-width: 640px) {
    .layout { grid-template-columns: 1fr; }
    .right-panel { flex-direction: row; flex-wrap: wrap; }
    .vocab-card, .ships-card { flex: 1 1 260px; }
  }
</style>
