import { useState } from 'react';
import { useApp } from '../../context/AppContext';
import { DataTable, Column } from '../../components/ui/DataTable';
import { Modal } from '../../components/ui/Modal';
import { SubscriptionPlan, Member } from '../../data/mockData';
import { Plus, Edit2, Trash2, CreditCard } from 'lucide-react';
import { toast } from 'sonner';

function usePlanColumns(): Column<SubscriptionPlan>[] {
  const { t } = useApp();
  return [
    { key: 'name', label: t('sub.colPlanName'), sortable: true, render: v => <span className="font-semibold">{String(v)}</span> },
    { key: 'duration', label: t('common.duration'), sortable: true, render: v => <span className="font-mono">{t('sub.colDuration', { days: String(v) })}</span> },
    { key: 'price', label: t('common.price'), sortable: true, render: v => <span className="font-mono font-bold text-primary">${Number(v).toFixed(2)}</span> },
    { key: 'description', label: t('common.description'), render: v => <span className="text-sm text-muted-foreground">{String(v)}</span> },
    {
      key: 'isActive', label: t('common.status'),
      render: v => <span className={`text-xs font-semibold px-2.5 py-0.5 rounded-full font-mono ${v ? 'bg-emerald-100 text-emerald-700 dark:bg-emerald-900/40 dark:text-emerald-400' : 'bg-muted text-muted-foreground'}`}>{v ? t('common.active') : t('common.inactive')}</span>,
    },
  ];
}

function MemberSubscriptions({ members }: { members: Member[] }) {
  const { t } = useApp();
  type FlatSub = { id: string; memberName: string; planName: string; startDate: string; endDate: string; price: number; isAutoRenew: boolean };
  const flat: FlatSub[] = members.flatMap(m =>
    m.subscriptions.map(s => ({
      id: s.id, memberName: `${m.person.firstName} ${m.person.lastName}`,
      planName: s.planName, startDate: s.startDate, endDate: s.endDate,
      price: s.price, isAutoRenew: s.isAutoRenew,
    }))
  );

  const cols: Column<FlatSub>[] = [
    { key: 'memberName', label: t('common.member'), sortable: true, render: v => <span className="font-semibold">{String(v)}</span> },
    { key: 'planName', label: t('common.plan'), sortable: true },
    { key: 'startDate', label: t('common.start'), sortable: true, render: v => <span className="font-mono text-sm">{String(v)}</span> },
    { key: 'endDate', label: t('common.end'), sortable: true, render: v => <span className="font-mono text-sm">{String(v)}</span> },
    { key: 'price', label: t('common.price'), render: v => <span className="font-mono font-bold text-primary">${Number(v).toFixed(2)}</span> },
    { key: 'isAutoRenew', label: t('sub.colAutoRenew'), render: v => v ? <span className="text-xs bg-blue-100 text-blue-700 dark:bg-blue-900/40 dark:text-blue-400 px-2 py-0.5 rounded-full font-semibold">{t('common.yes')}</span> : <span className="text-muted-foreground text-xs">{t('common.no')}</span> },
  ];
  return <DataTable data={flat} columns={cols} searchKeys={['memberName', 'planName'] as any} pageSize={8} />;
}

export function SubscriptionsPage() {
  const { plans, members, t } = useApp();
  const planColumns = usePlanColumns();
  const [tab, setTab] = useState<'plans' | 'history'>('plans');
  const [showModal, setShowModal] = useState(false);
  const [editing, setEditing] = useState<SubscriptionPlan | null>(null);

  return (
    <div className="space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h2 style={{ fontFamily: 'Nunito, sans-serif' }}>{t('sub.title')}</h2>
          <p className="text-sm text-muted-foreground">{t('sub.sub', { plans: plans.length, active: members.flatMap(m => m.subscriptions).length })}</p>
        </div>
        {tab === 'plans' && (
          <button onClick={() => { setEditing(null); setShowModal(true); }} className="flex items-center gap-2 px-4 py-2 bg-primary text-primary-foreground rounded-lg hover:bg-primary/90 text-sm font-medium">
            <Plus className="w-4 h-4" /> {t('sub.addPlan')}
          </button>
        )}
      </div>

      <div className="flex gap-1 bg-muted p-1 rounded-xl w-fit">
        {(['plans', 'history'] as const).map(tabKey => (
          <button key={tabKey} onClick={() => setTab(tabKey)} className={`px-4 py-1.5 rounded-lg text-sm font-medium transition-colors ${tab === tabKey ? 'bg-card shadow text-foreground' : 'text-muted-foreground hover:text-foreground'}`}>
            {tabKey === 'plans' ? t('sub.plansTab') : t('sub.historyTab')}
          </button>
        ))}
      </div>

      {tab === 'plans' ? (
        <DataTable
          data={plans}
          columns={planColumns}
          searchKeys={['name', 'description']}
          pageSize={8}
          actions={row => (
            <>
              <button onClick={() => { setEditing(row); setShowModal(true); }} className="p-1.5 hover:bg-muted rounded transition-colors text-muted-foreground hover:text-foreground"><Edit2 className="w-4 h-4" /></button>
              <button onClick={() => toast.error(t('sub.deletedToast'))} className="p-1.5 hover:bg-muted rounded transition-colors text-muted-foreground hover:text-red-500"><Trash2 className="w-4 h-4" /></button>
            </>
          )}
        />
      ) : (
        <MemberSubscriptions members={members} />
      )}

      <Modal open={showModal} onClose={() => { setShowModal(false); setEditing(null); }} title={editing ? t('sub.editTitle') : t('sub.addTitle')}>
        <form className="space-y-4" onSubmit={e => { e.preventDefault(); toast.success(editing ? t('sub.updatedToast') : t('sub.createdToast')); setShowModal(false); }}>
          {[
            { label: t('sub.colPlanName'), id: 'name', defaultValue: editing?.name, required: true },
            { label: t('sub.durationDays'), id: 'duration', type: 'number', defaultValue: String(editing?.duration ?? 30), required: true },
            { label: t('sub.price'), id: 'price', type: 'number', defaultValue: String(editing?.price ?? ''), required: true },
            { label: t('common.description'), id: 'desc', defaultValue: editing?.description },
          ].map(f => (
            <div key={f.id}>
              <label className="block text-sm font-medium mb-1">{f.label}</label>
              <input type={f.type ?? 'text'} defaultValue={f.defaultValue} required={f.required}
                className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30" />
            </div>
          ))}
          <div className="flex justify-end gap-3 pt-2">
            <button type="button" onClick={() => setShowModal(false)} className="px-4 py-2 rounded-lg border border-border text-sm font-medium hover:bg-muted">{t('common.cancel')}</button>
            <button type="submit" className="px-4 py-2 bg-primary text-primary-foreground rounded-lg text-sm font-medium hover:bg-primary/90">{editing ? t('common.save') : t('common.create')}</button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
