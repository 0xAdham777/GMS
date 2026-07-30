import { useState, useEffect, useMemo } from 'react';
import { useTranslation } from 'react-i18next';
import type { ColumnDef } from '@tanstack/react-table';
import { Pencil, Trash2 } from 'lucide-react';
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
import { formatDate } from '@/utils/format';
import type { RfidCard } from '@/types';

export default function RfidPage() {
  const { t } = useTranslation();
  const [data, setData] = useState<RfidCard[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(false);
  const [search, setSearch] = useState('');
  const [editing, setEditing] = useState<RfidCard | null>(null);
  const [showForm, setShowForm] = useState(false);
  const [deleteId, setDeleteId] = useState<string | null>(null);

  function load() { setLoading(true); setError(false); api.rfid.list().then(setData).catch(() => setError(true)).finally(() => setLoading(false)); }
  useEffect(() => { load(); }, []);

  const filtered = useMemo(() => data.filter((c) => c.code.toLowerCase().includes(search.toLowerCase()) || c.memberName?.toLowerCase().includes(search.toLowerCase())), [data, search]);

  async function save(f: Partial<RfidCard>) {
    if (editing) { await api.rfid.update(editing.id, f); } else { await api.rfid.create({ ...f, id: crypto.randomUUID() } as RfidCard); }
    load(); setEditing(null); setShowForm(false);
  }

  const columns: ColumnDef<RfidCard>[] = [
    { accessorKey: 'code', header: 'RFID Code' },
    { accessorKey: 'memberName', header: t('member.name') },
    { accessorKey: 'status', header: t('common.status'), cell: ({ getValue }) => <StatusBadge status={getValue() as string} /> },
    { accessorKey: 'assignedAt', header: 'Assigned', cell: ({ getValue }) => getValue() ? formatDate(getValue() as string) : '-' },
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
      <PageHeader title={t('rfid.list')} description={`${data.length} cards`} onAdd={() => { setEditing(null); setShowForm(true); }} addLabel={t('common.add')} />
      <div className="mb-4"><Input placeholder={t('common.search')} value={search} onChange={(e) => setSearch(e.target.value)} className="max-w-xs" /></div>
      {loading ? <TableSkeleton /> : filtered.length === 0 ? <EmptyState message={t('empty.rfid')} action={{ label: t('common.add'), onClick: () => setShowForm(true) }} /> : <DataTable columns={columns} data={filtered} />}
      <RfidForm open={showForm} onClose={() => { setShowForm(false); setEditing(null); }} onSave={save} initial={editing} />
      <ConfirmDialog open={!!deleteId} onClose={() => setDeleteId(null)} onConfirm={() => { if (deleteId) api.rfid.remove(deleteId).then(load); }} title="Delete RFID Card" message="Are you sure?" />
    </div>
  );
}

function RfidForm({ open, onClose, onSave, initial }: { open: boolean; onClose: () => void; onSave: (d: Partial<RfidCard>) => void; initial: RfidCard | null }) {
  const [form, setForm] = useState<Partial<RfidCard>>({ code: '', memberName: '' });
  useEffect(() => { if (open) setForm(initial || { code: '', memberName: '' }); }, [open, initial]);
  return (
    <Dialog open={open} onClose={onClose} title={initial ? 'Edit Card' : 'Add Card'}>
      <div className="space-y-4">
        <div><label className="text-sm font-medium text-text">Code</label><Input value={form.code || ''} onChange={(e) => setForm({ ...form, code: e.target.value })} /></div>
        <div><label className="text-sm font-medium text-text">Member Name</label><Input value={form.memberName || ''} onChange={(e) => setForm({ ...form, memberName: e.target.value })} /></div>
        <div className="flex justify-end gap-3 pt-2"><Button variant="outline" onClick={onClose}>Cancel</Button><Button onClick={() => onSave(form)}>Save</Button></div>
      </div>
    </Dialog>
  );
}
