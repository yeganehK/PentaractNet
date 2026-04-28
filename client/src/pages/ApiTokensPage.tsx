import { useState, type FormEvent } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { Plus, Trash2, Copy, Check } from 'lucide-react';
import { tokensApi, type ApiTokenCreated } from '@/api/tokens';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Badge } from '@/components/ui/badge';
import { Dialog, DialogHeader, DialogTitle } from '@/components/ui/dialog';

export default function ApiTokensPage() {
  const queryClient = useQueryClient();
  const [dialogOpen, setDialogOpen] = useState(false);
  const [name, setName] = useState('');
  const [newToken, setNewToken] = useState<ApiTokenCreated | null>(null);
  const [copied, setCopied] = useState(false);

  const { data: tokens = [], isLoading } = useQuery({
    queryKey: ['api-tokens'],
    queryFn: tokensApi.list,
  });

  const createMutation = useMutation({
    mutationFn: () => tokensApi.create(name, null),
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: ['api-tokens'] });
      setNewToken(data);
      setName('');
    },
  });

  const revokeMutation = useMutation({
    mutationFn: tokensApi.revoke,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['api-tokens'] }),
  });

  const copyToken = () => {
    if (newToken) {
      navigator.clipboard.writeText(newToken.rawToken);
      setCopied(true);
      setTimeout(() => setCopied(false), 2000);
    }
  };

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-2xl font-bold">API Tokens</h1>
        <Button onClick={() => { setDialogOpen(true); setNewToken(null); }}><Plus className="h-4 w-4 mr-1" />New Token</Button>
      </div>

      {isLoading ? <p className="text-muted-foreground">Loading...</p> : tokens.length === 0 ? (
        <p className="text-muted-foreground">No API tokens. Create one for headless API access.</p>
      ) : (
        <div className="border rounded-lg divide-y">
          <div className="grid grid-cols-4 gap-4 px-4 py-2 font-medium text-sm text-muted-foreground">
            <span>Name</span><span>Prefix</span><span>Created</span><span>Status</span>
          </div>
          {tokens.map((t) => (
            <div key={t.id} className="grid grid-cols-4 gap-4 px-4 py-2 text-sm items-center">
              <span>{t.name}</span>
              <span className="font-mono text-xs">{t.tokenPrefix}...</span>
              <span className="text-muted-foreground">{new Date(t.createdAt).toLocaleDateString()}</span>
              <div className="flex items-center gap-2">
                {t.revokedAt ? (
                  <Badge variant="destructive">Revoked</Badge>
                ) : (
                  <>
                    <Badge variant="default">Active</Badge>
                    <Button variant="ghost" size="icon" className="h-7 w-7" onClick={() => revokeMutation.mutate(t.id)}>
                      <Trash2 className="h-3 w-3 text-destructive" />
                    </Button>
                  </>
                )}
              </div>
            </div>
          ))}
        </div>
      )}

      <Dialog open={dialogOpen} onOpenChange={setDialogOpen}>
        <DialogHeader><DialogTitle>{newToken ? 'Token Created' : 'Create API Token'}</DialogTitle></DialogHeader>
        {newToken ? (
          <div className="space-y-4">
            <p className="text-sm text-muted-foreground">Copy this token now. It won't be shown again.</p>
            <div className="flex gap-2">
              <Input readOnly value={newToken.rawToken} className="font-mono text-xs" />
              <Button variant="outline" size="icon" onClick={copyToken}>
                {copied ? <Check className="h-4 w-4" /> : <Copy className="h-4 w-4" />}
              </Button>
            </div>
            <Button className="w-full" onClick={() => setDialogOpen(false)}>Done</Button>
          </div>
        ) : (
          <form onSubmit={(e: FormEvent) => { e.preventDefault(); createMutation.mutate(); }} className="space-y-4">
            <Input placeholder="Token name" value={name} onChange={(e) => setName(e.target.value)} required />
            <Button type="submit" className="w-full" disabled={createMutation.isPending}>Create</Button>
          </form>
        )}
      </Dialog>
    </div>
  );
}
