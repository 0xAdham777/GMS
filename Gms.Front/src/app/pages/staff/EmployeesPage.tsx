import { useState } from 'react';
import { useApp } from '../../context/AppContext';
import { DataTable, Column } from '../../components/ui/DataTable';
import { StatusBadge } from '../../components/ui/StatusBadge';
import { Modal } from '../../components/ui/Modal';
import { Employee } from '../../data/mockData';
import { UserPlus, Edit2, Trash2 } from 'lucide-react';
import { toast } from 'sonner';

function useEmployeeColumns(): Column<Employee>[] {
  const { t } = useApp();
  return [
    { key: 'person.photo', label: '', width: 'w-12', render: (_, row) => <img src={row.person.photo ?? `https://i.pravatar.cc/40?u=${row.id}`} alt="" className="w-8 h-8 rounded-full object-cover" /> },
    { key: 'person.firstName', label: t('common.name'), sortable: true, render: (_, row) => <div><div className="font-semibold">{row.person.firstName} {row.person.lastName}</div><div className="text-xs text-muted-foreground">{row.person.email}</div></div> },
    { key: 'role', label: t('common.role'), sortable: true, render: v => <StatusBadge status={String(v)} /> },
    { key: 'salary', label: t('common.salary'), sortable: true, render: v => <span className="font-mono font-bold">{t('emp.colSalary', { salary: `$${Number(v).toLocaleString()}` })}</span> },
    { key: 'hireDate', label: t('emp.colHired'), sortable: true, render: v => <span className="font-mono text-sm">{String(v)}</span> },
    { key: 'schedule', label: t('emp.colSchedule'), render: v => <span className="text-sm text-muted-foreground">{String(v)}</span> },
    { key: 'isActive', label: t('common.status'), render: v => <StatusBadge status={v ? 'Active' : 'Inactive'} /> },
  ];
}

export function EmployeesPage() {
  const { employees, t } = useApp();
  const columns = useEmployeeColumns();
  const [showModal, setShowModal] = useState(false);
  const [editing, setEditing] = useState<Employee | null>(null);

  return (
    <div className="space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h2 style={{ fontFamily: 'Nunito, sans-serif' }}>{t('emp.title')}</h2>
          <p className="text-sm text-muted-foreground">{t('emp.sub', { count: employees.length, active: employees.filter(e => e.isActive).length })}</p>
        </div>
        <button onClick={() => { setEditing(null); setShowModal(true); }} className="flex items-center gap-2 px-4 py-2 bg-primary text-primary-foreground rounded-lg hover:bg-primary/90 text-sm font-medium">
          <UserPlus className="w-4 h-4" /> {t('emp.add')}
        </button>
      </div>

      {/* Role breakdown */}
      <div className="grid grid-cols-4 gap-4">
        {(['Manager', 'Receptionist', 'Trainer', 'Coach'] as const).map(role => (
          <div key={role} className="bg-card border border-border rounded-xl p-4 text-center">
            <div className="text-2xl font-extrabold mb-1" style={{ fontFamily: 'Nunito, sans-serif' }}>{employees.filter(e => e.role === role).length}</div>
            <StatusBadge status={role} />
          </div>
        ))}
      </div>

      <DataTable
        data={employees}
        columns={columns}
        searchKeys={['person.firstName', 'person.lastName', 'role'] as any}
        pageSize={8}
        actions={row => (
          <>
            <button onClick={() => { setEditing(row); setShowModal(true); }} className="p-1.5 hover:bg-muted rounded transition-colors text-muted-foreground hover:text-foreground"><Edit2 className="w-4 h-4" /></button>
            <button onClick={() => toast.error(t('emp.removedToast'))} className="p-1.5 hover:bg-muted rounded transition-colors text-muted-foreground hover:text-red-500"><Trash2 className="w-4 h-4" /></button>
          </>
        )}
      />

      <Modal open={showModal} onClose={() => { setShowModal(false); setEditing(null); }} title={editing ? t('emp.editTitle') : t('emp.addTitle')} size="lg">
        <form className="space-y-4" onSubmit={e => { e.preventDefault(); toast.success(t('emp.savedToast')); setShowModal(false); }}>
          <div className="grid grid-cols-2 gap-4">
            {[
              { label: t('common.firstName'), id: 'fn', defaultValue: editing?.person.firstName, required: true },
              { label: t('common.lastName'), id: 'ln', defaultValue: editing?.person.lastName, required: true },
              { label: t('common.email'), id: 'email', type: 'email', defaultValue: editing?.person.email },
              { label: t('common.phone'), id: 'phone', defaultValue: editing?.person.phone },
              { label: t('emp.salaryPerMonth'), id: 'salary', type: 'number', defaultValue: String(editing?.salary ?? '') },
              { label: t('emp.hireDate'), id: 'hireDate', type: 'date', defaultValue: editing?.hireDate },
              { label: t('emp.schedule'), id: 'schedule', defaultValue: editing?.schedule },
            ].map(f => (
              <div key={f.id} className={f.id === 'schedule' ? 'col-span-2' : ''}>
                <label className="block text-sm font-medium mb-1">{f.label}</label>
                <input type={f.type ?? 'text'} defaultValue={f.defaultValue} required={f.required}
                  className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30" />
              </div>
            ))}
            <div>
              <label className="block text-sm font-medium mb-1">{t('common.role')}</label>
              <select className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30" defaultValue={editing?.role}>
                <option>{t('status.Manager')}</option><option>{t('status.Receptionist')}</option><option>{t('status.Trainer')}</option><option>{t('status.Coach')}</option>
              </select>
            </div>
          </div>
          <div className="flex justify-end gap-3 pt-2">
            <button type="button" onClick={() => setShowModal(false)} className="px-4 py-2 rounded-lg border border-border text-sm font-medium hover:bg-muted">{t('common.cancel')}</button>
            <button type="submit" className="px-4 py-2 bg-primary text-primary-foreground rounded-lg text-sm font-medium hover:bg-primary/90">{editing ? t('common.save') : t('common.add')}</button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
