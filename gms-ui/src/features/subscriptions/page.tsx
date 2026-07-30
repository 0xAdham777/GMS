import { useState, useEffect, useMemo } from 'react';
import { useTranslation } from 'react-i18next';
import type { ColumnDef } from '@tanstack/react-table';
import { Eye, Pencil, Trash2 } from 'lucide-react';
import { DataTable } from '@/components/common/data-table';
import { PageHeader } from '@/components/common/page-header';
import { EmptyState } from '@/components/common/empty-state';
import { ErrorState } from '@/components/common/error-state';
import { TableSkeleton } from '@/components/common/skeleton';
import { StatusBadge } from '@/components/common/status-badge';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Dialog } from '@/components/ui/dialog';
import { ConfirmDialog } from '@/components/common/confirm-dialog';
import { api } from '@/mock-data/services';
import { formatDate, formatCurrency } from '@/utils/format';
import type { Subscription } from '@/types';

export default function SubscriptionsPage() {
  const { t } = useTranslation();
  const [data, setData] = useState<Subscription[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(false);
  const [search, setSearch] = useState('');
  const [editing, setEditing] = useState<Subscription | null>(null);
  const [showForm, setShowForm] = useState(false);
  const [deleteId, setDeleteId] = useState<string | null>(null);
  const [viewId, setViewId] = useState<string | null>(null);

  function load() { setLoading(true); setError(false); api.subscriptions.list().then(setData).catch(() => setError(true)).finally(() => setLoading(false)); }
  useEffect(() => { load(); }, []);

  const filtered = useMemo(() => data.filter((s) => s.planName?.toLowerCase().includes(search.toLowerCase())), [data, search]);

  async function save(f: Partial<Subscription>) {
    if (editing) { await api.subscriptions.update(editing.id, f); } else { await api.subscriptions.create({ ...f, id: crypto.randomUUID() } as Subscription); }
    load(); setEditing(null); setShowForm(false);
  }

  const columns: ColumnDef<Subscription>[] = [
    { accessorKey: 'id', header: t('member.code'), cell: ({ getValue }) => `SUB-${(getValue() as string).slice(0, 8)}` },
    { accessorKey: 'planName', header: t('plan.name') },
    { accessorKey: 'startDate', header: t('subscription.start'), cell: ({ getValue }) => formatDate(getValue() as string) },
    { accessorKey: 'endDate', header: t('subscription.end'), cell: ({ getValue }) => formatDate(getValue() as string) },
    { accessorKey: 'price', header: t('plan.price'), cell: ({ getValue }) => formatCurrency(getValue() as number) },
    { accessorKey: 'status', header: t('common.status'), cell: ({ getValue }) => <StatusBadge status={getValue() as string} /> },
    { id: 'actions', header: '', cell: ({ row }) => (
      <div className="flex gap-1 justify-end">
        <Button variant="ghost" size="icon" onClick={() => setViewId(row.original.id)}><Eye size={14} /></Button>
        <Button variant="ghost" size="icon" onClick={() => { setEditing(row.original); setShowForm(true); }}><Pencil size={14} /></Button>
        <Button variant="ghost" size="icon" onClick={() => setDeleteId(row.original.id)} className="text-error"><Trash2 size={14} /></Button>
      </div>
    )},
  ];

  if (error) return <ErrorState onRetry={load} />;

  const sub = data.find((s) => s.id === viewId);

  return (
    <div>
      <PageHeader title={t('subscription.list')} description={`${data.length} subscriptions`} onAdd={() => { setEditing(null); setShowForm(true); }} addLabel={t('common.add')} />
      <div className="mb-4"><Input placeholder={t('common.search')} value={search} onChange={(e) => setSearch(e.target.value)} className="max-w-xs" /></div>
      {loading ? <TableSkeleton /> : filtered.length === 0 ? <EmptyState message={t('empty.subscriptions')} action={{ label: t('common.add'), onClick: () => setShowForm(true) }} /> : <DataTable columns={columns} data={filtered} />}
      <SubForm open={showForm} onClose={() => { setShowForm(false); setEditing(null); }} onSave={save} initial={editing} />
      <ConfirmDialog open={!!deleteId} onClose={() => setDeleteId(null)} onConfirm={() => { if (deleteId) api.subscriptions.remove(deleteId).then(load); }} title="Delete Subscription" message="Are you sure?" />
      <Dialog open={!!viewId} onClose={() => setViewId(null)} title={sub?.planName} className="max-w-xl">
        {sub && <div className="space-y-4 text-sm"><div className="grid grid-cols-2 gap-4">{[['Price', formatCurrency(sub.price)], ['Start', formatDate(sub.startDate)], ['End', formatDate(sub.endDate)], ['Remaining', `${sub.remainingDays}d`]].map(([l, v]) => (<div key={l}><span className="text-text-muted">{l}</span><p className="text-text font-medium">{v}</p></div>))}</div></div>}
      </Dialog>
    </div>
  );
}

function SubForm({ open, onClose, onSave, initial }: { open: boolean; onClose: () => void; onSave: (d: Partial<Subscription>) => void; initial: Subscription | null }) {
  const [form, setForm] = useState<Partial<Subscription>>({ planName: '', price: 0 });
  useEffect(() => { if (open) setForm(initial || { planName: '', price: 0 }); }, [open, initial]);
  return (
    <Dialog open={open} onClose={onClose} title={initial ? 'Edit Subscription' : 'Add Subscription'}>
      <div className="space-y-4">
        <div><label className="text-sm font-medium text-text">Plan Name</label><Input value={form.planName || ''} onChange={(e) => setForm({ ...form, planName: e.target.value })} /></div>
        <div><label className="text-sm font-medium text-text">Price</label><Input type="number" value={form.price || 0} onChange={(e) => setForm({ ...form, price: Number(e.target.value) })} /></div>
        <div className="flex justify-end gap-3 pt-2"><Button variant="outline" onClick={onClose}>Cancel</Button><Button onClick={() => onSave(form)}>Save</Button></div>
      </div>
    </Dialog>
  );
}
