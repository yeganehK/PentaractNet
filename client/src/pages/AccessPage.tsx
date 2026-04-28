import { useState, type FormEvent } from 'react';
import { useParams, useNavigate } from 'react-router';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { ArrowLeft, UserPlus, Trash2 } from 'lucide-react';
import { storagesApi } from '@/api/storages';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Badge } from '@/components/ui/badge';
import { Dialog, DialogHeader, DialogTitle } from '@/components/ui/dialog';

const accessLabels: Record<number, string> = { 0: 'Read', 1: 'Write', 2: 'Admin' };
const accessVariants: Record<number, 'default' | 'secondary' | 'destructive'> = { 0: 'secondary', 1: 'default', 2: 'destructive' };

export default function AccessPage() {
  const { id: storageId } = useParams();
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const [dialogOpen, setDialogOpen] = useState(false);
  const [email, setEmail] = useState('');
  const [accessType, setAccessType] = useState('r');

  const { data: accessList = [], isLoading } = useQuery({
    queryKey: ['access', storageId],
    queryFn: () => storagesApi.listAccess(storageId!),
  });

  const grantMutation = useMutation({
    mutationFn: () => storagesApi.grantAccess(storageId!, email, accessType),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['access', storageId] });
      setDialogOpen(false);
      setEmail('');
    },
  });

  const revokeMutation = useMutation({
    mutationFn: (userId: string) => storagesApi.revokeAccess(storageId!, userId),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['access', storageId] }),
  });

  return (
    <div>
      <div className="flex items-center gap-4 mb-6">
        <Button variant="outline" size="sm" onClick={() => navigate(`/storages/${storageId}/files/`)}>
          <ArrowLeft className="h-4 w-4" />
        </Button>
        <h1 className="text-2xl font-bold flex-1">Access Management</h1>
        <Button onClick={() => setDialogOpen(true)}><UserPlus className="h-4 w-4 mr-1" />Grant Access</Button>
      </div>

      {isLoading ? <p className="text-muted-foreground">Loading...</p> : (
        <div className="border rounded-lg divide-y">
          {accessList.map((a) => (
            <div key={a.id} className="flex items-center gap-3 px-4 py-3">
              <span className="flex-1 text-sm">{a.userEmail}</span>
              <Badge variant={accessVariants[a.accessType]}>{accessLabels[a.accessType]}</Badge>
              <Button variant="ghost" size="icon" className="h-7 w-7" onClick={() => revokeMutation.mutate(a.userId)}>
                <Trash2 className="h-3 w-3 text-destructive" />
              </Button>
            </div>
          ))}
        </div>
      )}

      <Dialog open={dialogOpen} onOpenChange={setDialogOpen}>
        <DialogHeader><DialogTitle>Grant Access</DialogTitle></DialogHeader>
        <form onSubmit={(e: FormEvent) => { e.preventDefault(); grantMutation.mutate(); }} className="space-y-4">
          <Input type="email" placeholder="User email" value={email} onChange={(e) => setEmail(e.target.value)} required />
          <select
            value={accessType} onChange={(e) => setAccessType(e.target.value)}
            className="flex h-9 w-full rounded-md border border-input bg-transparent px-3 py-1 text-sm"
          >
            <option value="r">Read</option>
            <option value="w">Write</option>
            <option value="a">Admin</option>
          </select>
          <Button type="submit" className="w-full" disabled={grantMutation.isPending}>Grant</Button>
        </form>
      </Dialog>
    </div>
  );
}
