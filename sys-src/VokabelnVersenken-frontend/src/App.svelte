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
      <button on:click={toggle} class="back-btn">Back</button>
      <GameView />
    </section>
  {/if}
</main>

<style>
  main{font-family:system-ui,-apple-system,Segoe UI,Roboto,'Helvetica Neue',Arial;margin:0;padding:2rem;}
  .start{display:flex;flex-direction:column;align-items:center;justify-content:center;height:70vh}
  h1{font-size:2rem;margin-bottom:1rem}
  .start-btn,.back-btn{background:#0b5fff;color:white;border:none;padding:0.6rem 1rem;border-radius:6px;cursor:pointer}
  .start-btn:hover,.back-btn:hover{opacity:0.9}
  .game{padding-top:0.5rem}
  .back-btn{margin-bottom:1rem}
</style>
