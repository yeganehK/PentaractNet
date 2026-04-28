import { useState, type FormEvent } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { Plus } from 'lucide-react';
import { storageWorkersApi } from '@/api/storageWorkers';
import { storagesApi } from '@/api/storages';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Dialog, DialogHeader, DialogTitle } from '@/components/ui/dialog';

export default function StorageWorkersPage() {
  const queryClient = useQueryClient();
  const [dialogOpen, setDialogOpen] = useState(false);
  const [name, setName] = useState('');
  const [token, setToken] = useState('');
  const [storageId, setStorageId] = useState('');

  const { data: workers = [], isLoading } = useQuery({
    queryKey: ['storage-workers'],
    queryFn: storageWorkersApi.list,
  });

  const { data: storages = [] } = useQuery({
    queryKey: ['storages'],
    queryFn: storagesApi.list,
  });

  const createMutation = useMutation({
    mutationFn: () => storageWorkersApi.create(name, token, storageId || null),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['storage-workers'] });
      setDialogOpen(false);
      setName('');
      setToken('');
      setStorageId('');
    },
  });

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-2xl font-bold">Storage Workers</h1>
        <Button onClick={() => setDialogOpen(true)}><Plus className="h-4 w-4 mr-1" />New Worker</Button>
      </div>

      {isLoading ? <p className="text-muted-foreground">Loading...</p> : workers.length === 0 ? (
        <p className="text-muted-foreground">No workers. Create one to enable file uploads.</p>
      ) : (
        <div className="border rounded-lg divide-y">
          <div className="grid grid-cols-3 gap-4 px-4 py-2 font-medium text-sm text-muted-foreground">
            <span>Name</span><span>Storage</span><span>Token</span>
          </div>
          {workers.map((w) => (
            <div key={w.id} className="grid grid-cols-3 gap-4 px-4 py-2 text-sm">
              <span>{w.name}</span>
              <span>{storages.find(s => s.id === w.storageId)?.name || w.storageId || '—'}</span>
              <span className="font-mono text-xs truncate">{w.token}</span>
            </div>
          ))}
        </div>
      )}

      <Dialog open={dialogOpen} onOpenChange={setDialogOpen}>
        <DialogHeader><DialogTitle>Create Worker</DialogTitle></DialogHeader>
        <form onSubmit={(e: FormEvent) => { e.preventDefault(); createMutation.mutate(); }} className="space-y-4">
          <Input placeholder="Worker name" value={name} onChange={(e) => setName(e.target.value)} required />
          <Input placeholder="Telegram bot token" value={token} onChange={(e) => setToken(e.target.value)} required />
          <select
            value={storageId} onChange={(e) => setStorageId(e.target.value)}
            className="flex h-9 w-full rounded-md border border-input bg-transparent px-3 py-1 text-sm"
          >
            <option value="">No storage (assign later)</option>
            {storages.map((s) => <option key={s.id} value={s.id}>{s.name}</option>)}
          </select>
          <Button type="submit" className="w-full" disabled={createMutation.isPending}>Create</Button>
        </form>
      </Dialog>
    </div>
  );
}
