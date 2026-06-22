import App from './App.svelte';
import { installMockBackend } from './lib/mock-backend.js';

// Dev-Mock: API lokal simulieren, solange das Backend (B1–B3) fehlt.
// Aktivierung über `?mock=1` in der URL oder VITE_MOCK=1 beim Start.
if (import.meta.env.VITE_MOCK === '1' ||
    (typeof window !== 'undefined' && new URLSearchParams(window.location.search).has('mock'))) {
  installMockBackend();
}

const app = new App({
  target: document.getElementById('app')
});

export default app;
