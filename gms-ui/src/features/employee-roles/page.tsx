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
import type { EmployeeRole } from '@/types';

export default function EmployeeRolesPage() {
  const { t } = useTranslation();
  const [data, setData] = useState<EmployeeRole[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(false);
  const [search, setSearch] = useState('');
  const [editing, setEditing] = useState<EmployeeRole | null>(null);
  const [showForm, setShowForm] = useState(false);
  const [deleteId, setDeleteId] = useState<string | null>(null);

  function load() { setLoading(true); setError(false); api.employeeRoles.list().then(setData).catch(() => setError(true)).finally(() => setLoading(false)); }
  useEffect(() => { load(); }, []);

  const filtered = useMemo(() => data.filter((r) => r.name.toLowerCase().includes(search.toLowerCase())), [data, search]);

  async function save(f: Partial<EmployeeRole>) {
    if (editing) { await api.employeeRoles.update(editing.id, f); } else { await api.employeeRoles.create({ ...f, id: crypto.randomUUID() } as EmployeeRole); }
    load(); setEditing(null); setShowForm(false);
  }

  const columns: ColumnDef<EmployeeRole>[] = [
    { accessorKey: 'name', header: t('role.name') },
    { accessorKey: 'description', header: t('role.description') },
    { accessorKey: 'permissions', header: t('role.permissions'), cell: ({ getValue }) => <span className="text-sm">{(getValue() as string[]).length} permissions</span> },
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
      <PageHeader title={t('role.list')} description={`${data.length} roles`} onAdd={() => { setEditing(null); setShowForm(true); }} addLabel={t('common.add')} />
      <div className="mb-4"><Input placeholder={t('common.search')} value={search} onChange={(e) => setSearch(e.target.value)} className="max-w-xs" /></div>
      {loading ? <TableSkeleton /> : filtered.length === 0 ? <EmptyState message={t('empty.roles')} action={{ label: t('common.add'), onClick: () => setShowForm(true) }} /> : <DataTable columns={columns} data={filtered} />}
      <RoleForm open={showForm} onClose={() => { setShowForm(false); setEditing(null); }} onSave={save} initial={editing} />
      <ConfirmDialog open={!!deleteId} onClose={() => setDeleteId(null)} onConfirm={() => { if (deleteId) api.employeeRoles.remove(deleteId).then(load); }} title="Delete Role" message="Are you sure?" />
    </div>
  );
}

function RoleForm({ open, onClose, onSave, initial }: { open: boolean; onClose: () => void; onSave: (d: Partial<EmployeeRole>) => void; initial: EmployeeRole | null }) {
  const [form, setForm] = useState<Partial<EmployeeRole>>({ name: '', description: '' });
  useEffect(() => { if (open) setForm(initial || { name: '', description: '' }); }, [open, initial]);
  return (
    <Dialog open={open} onClose={onClose} title={initial ? 'Edit Role' : 'Add Role'}>
      <div className="space-y-4">
        {(['name', 'description'] as const).map((f) => (<div key={f}><label className="text-sm font-medium text-text">{f}</label><Input value={form[f] || ''} onChange={(e) => setForm({ ...form, [f]: e.target.value })} /></div>))}
        <div className="flex justify-end gap-3 pt-2"><Button variant="outline" onClick={onClose}>Cancel</Button><Button onClick={() => onSave(form)}>Save</Button></div>
      </div>
    </Dialog>
  );
}
