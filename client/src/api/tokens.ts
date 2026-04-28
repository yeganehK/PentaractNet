import api from './client';

export interface ApiToken {
  id: string;
  name: string;
  tokenPrefix: string;
  createdAt: string;
  expiresAt: string | null;
  revokedAt: string | null;
}

export interface ApiTokenCreated {
  id: string;
  name: string;
  rawToken: string;
  expiresAt: string | null;
}

export const tokensApi = {
  list: async () => {
    const { data } = await api.get<ApiToken[]>('/tokens');
    return data;
  },
  create: async (name: string, expiresAt: string | null) => {
    const { data } = await api.post<ApiTokenCreated>('/tokens', { name, expiresAt });
    return data;
  },
  revoke: async (id: string) => {
    await api.delete(`/tokens/${id}`);
  },
};
