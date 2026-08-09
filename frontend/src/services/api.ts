import type { Vilao, VilaoForm } from '../types/vilao';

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
 *
 * - Imagens da Marvel vêm absolutas (https://i.annihil.us/...) → usadas como estão.
 * - Uploads locais vêm relativos (/images/viloes/...) → precisam do host da API,
 *   já que em produção o frontend (Vercel) e a API (Render) estão em domínios diferentes.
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
  viloes: {
    /** Lista vilões com filtros opcionais. */
    listar(params?: { busca?: string; poder?: string; favoritos?: boolean }) {
      const q = new URLSearchParams();
      if (params?.busca)     q.set('busca', params.busca);
      if (params?.poder)     q.set('poder', params.poder);
      if (params?.favoritos) q.set('favoritos', 'true');
      const qs = q.toString();
      return req<Vilao[]>(`/api/vilao${qs ? '?' + qs : ''}`);
    },

    obter: (id: number) => req<Vilao>(`/api/vilao/${id}`),

    criar: (form: VilaoForm) =>
      req<Vilao>('/api/vilao', { method: 'POST', body: JSON.stringify(form) }),

    atualizar: (id: number, form: VilaoForm) =>
      req<Vilao>(`/api/vilao/${id}`, { method: 'PUT', body: JSON.stringify(form) }),

    excluir: (id: number) =>
      req<void>(`/api/vilao/${id}`, { method: 'DELETE' }),

    toggleFavorito: (id: number) =>
      req<Vilao>(`/api/vilao/${id}/favoritar`, { method: 'PATCH' }),

    uploadImagem: async (id: number, file: File): Promise<Vilao> => {
      const form = new FormData();
      form.append('file', file);
      const res = await fetch(`${BASE}/api/vilao/${id}/imagem`, {
        method: 'POST',
        body: form,
      });
      if (!res.ok) throw new ApiError(res.status, await res.text());
      return res.json();
    },

    buscarImagemMarvel: (id: number) =>
      req<Vilao>(`/api/vilao/${id}/imagem/marvel`, { method: 'POST' }),

    poderes: () => req<string[]>('/api/vilao/poderes'),
  },
};
