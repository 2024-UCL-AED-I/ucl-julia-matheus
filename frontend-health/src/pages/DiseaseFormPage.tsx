import { useState, useEffect } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import { api } from '../services/api'
import { FORM_VAZIO, paraForm } from '../types/disease'
import type { DiseaseForm, DiseaseCategory } from '../types/disease'
import {
  SEVERITY_META, TRANSMISSIBILITY_META, COMPLICATION_RISK_META, MORTALITY_META,
  CURABILITY_META, PREVENTABILITY_META, TREATMENT_AVAILABILITY_META,
} from '../lib/indicators'

type TextFieldKey = Extract<{
  [K in keyof DiseaseForm]: DiseaseForm[K] extends string ? K : never
}[keyof DiseaseForm], string>

function Field({ label, value, onChange, textarea = false, required = false }: {
  label: string; value: string; onChange: (v: string) => void; textarea?: boolean; required?: boolean
}) {
  const cls = "w-full bg-atlas-panel border border-atlas-line rounded-xl px-3 py-2.5 text-sm text-white " +
              "placeholder-gray-600 outline-none focus:border-atlas-teal transition-colors"
  return (
    <label className="block mb-4">
      <span className="block text-xs text-gray-400 uppercase tracking-wider mb-1.5">
        {label}{required && <span className="text-atlas-red"> *</span>}
      </span>
      {textarea
        ? <textarea value={value} onChange={e => onChange(e.target.value)} rows={3} className={`${cls} resize-none`} />
        : <input value={value} onChange={e => onChange(e.target.value)} className={cls} />
      }
    </label>
  )
}

function Select<T extends string>({ label, value, onChange, options }: {
  label: string; value: T; onChange: (v: T) => void; options: Record<string, { label: string }>
}) {
  return (
    <label className="block mb-4">
      <span className="block text-xs text-gray-400 uppercase tracking-wider mb-1.5">{label}</span>
      <select
        value={value}
        onChange={e => onChange(e.target.value as T)}
        className="w-full bg-atlas-panel border border-atlas-line rounded-xl px-3 py-2.5 text-sm text-white outline-none focus:border-atlas-teal"
      >
        {Object.entries(options).map(([key, meta]) => (
          <option key={key} value={key}>{meta.label}</option>
        ))}
      </select>
    </label>
  )
}

export default function DiseaseFormPage() {
  const { id } = useParams<{ id: string }>()
  const nav = useNavigate()
  const editando = Boolean(id)

  const [form, setForm] = useState<DiseaseForm>(FORM_VAZIO)
  const [categorias, setCategorias] = useState<DiseaseCategory[]>([])
  const [carregando, setCarreg] = useState(editando)
  const [salvando, setSalvando] = useState(false)
  const [erro, setErro] = useState<string | null>(null)

  const set = <K extends TextFieldKey>(key: K) => (value: string) =>
    setForm(prev => ({ ...prev, [key]: value }))

  useEffect(() => {
    api.diseases.categorias().then(setCategorias).catch(() => {})
  }, [])

  useEffect(() => {
    if (!id) return
    api.diseases.obter(Number(id)).then(d => setForm(paraForm(d))).finally(() => setCarreg(false))
  }, [id])

  const toggleCategoria = (catId: number) => {
    setForm(prev => ({
      ...prev,
      categoriaIds: prev.categoriaIds.includes(catId)
        ? prev.categoriaIds.filter(c => c !== catId)
        : [...prev.categoriaIds, catId],
    }))
  }

  const addSintoma = () => setForm(prev => ({ ...prev, sintomas: [...prev.sintomas, { nome: '', frequencia: '' }] }))
  const removeSintoma = (i: number) => setForm(prev => ({ ...prev, sintomas: prev.sintomas.filter((_, idx) => idx !== i) }))
  const setSintoma = (i: number, campo: 'nome' | 'frequencia', v: string) =>
    setForm(prev => ({ ...prev, sintomas: prev.sintomas.map((s, idx) => idx === i ? { ...s, [campo]: v } : s) }))

  const salvar = async () => {
    if (!form.nome.trim() || !form.descricaoResumida.trim()) {
      setErro('Nome e descrição resumida são obrigatórios.')
      return
    }
    setSalvando(true)
    setErro(null)
    try {
      const payload = { ...form, sintomas: form.sintomas.filter(s => s.nome.trim()) }
      const salva = editando
        ? await api.diseases.atualizar(Number(id), payload)
        : await api.diseases.criar(payload)
      nav(`/doenca/${salva.id}`, { replace: true })
    } catch {
      setErro('Não foi possível salvar. Verifique os dados e tente novamente.')
    } finally {
      setSalvando(false)
    }
  }

  if (carregando) return (
    <div className="flex justify-center py-32">
      <div className="w-8 h-8 border-2 border-atlas-teal border-t-transparent rounded-full animate-spin" />
    </div>
  )

  return (
    <div className="pt-4 px-4 pb-8">
      <h1 className="text-xl font-bold text-white mb-5">
        {editando ? '✏️ Editar doença' : '➕ Nova doença'}
      </h1>

      {erro && (
        <div className="mb-4 bg-red-900/30 border border-red-800 rounded-xl p-3 text-sm text-red-300">{erro}</div>
      )}

      <p className="text-xs text-atlas-teal uppercase tracking-widest mb-3 font-semibold">Identificação</p>
      <Field label="Nome"              value={form.nome} onChange={set('nome')} required />
      <Field label="Nome científico"   value={form.nomeCientifico} onChange={set('nomeCientifico')} />
      <Field label="Outros nomes"      value={form.outrosNomes} onChange={set('outrosNomes')} />
      <Field label="Especialidade"     value={form.especialidade} onChange={set('especialidade')} />

      {/* Categorias ────────────────────────────── */}
      <span className="block text-xs text-gray-400 uppercase tracking-wider mb-1.5">Categorias</span>
      <div className="flex flex-wrap gap-2 mb-5">
        {categorias.map(c => (
          <button
            key={c.id}
            type="button"
            onClick={() => toggleCategoria(c.id)}
            className={`px-3 py-1 rounded-full text-xs font-medium border transition-colors
                        ${form.categoriaIds.includes(c.id)
                          ? 'bg-atlas-teal border-atlas-teal text-black'
                          : 'border-atlas-line text-gray-400 bg-atlas-panel'}`}
          >
            {c.nome}
          </button>
        ))}
      </div>

      <p className="text-xs text-atlas-teal uppercase tracking-widest mb-3 font-semibold mt-2">Informações</p>
      <Field label="Descrição resumida" value={form.descricaoResumida} onChange={set('descricaoResumida')} textarea required />
      <Field label="Origem"             value={form.origem} onChange={set('origem')} textarea />
      <Field label="Causa"              value={form.causa} onChange={set('causa')} textarea />
      <Field label="Agente causador"    value={form.agenteCausador} onChange={set('agenteCausador')} />
      <Field label="Fatores de risco"   value={form.fatoresDeRisco} onChange={set('fatoresDeRisco')} textarea />
      <Field label="Forma de transmissão" value={form.formaTransmissao} onChange={set('formaTransmissao')} textarea />
      <Field label="Órgãos/sistemas afetados" value={form.orgaosSistemasAfetados} onChange={set('orgaosSistemasAfetados')} />
      <Field label="Métodos de diagnóstico" value={form.metodosDiagnostico} onChange={set('metodosDiagnostico')} textarea />
      <Field label="Tratamento"         value={form.tratamento} onChange={set('tratamento')} textarea />
      <Field label="Prevenção"          value={form.prevencao} onChange={set('prevencao')} textarea />
      <Field label="Complicações"       value={form.complicacoes} onChange={set('complicacoes')} textarea />
      <Field label="Prognóstico"        value={form.prognostico} onChange={set('prognostico')} textarea />
      <Field label="URL da imagem principal" value={form.imagemPrincipalUrl} onChange={set('imagemPrincipalUrl')} />

      {/* Sintomas ──────────────────────────────── */}
      <span className="block text-xs text-gray-400 uppercase tracking-wider mb-1.5 mt-2">Sintomas</span>
      <div className="flex flex-col gap-2 mb-2">
        {form.sintomas.map((s, i) => (
          <div key={i} className="flex gap-2">
            <input
              value={s.nome}
              onChange={e => setSintoma(i, 'nome', e.target.value)}
              placeholder="Sintoma"
              className="flex-[2] bg-atlas-panel border border-atlas-line rounded-xl px-3 py-2 text-sm text-white outline-none focus:border-atlas-teal"
            />
            <input
              value={s.frequencia}
              onChange={e => setSintoma(i, 'frequencia', e.target.value)}
              placeholder="Frequência (opcional)"
              className="flex-1 bg-atlas-panel border border-atlas-line rounded-xl px-3 py-2 text-sm text-white outline-none focus:border-atlas-teal"
            />
            <button type="button" onClick={() => removeSintoma(i)} className="text-red-400 px-2">✕</button>
          </div>
        ))}
      </div>
      <button type="button" onClick={addSintoma} className="text-xs text-atlas-teal border border-atlas-line rounded-lg px-3 py-1.5 mb-6">
        + Adicionar sintoma
      </button>

      {/* Indicadores ───────────────────────────── */}
      <p className="text-xs text-atlas-amber uppercase tracking-widest mb-3 font-semibold">
        Indicadores (classificações qualitativas — não são métricas clínicas)
      </p>
      <Select label="Gravidade" value={form.gravidade} onChange={v => setForm(p => ({ ...p, gravidade: v }))} options={SEVERITY_META} />
      <Select label="Transmissibilidade" value={form.transmissibilidade} onChange={v => setForm(p => ({ ...p, transmissibilidade: v }))} options={TRANSMISSIBILITY_META} />
      <Select label="Risco de complicações" value={form.riscoComplicacoes} onChange={v => setForm(p => ({ ...p, riscoComplicacoes: v }))} options={COMPLICATION_RISK_META} />
      <Select label="Mortalidade" value={form.mortalidade} onChange={v => setForm(p => ({ ...p, mortalidade: v }))} options={MORTALITY_META} />
      <Select label="Curabilidade" value={form.curabilidade} onChange={v => setForm(p => ({ ...p, curabilidade: v }))} options={CURABILITY_META} />
      <Select label="Prevenção" value={form.prevenibilidade} onChange={v => setForm(p => ({ ...p, prevenibilidade: v }))} options={PREVENTABILITY_META} />
      <Select label="Disponibilidade de tratamento" value={form.disponibilidadeTratamento} onChange={v => setForm(p => ({ ...p, disponibilidadeTratamento: v }))} options={TREATMENT_AVAILABILITY_META} />
      <Field label="Nota sobre os indicadores" value={form.notaIndicadores} onChange={set('notaIndicadores')} textarea />

      <div className="flex gap-3 mt-4">
        <button
          onClick={salvar}
          disabled={salvando}
          className="flex-1 bg-atlas-teal text-black rounded-xl py-3 text-sm font-semibold active:scale-95 transition-transform disabled:opacity-50"
        >
          {salvando ? 'Salvando...' : '💾 Salvar'}
        </button>
        <button
          onClick={() => nav(-1)}
          className="flex-1 border border-atlas-line text-gray-300 rounded-xl py-3 text-sm font-semibold active:scale-95 transition-transform"
        >
          Cancelar
        </button>
      </div>
    </div>
  )
}
