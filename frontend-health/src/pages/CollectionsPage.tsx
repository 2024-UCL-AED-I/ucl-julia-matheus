import { useState, useEffect } from 'react'
import { useNavigate } from 'react-router-dom'
import { api } from '../services/api'
import type { Collection } from '../types/collection'

export default function CollectionsPage() {
  const nav = useNavigate()
  const [colecoes, setColecoes] = useState<Collection[]>([])
  const [carregando, setCarreg] = useState(true)
  const [nomeNova, setNomeNova] = useState('')
  const [criando, setCriando]   = useState(false)

  const carregar = async () => {
    try {
      setCarreg(true)
      setColecoes(await api.collections.listar())
    } finally {
      setCarreg(false)
    }
  }

  useEffect(() => { carregar() }, [])

  const criar = async () => {
    if (!nomeNova.trim()) return
    setCriando(true)
    try {
      await api.collections.criar({ nome: nomeNova.trim(), descricao: '' })
      setNomeNova('')
      await carregar()
    } finally {
      setCriando(false)
    }
  }

  const toggleFavorita = async (id: number) => {
    const atualizada = await api.collections.toggleFavorita(id)
    setColecoes(prev => prev.map(c => c.id === id ? atualizada : c))
  }

  return (
    <div className="pt-4">
      <div className="px-4 mb-5">
        <div className="flex items-center gap-2 mb-1">
          <span className="text-2xl">📚</span>
          <h1 className="text-xl font-bold text-white">Coleções</h1>
        </div>
        <p className="text-gray-500 text-sm">Agrupe doenças para estudar — ex: "Prova de Microbiologia".</p>
      </div>

      {/* Criar nova ─────────────────────────────── */}
      <div className="px-4 mb-5 flex gap-2">
        <input
          value={nomeNova}
          onChange={e => setNomeNova(e.target.value)}
          onKeyDown={e => e.key === 'Enter' && criar()}
          placeholder="Nome da nova coleção..."
          className="flex-1 bg-atlas-card border border-atlas-line rounded-xl px-4 py-3 text-sm text-white
                     placeholder-gray-500 outline-none focus:border-atlas-teal"
        />
        <button
          onClick={criar}
          disabled={criando || !nomeNova.trim()}
          className="bg-atlas-teal text-black text-sm font-semibold px-4 rounded-xl disabled:opacity-40"
        >
          Criar
        </button>
      </div>

      {carregando && (
        <div className="flex justify-center py-20">
          <div className="w-8 h-8 border-2 border-atlas-teal border-t-transparent rounded-full animate-spin" />
        </div>
      )}

      {!carregando && colecoes.length === 0 && (
        <div className="flex flex-col items-center py-16 gap-3 text-gray-500">
          <span className="text-5xl">📚</span>
          <p className="text-sm">Nenhuma coleção criada ainda.</p>
        </div>
      )}

      {!carregando && colecoes.length > 0 && (
        <div className="px-4 flex flex-col gap-2">
          {colecoes.map(c => (
            <div
              key={c.id}
              onClick={() => nav(`/colecoes/${c.id}`)}
              className="bg-atlas-card border border-atlas-line rounded-2xl p-4 cursor-pointer
                         active:scale-[0.98] transition-transform"
            >
              <div className="flex items-center justify-between">
                <p className="text-white font-semibold text-sm">{c.nome}</p>
                <button
                  onClick={e => { e.stopPropagation(); toggleFavorita(c.id) }}
                  className="text-lg active:scale-90 transition-transform"
                >
                  {c.isFavorita ? '⭐' : '☆'}
                </button>
              </div>
              {c.descricao && <p className="text-gray-500 text-xs mt-1">{c.descricao}</p>}
              <p className="text-gray-500 text-xs mt-2">
                {c.doencas.length === 1 ? '1 doença' : `${c.doencas.length} doenças`}
              </p>
            </div>
          ))}
        </div>
      )}
    </div>
  )
}
