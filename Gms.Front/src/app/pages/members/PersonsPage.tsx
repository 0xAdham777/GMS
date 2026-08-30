import { useState } from 'react';
import { useApp } from '../../context/AppContext';
import { DataTable, Column } from '../../components/ui/DataTable';
import { Modal } from '../../components/ui/Modal';
import { Person } from '../../data/mockData';
import { UserPlus, Edit2, Trash2 } from 'lucide-react';
import { toast } from 'sonner';

function usePersonColumns(): Column<Person>[] {
  const { t } = useApp();
  return [
    {
      key: 'photo', label: '', width: 'w-12',
      render: (_, row) => <img src={row.photo ?? `https://i.pravatar.cc/40?u=${row.id}`} alt="" className="w-8 h-8 rounded-full object-cover" />,
    },
    {
      key: 'firstName', label: t('person.colFull'), sortable: true,
      render: (_, row) => <div className="font-semibold">{row.firstName} {row.lastName}</div>,
    },
    { key: 'phone', label: t('common.phone'), render: v => <span className="font-mono text-sm">{String(v)}</span> },
    { key: 'email', label: t('common.email'), sortable: true, render: v => <span className="text-sm">{String(v)}</span> },
    { key: 'gender', label: t('common.gender'), sortable: true },
    { key: 'dateOfBirth', label: t('common.dateOfBirth'), sortable: true, render: v => <span className="font-mono text-sm">{String(v)}</span> },
    { key: 'address', label: t('common.address'), render: v => <span className="text-sm text-muted-foreground truncate max-w-48 block">{String(v)}</span> },
    { key: 'createdAt', label: t('person.colRegistered'), sortable: true, render: v => <span className="font-mono text-sm">{String(v)}</span> },
  ];
}

export function PersonsPage() {
  const { persons, t } = useApp();
  const columns = usePersonColumns();
  const [showModal, setShowModal] = useState(false);
  const [editing, setEditing] = useState<Person | null>(null);

  return (
    <div className="space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h2 style={{ fontFamily: 'Nunito, sans-serif' }}>{t('person.title')}</h2>
          <p className="text-sm text-muted-foreground">{t('person.sub', { count: persons.length })}</p>
        </div>
        <button
          onClick={() => { setEditing(null); setShowModal(true); }}
          className="flex items-center gap-2 px-4 py-2 bg-primary text-primary-foreground rounded-lg hover:bg-primary/90 transition-colors text-sm font-medium"
        >
          <UserPlus className="w-4 h-4" /> {t('person.add')}
        </button>
      </div>

      <DataTable
        data={persons}
        columns={columns}
        searchKeys={['firstName', 'lastName', 'email', 'phone']}
        pageSize={8}
        actions={row => (
          <>
            <button onClick={() => { setEditing(row); setShowModal(true); }} className="p-1.5 hover:bg-muted rounded transition-colors text-muted-foreground hover:text-foreground">
              <Edit2 className="w-4 h-4" />
            </button>
            <button onClick={() => toast.error(t('person.removedToast'), { description: t('person.deletedDesc', { name: `${row.firstName} ${row.lastName}` }) })} className="p-1.5 hover:bg-muted rounded transition-colors text-muted-foreground hover:text-red-500">
              <Trash2 className="w-4 h-4" />
            </button>
          </>
        )}
      />

      <Modal open={showModal} onClose={() => { setShowModal(false); setEditing(null); }} title={editing ? t('person.editTitle') : t('person.addTitle')} size="lg">
        <form className="space-y-4" onSubmit={e => {
          e.preventDefault();
          toast.success(editing ? t('person.updatedToast') : t('person.createdToast'), { description: t('person.recordSaved') });
          setShowModal(false);
        }}>
          <div className="grid grid-cols-2 gap-4">
            {[
              { label: t('common.firstName'), id: 'fn', defaultValue: editing?.firstName, required: true },
              { label: t('common.lastName'), id: 'ln', defaultValue: editing?.lastName, required: true },
              { label: t('common.email'), id: 'email', type: 'email', defaultValue: editing?.email, required: true },
              { label: t('common.phone'), id: 'phone', defaultValue: editing?.phone },
              { label: t('common.dateOfBirth'), id: 'dob', type: 'date', defaultValue: editing?.dateOfBirth },
              { label: t('common.address'), id: 'addr', defaultValue: editing?.address },
            ].map(f => (
              <div key={f.id} className={f.id === 'addr' ? 'col-span-2' : ''}>
                <label className="block text-sm font-medium mb-1">{f.label}</label>
                <input type={f.type ?? 'text'} defaultValue={f.defaultValue} required={f.required}
                  className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30" />
              </div>
            ))}
            <div>
              <label className="block text-sm font-medium mb-1">{t('common.gender')}</label>
              <select className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30" defaultValue={editing?.gender}>
                <option>{t('common.male')}</option><option>{t('common.female')}</option><option>{t('common.other')}</option>
              </select>
            </div>
          </div>
          <div className="flex justify-end gap-3 pt-2">
            <button type="button" onClick={() => setShowModal(false)} className="px-4 py-2 rounded-lg border border-border text-sm font-medium hover:bg-muted">{t('common.cancel')}</button>
            <button type="submit" className="px-4 py-2 bg-primary text-primary-foreground rounded-lg text-sm font-medium hover:bg-primary/90">{editing ? t('common.save') : t('common.create')}</button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
