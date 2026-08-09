import { BrowserRouter, Routes, Route } from 'react-router-dom'
import Navbar       from './components/Navbar'
import HomePage     from './pages/HomePage'
import DetailPage   from './pages/VilaoDetailPage'
import FormPage     from './pages/VilaoFormPage'
import FavPage      from './pages/FavoritesPage'

export default function App() {
  return (
    <BrowserRouter>
      {/* Layout: conteúdo + navbar fixa no rodapé */}
      <div className="min-h-screen flex flex-col">
        <main className="flex-1 mb-nav">
          <Routes>
            <Route path="/"                    element={<HomePage />} />
            <Route path="/favoritos"           element={<FavPage />} />
            {/* /vilao/novo DEVE vir antes de /vilao/:id */}
            <Route path="/vilao/novo"          element={<FormPage />} />
            <Route path="/vilao/:id"           element={<DetailPage />} />
            <Route path="/vilao/:id/editar"    element={<FormPage />} />
          </Routes>
        </main>
        <Navbar />
      </div>
    </BrowserRouter>
  )
}
