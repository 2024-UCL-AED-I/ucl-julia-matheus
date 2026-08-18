import type {
  ComplicationRisk, Curability, MortalityLevel, Preventability,
  Severity, Transmissibility, TreatmentAvailability,
} from '../types/disease';

/**
 * Tradução de cada indicador qualitativo para exibição: rótulo em português,
 * nível de preenchimento da barra (1 a 4, só para leitura visual rápida —
 * NÃO é uma métrica numérica real) e tom de cor (verde-azulado = favorável,
 * âmbar = atenção, vermelho = desfavorável).
 *
 * Ver Models/Enums.cs no backend para o porquê de tudo isso ser textual.
 */
export type Tone = 'good' | 'warn' | 'bad' | 'neutral';

interface IndicatorMeta { label: string; level: 1 | 2 | 3 | 4; tone: Tone }

const TONE_CLASSES: Record<Tone, string> = {
  good:    'bg-atlas-teal',
  warn:    'bg-atlas-amber',
  bad:     'bg-atlas-red',
  neutral: 'bg-gray-500',
};

export function toneClass(tone: Tone): string {
  return TONE_CLASSES[tone];
}

export const SEVERITY_META: Record<Severity, IndicatorMeta> = {
  Leve:     { label: 'Leve',     level: 1, tone: 'good' },
  Moderada: { label: 'Moderada', level: 2, tone: 'warn' },
  Grave:    { label: 'Grave',    level: 4, tone: 'bad' },
  Variavel: { label: 'Variável', level: 3, tone: 'neutral' },
};

export const TRANSMISSIBILITY_META: Record<Transmissibility, IndicatorMeta> = {
  NaoTransmissivel: { label: 'Não transmissível', level: 1, tone: 'good' },
  Baixa:            { label: 'Baixa',             level: 2, tone: 'good' },
  Moderada:         { label: 'Moderada',           level: 3, tone: 'warn' },
  Alta:             { label: 'Alta',               level: 4, tone: 'bad' },
};

export const COMPLICATION_RISK_META: Record<ComplicationRisk, IndicatorMeta> = {
  Baixo:    { label: 'Baixo',    level: 1, tone: 'good' },
  Moderado: { label: 'Moderado', level: 2, tone: 'warn' },
  Alto:     { label: 'Alto',     level: 4, tone: 'bad' },
  Variavel: { label: 'Variável', level: 3, tone: 'neutral' },
};

export const MORTALITY_META: Record<MortalityLevel, IndicatorMeta> = {
  Baixa:                    { label: 'Baixa',                       level: 1, tone: 'good' },
  Moderada:                 { label: 'Moderada',                    level: 2, tone: 'warn' },
  Alta:                     { label: 'Alta',                        level: 4, tone: 'bad' },
  VariavelConformeContexto: { label: 'Variável conforme contexto',  level: 3, tone: 'neutral' },
};

export const CURABILITY_META: Record<Curability, IndicatorMeta> = {
  Curavel:                    { label: 'Curável',                        level: 4, tone: 'good' },
  ControlavelComTratamento:   { label: 'Controlável com tratamento',     level: 3, tone: 'warn' },
  TratavelSemCuraDefinitiva:  { label: 'Tratável, sem cura definitiva',  level: 2, tone: 'warn' },
  SemTratamentoEspecifico:    { label: 'Sem tratamento específico',      level: 1, tone: 'bad' },
};

export const PREVENTABILITY_META: Record<Preventability, IndicatorMeta> = {
  Prevenivel:             { label: 'Prevenível',              level: 4, tone: 'good' },
  ParcialmentePrevenivel: { label: 'Parcialmente prevenível',  level: 2, tone: 'warn' },
  NaoPrevenivel:          { label: 'Não prevenível',           level: 1, tone: 'bad' },
};

export const TREATMENT_AVAILABILITY_META: Record<TreatmentAvailability, IndicatorMeta> = {
  DisponivelEAcessivel:        { label: 'Disponível e acessível',       level: 4, tone: 'good' },
  DisponivelComAcessoLimitado: { label: 'Disponível, acesso limitado',  level: 2, tone: 'warn' },
  ApenasSuporteSintomatico:    { label: 'Apenas suporte sintomático',   level: 1, tone: 'bad' },
};
