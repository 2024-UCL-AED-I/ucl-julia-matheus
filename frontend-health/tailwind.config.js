/** @type {import('tailwindcss').Config} */
export default {
  content: ['./index.html', './src/**/*.{js,ts,jsx,tsx}'],
  theme: {
    extend: {
      colors: {
        // Paleta "atlas": prontuário/ficha médica escura com acentos em
        // ciano (saúde/clínico) e âmbar (indicadores "de personagem").
        atlas: {
          bg:    '#0a0f14',
          card:  '#111a22',
          panel: '#0d151c',
          line:  '#1e2c37',
          teal:  '#2dd4bf',
          amber: '#d9a441',
          red:   '#e2544a',
        },
      },
      fontFamily: {
        sans: ['-apple-system', 'BlinkMacSystemFont', '"Segoe UI"', 'Roboto', 'sans-serif'],
      },
    },
  },
  plugins: [],
}
