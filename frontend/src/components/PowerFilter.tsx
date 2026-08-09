type Props = {
  poderes: string[]
  selecionado: string | null
  onChange: (poder: string | null) => void
}

export default function PowerFilter({ poderes, selecionado, onChange }: Props) {
  if (poderes.length === 0) return null

  return (
    <div className="flex gap-2 overflow-x-auto pb-2 px-4
                    scrollbar-none [-ms-overflow-style:none] [scrollbar-width:none]"
         style={{ WebkitOverflowScrolling: 'touch' }}>
      {/* Chip "Todos" */}
      <button
        onClick={() => onChange(null)}
        className={`shrink-0 px-3 py-1 rounded-full text-xs font-medium
                    border transition-colors
                    ${selecionado === null
                      ? 'bg-spider-red border-spider-red text-white'
                      : 'border-spider-line text-gray-400 bg-spider-gray'}`}
      >
        Todos
      </button>

      {poderes.map(poder => (
        <button
          key={poder}
          onClick={() => onChange(poder === selecionado ? null : poder)}
          className={`shrink-0 px-3 py-1 rounded-full text-xs font-medium
                      border transition-colors whitespace-nowrap
                      ${selecionado === poder
                        ? 'bg-spider-red border-spider-red text-white'
                        : 'border-spider-line text-gray-400 bg-spider-gray'}`}
        >
          {poder}
        </button>
      ))}
    </div>
  )
}
