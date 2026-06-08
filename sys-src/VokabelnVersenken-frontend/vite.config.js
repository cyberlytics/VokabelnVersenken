import { defineConfig } from 'vite'
import { svelte } from '@sveltejs/vite-plugin-svelte'

// Backend target for local dev. Override with VITE_DEV_API_TARGET if needed.
const devApiTarget = process.env.VITE_DEV_API_TARGET ?? 'http://localhost:5148'

export default defineConfig({
  plugins: [svelte()],
  server: {
    proxy: {
      // Mirrors the nginx prod setup: strip the /api prefix before forwarding.
      '/api': {
        target: devApiTarget,
        changeOrigin: true,
        rewrite: (path) => path.replace(/^\/api/, ''),
      },
    },
  },
})
