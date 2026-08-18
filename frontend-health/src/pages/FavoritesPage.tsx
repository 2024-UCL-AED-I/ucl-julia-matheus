import { useState, useEffect } from 'react'
import { api } from '../services/api'
import type { DiseaseSummary } from '../types/disease'
import DiseaseCard from '../components/DiseaseCard'

export default function FavoritesPage() {
  const [doencas, setDoencas]   = useState<DiseaseSummary[]>([])
  const [carregando, setCarreg] = useState(true)

  const carregar = async () => {
    try {
      setCarreg(true)
      setDoencas(await api.diseases.listar({ favoritos: true }))
    } finally {
      setCarreg(false)
    }
  }

  useEffect(() => { carregar() }, [])

  const toggleFavorito = async (id: number) => {
    await api.diseases.toggleFavorito(id)
    setDoencas(prev => prev.filter(d => d.id !== id)) // remove da lista ao desfavoritar
  }

  return (
    <div className="pt-4">
      <div className="px-4 mb-5">
        <div className="flex items-center gap-2 mb-1">
          <span className="text-2xl">❤️</span>
          <h1 className="text-xl font-bold text-white">Favoritos</h1>
        </div>
        <p className="text-gray-500 text-sm">
          {doencas.length === 1 ? '1 doença favoritada' : `${doencas.length} doenças favoritadas`}
        </p>
      </div>

      {carregando && (
        <div className="flex justify-center py-20">
          <div className="w-8 h-8 border-2 border-atlas-teal border-t-transparent rounded-full animate-spin" />
        </div>
      )}

      {!carregando && doencas.length === 0 && (
        <div className="flex flex-col items-center py-20 gap-3 text-gray-500">
          <span className="text-5xl">🤍</span>
          <p className="text-sm">Nenhuma doença favoritada ainda.</p>
          <p className="text-xs">Toque no coração na ficha de uma doença.</p>
        </div>
      )}

      {!carregando && doencas.length > 0 && (
        <div className="px-4 grid grid-cols-2 gap-3">
          {doencas.map(d => (
            <DiseaseCard key={d.id} disease={d} onToggleFavorito={toggleFavorito} />
          ))}
        </div>
      )}
    </div>
  )
}
