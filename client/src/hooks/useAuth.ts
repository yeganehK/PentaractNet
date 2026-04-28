import { useCallback } from 'react';
import { useNavigate } from 'react-router';

export function useAuth() {
  const navigate = useNavigate();

  const isAuthenticated = !!localStorage.getItem('access_token');
  const userEmail = localStorage.getItem('user') || '';

  const login = useCallback((token: string, email: string) => {
    localStorage.setItem('access_token', token);
    localStorage.setItem('user', email);
    navigate('/storages');
  }, [navigate]);

  const logout = useCallback(() => {
    localStorage.removeItem('access_token');
    localStorage.removeItem('user');
    navigate('/login');
  }, [navigate]);

  return { isAuthenticated, userEmail, login, logout };
}
