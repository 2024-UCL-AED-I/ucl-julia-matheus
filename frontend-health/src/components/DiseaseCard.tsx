import { useNavigate } from 'react-router-dom'
import type { DiseaseSummary } from '../types/disease'
import { resolveImageUrl } from '../services/api'
import { SEVERITY_META, toneClass } from '../lib/indicators'

type Props = {
  disease: DiseaseSummary
  onToggleFavorito: (id: number) => void
}

export default function DiseaseCard({ disease, onToggleFavorito }: Props) {
  const nav = useNavigate()
  const imagem = resolveImageUrl(disease.imagemPrincipalUrl)
  const gravidade = SEVERITY_META[disease.gravidade]

  return (
    <div
      onClick={() => nav(`/doenca/${disease.id}`)}
      className="bg-atlas-card border border-atlas-line rounded-2xl overflow-hidden
                 cursor-pointer active:scale-95 transition-transform duration-100 select-none"
    >
      {/* Imagem 4:3 */}
      <div className="relative aspect-[4/3] bg-atlas-panel">
        {imagem ? (
          <img src={imagem} alt={disease.nome} className="w-full h-full object-cover" loading="lazy" />
        ) : (
          <div className="w-full h-full flex items-center justify-center text-5xl">🧬</div>
        )}

        <div className="absolute inset-x-0 bottom-0 h-14 bg-gradient-to-t from-black/70 to-transparent" />

        {/* Selo de gravidade */}
        <span className={`absolute top-2 left-2 text-[10px] font-semibold px-2 py-0.5 rounded-full
                          text-black/80 ${toneClass(gravidade.tone)}`}>
          {gravidade.label}
        </span>

        {/* Favorito */}
        <button
          aria-label={disease.isFavorito ? 'Desfavoritar' : 'Favoritar'}
          onClick={e => { e.stopPropagation(); onToggleFavorito(disease.id) }}
          className="absolute top-2 right-2 w-8 h-8 rounded-full
                     bg-black/50 backdrop-blur-sm flex items-center justify-center
                     active:scale-90 transition-transform"
        >
          <span className="text-base">{disease.isFavorito ? '❤️' : '🤍'}</span>
        </button>
      </div>

      {/* Nome + categorias */}
      <div className="px-3 py-2">
        <p className="text-white font-semibold text-sm line-clamp-1">{disease.nome}</p>
        {disease.nomeCientifico && (
          <p className="text-gray-500 text-xs italic mt-0.5 line-clamp-1">{disease.nomeCientifico}</p>
        )}
        {disease.categorias.length > 0 && (
          <div className="flex flex-wrap gap-1 mt-1.5">
            {disease.categorias.slice(0, 2).map(c => (
              <span key={c.id} className="text-[10px] bg-atlas-panel text-atlas-teal px-1.5 py-0.5 rounded-full border border-atlas-line">
                {c.nome}
              </span>
            ))}
          </div>
        )}
      </div>
    </div>
  )
}
