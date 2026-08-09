import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      // Transparente para o React: /api → backend em :5099
      '/api': {
        target: 'http://localhost:5099',
        changeOrigin: true,
      },
      '/images': {
        target: 'http://localhost:5099',
        changeOrigin: true,
      },
    },
  },
})
