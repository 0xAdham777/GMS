import { useState, useEffect, useMemo } from 'react';
import { useTranslation } from 'react-i18next';
import type { ColumnDef } from '@tanstack/react-table';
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
import type { Member } from '@/types';
import { Eye, Pencil, Trash2 } from 'lucide-react';

export default function MembersPage() {
  const { t } = useTranslation();
  const [data, setData] = useState<Member[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(false);
  const [search, setSearch] = useState('');
  const [editing, setEditing] = useState<Member | null>(null);
  const [showForm, setShowForm] = useState(false);
  const [deleteId, setDeleteId] = useState<string | null>(null);
  const [viewId, setViewId] = useState<string | null>(null);

  function load() { setLoading(true); setError(false); api.members.list().then(setData).catch(() => setError(true)).finally(() => setLoading(false)); }
  useEffect(() => { load(); }, []);

  const filtered = useMemo(() => data.filter((m) => m.fullName.toLowerCase().includes(search.toLowerCase()) || m.code.includes(search)), [data, search]);

  async function save(f: Partial<Member>) {
    if (editing) { await api.members.update(editing.id, f); } else { await api.members.create({ ...f, id: crypto.randomUUID(), code: `M-${String(data.length + 1).padStart(3, '0')}`, registeredAt: new Date().toISOString() } as Member); }
    load(); setEditing(null); setShowForm(false);
  }

  const columns: ColumnDef<Member>[] = [
    { accessorKey: 'code', header: t('member.code') },
    { accessorKey: 'fullName', header: t('member.name') },
    { accessorKey: 'phone', header: t('member.phone') },
    { accessorKey: 'subscriptionStatus', header: t('member.status'), cell: ({ getValue }) => <StatusBadge status={getValue() as string} /> },
    { accessorKey: 'remainingDays', header: t('member.remainingDays'), cell: ({ getValue }) => { const v = getValue() as number; return <span className={v === 0 ? 'text-error font-medium' : v === 1 ? 'text-warning font-medium' : ''}>{v}d</span>; } },
    { accessorKey: 'registeredAt', header: t('member.registeredAt'), cell: ({ getValue }) => formatDate(getValue() as string) },
    { id: 'actions', header: '', cell: ({ row }) => (
      <div className="flex gap-1 justify-end">
        <Button variant="ghost" size="icon" onClick={() => setViewId(row.original.id)}><Eye size={14} /></Button>
        <Button variant="ghost" size="icon" onClick={() => { setEditing(row.original); setShowForm(true); }}><Pencil size={14} /></Button>
        <Button variant="ghost" size="icon" onClick={() => setDeleteId(row.original.id)} className="text-error"><Trash2 size={14} /></Button>
      </div>
    )},
  ];

  if (error) return <ErrorState onRetry={load} />;

  const member = data.find((m) => m.id === viewId);

  return (
    <div>
      <PageHeader title={t('member.list')} description={`${data.length} registered members`} onAdd={() => { setEditing(null); setShowForm(true); }} addLabel={t('common.add')} />
      <div className="mb-4"><Input placeholder={t('common.search')} value={search} onChange={(e) => setSearch(e.target.value)} className="max-w-xs" /></div>
      {loading ? <TableSkeleton /> : filtered.length === 0 ? <EmptyState message={t('empty.members')} action={{ label: t('common.add'), onClick: () => setShowForm(true) }} /> : <DataTable columns={columns} data={filtered} />}
      <MemberForm open={showForm} onClose={() => { setShowForm(false); setEditing(null); }} onSave={save} initial={editing} />
      <ConfirmDialog open={!!deleteId} onClose={() => setDeleteId(null)} onConfirm={() => { if (deleteId) api.members.remove(deleteId).then(load); }} title="Delete Member" message="Are you sure?" />
      <Dialog open={!!viewId} onClose={() => setViewId(null)} title={member?.fullName} className="max-w-xl">
        {member && (
          <div className="space-y-4">
            <div className="grid grid-cols-2 gap-4 text-sm">
              {[['Code', member.code], ['Phone', member.phone], ['Email', member.email], ['Status', member.subscriptionStatus], ['Registered', formatDate(member.registeredAt)], ['Remaining Days', String(member.remainingDays ?? '-')]].map(([l, v]) => (
                <div key={l}><span className="text-text-muted">{l}</span><p className="text-text font-medium">{v}</p></div>
              ))}
            </div>
            <div className="border-t border-border pt-4">
              <h4 className="text-sm font-medium text-text mb-2">Subscription History</h4>
              <p className="text-sm text-text-muted">Basic Monthly - Active (45 days remaining)</p>
              <p className="text-sm text-text-muted">Started: {formatDate(member.registeredAt)}</p>
            </div>
          </div>
        )}
      </Dialog>
    </div>
  );
}

function MemberForm({ open, onClose, onSave, initial }: { open: boolean; onClose: () => void; onSave: (d: Partial<Member>) => void; initial: Member | null }) {
  const [form, setForm] = useState<Partial<Member>>({ fullName: '', phone: '', email: '' });
  useEffect(() => { if (open) setForm(initial || { fullName: '', phone: '', email: '' }); }, [open, initial]);
  return (
    <Dialog open={open} onClose={onClose} title={initial ? 'Edit Member' : 'Add Member'}>
      <div className="space-y-4">
        {(['fullName', 'phone', 'email'] as const).map((f) => (
          <div key={f}><label className="text-sm font-medium text-text">{f}</label>
            <Input value={form[f] || ''} onChange={(e) => setForm({ ...form, [f]: e.target.value })} /></div>
        ))}
        <div className="flex justify-end gap-3 pt-2">
          <Button variant="outline" onClick={onClose}>Cancel</Button>
          <Button onClick={() => onSave(form)}>Save</Button>
        </div>
      </div>
    </Dialog>
  );
}
