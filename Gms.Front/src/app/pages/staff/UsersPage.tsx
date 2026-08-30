import { useState } from 'react';
import { useApp } from '../../context/AppContext';
import { DataTable, Column } from '../../components/ui/DataTable';
import { StatusBadge } from '../../components/ui/StatusBadge';
import { Modal } from '../../components/ui/Modal';
import { User } from '../../data/mockData';
import { Plus, Edit2, Trash2, Check, X } from 'lucide-react';
import { toast } from 'sonner';

const modules = ['members', 'persons', 'employees', 'coaches', 'attendance', 'products', 'purchases', 'invoices', 'reports'];
const perms = ['view', 'create', 'edit', 'delete'] as const;

function useUserColumns(): Column<User>[] {
  const { t } = useApp();
  return [
    { key: 'username', label: t('user.colUsername'), sortable: true, render: v => <span className="font-mono font-semibold">{String(v)}</span> },
    { key: 'email', label: t('common.email'), sortable: true },
    { key: 'role', label: t('common.role'), sortable: true, render: v => <StatusBadge status={String(v)} /> },
    {
      key: 'isActive', label: t('common.status'),
      render: v => v ? <span className="text-xs bg-emerald-100 text-emerald-700 dark:bg-emerald-900/40 dark:text-emerald-400 px-2.5 py-0.5 rounded-full font-semibold font-mono">{t('common.active')}</span> : <span className="text-xs bg-muted text-muted-foreground px-2.5 py-0.5 rounded-full font-semibold font-mono">{t('common.inactive')}</span>,
    },
    { key: 'lastLogin', label: t('user.colLastLogin'), sortable: true, render: v => <span className="font-mono text-sm">{new Date(String(v)).toLocaleString()}</span> },
    { key: 'createdAt', label: t('user.colCreated'), sortable: true, render: v => <span className="font-mono text-sm">{String(v)}</span> },
  ];
}

export function UsersPage() {
  const { users, t } = useApp();
  const columns = useUserColumns();
  const [tab, setTab] = useState<'users' | 'permissions'>('users');
  const [showModal, setShowModal] = useState(false);
  const [editing, setEditing] = useState<User | null>(null);
  const [selectedUser, setSelectedUser] = useState<User | null>(users[0]);

  return (
    <div className="space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h2 style={{ fontFamily: 'Nunito, sans-serif' }}>{t('user.title')}</h2>
          <p className="text-sm text-muted-foreground">{t('user.sub', { count: users.length })}</p>
        </div>
        <button onClick={() => { setEditing(null); setShowModal(true); }} className="flex items-center gap-2 px-4 py-2 bg-primary text-primary-foreground rounded-lg hover:bg-primary/90 text-sm font-medium">
          <Plus className="w-4 h-4" /> {t('user.add')}
        </button>
      </div>

      <div className="flex gap-1 bg-muted p-1 rounded-xl w-fit">
        {(['users', 'permissions'] as const).map(tabKey => (
          <button key={tabKey} onClick={() => setTab(tabKey)} className={`px-4 py-1.5 rounded-lg text-sm font-medium transition-colors ${tab === tabKey ? 'bg-card shadow text-foreground' : 'text-muted-foreground hover:text-foreground'}`}>
            {tabKey === 'users' ? t('user.usersTab') : t('user.permsTab')}
          </button>
        ))}
      </div>

      {tab === 'users' ? (
        <DataTable data={users} columns={columns} searchKeys={['username', 'email', 'role']} pageSize={8} actions={row => (
          <>
            <button onClick={() => { setEditing(row); setShowModal(true); }} className="p-1.5 hover:bg-muted rounded transition-colors text-muted-foreground hover:text-foreground"><Edit2 className="w-4 h-4" /></button>
            <button onClick={() => toast.error(t('user.deletedToast'))} className="p-1.5 hover:bg-muted rounded transition-colors text-muted-foreground hover:text-red-500"><Trash2 className="w-4 h-4" /></button>
          </>
        )} />
      ) : (
        <div className="bg-card border border-border rounded-xl overflow-hidden">
          <div className="flex border-b border-border bg-muted/50">
            <div className="w-40 shrink-0 px-4 py-3 text-sm font-semibold text-muted-foreground">{t('user.selectUser')}</div>
            <div className="flex-1 px-4 py-2 flex gap-2 overflow-x-auto">
              {users.map(u => (
                <button key={u.id} onClick={() => setSelectedUser(u)}
                  className={`px-3 py-1.5 rounded-lg text-sm font-medium whitespace-nowrap transition-colors ${selectedUser?.id === u.id ? 'bg-primary text-primary-foreground' : 'hover:bg-muted'}`}>
                  {u.username}
                </button>
              ))}
            </div>
          </div>
          <div className="overflow-x-auto">
            <table className="w-full text-sm">
              <thead>
                <tr className="border-b border-border">
                  <th className="px-4 py-3 text-start font-semibold text-muted-foreground w-36">{t('user.module')}</th>
                  {perms.map(p => (
                    <th key={p} className="px-4 py-3 text-center font-semibold text-muted-foreground">{t(`user.perm.${p}`)}</th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {modules.map((mod, i) => (
                  <tr key={mod} className={`border-b border-border last:border-0 ${i % 2 === 0 ? '' : 'bg-muted/10'}`}>
                    <td className="px-4 py-3 font-medium">{t(`nav.${mod}`)}</td>
                    {perms.map(p => {
                      const has = selectedUser?.permissions[mod]?.includes(p);
                      return (
                        <td key={p} className="px-4 py-3 text-center">
                          {has
                            ? <Check className="w-4 h-4 text-emerald-500 mx-auto" />
                            : <X className="w-4 h-4 text-muted-foreground/30 mx-auto" />}
                        </td>
                      );
                    })}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}

      <Modal open={showModal} onClose={() => { setShowModal(false); setEditing(null); }} title={editing ? t('user.editTitle') : t('user.addTitle')} size="md">
        <form className="space-y-4" onSubmit={e => { e.preventDefault(); toast.success(t('user.savedToast')); setShowModal(false); }}>
          <div>
            <label className="block text-sm font-medium mb-1">{t('user.username')}</label>
            <input type="text" defaultValue={editing?.username} required className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30 font-mono" />
          </div>
          <div>
            <label className="block text-sm font-medium mb-1">{t('common.email')}</label>
            <input type="email" defaultValue={editing?.email} required className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30" />
          </div>
          <div>
            <label className="block text-sm font-medium mb-1">{t('common.role')}</label>
            <select className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30" defaultValue={editing?.role}>
              <option>{t('status.Super Admin')}</option><option>{t('status.Admin')}</option><option>{t('status.Manager')}</option><option>{t('status.Staff')}</option>
            </select>
          </div>
          {!editing && (
            <div>
              <label className="block text-sm font-medium mb-1">{t('user.password')}</label>
              <input type="password" required className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30" />
            </div>
          )}
          <div className="flex justify-end gap-3 pt-2">
            <button type="button" onClick={() => setShowModal(false)} className="px-4 py-2 rounded-lg border border-border text-sm font-medium hover:bg-muted">{t('common.cancel')}</button>
            <button type="submit" className="px-4 py-2 bg-primary text-primary-foreground rounded-lg text-sm font-medium hover:bg-primary/90">{editing ? t('common.save') : t('common.create')}</button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
