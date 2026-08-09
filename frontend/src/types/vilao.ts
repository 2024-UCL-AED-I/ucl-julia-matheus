export interface Vilao {
  id: number;
  nomeVilao: string;
  nome: string | null;
  idade: string | null;
  ocupacao: string | null;
  formacao: string | null;
  relacoes: string | null;
  curiosidades: string | null;
  equipamentos: string | null;
  fraquezas: string | null;
  imageUrl: string | null;
  nomeEmIngles: string | null;
  isFavorito: boolean;
  poderes: string[];
}

/** Enviado ao criar ou editar um vilão. */
export interface VilaoForm {
  nomeVilao: string;
  nome: string;
  idade: string;
  ocupacao: string;
  formacao: string;
  relacoes: string;
  curiosidades: string;
  equipamentos: string;
  fraquezas: string;
  imageUrl: string;
  nomeEmIngles: string;
  poderes: string[];
}

export const FORM_VAZIO: VilaoForm = {
  nomeVilao: '',
  nome: '',
  idade: '',
  ocupacao: '',
  formacao: '',
  relacoes: '',
  curiosidades: '',
  equipamentos: '',
  fraquezas: '',
  imageUrl: '',
  nomeEmIngles: '',
  poderes: [],
};
