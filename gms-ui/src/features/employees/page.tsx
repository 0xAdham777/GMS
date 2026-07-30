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
import type { Employee } from '@/types';

export default function EmployeesPage() {
  const { t } = useTranslation();
  const [data, setData] = useState<Employee[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(false);
  const [search, setSearch] = useState('');
  const [editing, setEditing] = useState<Employee | null>(null);
  const [showForm, setShowForm] = useState(false);
  const [deleteId, setDeleteId] = useState<string | null>(null);

  function load() { setLoading(true); setError(false); api.employees.list().then(setData).catch(() => setError(true)).finally(() => setLoading(false)); }
  useEffect(() => { load(); }, []);

  const filtered = useMemo(() => data.filter((e) => e.fullName.toLowerCase().includes(search.toLowerCase())), [data, search]);

  async function save(f: Partial<Employee>) {
    if (editing) { await api.employees.update(editing.id, f); } else { await api.employees.create({ ...f, id: crypto.randomUUID(), registeredAt: new Date().toISOString() } as Employee); }
    load(); setEditing(null); setShowForm(false);
  }

  const columns: ColumnDef<Employee>[] = [
    { accessorKey: 'fullName', header: t('employee.name') },
    { accessorKey: 'roleName', header: t('employee.role') },
    { accessorKey: 'phone', header: t('employee.phone') },
    { accessorKey: 'email', header: t('employee.email') },
    { accessorKey: 'status', header: t('common.status'), cell: ({ getValue }) => <StatusBadge status={getValue() as string} /> },
    { accessorKey: 'registeredAt', header: t('employee.registeredAt'), cell: ({ getValue }) => formatDate(getValue() as string) },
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
      <PageHeader title={t('employee.list')} description={`${data.length} employees`} onAdd={() => { setEditing(null); setShowForm(true); }} addLabel={t('common.add')} />
      <div className="mb-4"><Input placeholder={t('common.search')} value={search} onChange={(e) => setSearch(e.target.value)} className="max-w-xs" /></div>
      {loading ? <TableSkeleton /> : filtered.length === 0 ? <EmptyState message={t('empty.employees')} action={{ label: t('common.add'), onClick: () => setShowForm(true) }} /> : <DataTable columns={columns} data={filtered} />}
      <EmployeeForm open={showForm} onClose={() => { setShowForm(false); setEditing(null); }} onSave={save} initial={editing} />
      <ConfirmDialog open={!!deleteId} onClose={() => setDeleteId(null)} onConfirm={() => { if (deleteId) api.employees.remove(deleteId).then(load); }} title="Delete Employee" message="Are you sure?" />
    </div>
  );
}

function EmployeeForm({ open, onClose, onSave, initial }: { open: boolean; onClose: () => void; onSave: (d: Partial<Employee>) => void; initial: Employee | null }) {
  const [form, setForm] = useState<Partial<Employee>>({ fullName: '', phone: '', email: '' });
  useEffect(() => { if (open) setForm(initial || { fullName: '', phone: '', email: '' }); }, [open, initial]);
  return (
    <Dialog open={open} onClose={onClose} title={initial ? 'Edit Employee' : 'Add Employee'}>
      <div className="space-y-4">
        {(['fullName', 'phone', 'email'] as const).map((f) => (<div key={f}><label className="text-sm font-medium text-text">{f}</label><Input value={form[f] || ''} onChange={(e) => setForm({ ...form, [f]: e.target.value })} /></div>))}
        <div className="flex justify-end gap-3 pt-2"><Button variant="outline" onClick={onClose}>Cancel</Button><Button onClick={() => onSave(form)}>Save</Button></div>
      </div>
    </Dialog>
  );
}
