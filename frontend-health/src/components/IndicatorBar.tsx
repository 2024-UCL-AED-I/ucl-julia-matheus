import { toneClass, type Tone } from '../lib/indicators'

type Props = {
  label: string
  valueLabel: string
  level: 1 | 2 | 3 | 4
  tone: Tone
}

/**
 * Barra de indicador "de ficha de personagem" — preenchimento de 1 a 4 níveis,
 * sempre acompanhada do rótulo textual. O nível é só um recurso visual de
 * leitura rápida, não uma métrica clínica (ver src/lib/indicators.ts).
 */
export default function IndicatorBar({ label, valueLabel, level, tone }: Props) {
  return (
    <div>
      <div className="flex items-baseline justify-between mb-1">
        <span className="text-[11px] text-gray-500 uppercase tracking-wider">{label}</span>
        <span className="text-xs text-gray-300 font-medium">{valueLabel}</span>
      </div>
      <div className="flex gap-1">
        {[1, 2, 3, 4].map(i => (
          <div
            key={i}
            className={`h-1.5 flex-1 rounded-full ${i <= level ? toneClass(tone) : 'bg-atlas-line'}`}
          />
        ))}
      </div>
    </div>
  )
}
