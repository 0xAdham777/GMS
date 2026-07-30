import { useState, useEffect, useMemo } from 'react';
import { useTranslation } from 'react-i18next';
import type { ColumnDef } from '@tanstack/react-table';
import { DataTable } from '@/components/common/data-table';
import { PageHeader } from '@/components/common/page-header';
import { EmptyState } from '@/components/common/empty-state';
import { ErrorState } from '@/components/common/error-state';
import { TableSkeleton } from '@/components/common/skeleton';
import { useNavigate } from 'react-router-dom';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Dialog } from '@/components/ui/dialog';
import { ConfirmDialog } from '@/components/common/confirm-dialog';
import { api } from '@/mock-data/services';
import type { Person } from '@/types';
import { Pencil, Trash2, Plus } from 'lucide-react';

export default function PersonsPage() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const [data, setData] = useState<Person[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(false);
  const [search, setSearch] = useState('');
  const [editing, setEditing] = useState<Person | null>(null);
  const [showForm, setShowForm] = useState(false);
  const [deleteId, setDeleteId] = useState<string | null>(null);

  function load() { setLoading(true); setError(false); api.persons.list().then(setData).catch(() => setError(true)).finally(() => setLoading(false)); }
  useEffect(() => { load(); }, []);
  useEffect(() => { setShowForm(editing !== null); }, [editing]);

  const filtered = useMemo(() => data.filter((p) => p.fullName.toLowerCase().includes(search.toLowerCase()) || p.phone.includes(search)), [data, search]);

  async function save(form: Partial<Person>) {
    if (editing) { await api.persons.update(editing.id, form); } else { await api.persons.create({ ...form, id: crypto.randomUUID() } as Person); }
    load(); setEditing(null); setShowForm(false);
  }

  const columns: ColumnDef<Person>[] = [
    { accessorKey: 'fullName', header: t('member.name') },
    { accessorKey: 'phone', header: t('member.phone') },
    { accessorKey: 'email', header: t('member.email') },
    { accessorKey: 'gender', header: 'Gender', cell: ({ getValue }) => (getValue() as number) === 0 ? 'Male' : 'Female' },
    { id: 'actions', header: '', cell: ({ row }) => (
      <div className="flex gap-1 justify-end">
        <Button variant="ghost" size="icon" onClick={() => setEditing(row.original)}><Pencil size={14} /></Button>
        <Button variant="ghost" size="icon" onClick={() => setDeleteId(row.original.id)} className="text-error"><Trash2 size={14} /></Button>
      </div>
    )},
  ];

  if (error) return <ErrorState onRetry={load} />;

  return (
    <div>
      <PageHeader title="Persons" description="Manage all persons in the system">
        <Button onClick={() => navigate('/persons/add')}><Plus size={16} /> Add Person</Button>
      </PageHeader>
      <div className="mb-4"><Input placeholder={t('common.search')} value={search} onChange={(e) => setSearch(e.target.value)} className="max-w-xs" /></div>
      {loading ? <TableSkeleton /> : filtered.length === 0 ? <EmptyState message={t('empty.persons')} /> : <DataTable columns={columns} data={filtered} />}
      <PersonForm open={showForm} onClose={() => { setShowForm(false); setEditing(null); }} onSave={save} initial={editing} />
      <ConfirmDialog open={!!deleteId} onClose={() => setDeleteId(null)} onConfirm={() => { if (deleteId) api.persons.remove(deleteId).then(load); }} title="Delete Person" message="Are you sure?" />
    </div>
  );
}

function PersonForm({ open, onClose, onSave, initial }: { open: boolean; onClose: () => void; onSave: (d: Partial<Person>) => void; initial: Person | null }) {
  const [form, setForm] = useState<Partial<Person>>({ firstName: '', lastName: '', phone: '', email: '', gender: 0 });
  useEffect(() => { if (open) setForm(initial ? { firstName: initial.firstName, lastName: initial.lastName, phone: initial.phone, email: initial.email, gender: initial.gender } : { firstName: '', lastName: '', phone: '', email: '', gender: 0 }); }, [open, initial]);
  return (
    <Dialog open={open} onClose={onClose} title={initial ? 'Edit Person' : 'Add Person'}>
      <div className="space-y-4">
        {(['firstName', 'lastName', 'phone', 'email'] as const).map((f) => (<div key={f}><label className="text-sm font-medium text-text">{f}</label><Input value={form[f] || ''} onChange={(e) => setForm({ ...form, [f]: e.target.value })} /></div>))}
        <div className="flex justify-end gap-3 pt-2">
          <Button variant="outline" onClick={onClose}>Cancel</Button>
          <Button onClick={() => onSave(form)}>Save</Button>
        </div>
      </div>
    </Dialog>
  );
}
