import { useState, useEffect, useCallback } from 'react'
import { api } from '../services/api'
import type { DiseaseSummary, DiseaseCategory } from '../types/disease'
import DiseaseCard     from '../components/DiseaseCard'
import CategoryFilter  from '../components/CategoryFilter'
import EducationalNotice from '../components/EducationalNotice'

export default function HomePage() {
  const [doencas, setDoencas]         = useState<DiseaseSummary[]>([])
  const [categorias, setCategorias]   = useState<DiseaseCategory[]>([])
  const [busca, setBusca]             = useState('')
  const [categoria, setCategoria]     = useState<string | null>(null)
  const [carregando, setCarreg]       = useState(true)
  const [erro, setErro]               = useState<string | null>(null)

  const carregar = useCallback(async () => {
    try {
      setCarreg(true)
      setErro(null)
      const dados = await api.diseases.listar({ busca: busca || undefined, categoria: categoria ?? undefined })
      setDoencas(dados)
    } catch {
      setErro('Não foi possível carregar as doenças. Verifique se a API está rodando.')
    } finally {
      setCarreg(false)
    }
  }, [busca, categoria])

  useEffect(() => {
    api.diseases.categorias().then(setCategorias).catch(() => {})
  }, [])

  useEffect(() => {
    const id = setTimeout(carregar, 300)
    return () => clearTimeout(id)
  }, [carregar])

  const toggleFavorito = async (id: number) => {
    try {
      const atualizada = await api.diseases.toggleFavorito(id)
      setDoencas(prev => prev.map(d => d.id === id ? { ...d, isFavorito: atualizada.isFavorito } : d))
    } catch {
      // silencioso: UX não quebra
    }
  }

  return (
    <div className="pt-4">
      {/* Header ──────────────────────────────────── */}
      <div className="px-4 mb-4">
        <div className="flex items-center gap-2 mb-1">
          <span className="text-2xl">🧭</span>
          <h1 className="text-xl font-bold text-white">Health Atlas</h1>
        </div>
        <p className="text-gray-500 text-sm">
          {doencas.length === 1 ? '1 doença encontrada' : `${doencas.length} doenças encontradas`}
        </p>
      </div>

      {/* Busca ───────────────────────────────────── */}
      <div className="px-4 mb-3">
        <input
          type="search"
          value={busca}
          onChange={e => setBusca(e.target.value)}
          placeholder="Buscar por nome, sintoma, agente causador..."
          className="w-full bg-atlas-card text-white placeholder-gray-500
                     rounded-xl px-4 py-3 text-sm outline-none
                     border border-atlas-line focus:border-atlas-teal
                     transition-colors"
        />
      </div>

      {/* Filtro por categoria ────────────────────── */}
      <div className="mb-4">
        <CategoryFilter categorias={categorias} selecionada={categoria} onChange={setCategoria} />
      </div>

      {/* Estados: loading / erro / vazio / grid ──── */}
      {carregando && (
        <div className="flex justify-center py-20">
          <div className="w-8 h-8 border-2 border-atlas-teal border-t-transparent rounded-full animate-spin" />
        </div>
      )}

      {!carregando && erro && (
        <div className="mx-4 bg-red-900/30 border border-red-800 rounded-xl p-4 text-sm text-red-300">
          {erro}
        </div>
      )}

      {!carregando && !erro && doencas.length === 0 && (
        <div className="flex flex-col items-center py-20 gap-3 text-gray-500">
          <span className="text-5xl">🔎</span>
          <p className="text-sm">Nenhuma doença encontrada.</p>
        </div>
      )}

      {!carregando && !erro && doencas.length > 0 && (
        <div className="px-4 grid grid-cols-2 gap-3">
          {doencas.map(d => (
            <DiseaseCard key={d.id} disease={d} onToggleFavorito={toggleFavorito} />
          ))}
        </div>
      )}

      <div className="px-4 mt-8">
        <EducationalNotice />
      </div>
    </div>
  )
}
