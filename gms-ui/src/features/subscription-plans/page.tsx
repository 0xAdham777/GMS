import { useState, useEffect, useMemo } from 'react';
import { useTranslation } from 'react-i18next';
import type { ColumnDef } from '@tanstack/react-table';
import { motion } from 'framer-motion';
import { Pencil, Trash2 } from 'lucide-react';
import { DataTable } from '@/components/common/data-table';
import { PageHeader } from '@/components/common/page-header';
import { EmptyState } from '@/components/common/empty-state';
import { ErrorState } from '@/components/common/error-state';
import { TableSkeleton } from '@/components/common/skeleton';
import { StatusBadge } from '@/components/common/status-badge';
import { Card, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Dialog } from '@/components/ui/dialog';
import { ConfirmDialog } from '@/components/common/confirm-dialog';
import { api } from '@/mock-data/services';
import { formatCurrency } from '@/utils/format';
import type { SubscriptionPlan } from '@/types';

export default function PlansPage() {
  const { t } = useTranslation();
  const [data, setData] = useState<SubscriptionPlan[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(false);
  const [search, setSearch] = useState('');
  const [editing, setEditing] = useState<SubscriptionPlan | null>(null);
  const [showForm, setShowForm] = useState(false);
  const [deleteId, setDeleteId] = useState<string | null>(null);
  const [view, setView] = useState<'table' | 'cards'>('cards');

  function load() { setLoading(true); setError(false); api.plans.list().then(setData).catch(() => setError(true)).finally(() => setLoading(false)); }
  useEffect(() => { load(); }, []);

  const filtered = useMemo(() => data.filter((p) => p.name.toLowerCase().includes(search.toLowerCase())), [data, search]);

  async function save(f: Partial<SubscriptionPlan>) {
    const price = f.price ?? 0; const discount = f.discount ?? 0;
    const plan = { ...f, finalPrice: price - discount } as SubscriptionPlan;
    if (editing) { await api.plans.update(editing.id, plan); } else { await api.plans.create({ ...plan, id: crypto.randomUUID(), status: 'Active' }); }
    load(); setEditing(null); setShowForm(false);
  }

  const columns: ColumnDef<SubscriptionPlan>[] = [
    { accessorKey: 'name', header: t('plan.name') },
    { accessorKey: 'durationDays', header: t('plan.duration') },
    { accessorKey: 'sessions', header: t('plan.sessions') },
    { accessorKey: 'price', header: t('plan.price'), cell: ({ getValue }) => formatCurrency(getValue() as number) },
    { accessorKey: 'finalPrice', header: t('plan.finalPrice'), cell: ({ getValue }) => <span className="font-semibold text-accent">{formatCurrency(getValue() as number)}</span> },
    { accessorKey: 'status', header: t('common.status'), cell: ({ getValue }) => <StatusBadge status={getValue() as string} /> },
    { id: 'actions', header: '', cell: ({ row }) => (
      <div className="flex gap-1 justify-end">
        <Button variant="ghost" size="icon" onClick={() => { setEditing(row.original); setShowForm(true); }}><Pencil size={14} /></Button>
        <Button variant="ghost" size="icon" onClick={() => setDeleteId(row.original.id)} className="text-error"><Trash2 size={14} /></Button>
      </div>
    )},
  ];

  if (error) return <ErrorState onRetry={load} />;

  return (
    <div>
      <PageHeader title={t('plan.list')} onAdd={() => { setEditing(null); setShowForm(true); }} addLabel={t('common.add')}>
        <Button variant={view === 'cards' ? 'default' : 'outline'} size="sm" onClick={() => setView('cards')}>Cards</Button>
        <Button variant={view === 'table' ? 'default' : 'outline'} size="sm" onClick={() => setView('table')}>Table</Button>
      </PageHeader>
      <div className="mb-4"><Input placeholder={t('common.search')} value={search} onChange={(e) => setSearch(e.target.value)} className="max-w-xs" /></div>
      {loading ? <TableSkeleton /> : filtered.length === 0 ? <EmptyState message={t('empty.plans')} action={{ label: t('common.add'), onClick: () => setShowForm(true) }} /> :
        view === 'cards' ? (
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-4">
            {filtered.map((plan) => (
              <motion.div key={plan.id} whileHover={{ y: -2 }}>
                <Card className="overflow-hidden">
                  <div className="h-2 bg-accent" />
                  <CardContent className="p-6">
                    <h3 className="text-lg font-semibold text-text mb-1">{plan.name}</h3>
                    <p className="text-sm text-text-muted mb-4">{plan.description}</p>
                    <div className="text-3xl font-bold text-accent mb-4">{formatCurrency(plan.finalPrice)}</div>
                    <div className="space-y-2 text-sm text-text-muted">
                      <div className="flex justify-between"><span>Duration</span><span className="text-text font-medium">{plan.durationDays} days</span></div>
                      <div className="flex justify-between"><span>Sessions</span><span className="text-text font-medium">{plan.sessions}</span></div>
                      {plan.discount > 0 && <div className="flex justify-between"><span>Discount</span><span className="text-success font-medium">-{formatCurrency(plan.discount)}</span></div>}
                    </div>
                    <StatusBadge status={plan.status} />
                  </CardContent>
                </Card>
              </motion.div>
            ))}
          </div>
        ) : <DataTable columns={columns} data={filtered} />
      }
      <PlanForm open={showForm} onClose={() => { setShowForm(false); setEditing(null); }} onSave={save} initial={editing} />
      <ConfirmDialog open={!!deleteId} onClose={() => setDeleteId(null)} onConfirm={() => { if (deleteId) api.plans.remove(deleteId).then(load); }} title="Delete Plan" message="Are you sure?" />
    </div>
  );
}

function PlanForm({ open, onClose, onSave, initial }: { open: boolean; onClose: () => void; onSave: (d: Partial<SubscriptionPlan>) => void; initial: SubscriptionPlan | null }) {
  const [form, setForm] = useState<Partial<SubscriptionPlan>>({ name: '', description: '', durationDays: 30, sessions: 30, price: 0, discount: 0 });
  useEffect(() => { if (open) setForm(initial || { name: '', description: '', durationDays: 30, sessions: 30, price: 0, discount: 0 }); }, [open, initial]);
  return (
    <Dialog open={open} onClose={onClose} title={initial ? 'Edit Plan' : 'Add Plan'}>
      <div className="space-y-4">
        {(['name', 'description'] as const).map((f) => (<div key={f}><label className="text-sm font-medium text-text">{f}</label><Input value={form[f] || ''} onChange={(e) => setForm({ ...form, [f]: e.target.value })} /></div>))}
        {(['durationDays', 'sessions', 'price', 'discount'] as const).map((f) => (<div key={f}><label className="text-sm font-medium text-text">{f}</label><Input type="number" value={form[f] || 0} onChange={(e) => setForm({ ...form, [f]: Number(e.target.value) })} /></div>))}
        {form.price !== undefined && <p className="text-sm text-accent font-semibold">Final: {formatCurrency((form.price ?? 0) - (form.discount ?? 0))}</p>}
        <div className="flex justify-end gap-3 pt-2"><Button variant="outline" onClick={onClose}>Cancel</Button><Button onClick={() => onSave(form)}>Save</Button></div>
      </div>
    </Dialog>
  );
}
