<script>
  import GameView from './game-view.svelte';
  import { onDestroy } from 'svelte';
  import logo from '../../../assets/logo.png';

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

  onDestroy(() => {
    if (waitingTimer) clearTimeout(waitingTimer);
  });
</script>

<main>
  {#if !showGame}
    <section class="start">
      <div class="hero">
        <img class="logo" src={logo} alt="Vokabeln Versenken Logo" />
        <div class="copy">
          <h1>Vokabeln Versenken</h1>
          <p>Starte eine neue Partie und warte auf deinen Mitspieler.</p>
        </div>
      </div>

      <button on:click={startNewGame} class="start-btn" disabled={isWaiting}>
        Neue Partie erstellen
      </button>

      {#if isWaiting}
        <p class="waiting">Warte auf Mitspieler</p>
      {/if}
    </section>
  {:else}
    <section class="game">
      <GameView />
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
    gap: 1rem;
    max-width: 32rem;
  }
  .logo {
    width: min(42vw, 11rem);
    height: auto;
    filter: drop-shadow(0 16px 28px rgba(0, 0, 0, 0.35));
  }
  .copy h1 {
    font-size: clamp(2.2rem, 5vw, 4rem);
    margin: 0;
    letter-spacing: 0.02em;
  }
  .copy p {
    margin: 0.65rem 0 0;
    color: #8da6bb;
    font-size: 1rem;
    line-height: 1.5;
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
  .start-btn:hover:not([disabled]) {
    transform: translateY(-1px);
    box-shadow: 0 12px 28px rgba(11, 95, 255, 0.34);
  }
  .start-btn[disabled] {
    cursor: progress;
    opacity: 0.8;
  }
  .waiting {
    margin: 0;
    min-height: 1.5rem;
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
  }
</style>
