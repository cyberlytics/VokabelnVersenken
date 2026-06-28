<script>
  import GameView from './game-view.svelte';
  import { onDestroy } from 'svelte';
  import logo from '../assets/logo_transparent.png';

  // Configurable via VITE_API_BASE_URL (build-time env var).
  // Default: relative '/api' -> proxied by nginx (prod) and Vite dev server (dev).
  const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? '/api';

  let showGame = false;
  let isWaiting = false;
  let waitingTimer;
  let pollIntervalId;
  let error = '';
  let playerData = null;
  let showJoinInput = false;
  let joinGameId = '';
  let showNameInput = false;
  let playerName = '';
  let pendingAction = null; // 'create', 'play', or 'join'

  // Call the backend API endpoint and return the payload.
  // Builds a URL from `API_BASE_URL` and `endpoint`, appends `params` as
  // query string parameters, performs `fetch`, parses JSON and returns
  // `data.payload`. On error sets `error` and returns `null`.
  async function callApi(endpoint, params = {}) {
    try {
      // Second arg lets relative bases (e.g. '/api') resolve against the current origin.
      const url = new URL(`${API_BASE_URL}${endpoint}`, window.location.origin);
      Object.keys(params).forEach(key => url.searchParams.append(key, params[key]));
      
      const response = await fetch(url.toString());
      const data = await response.json();
      
      if (data.status === 'error') {
        // backend Error has ErrorMessage property
        error = data.payload?.ErrorMessage || data.payload?.errorMessage || 'Ein Fehler ist aufgetreten.';
        return null;
      }

      // success -> return payload
      return data.payload;
    } catch (err) {
      error = `Verbindungsfehler: ${err.message}`;
      return null;
    }
  }

  // Clear any visible error message in the UI state.
  function resetError() {
    error = '';
  }

  // Prepare UI state for starting a quick-play game: open name input
  // and mark the pending action as 'play'. No network call here.
  async function handlePlayGame() {
    if (isWaiting || showGame || showNameInput) return;
    resetError();
    pendingAction = 'play';
    showNameInput = true;
    playerName = '';
  }

  // Prepare UI state for creating a new game: open name input and
  // record that the pending action is 'create'.
  async function handleCreateGame() {
    if (isWaiting || showGame || showNameInput) return;
    resetError();
    pendingAction = 'create';
    showNameInput = true;
    playerName = '';
  }

  // Show the UI for joining a game by ID.
  function handleJoinClick() {
    resetError();
    showJoinInput = true;
  }

  // Submit the entered player name to either create a new game or
  // join a quick-play, depending on `pendingAction`. Updates local
  // `playerData`, starts polling if waiting for other players, or
  // opens the game view when ready. Handles errors via `callApi`.
  async function handleNameSubmit() {
    if (!playerName.trim()) {
      error = 'Bitte gib einen Namen ein.';
      return;
    }

    showNameInput = false;
    isWaiting = true;

    let result;
    if (pendingAction === 'play') {
      result = await callApi('/PlayGame', { name: playerName });
    } else if (pendingAction === 'create') {
      result = await callApi('/CreateGame', { name: playerName });
    }

    if (result) {
      playerData = result;
      const statusNum = Number(result.status);
      // 1 = WaitingForPlayer (öffentlich), 2 = WaitingForPlayerPrivate (per "Erstellen"):
      // in beiden Fällen auf der Startseite warten und die Spiel-ID anzeigen.
      if (statusNum === 1 || statusNum === 2) {
        startPollingGame(result.game_id);
      } else {
        showGame = true;
      }
    } else {
      isWaiting = false;
    }

    playerName = '';
    pendingAction = null;
  }

  // Submit a join-by-ID request to the backend. Validates the entered
  // game ID and player name, calls `/JoinGame`, handles waiting state
  // and transitions to polling or the game view depending on response.
  async function handleJoinSubmit() {
    // normalize joinGameId to string for trimming, allow numeric input bindings.
    // ?? (nicht ||), damit die gültige Spiel-ID 0 nicht als "leer" gilt.
    const gameIdStr = String(joinGameId ?? '').trim();
    if (gameIdStr === '') {
      error = 'Bitte gib eine Spiel-ID ein.';
      return;
    }

    showJoinInput = false;
    
    if (!playerName.trim()) {
      error = 'Bitte gib einen Namen ein.';
      showJoinInput = true;
      return;
    }

    isWaiting = true;
    
    const result = await callApi('/JoinGame', { gameId: Number(gameIdStr), name: playerName });
    
    if (result) {
      playerData = result;
      const statusNum = Number(result.status);
      if (statusNum === 1) {
        startPollingGame(result.game_id);
      } else {
        showGame = true;
      }
    } else {
      isWaiting = false;
    }

    joinGameId = '';
    playerName = '';
  }

  // Periodically poll the backend `/GetGame` for the current game
  // status. If the returned status indicates the game has started,
  // stop polling, clear waiting state and enter the game view.
  function startPollingGame(gameId) {
    // ensure previous pollers cleared
    if (pollIntervalId) clearInterval(pollIntervalId);
    isWaiting = true;
    pollIntervalId = setInterval(async () => {
      const statusRes = await callApi('/GetGame', { gameId });
      if (statusRes && typeof statusRes.status !== 'undefined') {
        // Weiter warten, solange das Spiel auf einen Mitspieler wartet
        // (1 = öffentlich, 2 = privat). Erst bei Statuswechsel (z. B. 3 = Running) starten.
        if (statusRes.status !== 1 && statusRes.status !== 2) {
          // game started or changed
          clearInterval(pollIntervalId);
          pollIntervalId = undefined;
          isWaiting = false;
          showGame = true;
        }
      }
    }, 1500);
  }

  // Reset UI and local state when the user navigates back to the main
  // menu: cancel timers/pollers and clear player/game-related state.
  function handleBack() {
    if (waitingTimer) {
      clearTimeout(waitingTimer);
      waitingTimer = undefined;
    }
    if (pollIntervalId) {
      clearInterval(pollIntervalId);
      pollIntervalId = undefined;
    }

    isWaiting = false;
    showGame = false;
    error = '';
    playerData = null;
    showJoinInput = false;
    showNameInput = false;
    playerName = '';
    pendingAction = null;
  }

  onDestroy(() => {
    if (waitingTimer) clearTimeout(waitingTimer);
  });
</script>

<main>
  {#if !showGame}
    <section class="start">
      <div class="hero">
        <div class="logo-ring" aria-label="Slogans um das Logo">
          <span class="slogan slogan-top-left">Lernen war noch nie so treffsicher.</span>
          <span class="slogan slogan-top-right">Erst denken. Dann feuern.</span>
          <span class="slogan slogan-right">Die spannendste Art, Vokabeln zu lernen.</span>
          <span class="slogan slogan-bottom-right">Strategie trifft Sprachtraining.</span>
          <span class="slogan slogan-bottom-left">Vokabeln lernen als Multiplayer-Game.</span>
          <span class="slogan slogan-left">Auswendiglernen war gestern.</span>
          <img class="logo" src={logo} alt="Vokabeln Versenken Logo" />
        </div>
      </div>

      <div class="button-row">
        <button type="button" class="side-btn" on:click={handleCreateGame}>Neue Partie erstellen</button>
        <button on:click={handlePlayGame} class="start-btn" disabled={isWaiting}>
          Neue Partie spielen
        </button>
        <button type="button" class="side-btn" on:click={handleJoinClick}>Partie beitreten</button>
      </div>

      <div class="waiting-slot" aria-live="polite">
        {#if showNameInput}
          <div class="input-group">
            <input 
              type="text" 
              bind:value={playerName} 
              placeholder="Dein Name" 
              class="name-input"
              on:keydown={(e) => e.key === 'Enter' && handleNameSubmit()}
            />
            <button on:click={handleNameSubmit} class="submit-btn">Spielen</button>
            <button on:click={() => { showNameInput = false; playerName = ''; pendingAction = null; }} class="cancel-btn">Abbrechen</button>
          </div>
        {:else if showJoinInput}
          <div class="input-group">
            <input 
              type="number" 
              bind:value={joinGameId} 
              placeholder="Spiel-ID" 
              class="name-input"
              on:keydown={(e) => e.key === 'Enter' && handleJoinSubmit()}
            />
            <input 
              type="text" 
              bind:value={playerName} 
              placeholder="Dein Name" 
              class="name-input"
              on:keydown={(e) => e.key === 'Enter' && handleJoinSubmit()}
            />
            <button on:click={handleJoinSubmit} class="submit-btn">Beitreten</button>
            <button on:click={() => { showJoinInput = false; joinGameId = ''; playerName = ''; }} class="cancel-btn">Abbrechen</button>
          </div>
        {:else if error}
          <p class="error-message">{error}</p>
        {:else if isWaiting}
          <div class="waiting-with-id">
            <p class="waiting">Warte auf Mitspieler</p>
            {#if playerData && playerData.game_id != null}
              <p class="game-id">Spiel‑ID: {playerData.game_id}</p>
            {/if}
          </div>
        {/if}
      </div>
    </section>
  {:else}
    <section class="game">
      <GameView on:back={handleBack} {playerData} />
    </section>
  {/if}
</main>

<style>
  :global(html), :global(body) { width: 100%; height: 100%; margin: 0; overflow: hidden; }
  main {
    font-family: system-ui, -apple-system, Segoe UI, Roboto, 'Helvetica Neue', Arial;
    margin: 0;
    height: 100dvh;
    overflow: hidden;
    background:
      radial-gradient(circle at top, rgba(11, 95, 255, 0.18), transparent 35%),
      linear-gradient(180deg, #101b27 0%, #0f1923 100%);
    color: #e8edf2;
  }
  .start {
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    gap: 1.2rem;
    height: 100%;
    padding: 2rem;
    box-sizing: border-box;
    text-align: center;
  }
  .hero {
    display: flex;
    flex-direction: column;
    align-items: center;
    max-width: 32rem;
  }
  .logo-ring {
    position: relative;
    width: min(84vw, 34rem);
    aspect-ratio: 1;
    display: grid;
    place-items: center;
  }
  .logo {
    width: min(44vw, 15rem);
    height: auto;
    filter: drop-shadow(0 16px 28px rgba(0, 0, 0, 0.35));
    z-index: 2;
    position: relative;
  }
  .slogan {
    position: absolute;
    max-width: 40%;
    padding: 0.5rem 0.7rem;
    border-radius: 999px;
    background: rgba(16, 28, 40, 0.78);
    border: 1px solid rgba(91, 200, 245, 0.18);
    color: #d8e8f5;
    font-size: clamp(0.72rem, 1.55vw, 0.92rem);
    line-height: 1.35;
    box-shadow: 0 10px 24px rgba(0, 0, 0, 0.18);
    backdrop-filter: blur(8px);
    z-index: 1;
  }
  .slogan-top-left {
    top: 9%;
    left: 4%;
    transform: rotate(-12deg);
  }
  .slogan-top-right {
    top: 8%;
    right: 4%;
    transform: rotate(11deg);
    text-align: right;
  }
  .slogan-right {
    top: 50%;
    right: -18%;
    transform: translateY(-50%);
    text-align: center;
    max-width: 34%;
  }
  .slogan-bottom-right {
    right: 4%;
    bottom: 11%;
    transform: rotate(-9deg);
    text-align: right;
  }
  .slogan-bottom-left {
    left: 4%;
    bottom: 10%;
    transform: rotate(8deg);
  }
  .slogan-left {
    top: 50%;
    left: -18%;
    transform: translateY(-50%);
    text-align: center;
    max-width: 34%;
  }
  .start-btn {
    background: linear-gradient(180deg, #0b5fff 0%, #084ad0 100%);
    color: white;
    border: none;
    padding: 0.85rem 1.3rem;
    border-radius: 999px;
    cursor: pointer;
    font: inherit;
    font-weight: 700;
    min-width: 12rem;
    box-shadow: 0 10px 24px rgba(11, 95, 255, 0.28);
    transition: transform 0.15s ease, opacity 0.15s ease, box-shadow 0.15s ease;
  }
  .button-row {
    display: flex;
    gap: 0.75rem;
    align-items: center;
    justify-content: center;
  }
  .side-btn {
    background: linear-gradient(180deg, #0b5fff 0%, #084ad0 100%);
    color: white;
    border: none;
    padding: 0.85rem 1.3rem;
    border-radius: 999px;
    cursor: pointer;
    font: inherit;
    font-weight: 700;
    min-width: 12rem;
    box-shadow: 0 10px 24px rgba(11, 95, 255, 0.28);
    transition: transform 0.15s ease, opacity 0.15s ease, box-shadow 0.15s ease;
  }
  .side-btn:hover:not([disabled]) {
    transform: translateY(-1px);
    box-shadow: 0 12px 28px rgba(11, 95, 255, 0.34);
  }
  .start-btn:hover:not([disabled]) {
    transform: translateY(-1px);
    box-shadow: 0 12px 28px rgba(11, 95, 255, 0.34);
  }
  .start-btn[disabled] {
    cursor: progress;
    opacity: 0.8;
  }
  .waiting-slot {
    min-height: 1.5rem;
    display: flex;
    align-items: center;
    justify-content: center;
    flex-direction: column;
    gap: 0.5rem;
  }
  .waiting {
    margin: 0;
    color: #5bc8f5;
    font-weight: 600;
    letter-spacing: 0.02em;
    animation: pulse 1.2s ease-in-out infinite;
  }
  .waiting-with-id { display: flex; gap: 0.75rem; align-items: center; }
  .game-id { margin: 0; color: #d8e8f5; font-weight: 700; background: rgba(255,255,255,0.06); padding: 0.35rem 0.6rem; border-radius: 6px; border: 1px solid rgba(91,200,245,0.12); }
  .error-message {
    margin: 0;
    color: #ff6b6b;
    font-weight: 600;
    letter-spacing: 0.02em;
    max-width: 20rem;
    word-wrap: break-word;
  }
  .join-input-group {
    display: flex;
    gap: 0.5rem;
    align-items: center;
    justify-content: center;
    flex-wrap: wrap;
  }
  .game-id-input {
    padding: 0.6rem 0.8rem;
    border-radius: 6px;
    border: 1px solid rgba(91, 200, 245, 0.3);
    background: rgba(16, 28, 40, 0.5);
    color: #d8e8f5;
    font-size: 0.9rem;
    font-family: inherit;
    min-width: 8rem;
  }
  .game-id-input::placeholder {
    color: rgba(216, 232, 245, 0.5);
  }
  .game-id-input:focus {
    outline: none;
    border-color: rgba(91, 200, 245, 0.6);
    background: rgba(16, 28, 40, 0.7);
  }
  .join-submit-btn, .join-cancel-btn {
    padding: 0.6rem 1rem;
    border-radius: 6px;
    border: none;
    cursor: pointer;
    font: inherit;
    font-weight: 600;
    font-size: 0.9rem;
    transition: all 0.15s ease;
  }
  .join-submit-btn {
    background: linear-gradient(180deg, #0b5fff 0%, #084ad0 100%);
    color: white;
    box-shadow: 0 6px 16px rgba(11, 95, 255, 0.2);
  }
  .join-submit-btn:hover {
    transform: translateY(-1px);
    box-shadow: 0 8px 20px rgba(11, 95, 255, 0.3);
  }
  .join-cancel-btn {
    background: rgba(16, 28, 40, 0.4);
    color: #d8e8f5;
    border: 1px solid rgba(91, 200, 245, 0.2);
  }
  .join-cancel-btn:hover {
    background: rgba(16, 28, 40, 0.6);
  }
  /* Unified input styles for both name and join */
  .input-group {
    display: flex;
    gap: 0.5rem;
    align-items: center;
    justify-content: center;
    flex-wrap: wrap;
  }
  .name-input {
    padding: 0.6rem 0.8rem;
    border-radius: 6px;
    border: 1px solid rgba(91, 200, 245, 0.3);
    background: rgba(16, 28, 40, 0.5);
    color: #d8e8f5;
    font-size: 0.9rem;
    font-family: inherit;
    min-width: 10rem;
  }
  .name-input::placeholder {
    color: rgba(216, 232, 245, 0.5);
  }
  .name-input:focus {
    outline: none;
    border-color: rgba(91, 200, 245, 0.6);
    background: rgba(16, 28, 40, 0.7);
  }
  .submit-btn, .cancel-btn {
    padding: 0.6rem 1rem;
    border-radius: 6px;
    border: none;
    cursor: pointer;
    font: inherit;
    font-weight: 600;
    font-size: 0.9rem;
    transition: all 0.15s ease;
  }
  .submit-btn {
    background: linear-gradient(180deg, #0b5fff 0%, #084ad0 100%);
    color: white;
    box-shadow: 0 6px 16px rgba(11, 95, 255, 0.2);
  }
  .submit-btn:hover {
    transform: translateY(-1px);
    box-shadow: 0 8px 20px rgba(11, 95, 255, 0.3);
  }
  .cancel-btn {
    background: rgba(16, 28, 40, 0.4);
    color: #d8e8f5;
    border: 1px solid rgba(91, 200, 245, 0.2);
  }
  .cancel-btn:hover {
    background: rgba(16, 28, 40, 0.6);
  }
  .game { height: 100%; padding: 0.75rem; background: #0f1923; box-sizing: border-box; overflow: hidden; }

  @keyframes pulse {
    0%, 100% { opacity: 0.65; transform: translateY(0); }
    50% { opacity: 1; transform: translateY(-1px); }
  }

  @media (max-width: 900px), (max-height: 820px) {
    :global(html), :global(body) { height: auto; overflow: auto; }
    main { height: auto; min-height: 100dvh; overflow: auto; }
    .start { min-height: 100dvh; }
    .game { height: auto; min-height: 100dvh; overflow: auto; }
    .logo-ring {
      width: min(92vw, 30rem);
    }
    .logo {
      width: min(52vw, 13rem);
    }
    .slogan {
      max-width: 42%;
      font-size: 0.74rem;
    }
    .slogan-right,
    .slogan-left {
      max-width: 36%;
    }
  }
</style>
