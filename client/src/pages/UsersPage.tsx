import { useState, type FormEvent } from 'react';
import { useMutation } from '@tanstack/react-query';
import { UserPlus } from 'lucide-react';
import { usersApi } from '@/api/users';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Dialog, DialogHeader, DialogTitle } from '@/components/ui/dialog';

export default function UsersPage() {
  const [dialogOpen, setDialogOpen] = useState(false);
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [success, setSuccess] = useState('');
  const [error, setError] = useState('');

  const createMutation = useMutation({
    mutationFn: () => usersApi.create(email, password),
    onSuccess: (data) => {
      setSuccess(`User '${data.email}' created successfully.`);
      setDialogOpen(false);
      setEmail('');
      setPassword('');
      setError('');
    },
    onError: (err: any) => {
      setError(err.response?.data?.error || 'Failed to create user');
    },
  });

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-2xl font-bold">Users</h1>
        <Button onClick={() => { setDialogOpen(true); setSuccess(''); setError(''); }}>
          <UserPlus className="h-4 w-4 mr-1" />Create User
        </Button>
      </div>

      {success && (
        <div className="p-4 rounded-lg bg-green-50 text-green-800 border border-green-200 mb-4">{success}</div>
      )}

      <p className="text-muted-foreground">
        As an admin, you can create new user accounts. Users can then log in with their credentials.
      </p>

      <Dialog open={dialogOpen} onOpenChange={setDialogOpen}>
        <DialogHeader><DialogTitle>Create User</DialogTitle></DialogHeader>
        <form onSubmit={(e: FormEvent) => { e.preventDefault(); createMutation.mutate(); }} className="space-y-4">
          {error && <p className="text-sm text-destructive">{error}</p>}
          <Input type="email" placeholder="Email" value={email} onChange={(e) => setEmail(e.target.value)} required />
          <Input type="password" placeholder="Password (min 6 chars)" value={password} onChange={(e) => setPassword(e.target.value)} required minLength={6} />
          <Button type="submit" className="w-full" disabled={createMutation.isPending}>Create</Button>
        </form>
      </Dialog>
    </div>
  );
}
