import { useNavigate } from 'react-router-dom'
import type { Vilao } from '../types/vilao'
import { resolveImageUrl } from '../services/api'

type Props = {
  vilao: Vilao
  onToggleFavorito: (id: number) => void
}

export default function VilaoCard({ vilao, onToggleFavorito }: Props) {
  const nav = useNavigate()
  const imagem = resolveImageUrl(vilao.imageUrl)

  return (
    <div
      onClick={() => nav(`/vilao/${vilao.id}`)}
      className="bg-spider-card rounded-2xl overflow-hidden cursor-pointer
                 active:scale-95 transition-transform duration-100 select-none"
    >
      {/* Imagem 3:4 */}
      <div className="relative aspect-[3/4] bg-spider-gray">
        {imagem ? (
          <img
            src={imagem}
            alt={vilao.nomeVilao}
            className="w-full h-full object-cover"
            loading="lazy"
          />
        ) : (
          <div className="w-full h-full flex items-center justify-center text-6xl">
            🕷️
          </div>
        )}

        {/* Gradiente inferior */}
        <div className="absolute inset-x-0 bottom-0 h-16
                        bg-gradient-to-t from-black/80 to-transparent" />

        {/* Botão de favorito */}
        <button
          aria-label={vilao.isFavorito ? 'Desfavoritar' : 'Favoritar'}
          onClick={e => { e.stopPropagation(); onToggleFavorito(vilao.id) }}
          className="absolute top-2 right-2 w-9 h-9 rounded-full
                     bg-black/50 backdrop-blur-sm flex items-center justify-center
                     active:scale-90 transition-transform"
        >
          <span className="text-lg">{vilao.isFavorito ? '❤️' : '🤍'}</span>
        </button>
      </div>

      {/* Nome */}
      <div className="px-3 py-2">
        <p className="text-white font-semibold text-sm line-clamp-1">
          {vilao.nomeVilao}
        </p>
        {vilao.nome && (
          <p className="text-gray-400 text-xs mt-0.5 line-clamp-1">{vilao.nome}</p>
        )}
      </div>
    </div>
  )
}
