import type { DiseaseSummary } from './disease';

export interface Collection {
  id: number;
  nome: string;
  descricao: string | null;
  isFavorita: boolean;
  criadoEm: string;
  atualizadoEm: string;
  doencas: DiseaseSummary[];
}

export interface CollectionForm {
  nome: string;
  descricao: string;
}
