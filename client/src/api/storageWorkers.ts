import api from './client';

export interface StorageWorker {
  id: string;
  name: string;
  userId: string;
  token: string;
  storageId: string | null;
}

export const storageWorkersApi = {
  list: async () => {
    const { data } = await api.get<StorageWorker[]>('/storage_workers');
    return data;
  },
  create: async (name: string, token: string, storageId: string | null) => {
    const { data } = await api.post<StorageWorker>('/storage_workers', { name, token, storageId });
    return data;
  },
  hasWorkers: async (storageId: string) => {
    const { data } = await api.get<{ has_workers: boolean }>('/storage_workers/has_workers', {
      params: { storage_id: storageId },
    });
    return data.has_workers;
  },
};
