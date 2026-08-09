import { useState, useEffect, useCallback } from 'react'
import { api } from '../services/api'
import type { Vilao } from '../types/vilao'
import VilaoCard   from '../components/VilaoCard'
import PowerFilter from '../components/PowerFilter'

export default function HomePage() {
  const [viloes, setViloes]       = useState<Vilao[]>([])
  const [poderes, setPoderes]     = useState<string[]>([])
  const [busca, setBusca]         = useState('')
  const [poder, setPoder]         = useState<string | null>(null)
  const [carregando, setCarreg]   = useState(true)
  const [erro, setErro]           = useState<string | null>(null)

  const carregar = useCallback(async () => {
    try {
      setCarreg(true)
      setErro(null)
      const dados = await api.viloes.listar({ busca: busca || undefined, poder: poder ?? undefined })
      setViloes(dados)
    } catch {
      setErro('Não foi possível carregar os vilões. Verifique se o backend está rodando.')
    } finally {
      setCarreg(false)
    }
  }, [busca, poder])

  // Carrega poderes uma vez
  useEffect(() => {
    api.viloes.poderes().then(setPoderes).catch(() => {})
  }, [])

  // Recarrega quando busca ou poder mudam
  useEffect(() => {
    const id = setTimeout(carregar, 300) // debounce de 300ms na busca
    return () => clearTimeout(id)
  }, [carregar])

  const toggleFavorito = async (id: number) => {
    try {
      const atualizado = await api.viloes.toggleFavorito(id)
      setViloes(prev => prev.map(v => v.id === id ? atualizado : v))
    } catch {
      // silencioso: UX não quebra
    }
  }

  return (
    <div className="pt-4">
      {/* Header ──────────────────────────────────── */}
      <div className="px-4 mb-4">
        <div className="flex items-center gap-2 mb-1">
          <span className="text-2xl">🕷️</span>
          <h1 className="text-xl font-bold text-white">Rogues Gallery</h1>
        </div>
        <p className="text-gray-500 text-sm">
          {viloes.length === 1
            ? '1 vilão encontrado'
            : `${viloes.length} vilões encontrados`}
        </p>
      </div>

      {/* Busca ───────────────────────────────────── */}
      <div className="px-4 mb-3">
        <input
          type="search"
          value={busca}
          onChange={e => setBusca(e.target.value)}
          placeholder="Buscar vilão..."
          className="w-full bg-spider-gray text-white placeholder-gray-500
                     rounded-xl px-4 py-3 text-sm outline-none
                     border border-spider-line focus:border-spider-red
                     transition-colors"
        />
      </div>

      {/* Filtro por poder ────────────────────────── */}
      <div className="mb-4">
        <PowerFilter poderes={poderes} selecionado={poder} onChange={setPoder} />
      </div>

      {/* Estados: loading / erro / vazio / grid ──── */}
      {carregando && (
        <div className="flex justify-center py-20">
          <div className="w-8 h-8 border-2 border-spider-red border-t-transparent
                          rounded-full animate-spin" />
        </div>
      )}

      {!carregando && erro && (
        <div className="mx-4 bg-red-900/30 border border-red-800 rounded-xl p-4 text-sm text-red-300">
          {erro}
        </div>
      )}

      {!carregando && !erro && viloes.length === 0 && (
        <div className="flex flex-col items-center py-20 gap-3 text-gray-500">
          <span className="text-5xl">🕸️</span>
          <p className="text-sm">Nenhum vilão encontrado.</p>
        </div>
      )}

      {!carregando && !erro && viloes.length > 0 && (
        <div className="px-4 grid grid-cols-2 gap-3">
          {viloes.map(v => (
            <VilaoCard key={v.id} vilao={v} onToggleFavorito={toggleFavorito} />
          ))}
        </div>
      )}
    </div>
  )
}
