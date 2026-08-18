// ── Indicadores qualitativos ──────────────────────────────────────
//
// Espelham os enums do backend (Models/Enums.cs). São classificações
// textuais/didáticas, não notas numéricas — ver nota em cada ficha
// (DiseaseIndicators.nota).

export type Severity = 'Leve' | 'Moderada' | 'Grave' | 'Variavel';
export type Transmissibility = 'NaoTransmissivel' | 'Baixa' | 'Moderada' | 'Alta';
export type ComplicationRisk = 'Baixo' | 'Moderado' | 'Alto' | 'Variavel';
export type MortalityLevel = 'Baixa' | 'Moderada' | 'Alta' | 'VariavelConformeContexto';
export type Curability = 'Curavel' | 'TratavelSemCuraDefinitiva' | 'ControlavelComTratamento' | 'SemTratamentoEspecifico';
export type Preventability = 'Prevenivel' | 'ParcialmentePrevenivel' | 'NaoPrevenivel';
export type TreatmentAvailability = 'DisponivelEAcessivel' | 'DisponivelComAcessoLimitado' | 'ApenasSuporteSintomatico';
export type DiseaseImageType =
  | 'ManifestacaoClinica' | 'Microscopia' | 'AgenteInfeccioso' | 'OrgaoAfetado'
  | 'Diagrama' | 'Exame' | 'IlustracaoMedica' | 'Outra';

export interface DiseaseCategory {
  id: number;
  nome: string;
  slug: string;
}

export interface DiseaseSymptom {
  symptomId: number;
  nome: string;
  frequencia: string | null;
}

export interface DiseaseImage {
  id: number;
  url: string;
  tipo: DiseaseImageType;
  legenda: string | null;
  fonteNome: string | null;
  fonteUrl: string | null;
}

export interface DiseaseReference {
  id: number;
  titulo: string;
  instituicao: string | null;
  url: string | null;
  dataConsulta: string | null;
  dataRevisaoConteudo: string | null;
}

export interface DiseaseIndicators {
  gravidade: Severity;
  transmissibilidade: Transmissibility;
  riscoComplicacoes: ComplicationRisk;
  mortalidade: MortalityLevel;
  curabilidade: Curability;
  prevenibilidade: Preventability;
  disponibilidadeTratamento: TreatmentAvailability;
  nota: string | null;
}

/** Card resumido — usado na listagem/busca. */
export interface DiseaseSummary {
  id: number;
  nome: string;
  nomeCientifico: string | null;
  descricaoResumida: string;
  imagemPrincipalUrl: string | null;
  isFavorito: boolean;
  categorias: DiseaseCategory[];
  gravidade: Severity;
  transmissibilidade: Transmissibility;
}

/** Ficha completa da doença. */
export interface Disease {
  id: number;
  nome: string;
  nomeCientifico: string | null;
  outrosNomes: string | null;
  especialidade: string | null;
  descricaoResumida: string;
  origem: string | null;
  causa: string | null;
  agenteCausador: string | null;
  fatoresDeRisco: string | null;
  formaTransmissao: string | null;
  orgaosSistemasAfetados: string | null;
  metodosDiagnostico: string | null;
  tratamento: string | null;
  prevencao: string | null;
  complicacoes: string | null;
  prognostico: string | null;
  imagemPrincipalUrl: string | null;
  isFavorito: boolean;
  categorias: DiseaseCategory[];
  sintomas: DiseaseSymptom[];
  imagens: DiseaseImage[];
  referencias: DiseaseReference[];
  indicadores: DiseaseIndicators;
}

/** Entrada de criação/edição de doença. */
export interface DiseaseForm {
  nome: string;
  nomeCientifico: string;
  outrosNomes: string;
  especialidade: string;
  descricaoResumida: string;
  origem: string;
  causa: string;
  agenteCausador: string;
  fatoresDeRisco: string;
  formaTransmissao: string;
  orgaosSistemasAfetados: string;
  metodosDiagnostico: string;
  tratamento: string;
  prevencao: string;
  complicacoes: string;
  prognostico: string;
  imagemPrincipalUrl: string;
  categoriaIds: number[];
  sintomas: { nome: string; frequencia: string }[];
  gravidade: Severity;
  transmissibilidade: Transmissibility;
  riscoComplicacoes: ComplicationRisk;
  mortalidade: MortalityLevel;
  curabilidade: Curability;
  prevenibilidade: Preventability;
  disponibilidadeTratamento: TreatmentAvailability;
  notaIndicadores: string;
}

export const FORM_VAZIO: DiseaseForm = {
  nome: '',
  nomeCientifico: '',
  outrosNomes: '',
  especialidade: '',
  descricaoResumida: '',
  origem: '',
  causa: '',
  agenteCausador: '',
  fatoresDeRisco: '',
  formaTransmissao: '',
  orgaosSistemasAfetados: '',
  metodosDiagnostico: '',
  tratamento: '',
  prevencao: '',
  complicacoes: '',
  prognostico: '',
  imagemPrincipalUrl: '',
  categoriaIds: [],
  sintomas: [],
  gravidade: 'Variavel',
  transmissibilidade: 'NaoTransmissivel',
  riscoComplicacoes: 'Baixo',
  mortalidade: 'Baixa',
  curabilidade: 'ControlavelComTratamento',
  prevenibilidade: 'ParcialmentePrevenivel',
  disponibilidadeTratamento: 'DisponivelEAcessivel',
  notaIndicadores: '',
};

export function paraForm(d: Disease): DiseaseForm {
  return {
    nome: d.nome,
    nomeCientifico: d.nomeCientifico ?? '',
    outrosNomes: d.outrosNomes ?? '',
    especialidade: d.especialidade ?? '',
    descricaoResumida: d.descricaoResumida,
    origem: d.origem ?? '',
    causa: d.causa ?? '',
    agenteCausador: d.agenteCausador ?? '',
    fatoresDeRisco: d.fatoresDeRisco ?? '',
    formaTransmissao: d.formaTransmissao ?? '',
    orgaosSistemasAfetados: d.orgaosSistemasAfetados ?? '',
    metodosDiagnostico: d.metodosDiagnostico ?? '',
    tratamento: d.tratamento ?? '',
    prevencao: d.prevencao ?? '',
    complicacoes: d.complicacoes ?? '',
    prognostico: d.prognostico ?? '',
    imagemPrincipalUrl: d.imagemPrincipalUrl ?? '',
    categoriaIds: d.categorias.map(c => c.id),
    sintomas: d.sintomas.map(s => ({ nome: s.nome, frequencia: s.frequencia ?? '' })),
    gravidade: d.indicadores.gravidade,
    transmissibilidade: d.indicadores.transmissibilidade,
    riscoComplicacoes: d.indicadores.riscoComplicacoes,
    mortalidade: d.indicadores.mortalidade,
    curabilidade: d.indicadores.curabilidade,
    prevenibilidade: d.indicadores.prevenibilidade,
    disponibilidadeTratamento: d.indicadores.disponibilidadeTratamento,
    notaIndicadores: d.indicadores.nota ?? '',
  };
}
