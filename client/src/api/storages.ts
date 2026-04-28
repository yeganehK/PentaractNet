import api from './client';

export interface Storage {
  id: string;
  name: string;
  chatId: number;
  filesCount: number;
  totalSize: number;
}

export interface Access {
  id: string;
  userId: string;
  userEmail: string;
  storageId: string;
  accessType: number;
}

export const storagesApi = {
  list: async () => {
    const { data } = await api.get<Storage[]>('/storages');
    return data;
  },
  get: async (id: string) => {
    const { data } = await api.get<Storage>(`/storages/${id}`);
    return data;
  },
  create: async (name: string, chatId: number) => {
    const { data } = await api.post<Storage>('/storages', { name, chatId });
    return data;
  },
  delete: async (id: string) => {
    await api.delete(`/storages/${id}`);
  },
  listAccess: async (storageId: string) => {
    const { data } = await api.get<Access[]>(`/storages/${storageId}/access`);
    return data;
  },
  grantAccess: async (storageId: string, userEmail: string, accessType: string) => {
    const { data } = await api.post<Access>(`/storages/${storageId}/access`, { userEmail, accessType });
    return data;
  },
  revokeAccess: async (storageId: string, userId: string) => {
    await api.delete(`/storages/${storageId}/access`, { data: { userId } });
  },
};
