import type { DiseaseCategory } from '../types/disease'

type Props = {
  categorias: DiseaseCategory[]
  selecionada: string | null
  onChange: (slug: string | null) => void
}

export default function CategoryFilter({ categorias, selecionada, onChange }: Props) {
  if (categorias.length === 0) return null

  return (
    <div className="flex gap-2 overflow-x-auto pb-2 px-4 scrollbar-none"
         style={{ WebkitOverflowScrolling: 'touch' }}>
      <button
        onClick={() => onChange(null)}
        className={`shrink-0 px-3 py-1 rounded-full text-xs font-medium border transition-colors
                    ${selecionada === null
                      ? 'bg-atlas-teal border-atlas-teal text-black'
                      : 'border-atlas-line text-gray-400 bg-atlas-card'}`}
      >
        Todas
      </button>

      {categorias.map(cat => (
        <button
          key={cat.id}
          onClick={() => onChange(cat.slug === selecionada ? null : cat.slug)}
          className={`shrink-0 px-3 py-1 rounded-full text-xs font-medium border transition-colors whitespace-nowrap
                      ${selecionada === cat.slug
                        ? 'bg-atlas-teal border-atlas-teal text-black'
                        : 'border-atlas-line text-gray-400 bg-atlas-card'}`}
        >
          {cat.nome}
        </button>
      ))}
    </div>
  )
}
