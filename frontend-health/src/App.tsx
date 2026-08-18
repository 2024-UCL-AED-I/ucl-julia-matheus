import { BrowserRouter, Routes, Route } from 'react-router-dom'
import Navbar              from './components/Navbar'
import HomePage             from './pages/HomePage'
import DiseaseDetailPage    from './pages/DiseaseDetailPage'
import DiseaseFormPage      from './pages/DiseaseFormPage'
import FavoritesPage        from './pages/FavoritesPage'
import CollectionsPage      from './pages/CollectionsPage'
import CollectionDetailPage from './pages/CollectionDetailPage'

export default function App() {
  return (
    <BrowserRouter>
      <div className="min-h-screen flex flex-col">
        <main className="flex-1 mb-nav">
          <Routes>
            <Route path="/"                     element={<HomePage />} />
            <Route path="/favoritos"            element={<FavoritesPage />} />
            <Route path="/colecoes"             element={<CollectionsPage />} />
            <Route path="/colecoes/:id"         element={<CollectionDetailPage />} />
            {/* /doenca/novo DEVE vir antes de /doenca/:id */}
            <Route path="/doenca/novo"          element={<DiseaseFormPage />} />
            <Route path="/doenca/:id"           element={<DiseaseDetailPage />} />
            <Route path="/doenca/:id/editar"    element={<DiseaseFormPage />} />
          </Routes>
        </main>
        <Navbar />
      </div>
    </BrowserRouter>
  )
}
