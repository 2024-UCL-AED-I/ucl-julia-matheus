/** @type {import('tailwindcss').Config} */
export default {
  content: ['./index.html', './src/**/*.{js,ts,jsx,tsx}'],
  theme: {
    extend: {
      colors: {
        spider: {
          red:  '#E23636',   // vermelho Spider-Man
          dark: '#0a0a0a',   // fundo
          card: '#141414',   // card
          gray: '#1e1e1e',   // input / secondary card
          line: '#2a2a2a',   // borders
          blue: '#1a3a5c',   // destaque secundário
        },
      },
      fontFamily: {
        sans: ['-apple-system', 'BlinkMacSystemFont', '"Segoe UI"', 'Roboto', 'sans-serif'],
      },
    },
  },
  plugins: [],
}
