import api from './client';

export interface User {
  id: string;
  email: string;
  createdAt: string;
}

export const usersApi = {
  create: async (email: string, password: string) => {
    const { data } = await api.post<User>('/users', { email, password });
    return data;
  },
};
