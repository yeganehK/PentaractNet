import api from './client';

export interface FileItem {
  id: string;
  path: string;
  name: string;
  size: number;
  isFolder: boolean;
  isUploaded: boolean;
}

export const filesApi = {
  listDirectory: async (storageId: string, path: string) => {
    const { data } = await api.get<FileItem[]>(`/storages/${storageId}/files/tree/${path}`);
    return data;
  },
  download: (storageId: string, path: string) => {
    return api.get(`/storages/${storageId}/files/download/${path}`, { responseType: 'blob' });
  },
  search: async (storageId: string, path: string, searchPath: string) => {
    const { data } = await api.get<FileItem[]>(`/storages/${storageId}/files/search/${path}`, {
      params: { search_path: searchPath },
    });
    return data;
  },
  upload: async (storageId: string, path: string, file: File) => {
    const formData = new FormData();
    formData.append('file', file);
    formData.append('path', path);
    const { data } = await api.post<FileItem>(`/storages/${storageId}/files/upload`, formData);
    return data;
  },
  uploadTo: async (storageId: string, path: string, file: File) => {
    const formData = new FormData();
    formData.append('file', file);
    formData.append('path', path);
    const { data } = await api.post<FileItem>(`/storages/${storageId}/files/upload_to`, formData);
    return data;
  },
  createFolder: async (storageId: string, path: string, folderName: string) => {
    const { data } = await api.post<FileItem>(`/storages/${storageId}/files/create_folder`, { path, folderName });
    return data;
  },
  delete: async (storageId: string, path: string) => {
    await api.delete(`/storages/${storageId}/files/${path}`);
  },
};
