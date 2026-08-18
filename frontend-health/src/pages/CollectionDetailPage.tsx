import { useState, useEffect } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import { api } from '../services/api'
import type { Collection } from '../types/collection'
import DiseaseCard from '../components/DiseaseCard'

export default function CollectionDetailPage() {
  const { id } = useParams<{ id: string }>()
  const nav    = useNavigate()
  const [colecao, setColecao]     = useState<Collection | null>(null)
  const [carregando, setCarreg]   = useState(true)
  const [editando, setEditando]   = useState(false)
  const [nome, setNome]           = useState('')
  const [descricao, setDescricao] = useState('')

  const carregar = async () => {
    if (!id) return
    setCarreg(true)
    try {
      const dados = await api.collections.obter(Number(id))
      setColecao(dados)
      setNome(dados.nome)
      setDescricao(dados.descricao ?? '')
    } finally {
      setCarreg(false)
    }
  }

  useEffect(() => { carregar() }, [id])

  const salvar = async () => {
    if (!colecao || !nome.trim()) return
    const atualizada = await api.collections.atualizar(colecao.id, { nome: nome.trim(), descricao })
    setColecao(atualizada)
    setEditando(false)
  }

  const excluir = async () => {
    if (!colecao || !confirm(`Excluir a coleção "${colecao.nome}"? As doenças não serão apagadas.`)) return
    await api.collections.excluir(colecao.id)
    nav('/colecoes', { replace: true })
  }

  const removerDoenca = async (diseaseId: number) => {
    if (!colecao) return
    const atualizada = await api.collections.removerDoenca(colecao.id, diseaseId)
    setColecao(atualizada)
  }

  const toggleFavoritoGlobal = async (diseaseId: number) => {
    await api.diseases.toggleFavorito(diseaseId)
    carregar()
  }

  if (carregando) return (
    <div className="flex justify-center py-32">
      <div className="w-8 h-8 border-2 border-atlas-teal border-t-transparent rounded-full animate-spin" />
    </div>
  )
  if (!colecao) return <p className="p-8 text-gray-400 text-center">Coleção não encontrada.</p>

  return (
    <div className="pt-4">
      <div className="px-4 mb-5">
        <button onClick={() => nav('/colecoes')} className="text-gray-500 text-sm mb-3">‹ Coleções</button>

        {!editando ? (
          <>
            <div className="flex items-center gap-2 mb-1">
              <span className="text-2xl">{colecao.isFavorita ? '⭐' : '📚'}</span>
              <h1 className="text-xl font-bold text-white">{colecao.nome}</h1>
            </div>
            {colecao.descricao && <p className="text-gray-500 text-sm">{colecao.descricao}</p>}
            <div className="flex gap-2 mt-3">
              <button onClick={() => setEditando(true)} className="text-xs text-atlas-teal border border-atlas-line rounded-lg px-3 py-1.5">
                ✏️ Editar
              </button>
              <button onClick={excluir} className="text-xs text-red-400 border border-red-800 rounded-lg px-3 py-1.5">
                🗑️ Excluir coleção
              </button>
            </div>
          </>
        ) : (
          <div className="flex flex-col gap-2">
            <input
              value={nome}
              onChange={e => setNome(e.target.value)}
              className="bg-atlas-card border border-atlas-line rounded-xl px-3 py-2 text-sm text-white outline-none focus:border-atlas-teal"
            />
            <textarea
              value={descricao}
              onChange={e => setDescricao(e.target.value)}
              placeholder="Descrição (opcional)"
              rows={2}
              className="bg-atlas-card border border-atlas-line rounded-xl px-3 py-2 text-sm text-white outline-none focus:border-atlas-teal resize-none"
            />
            <div className="flex gap-2">
              <button onClick={salvar} className="bg-atlas-teal text-black text-sm font-semibold px-4 py-2 rounded-xl">Salvar</button>
              <button onClick={() => setEditando(false)} className="text-sm text-gray-400 px-4 py-2">Cancelar</button>
            </div>
          </div>
        )}
      </div>

      {colecao.doencas.length === 0 ? (
        <div className="flex flex-col items-center py-16 gap-3 text-gray-500">
          <span className="text-5xl">🗂️</span>
          <p className="text-sm">Nenhuma doença nesta coleção ainda.</p>
          <p className="text-xs">Adicione pela ficha de uma doença no Atlas.</p>
        </div>
      ) : (
        <div className="px-4 grid grid-cols-2 gap-3">
          {colecao.doencas.map(d => (
            <div key={d.id} className="relative">
              <DiseaseCard disease={d} onToggleFavorito={toggleFavoritoGlobal} />
              <button
                onClick={() => removerDoenca(d.id)}
                className="mt-1.5 w-full text-[11px] text-red-400 border border-red-900 rounded-lg py-1"
              >
                Remover da coleção
              </button>
            </div>
          ))}
        </div>
      )}
    </div>
  )
}
