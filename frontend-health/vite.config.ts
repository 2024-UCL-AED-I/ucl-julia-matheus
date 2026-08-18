import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5174,
    proxy: {
      // Transparente para o React: /api → backend em :5199
      '/api': {
        target: 'http://localhost:5199',
        changeOrigin: true,
      },
      '/images': {
        target: 'http://localhost:5199',
        changeOrigin: true,
      },
    },
  },
})
