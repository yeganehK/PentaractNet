import { useEffect } from 'react';
import { Outlet, useNavigate, Link, useLocation } from 'react-router';
import { HardDrive, Bot, Key, Users, LogOut } from 'lucide-react';
import { Button } from '@/components/ui/button';
import { useAuth } from '@/hooks/useAuth';
import { cn } from '@/lib/utils';

const navItems = [
  { to: '/storages', label: 'Storages', icon: HardDrive },
  { to: '/storage-workers', label: 'Workers', icon: Bot },
  { to: '/api-tokens', label: 'API Tokens', icon: Key },
  { to: '/users', label: 'Users', icon: Users },
];

export default function AppLayout() {
  const navigate = useNavigate();
  const location = useLocation();
  const { isAuthenticated, userEmail, logout } = useAuth();

  useEffect(() => {
    if (!isAuthenticated) navigate('/login');
  }, [isAuthenticated, navigate]);

  if (!isAuthenticated) return null;

  return (
    <div className="min-h-screen bg-background">
      <header className="sticky top-0 z-40 border-b bg-background/95 backdrop-blur">
        <div className="flex h-14 items-center px-6 gap-6">
          <Link to="/storages" className="text-lg font-bold">Pentaract</Link>
          <nav className="flex items-center gap-1 flex-1">
            {navItems.map(({ to, label, icon: Icon }) => (
              <Link key={to} to={to}>
                <Button
                  variant={location.pathname.startsWith(to) ? 'secondary' : 'ghost'}
                  size="sm"
                  className={cn("gap-2")}
                >
                  <Icon className="h-4 w-4" />
                  {label}
                </Button>
              </Link>
            ))}
          </nav>
          <div className="flex items-center gap-3">
            <span className="text-sm text-muted-foreground">{userEmail}</span>
            <Button variant="ghost" size="icon" onClick={logout}><LogOut className="h-4 w-4" /></Button>
          </div>
        </div>
      </header>
      <main className="p-6 max-w-7xl mx-auto">
        <Outlet />
      </main>
    </div>
  );
}
