<script>
  import GameView from './game-view.svelte';
  let showGame = false;
  const toggle = () => showGame = !showGame;
</script>

<main>
  {#if !showGame}
    <section class="start">
      <h1>Vokabeln Versenken</h1>
      <button on:click={toggle} class="start-btn">Start Game</button>
    </section>
  {:else}
    <section class="game">
      <GameView on:back={toggle} />
    </section>
  {/if}
</main>

<style>
  :global(html), :global(body) { width: 100%; height: 100%; margin: 0; overflow: hidden; }
  main{font-family:system-ui,-apple-system,Segoe UI,Roboto,'Helvetica Neue',Arial;margin:0;height:100dvh;overflow:hidden;background:#0f1923;color:#e8edf2;}
  .start{display:flex;flex-direction:column;align-items:center;justify-content:center;height:100%;padding:2rem;box-sizing:border-box;}
  h1{font-size:2rem;margin-bottom:1rem}
  .start-btn{background:#0b5fff;color:white;border:none;padding:0.6rem 1rem;border-radius:6px;cursor:pointer}
  .start-btn:hover{opacity:0.9}
  .game{height:100%;padding:0.75rem;background:#0f1923;box-sizing:border-box;overflow:hidden}

  @media (max-width: 900px), (max-height: 820px) {
    :global(html), :global(body) { height: auto; overflow: auto; }
    main { height: auto; min-height: 100dvh; overflow: auto; }
    .start { min-height: 100dvh; }
    .game { height: auto; min-height: 100dvh; overflow: auto; }
  }
</style>
