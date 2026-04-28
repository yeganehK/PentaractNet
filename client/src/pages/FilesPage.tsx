import { useState, useRef, type FormEvent } from 'react';
import { useParams, useNavigate } from 'react-router';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { Folder, File, Upload, FolderPlus, Trash2, Download, Search, ArrowLeft } from 'lucide-react';
import { filesApi } from '@/api/files';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Dialog, DialogHeader, DialogTitle } from '@/components/ui/dialog';
import { formatBytes } from '@/lib/utils';

export default function FilesPage() {
  const { id: storageId, '*': pathParam } = useParams();
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const fileInputRef = useRef<HTMLInputElement>(null);
  const currentPath = pathParam || '';

  const [folderDialogOpen, setFolderDialogOpen] = useState(false);
  const [folderName, setFolderName] = useState('');
  const [searchQuery, setSearchQuery] = useState('');
  const [searching, setSearching] = useState(false);
  const [searchResults, setSearchResults] = useState<any[] | null>(null);

  const { data: files = [], isLoading } = useQuery({
    queryKey: ['files', storageId, currentPath],
    queryFn: () => filesApi.listDirectory(storageId!, currentPath),
  });

  const uploadMutation = useMutation({
    mutationFn: (file: File) => filesApi.upload(storageId!, currentPath, file),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['files', storageId, currentPath] }),
  });

  const createFolderMutation = useMutation({
    mutationFn: () => filesApi.createFolder(storageId!, currentPath, folderName),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['files', storageId, currentPath] });
      setFolderDialogOpen(false);
      setFolderName('');
    },
  });

  const deleteMutation = useMutation({
    mutationFn: (path: string) => filesApi.delete(storageId!, path),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['files', storageId, currentPath] }),
  });

  const handleFileUpload = (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (file) uploadMutation.mutate(file);
    e.target.value = '';
  };

  const handleSearch = async (e: FormEvent) => {
    e.preventDefault();
    if (!searchQuery.trim()) { setSearchResults(null); return; }
    setSearching(true);
    try {
      const results = await filesApi.search(storageId!, currentPath, searchQuery);
      setSearchResults(results);
    } finally { setSearching(false); }
  };

  const handleDownload = async (path: string, fileName: string) => {
    const response = await filesApi.download(storageId!, path);
    const url = window.URL.createObjectURL(new Blob([response.data]));
    const a = document.createElement('a');
    a.href = url;
    a.download = fileName;
    a.click();
    window.URL.revokeObjectURL(url);
  };

  const goToParent = () => {
    const trimmed = currentPath.replace(/\/$/, '');
    const lastSlash = trimmed.lastIndexOf('/');
    const parentPath = lastSlash < 0 ? '' : trimmed.substring(0, lastSlash + 1);
    navigate(`/storages/${storageId}/files/${parentPath}`);
  };

  const displayFiles = searchResults ?? files;

  return (
    <div>
      <div className="flex items-center gap-4 mb-4">
        <Button variant="outline" size="sm" onClick={() => navigate('/storages')}>
          <ArrowLeft className="h-4 w-4" />
        </Button>
        <h1 className="text-xl font-bold flex-1">/{currentPath}</h1>
        <form onSubmit={handleSearch} className="flex gap-2">
          <Input placeholder="Search files..." value={searchQuery} onChange={(e) => setSearchQuery(e.target.value)} className="w-48" />
          <Button type="submit" variant="outline" size="icon" disabled={searching}><Search className="h-4 w-4" /></Button>
        </form>
      </div>

      <div className="flex gap-2 mb-4">
        <Button variant="outline" size="sm" onClick={() => setFolderDialogOpen(true)}>
          <FolderPlus className="h-4 w-4 mr-1" />Folder
        </Button>
        <Button variant="outline" size="sm" onClick={() => fileInputRef.current?.click()}>
          <Upload className="h-4 w-4 mr-1" />Upload
        </Button>
        <input ref={fileInputRef} type="file" className="hidden" onChange={handleFileUpload} />
        {searchResults && (
          <Button variant="ghost" size="sm" onClick={() => { setSearchResults(null); setSearchQuery(''); }}>Clear Search</Button>
        )}
      </div>

      {isLoading ? (
        <p className="text-muted-foreground">Loading...</p>
      ) : (
        <div className="border rounded-lg divide-y">
          {currentPath && !searchResults && (
            <div className="flex items-center gap-3 px-4 py-2 hover:bg-accent cursor-pointer" onClick={goToParent}>
              <Folder className="h-4 w-4 text-muted-foreground" />
              <span className="text-sm">..</span>
            </div>
          )}
          {displayFiles.length === 0 && !currentPath && (
            <p className="px-4 py-8 text-center text-muted-foreground">Empty directory</p>
          )}
          {displayFiles.map((f) => (
            <div key={f.id} className="flex items-center gap-3 px-4 py-2 hover:bg-accent group">
              {f.isFolder ? <Folder className="h-4 w-4 text-blue-500" /> : <File className="h-4 w-4 text-muted-foreground" />}
              <span
                className="flex-1 text-sm cursor-pointer"
                onClick={() => f.isFolder ? navigate(`/storages/${storageId}/files/${f.path}`) : undefined}
              >
                {f.name}
              </span>
              {!f.isFolder && <span className="text-xs text-muted-foreground">{formatBytes(f.size)}</span>}
              <div className="flex gap-1 opacity-0 group-hover:opacity-100 transition-opacity">
                {!f.isFolder && (
                  <Button variant="ghost" size="icon" className="h-7 w-7" onClick={() => handleDownload(f.path, f.name)}>
                    <Download className="h-3 w-3" />
                  </Button>
                )}
                <Button variant="ghost" size="icon" className="h-7 w-7" onClick={() => deleteMutation.mutate(f.path)}>
                  <Trash2 className="h-3 w-3 text-destructive" />
                </Button>
              </div>
            </div>
          ))}
        </div>
      )}

      {uploadMutation.isPending && (
        <div className="fixed bottom-4 right-4 bg-primary text-primary-foreground px-4 py-2 rounded-lg shadow-lg">
          Uploading...
        </div>
      )}

      <Dialog open={folderDialogOpen} onOpenChange={setFolderDialogOpen}>
        <DialogHeader><DialogTitle>Create Folder</DialogTitle></DialogHeader>
        <form onSubmit={(e) => { e.preventDefault(); createFolderMutation.mutate(); }} className="space-y-4">
          <Input placeholder="Folder name" value={folderName} onChange={(e) => setFolderName(e.target.value)} required />
          <Button type="submit" className="w-full" disabled={createFolderMutation.isPending}>Create</Button>
        </form>
      </Dialog>
    </div>
  );
}
