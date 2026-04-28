import { BrowserRouter, Routes, Route, Navigate } from 'react-router';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import AppLayout from '@/layouts/AppLayout';
import LoginPage from '@/pages/LoginPage';
import StoragesPage from '@/pages/StoragesPage';
import FilesPage from '@/pages/FilesPage';
import AccessPage from '@/pages/AccessPage';
import StorageWorkersPage from '@/pages/StorageWorkersPage';
import ApiTokensPage from '@/pages/ApiTokensPage';
import UsersPage from '@/pages/UsersPage';

const queryClient = new QueryClient({
  defaultOptions: {
    queries: { retry: 1, refetchOnWindowFocus: false },
  },
});

export default function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <BrowserRouter>
        <Routes>
          <Route path="/login" element={<LoginPage />} />
          <Route element={<AppLayout />}>
            <Route path="/storages" element={<StoragesPage />} />
            <Route path="/storages/:id/files/*" element={<FilesPage />} />
            <Route path="/storages/:id/access" element={<AccessPage />} />
            <Route path="/storage-workers" element={<StorageWorkersPage />} />
            <Route path="/api-tokens" element={<ApiTokensPage />} />
            <Route path="/users" element={<UsersPage />} />
          </Route>
          <Route path="*" element={<Navigate to="/storages" replace />} />
        </Routes>
      </BrowserRouter>
    </QueryClientProvider>
  );
}
