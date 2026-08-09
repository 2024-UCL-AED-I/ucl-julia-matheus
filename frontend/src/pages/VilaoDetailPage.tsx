import { useState, useEffect } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import { api, resolveImageUrl } from '../services/api'
import type { Vilao } from '../types/vilao'

type SectionProps = { titulo: string; valor: string | null }
function Section({ titulo, valor }: SectionProps) {
  if (!valor) return null
  return (
    <div className="mb-4">
      <p className="text-xs text-gray-500 uppercase tracking-widest mb-1">{titulo}</p>
      <p className="text-sm text-gray-200 leading-relaxed">{valor}</p>
    </div>
  )
}

export default function VilaoDetailPage() {
  const { id }   = useParams<{ id: string }>()
  const nav      = useNavigate()
  const [vilao, setVilao]         = useState<Vilao | null>(null)
  const [carregando, setCarreg]   = useState(true)
  const [excluindo, setExcluindo] = useState(false)
  const [marvelBusy, setMarvelB]  = useState(false)
  const [msg, setMsg]             = useState<string | null>(null)

  useEffect(() => {
    if (!id) return
    api.viloes.obter(Number(id))
      .then(setVilao)
      .finally(() => setCarreg(false))
  }, [id])

  const toggleFav = async () => {
    if (!vilao) return
    const novo = await api.viloes.toggleFavorito(vilao.id)
    setVilao(novo)
  }

  const excluir = async () => {
    if (!vilao || !confirm(`Excluir "${vilao.nomeVilao}"?`)) return
    setExcluindo(true)
    try {
      await api.viloes.excluir(vilao.id)
      nav('/', { replace: true })
    } finally {
      setExcluindo(false)
    }
  }

  const buscarMarvel = async () => {
    if (!vilao) return
    setMarvelB(true)
    setMsg(null)
    try {
      const atualizado = await api.viloes.buscarImagemMarvel(vilao.id)
      setVilao(atualizado)
      setMsg('✅ Imagem da Marvel atualizada!')
    } catch (e: unknown) {
      const texto = e instanceof Error ? e.message : String(e)
      setMsg(`⚠️ ${texto}`)
    } finally {
      setMarvelB(false)
    }
  }

  const uploadImagem = async (e: React.ChangeEvent<HTMLInputElement>) => {
    if (!vilao || !e.target.files?.[0]) return
    try {
      const atualizado = await api.viloes.uploadImagem(vilao.id, e.target.files[0])
      setVilao(atualizado)
      setMsg('✅ Imagem atualizada!')
    } catch {
      setMsg('❌ Erro ao enviar imagem.')
    }
    e.target.value = ''
  }

  if (carregando) return (
    <div className="flex justify-center py-32">
      <div className="w-8 h-8 border-2 border-spider-red border-t-transparent rounded-full animate-spin" />
    </div>
  )
  if (!vilao) return <p className="p-8 text-gray-400 text-center">Vilão não encontrado.</p>

  return (
    <div className="pb-8">
      {/* Hero image ──────────────────────────────── */}
      <div className="relative w-full aspect-[4/3] bg-spider-gray">
        {resolveImageUrl(vilao.imageUrl)
          ? <img src={resolveImageUrl(vilao.imageUrl)!} alt={vilao.nomeVilao} className="w-full h-full object-cover" />
          : <div className="w-full h-full flex items-center justify-center text-8xl">🕷️</div>
        }

        {/* Gradiente */}
        <div className="absolute inset-0 bg-gradient-to-t from-spider-dark via-transparent to-black/40" />

        {/* Botão voltar */}
        <button
          onClick={() => nav(-1)}
          className="absolute top-4 left-4 w-10 h-10 rounded-full
                     bg-black/60 backdrop-blur flex items-center justify-center
                     text-white text-xl active:scale-90 transition-transform"
        >
          ‹
        </button>

        {/* Nome sobre a imagem */}
        <div className="absolute bottom-4 left-4 right-14">
          <h1 className="text-2xl font-bold text-white drop-shadow">{vilao.nomeVilao}</h1>
          {vilao.nome && <p className="text-gray-300 text-sm">{vilao.nome}</p>}
        </div>

        {/* Favorito */}
        <button
          onClick={toggleFav}
          className="absolute bottom-4 right-4 w-11 h-11 rounded-full
                     bg-black/60 backdrop-blur flex items-center justify-center
                     text-2xl active:scale-90 transition-transform"
        >
          {vilao.isFavorito ? '❤️' : '🤍'}
        </button>
      </div>

      {/* Conteúdo ────────────────────────────────── */}
      <div className="px-4 pt-5">
        {/* Poderes */}
        {vilao.poderes.length > 0 && (
          <div className="mb-5">
            <p className="text-xs text-gray-500 uppercase tracking-widest mb-2">Poderes</p>
            <div className="flex flex-wrap gap-2">
              {vilao.poderes.map(p => (
                <span key={p}
                      className="bg-spider-blue/40 border border-spider-blue text-blue-300
                                 text-xs px-2 py-0.5 rounded-full">
                  {p}
                </span>
              ))}
            </div>
          </div>
        )}

        <Section titulo="Idade"         valor={vilao.idade} />
        <Section titulo="Ocupação"      valor={vilao.ocupacao} />
        <Section titulo="Formação"      valor={vilao.formacao} />
        <Section titulo="Relações"      valor={vilao.relacoes} />
        <Section titulo="Curiosidades"  valor={vilao.curiosidades} />
        <Section titulo="Equipamentos"  valor={vilao.equipamentos} />
        <Section titulo="Fraquezas"     valor={vilao.fraquezas} />

        {/* Ações de imagem ─────────────────────── */}
        <div className="mt-6 border-t border-spider-line pt-5">
          <p className="text-xs text-gray-500 uppercase tracking-widest mb-3">Imagem</p>

          {msg && (
            <p className="text-sm mb-3 text-gray-300">{msg}</p>
          )}

          <div className="flex flex-col gap-2">
            {/* Upload */}
            <label className="flex items-center justify-center gap-2
                               bg-spider-gray rounded-xl py-3 text-sm text-gray-300
                               cursor-pointer active:scale-95 transition-transform
                               border border-spider-line">
              <span>📁 Enviar imagem</span>
              <input type="file" accept="image/*" className="hidden" onChange={uploadImagem} />
            </label>

            {/* Marvel API */}
            <button
              onClick={buscarMarvel}
              disabled={marvelBusy}
              className="flex items-center justify-center gap-2
                         bg-spider-gray rounded-xl py-3 text-sm text-gray-300
                         border border-spider-line
                         active:scale-95 transition-transform
                         disabled:opacity-50 disabled:cursor-not-allowed"
            >
              {marvelBusy
                ? <span className="w-4 h-4 border border-gray-400 border-t-transparent rounded-full animate-spin" />
                : '🦸'
              }
              Buscar na Marvel API
            </button>
          </div>
        </div>

        {/* Ações ───────────────────────────────── */}
        <div className="flex gap-3 mt-6">
          <button
            onClick={() => nav(`/vilao/${vilao.id}/editar`)}
            className="flex-1 bg-spider-red text-white rounded-xl py-3
                       text-sm font-semibold active:scale-95 transition-transform"
          >
            ✏️ Editar
          </button>
          <button
            onClick={excluir}
            disabled={excluindo}
            className="flex-1 border border-red-800 text-red-400 rounded-xl py-3
                       text-sm font-semibold active:scale-95 transition-transform
                       disabled:opacity-50"
          >
            🗑️ Excluir
          </button>
        </div>
      </div>
    </div>
  )
}
