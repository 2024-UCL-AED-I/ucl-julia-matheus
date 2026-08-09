import { useState, useEffect } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import { api } from '../services/api'
import type { VilaoForm } from '../types/vilao'
import { FORM_VAZIO } from '../types/vilao'

export default function VilaoFormPage() {
  const { id } = useParams<{ id: string }>()
  const nav    = useNavigate()
  const editando = Boolean(id)

  const [form, setForm]       = useState<VilaoForm>(FORM_VAZIO)
  const [poderInput, setPIn]  = useState('')
  const [salvando, setSalv]   = useState(false)
  const [erro, setErro]       = useState<string | null>(null)

  // Carrega dados ao editar
  useEffect(() => {
    if (!id) return
    api.viloes.obter(Number(id)).then(v => {
      setForm({
        nomeVilao:    v.nomeVilao,
        nome:         v.nome ?? '',
        idade:        v.idade ?? '',
        ocupacao:     v.ocupacao ?? '',
        formacao:     v.formacao ?? '',
        relacoes:     v.relacoes ?? '',
        curiosidades: v.curiosidades ?? '',
        equipamentos: v.equipamentos ?? '',
        fraquezas:    v.fraquezas ?? '',
        imageUrl:     v.imageUrl ?? '',
        nomeEmIngles: v.nomeEmIngles ?? '',
        poderes:      [...v.poderes],
      })
    })
  }, [id])

  const campo = (key: keyof VilaoForm) => ({
    value: typeof form[key] === 'string' ? (form[key] as string) : '',
    onChange: (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) =>
      setForm(prev => ({ ...prev, [key]: e.target.value })),
  })

  const adicionarPoder = () => {
    const p = poderInput.trim()
    if (!p || form.poderes.includes(p)) return
    setForm(prev => ({ ...prev, poderes: [...prev.poderes, p] }))
    setPIn('')
  }

  const removerPoder = (p: string) =>
    setForm(prev => ({ ...prev, poderes: prev.poderes.filter(x => x !== p) }))

  const salvar = async (e: React.FormEvent) => {
    e.preventDefault()
    if (!form.nomeVilao.trim()) { setErro('Nome do vilão é obrigatório.'); return }
    setSalv(true)
    setErro(null)
    try {
      if (editando) {
        await api.viloes.atualizar(Number(id), form)
        nav(`/vilao/${id}`, { replace: true })
      } else {
        const novo = await api.viloes.criar(form)
        nav(`/vilao/${novo.id}`, { replace: true })
      }
    } catch (err: unknown) {
      setErro(err instanceof Error ? err.message : 'Erro ao salvar.')
    } finally {
      setSalv(false)
    }
  }

  const inputCls = `w-full bg-spider-gray text-white placeholder-gray-500
                    rounded-xl px-4 py-3 text-sm outline-none
                    border border-spider-line focus:border-spider-red transition-colors`
  const labelCls = `text-xs text-gray-500 uppercase tracking-widest mb-1 block`

  return (
    <form onSubmit={salvar} className="pb-8">
      {/* Header ─────────────────────────────── */}
      <div className="flex items-center gap-3 px-4 pt-5 pb-4 border-b border-spider-line">
        <button
          type="button"
          onClick={() => nav(-1)}
          className="w-9 h-9 rounded-full bg-spider-gray flex items-center justify-center
                     text-white text-xl active:scale-90 transition-transform"
        >
          ‹
        </button>
        <h1 className="text-lg font-bold text-white">
          {editando ? 'Editar Vilão' : 'Novo Vilão'}
        </h1>
      </div>

      <div className="px-4 pt-5 space-y-5">
        {/* Nome do vilão — obrigatório */}
        <div>
          <label className={labelCls}>Nome do Vilão *</label>
          <input {...campo('nomeVilao')} placeholder="ex: Duende Verde"
                 className={inputCls} required />
        </div>

        <div>
          <label className={labelCls}>Nome Civil</label>
          <input {...campo('nome')} placeholder="ex: Norman Osborn" className={inputCls} />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className={labelCls}>Idade</label>
            <input {...campo('idade')} placeholder="ex: 40-50 anos" className={inputCls} />
          </div>
          <div>
            <label className={labelCls}>Ocupação</label>
            <input {...campo('ocupacao')} placeholder="ex: Empresário" className={inputCls} />
          </div>
        </div>

        {/* Poderes ──────────────────────────── */}
        <div>
          <label className={labelCls}>Poderes</label>
          <div className="flex gap-2 mb-2">
            <input
              value={poderInput}
              onChange={e => setPIn(e.target.value)}
              onKeyDown={e => { if (e.key === 'Enter') { e.preventDefault(); adicionarPoder() } }}
              placeholder="Adicionar poder..."
              className={`${inputCls} flex-1`}
            />
            <button
              type="button"
              onClick={adicionarPoder}
              className="bg-spider-red text-white rounded-xl px-4 text-sm font-semibold
                         active:scale-95 transition-transform shrink-0"
            >
              +
            </button>
          </div>
          {form.poderes.length > 0 && (
            <div className="flex flex-wrap gap-2">
              {form.poderes.map(p => (
                <span key={p}
                      className="flex items-center gap-1 bg-spider-blue/40 border border-spider-blue
                                 text-blue-300 text-xs px-2 py-0.5 rounded-full">
                  {p}
                  <button type="button" onClick={() => removerPoder(p)} className="text-blue-400 ml-0.5">×</button>
                </span>
              ))}
            </div>
          )}
        </div>

        {/* Extras ───────────────────────────── */}
        {(['formacao','relacoes','curiosidades','equipamentos','fraquezas'] as const).map(k => (
          <div key={k}>
            <label className={labelCls}>
              {k === 'formacao'     ? 'Formação'
               : k === 'relacoes'  ? 'Relações'
               : k === 'curiosidades' ? 'Curiosidades'
               : k === 'equipamentos' ? 'Equipamentos'
               : 'Fraquezas'}
            </label>
            <textarea
              {...campo(k)}
              rows={2}
              className={`${inputCls} resize-none`}
            />
          </div>
        ))}

        {/* Imagem ───────────────────────────── */}
        <div>
          <label className={labelCls}>URL da Imagem</label>
          <input {...campo('imageUrl')} placeholder="https://..." className={inputCls} type="url" />
        </div>

        <div>
          <label className={labelCls}>Nome em inglês (para busca na Marvel)</label>
          <input {...campo('nomeEmIngles')} placeholder="ex: Green Goblin" className={inputCls} />
          <p className="text-xs text-gray-600 mt-1">
            Usado para buscar a imagem oficial na Marvel API.
          </p>
        </div>

        {/* Erro ─────────────────────────────── */}
        {erro && (
          <div className="bg-red-900/30 border border-red-800 rounded-xl px-4 py-3 text-sm text-red-300">
            {erro}
          </div>
        )}

        {/* Salvar ───────────────────────────── */}
        <button
          type="submit"
          disabled={salvando}
          className="w-full bg-spider-red text-white rounded-xl py-4
                     text-base font-semibold active:scale-95 transition-transform
                     disabled:opacity-60 disabled:cursor-not-allowed"
        >
          {salvando
            ? <span className="flex items-center justify-center gap-2">
                <span className="w-4 h-4 border border-white border-t-transparent rounded-full animate-spin" />
                Salvando...
              </span>
            : editando ? '💾 Salvar alterações' : '➕ Criar vilão'
          }
        </button>
      </div>
    </form>
  )
}
