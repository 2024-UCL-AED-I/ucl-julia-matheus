import { useState, useEffect, useCallback } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import { api, resolveImageUrl } from '../services/api'
import type { Disease } from '../types/disease'
import type { Collection } from '../types/collection'
import IndicatorBar from '../components/IndicatorBar'
import EducationalNotice from '../components/EducationalNotice'
import {
  SEVERITY_META, TRANSMISSIBILITY_META, COMPLICATION_RISK_META, MORTALITY_META,
  CURABILITY_META, PREVENTABILITY_META, TREATMENT_AVAILABILITY_META,
} from '../lib/indicators'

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

export default function DiseaseDetailPage() {
  const { id }   = useParams<{ id: string }>()
  const nav      = useNavigate()
  const [doenca, setDoenca]         = useState<Disease | null>(null)
  const [carregando, setCarreg]     = useState(true)
  const [excluindo, setExcluindo]   = useState(false)
  const [colecoes, setColecoes]     = useState<Collection[] | null>(null)
  const [novaColecao, setNovaColecao] = useState('')

  useEffect(() => {
    if (!id) return
    setCarreg(true)
    api.diseases.obter(Number(id)).then(setDoenca).finally(() => setCarreg(false))
  }, [id])

  const carregarColecoes = useCallback(() => {
    api.collections.listar().then(setColecoes).catch(() => {})
  }, [])

  const toggleFav = async () => {
    if (!doenca) return
    const atualizada = await api.diseases.toggleFavorito(doenca.id)
    setDoenca(atualizada)
  }

  const excluir = async () => {
    if (!doenca || !confirm(`Excluir "${doenca.nome}" do atlas?`)) return
    setExcluindo(true)
    try {
      await api.diseases.excluir(doenca.id)
      nav('/', { replace: true })
    } finally {
      setExcluindo(false)
    }
  }

  const alternarNaColecao = async (colecaoId: number, contem: boolean) => {
    if (!doenca) return
    if (contem) await api.collections.removerDoenca(colecaoId, doenca.id)
    else        await api.collections.adicionarDoenca(colecaoId, doenca.id)
    carregarColecoes()
  }

  const criarEAdicionar = async () => {
    if (!doenca || !novaColecao.trim()) return
    const criada = await api.collections.criar({ nome: novaColecao.trim(), descricao: '' })
    await api.collections.adicionarDoenca(criada.id, doenca.id)
    setNovaColecao('')
    carregarColecoes()
  }

  if (carregando) return (
    <div className="flex justify-center py-32">
      <div className="w-8 h-8 border-2 border-atlas-teal border-t-transparent rounded-full animate-spin" />
    </div>
  )
  if (!doenca) return <p className="p-8 text-gray-400 text-center">Doença não encontrada.</p>

  const ind = doenca.indicadores
  const imagem = resolveImageUrl(doenca.imagemPrincipalUrl)

  return (
    <div className="pb-8">
      {/* Hero ────────────────────────────────────── */}
      <div className="relative w-full aspect-[4/3] bg-atlas-panel">
        {imagem
          ? <img src={imagem} alt={doenca.nome} className="w-full h-full object-cover" />
          : <div className="w-full h-full flex items-center justify-center text-8xl">🧬</div>
        }
        <div className="absolute inset-0 bg-gradient-to-t from-atlas-bg via-transparent to-black/40" />

        <button
          onClick={() => nav(-1)}
          className="absolute top-4 left-4 w-10 h-10 rounded-full bg-black/60 backdrop-blur
                     flex items-center justify-center text-white text-xl active:scale-90 transition-transform"
        >
          ‹
        </button>

        <div className="absolute bottom-4 left-4 right-14">
          <h1 className="text-2xl font-bold text-white drop-shadow">{doenca.nome}</h1>
          {doenca.nomeCientifico && <p className="text-gray-300 text-sm italic">{doenca.nomeCientifico}</p>}
          {doenca.categorias.length > 0 && (
            <div className="flex flex-wrap gap-1.5 mt-2">
              {doenca.categorias.map(c => (
                <span key={c.id} className="text-[11px] bg-black/50 border border-atlas-teal/50 text-atlas-teal px-2 py-0.5 rounded-full">
                  {c.nome}
                </span>
              ))}
            </div>
          )}
        </div>

        <button
          onClick={toggleFav}
          className="absolute bottom-4 right-4 w-11 h-11 rounded-full bg-black/60 backdrop-blur
                     flex items-center justify-center text-2xl active:scale-90 transition-transform"
        >
          {doenca.isFavorito ? '❤️' : '🤍'}
        </button>
      </div>

      <div className="px-4 pt-5">
        {/* Identificação ─────────────────────────── */}
        <Section titulo="Outros nomes"   valor={doenca.outrosNomes} />
        <Section titulo="Especialidade"  valor={doenca.especialidade} />
        <Section titulo="Descrição"      valor={doenca.descricaoResumida} />

        {/* Indicadores — "ficha de personagem" ───── */}
        <div className="my-5 bg-atlas-card border border-atlas-line rounded-2xl p-4">
          <p className="text-xs text-atlas-amber uppercase tracking-widest mb-3 font-semibold">Indicadores</p>
          <div className="grid grid-cols-2 gap-x-4 gap-y-3">
            {(() => {
              const gravidade = SEVERITY_META[ind.gravidade]
              const transmissibilidade = TRANSMISSIBILITY_META[ind.transmissibilidade]
              const riscoComplicacoes = COMPLICATION_RISK_META[ind.riscoComplicacoes]
              const mortalidade = MORTALITY_META[ind.mortalidade]
              const curabilidade = CURABILITY_META[ind.curabilidade]
              const prevenibilidade = PREVENTABILITY_META[ind.prevenibilidade]
              const disponibilidadeTratamento = TREATMENT_AVAILABILITY_META[ind.disponibilidadeTratamento]
              return (
                <>
                  <IndicatorBar label="Gravidade" valueLabel={gravidade.label} level={gravidade.level} tone={gravidade.tone} />
                  <IndicatorBar label="Transmissibilidade" valueLabel={transmissibilidade.label} level={transmissibilidade.level} tone={transmissibilidade.tone} />
                  <IndicatorBar label="Risco de complicações" valueLabel={riscoComplicacoes.label} level={riscoComplicacoes.level} tone={riscoComplicacoes.tone} />
                  <IndicatorBar label="Mortalidade" valueLabel={mortalidade.label} level={mortalidade.level} tone={mortalidade.tone} />
                  <IndicatorBar label="Curabilidade" valueLabel={curabilidade.label} level={curabilidade.level} tone={curabilidade.tone} />
                  <IndicatorBar label="Prevenção" valueLabel={prevenibilidade.label} level={prevenibilidade.level} tone={prevenibilidade.tone} />
                  <IndicatorBar label="Trat. disponível" valueLabel={disponibilidadeTratamento.label} level={disponibilidadeTratamento.level} tone={disponibilidadeTratamento.tone} />
                </>
              )
            })()}
          </div>
          {ind.nota && (
            <p className="text-[11px] text-gray-500 mt-4 leading-relaxed border-t border-atlas-line pt-3">
              {ind.nota}
            </p>
          )}
        </div>

        {/* Sintomas ──────────────────────────────── */}
        {doenca.sintomas.length > 0 && (
          <div className="mb-5">
            <p className="text-xs text-gray-500 uppercase tracking-widest mb-2">Sintomas</p>
            <div className="flex flex-wrap gap-2">
              {doenca.sintomas.map(s => (
                <span key={s.symptomId}
                      className="bg-atlas-panel border border-atlas-line text-gray-200
                                 text-xs px-2 py-1 rounded-full">
                  {s.nome}{s.frequencia && <span className="text-gray-500"> · {s.frequencia}</span>}
                </span>
              ))}
            </div>
          </div>
        )}

        {/* Painéis de informação ─────────────────── */}
        <Section titulo="Causa"                    valor={doenca.causa} />
        <Section titulo="Agente causador"           valor={doenca.agenteCausador} />
        <Section titulo="Origem"                    valor={doenca.origem} />
        <Section titulo="Forma de transmissão"      valor={doenca.formaTransmissao} />
        <Section titulo="Fatores de risco"          valor={doenca.fatoresDeRisco} />
        <Section titulo="Órgãos/sistemas afetados"  valor={doenca.orgaosSistemasAfetados} />
        <Section titulo="Métodos de diagnóstico"    valor={doenca.metodosDiagnostico} />
        <Section titulo="Tratamento"                valor={doenca.tratamento} />
        <Section titulo="Prevenção"                 valor={doenca.prevencao} />
        <Section titulo="Complicações"               valor={doenca.complicacoes} />
        <Section titulo="Prognóstico"                valor={doenca.prognostico} />

        {/* Coleções ──────────────────────────────── */}
        <div className="mt-6 border-t border-atlas-line pt-5">
          <p className="text-xs text-gray-500 uppercase tracking-widest mb-3">Adicionar a uma coleção</p>
          {!colecoes && (
            <button
              onClick={carregarColecoes}
              className="text-sm text-atlas-teal border border-atlas-line rounded-xl px-4 py-2"
            >
              📚 Ver coleções
            </button>
          )}
          {colecoes && (
            <div className="flex flex-col gap-2">
              {colecoes.map(c => {
                const contem = c.doencas.some(d => d.id === doenca.id)
                return (
                  <button
                    key={c.id}
                    onClick={() => alternarNaColecao(c.id, contem)}
                    className={`flex items-center justify-between rounded-xl px-4 py-2.5 text-sm border transition-colors
                                ${contem ? 'bg-atlas-teal/10 border-atlas-teal text-atlas-teal' : 'border-atlas-line text-gray-300 bg-atlas-panel'}`}
                  >
                    <span>{c.nome}</span>
                    <span>{contem ? '✓ Adicionada' : '+ Adicionar'}</span>
                  </button>
                )
              })}
              {colecoes.length === 0 && (
                <p className="text-xs text-gray-500">Nenhuma coleção criada ainda.</p>
              )}
              <div className="flex gap-2 mt-1">
                <input
                  value={novaColecao}
                  onChange={e => setNovaColecao(e.target.value)}
                  placeholder="Nova coleção..."
                  className="flex-1 bg-atlas-panel border border-atlas-line rounded-xl px-3 py-2 text-sm text-white outline-none focus:border-atlas-teal"
                />
                <button
                  onClick={criarEAdicionar}
                  disabled={!novaColecao.trim()}
                  className="bg-atlas-teal text-black text-sm font-semibold px-4 rounded-xl disabled:opacity-40"
                >
                  Criar
                </button>
              </div>
            </div>
          )}
        </div>

        {/* Fontes e referências ──────────────────── */}
        {doenca.referencias.length > 0 && (
          <div className="mt-6 border-t border-atlas-line pt-5">
            <p className="text-xs text-gray-500 uppercase tracking-widest mb-3">Fontes e referências</p>
            <ul className="flex flex-col gap-2">
              {doenca.referencias.map(r => (
                <li key={r.id} className="text-xs text-gray-400 bg-atlas-panel border border-atlas-line rounded-xl p-3">
                  <p className="text-gray-200 font-medium">{r.titulo}</p>
                  {r.instituicao && <p className="mt-0.5">{r.instituicao}</p>}
                  {r.url && (
                    <a href={r.url} target="_blank" rel="noreferrer" className="text-atlas-teal break-all mt-0.5 block">
                      {r.url}
                    </a>
                  )}
                  {r.dataConsulta && <p className="mt-0.5 text-gray-500">Consultado em {r.dataConsulta}</p>}
                </li>
              ))}
            </ul>
          </div>
        )}

        {/* Ações ─────────────────────────────────── */}
        <div className="flex gap-3 mt-6">
          <button
            onClick={() => nav(`/doenca/${doenca.id}/editar`)}
            className="flex-1 bg-atlas-teal text-black rounded-xl py-3 text-sm font-semibold
                       active:scale-95 transition-transform"
          >
            ✏️ Editar
          </button>
          <button
            onClick={excluir}
            disabled={excluindo}
            className="flex-1 border border-red-800 text-red-400 rounded-xl py-3 text-sm font-semibold
                       active:scale-95 transition-transform disabled:opacity-50"
          >
            🗑️ Excluir
          </button>
        </div>

        <EducationalNotice className="mt-6" />
      </div>
    </div>
  )
}
