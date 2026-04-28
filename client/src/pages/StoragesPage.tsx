import { useState, type FormEvent } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { useNavigate } from 'react-router';
import { Plus, Trash2 } from 'lucide-react';
import { storagesApi } from '@/api/storages';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Card, CardHeader, CardTitle, CardContent } from '@/components/ui/card';
import { Dialog, DialogHeader, DialogTitle } from '@/components/ui/dialog';
import { formatBytes } from '@/lib/utils';

export default function StoragesPage() {
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const [dialogOpen, setDialogOpen] = useState(false);
  const [name, setName] = useState('');
  const [chatId, setChatId] = useState('');

  const { data: storages = [], isLoading } = useQuery({
    queryKey: ['storages'],
    queryFn: storagesApi.list,
  });

  const createMutation = useMutation({
    mutationFn: () => storagesApi.create(name, Number(chatId)),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['storages'] });
      setDialogOpen(false);
      setName('');
      setChatId('');
    },
  });

  const deleteMutation = useMutation({
    mutationFn: storagesApi.delete,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['storages'] }),
  });

  const handleCreate = (e: FormEvent) => {
    e.preventDefault();
    createMutation.mutate();
  };

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-2xl font-bold">Storages</h1>
        <Button onClick={() => setDialogOpen(true)}><Plus className="h-4 w-4 mr-1" />New Storage</Button>
      </div>

      {isLoading ? (
        <p className="text-muted-foreground">Loading...</p>
      ) : storages.length === 0 ? (
        <p className="text-muted-foreground">No storages yet. Create one to get started.</p>
      ) : (
        <div className="grid gap-4 md:grid-cols-2 lg:grid-cols-3">
          {storages.map((s) => (
            <Card key={s.id} className="cursor-pointer hover:shadow-md transition-shadow" onClick={() => navigate(`/storages/${s.id}/files/`)}>
              <CardHeader className="flex flex-row items-center justify-between pb-2">
                <CardTitle className="text-lg">{s.name}</CardTitle>
                <Button variant="ghost" size="icon" onClick={(e) => { e.stopPropagation(); deleteMutation.mutate(s.id); }}>
                  <Trash2 className="h-4 w-4 text-destructive" />
                </Button>
              </CardHeader>
              <CardContent>
                <p className="text-sm text-muted-foreground">Chat ID: {s.chatId}</p>
                <p className="text-sm text-muted-foreground">{s.filesCount} files &middot; {formatBytes(s.totalSize)}</p>
              </CardContent>
            </Card>
          ))}
        </div>
      )}

      <Dialog open={dialogOpen} onOpenChange={setDialogOpen}>
        <DialogHeader><DialogTitle>Create Storage</DialogTitle></DialogHeader>
        <form onSubmit={handleCreate} className="space-y-4">
          <Input placeholder="Storage name" value={name} onChange={(e) => setName(e.target.value)} required />
          <Input type="number" placeholder="Telegram Chat ID" value={chatId} onChange={(e) => setChatId(e.target.value)} required />
          <Button type="submit" className="w-full" disabled={createMutation.isPending}>Create</Button>
        </form>
      </Dialog>
    </div>
  );
}
