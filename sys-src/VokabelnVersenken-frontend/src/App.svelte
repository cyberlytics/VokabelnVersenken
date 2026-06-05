<script>
  import GameView from './game-view.svelte';
  import { onDestroy } from 'svelte';
  import logo from '../assets/logo.png';

  let showGame = false;
  let isWaiting = false;
  let waitingTimer;

  function startNewGame() {
    if (isWaiting || showGame) return;

    isWaiting = true;
    waitingTimer = setTimeout(() => {
      showGame = true;
      isWaiting = false;
      waitingTimer = undefined;
    }, 3000);
  }

  function handleBack() {
    if (waitingTimer) {
      clearTimeout(waitingTimer);
      waitingTimer = undefined;
    }

    isWaiting = false;
    showGame = false;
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
        <button type="button" class="side-btn">Neue Partie erstellen</button>
        <button on:click={startNewGame} class="start-btn" disabled={isWaiting}>
          Neue Partie spielen
        </button>
        <button type="button" class="side-btn">Partie beitreten</button>
      </div>

      <div class="waiting-slot" aria-live="polite">
        {#if isWaiting}
          <p class="waiting">Warte auf Mitspieler</p>
        {/if}
      </div>
    </section>
  {:else}
    <section class="game">
      <GameView on:back={handleBack} />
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
  }
  .waiting {
    margin: 0;
    color: #5bc8f5;
    font-weight: 600;
    letter-spacing: 0.02em;
    animation: pulse 1.2s ease-in-out infinite;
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
