import type { Disease, DiseaseForm, DiseaseSummary, DiseaseCategory, DiseaseImageType } from '../types/disease';
import type { Collection, CollectionForm } from '../types/collection';

// Em dev, o proxy do Vite redireciona /api → backend.
// Em produção, use a variável de ambiente VITE_API_URL.
const BASE = import.meta.env.VITE_API_URL ?? '';

class ApiError extends Error {
  constructor(public status: number, message: string) {
    super(message);
  }
}

/**
 * Resolve a URL de exibição de uma imagem.
 * Uploads locais vêm relativos (/images/diseases/...) e precisam do host da
 * API quando frontend e API estão em domínios diferentes em produção.
 */
export function resolveImageUrl(url: string | null): string | null {
  if (!url) return null;
  if (/^https?:\/\//i.test(url)) return url;
  return `${BASE}${url}`;
}

async function req<T>(path: string, init?: RequestInit): Promise<T> {
  const res = await fetch(`${BASE}${path}`, {
    headers: { 'Content-Type': 'application/json', ...(init?.headers ?? {}) },
    ...init,
  });
  if (!res.ok) {
    const texto = await res.text().catch(() => String(res.status));
    throw new ApiError(res.status, texto);
  }
  if (res.status === 204) return undefined as T;
  return res.json() as Promise<T>;
}

export const api = {
  diseases: {
    /** Lista doenças com filtros opcionais. */
    listar(params?: { busca?: string; categoria?: string; sintoma?: string; transmissao?: string; favoritos?: boolean }) {
      const q = new URLSearchParams();
      if (params?.busca)       q.set('busca', params.busca);
      if (params?.categoria)   q.set('categoria', params.categoria);
      if (params?.sintoma)     q.set('sintoma', params.sintoma);
      if (params?.transmissao) q.set('transmissao', params.transmissao);
      if (params?.favoritos)   q.set('favoritos', 'true');
      const qs = q.toString();
      return req<DiseaseSummary[]>(`/api/disease${qs ? '?' + qs : ''}`);
    },

    obter: (id: number) => req<Disease>(`/api/disease/${id}`),

    criar: (form: DiseaseForm) =>
      req<Disease>('/api/disease', { method: 'POST', body: JSON.stringify(form) }),

    atualizar: (id: number, form: DiseaseForm) =>
      req<Disease>(`/api/disease/${id}`, { method: 'PUT', body: JSON.stringify(form) }),

    excluir: (id: number) =>
      req<void>(`/api/disease/${id}`, { method: 'DELETE' }),

    toggleFavorito: (id: number) =>
      req<Disease>(`/api/disease/${id}/favorite`, { method: 'PATCH' }),

    categorias: () => req<DiseaseCategory[]>('/api/disease/categories'),

    sintomasConhecidos: () => req<string[]>('/api/disease/symptoms'),

    uploadImagem: async (id: number, file: File, tipo: DiseaseImageType, legenda?: string) => {
      const form = new FormData();
      form.append('file', file);
      form.append('tipo', tipo);
      if (legenda) form.append('legenda', legenda);
      const res = await fetch(`${BASE}/api/disease/${id}/images`, { method: 'POST', body: form });
      if (!res.ok) throw new ApiError(res.status, await res.text());
      return res.json();
    },

    excluirImagem: (id: number, imageId: number) =>
      req<void>(`/api/disease/${id}/images/${imageId}`, { method: 'DELETE' }),

    adicionarReferencia: (id: number, ref: { titulo: string; instituicao?: string; url?: string; dataConsulta?: string; dataRevisaoConteudo?: string }) =>
      req(`/api/disease/${id}/references`, { method: 'POST', body: JSON.stringify(ref) }),

    excluirReferencia: (id: number, refId: number) =>
      req<void>(`/api/disease/${id}/references/${refId}`, { method: 'DELETE' }),
  },

  collections: {
    listar: () => req<Collection[]>('/api/collection'),

    obter: (id: number) => req<Collection>(`/api/collection/${id}`),

    criar: (form: CollectionForm) =>
      req<Collection>('/api/collection', { method: 'POST', body: JSON.stringify(form) }),

    atualizar: (id: number, form: CollectionForm) =>
      req<Collection>(`/api/collection/${id}`, { method: 'PUT', body: JSON.stringify(form) }),

    excluir: (id: number) =>
      req<void>(`/api/collection/${id}`, { method: 'DELETE' }),

    toggleFavorita: (id: number) =>
      req<Collection>(`/api/collection/${id}/favorite`, { method: 'PATCH' }),

    adicionarDoenca: (id: number, diseaseId: number) =>
      req<Collection>(`/api/collection/${id}/diseases/${diseaseId}`, { method: 'POST' }),

    removerDoenca: (id: number, diseaseId: number) =>
      req<Collection>(`/api/collection/${id}/diseases/${diseaseId}`, { method: 'DELETE' }),
  },
};
