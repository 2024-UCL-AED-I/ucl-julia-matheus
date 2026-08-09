import { useState, useEffect } from 'react'
import { api } from '../services/api'
import type { Vilao } from '../types/vilao'
import VilaoCard from '../components/VilaoCard'

export default function FavoritesPage() {
  const [viloes, setViloes]     = useState<Vilao[]>([])
  const [carregando, setCarreg] = useState(true)

  const carregar = async () => {
    try {
      setCarreg(true)
      setViloes(await api.viloes.listar({ favoritos: true }))
    } finally {
      setCarreg(false)
    }
  }

  useEffect(() => { carregar() }, [])

  const toggleFavorito = async (id: number) => {
    await api.viloes.toggleFavorito(id)
    setViloes(prev => prev.filter(v => v.id !== id)) // remove da lista ao desfavoritar
  }

  return (
    <div className="pt-4">
      <div className="px-4 mb-5">
        <div className="flex items-center gap-2 mb-1">
          <span className="text-2xl">❤️</span>
          <h1 className="text-xl font-bold text-white">Favoritos</h1>
        </div>
        <p className="text-gray-500 text-sm">
          {viloes.length === 1
            ? '1 vilão favoritado'
            : `${viloes.length} vilões favoritados`}
        </p>
      </div>

      {carregando && (
        <div className="flex justify-center py-20">
          <div className="w-8 h-8 border-2 border-spider-red border-t-transparent rounded-full animate-spin" />
        </div>
      )}

      {!carregando && viloes.length === 0 && (
        <div className="flex flex-col items-center py-20 gap-3 text-gray-500">
          <span className="text-5xl">🤍</span>
          <p className="text-sm">Nenhum vilão favoritado ainda.</p>
          <p className="text-xs">Toque no coração na tela de um vilão.</p>
        </div>
      )}

      {!carregando && viloes.length > 0 && (
        <div className="px-4 grid grid-cols-2 gap-3">
          {viloes.map(v => (
            <VilaoCard key={v.id} vilao={v} onToggleFavorito={toggleFavorito} />
          ))}
        </div>
      )}
    </div>
  )
}
