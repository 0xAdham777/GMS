import { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import { motion } from 'framer-motion';
import { Tags, Pencil, Trash2 } from 'lucide-react';
import { PageHeader } from '@/components/common/page-header';
import { EmptyState } from '@/components/common/empty-state';
import { ErrorState } from '@/components/common/error-state';
import { TableSkeleton } from '@/components/common/skeleton';
import { Card, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Dialog } from '@/components/ui/dialog';
import { Input } from '@/components/ui/input';
import { ConfirmDialog } from '@/components/common/confirm-dialog';
import { api } from '@/mock-data/services';
import type { ProductCategory } from '@/types';

export default function CategoriesPage() {
  const { t } = useTranslation();
  const [data, setData] = useState<ProductCategory[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(false);
  const [editing, setEditing] = useState<ProductCategory | null>(null);
  const [showForm, setShowForm] = useState(false);
  const [deleteId, setDeleteId] = useState<string | null>(null);

  function load() { setLoading(true); setError(false); api.categories.list().then(setData).catch(() => setError(true)).finally(() => setLoading(false)); }
  useEffect(() => { load(); }, []);

  async function save(f: Partial<ProductCategory>) {
    if (editing) { await api.categories.update(editing.id, f); } else { await api.categories.create({ ...f, id: crypto.randomUUID() } as ProductCategory); }
    load(); setEditing(null); setShowForm(false);
  }

  if (error) return <ErrorState onRetry={load} />;

  return (
    <div>
      <PageHeader title={t('productCategory.list')} onAdd={() => { setEditing(null); setShowForm(true); }} addLabel={t('common.add')} />
      {loading ? <TableSkeleton /> : data.length === 0 ? <EmptyState message={t('empty.categories')} /> : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
          {data.map((c) => (
            <motion.div key={c.id} whileHover={{ y: -2 }}>
              <Card><CardContent className="p-5 flex items-start gap-4">
                <div className="rounded-lg bg-accent/10 p-3"><Tags size={20} className="text-accent" /></div>
                <div className="flex-1"><h3 className="font-semibold text-text">{c.name}</h3><p className="text-sm text-text-muted">{c.description}</p></div>
                <div className="flex gap-1">
                  <Button variant="ghost" size="icon" onClick={() => { setEditing(c); setShowForm(true); }}><Pencil size={14} /></Button>
                  <Button variant="ghost" size="icon" onClick={() => setDeleteId(c.id)} className="text-error"><Trash2 size={14} /></Button>
                </div>
              </CardContent></Card>
            </motion.div>
          ))}
        </div>
      )}
      <Dialog open={showForm} onClose={() => { setShowForm(false); setEditing(null); }} title={editing ? 'Edit Category' : 'Add Category'}>
        <div className="space-y-4">
          <div><label className="text-sm font-medium text-text">Name</label><Input defaultValue={editing?.name || ''} onChange={(e) => setEditing((prev) => prev ? { ...prev, name: e.target.value } : { id: '', name: e.target.value, description: '' })} /></div>
          <div><label className="text-sm font-medium text-text">Description</label><Input defaultValue={editing?.description || ''} onChange={(e) => setEditing((prev) => prev ? { ...prev, description: e.target.value } : { id: '', name: '', description: e.target.value })} /></div>
          <div className="flex justify-end gap-3 pt-2"><Button variant="outline" onClick={() => setShowForm(false)}>Cancel</Button><Button onClick={() => save(editing || { name: '', description: '' })}>Save</Button></div>
        </div>
      </Dialog>
      <ConfirmDialog open={!!deleteId} onClose={() => setDeleteId(null)} onConfirm={() => { if (deleteId) api.categories.remove(deleteId).then(load); }} title="Delete Category" message="Are you sure?" />
    </div>
  );
}
