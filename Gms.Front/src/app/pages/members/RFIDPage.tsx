import { useState } from 'react';
import { useApp } from '../../context/AppContext';
import { DataTable, Column } from '../../components/ui/DataTable';
import { StatusBadge } from '../../components/ui/StatusBadge';
import { Modal } from '../../components/ui/Modal';
import { RFIDCard, rfidEvents } from '../../data/mockData';
import { Plus, LogIn, LogOut } from 'lucide-react';
import { toast } from 'sonner';

function useCardColumns(): Column<RFIDCard>[] {
  const { t } = useApp();
  return [
    { key: 'cardNumber', label: t('rfid.colCardNumber'), sortable: true, render: v => <span className="font-mono font-medium">{String(v)}</span> },
    {
      key: 'memberName', label: t('rfid.colAssignedTo'),
      render: (_, row) => row.memberName
        ? <span className="font-semibold">{row.memberName}</span>
        : <span className="text-muted-foreground text-sm italic">{t('common.unassigned')}</span>,
    },
    { key: 'status', label: t('common.status'), sortable: true, render: v => <StatusBadge status={String(v)} /> },
    { key: 'assignedAt', label: t('common.assigned'), render: v => v ? <span className="font-mono text-sm">{String(v)}</span> : <span className="text-muted-foreground">—</span> },
    { key: 'createdAt', label: t('common.registered'), sortable: true, render: v => <span className="font-mono text-sm">{String(v)}</span> },
  ];
}

function useEventColumns(): Column<typeof rfidEvents[0]>[] {
  const { t } = useApp();
  return [
    { key: 'cardNumber', label: t('rfid.colCard'), render: v => <span className="font-mono text-sm">{String(v)}</span> },
    { key: 'memberName', label: t('common.member'), render: v => <span className="font-semibold">{String(v)}</span> },
    {
      key: 'event', label: t('rfid.colEvent'),
      render: v => (
        <span className={`inline-flex items-center gap-1 text-xs font-semibold px-2 py-0.5 rounded-full font-mono ${v === 'Entry' ? 'bg-emerald-100 text-emerald-700 dark:bg-emerald-900/40 dark:text-emerald-400' : 'bg-slate-100 text-slate-600 dark:bg-slate-800 dark:text-slate-400'}`}>
          {v === 'Entry' ? <LogIn className="w-3 h-3" /> : <LogOut className="w-3 h-3" />}
          {v === 'Entry' ? t('common.entry') : t('common.exit')}
        </span>
      ),
    },
    { key: 'timestamp', label: t('rfid.colTimestamp'), sortable: true, render: v => <span className="font-mono text-sm">{new Date(String(v)).toLocaleString()}</span> },
  ];
}

export function RFIDPage() {
  const { rfidCards, t } = useApp();
  const cardColumns = useCardColumns();
  const eventColumns = useEventColumns();
  const [tab, setTab] = useState<'cards' | 'events'>('cards');
  const [showModal, setShowModal] = useState(false);

  return (
    <div className="space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h2 style={{ fontFamily: 'Nunito, sans-serif' }}>{t('rfid.title')}</h2>
          <p className="text-sm text-muted-foreground">{t('rfid.sub', { count: rfidCards.length, active: rfidCards.filter(c => c.status === 'Active').length })}</p>
        </div>
        <button onClick={() => setShowModal(true)} className="flex items-center gap-2 px-4 py-2 bg-primary text-primary-foreground rounded-lg hover:bg-primary/90 text-sm font-medium">
          <Plus className="w-4 h-4" /> {t('rfid.addCard')}
        </button>
      </div>

      {/* Status summary */}
      <div className="grid grid-cols-3 gap-4">
        {(['Active', 'Inactive', 'Lost'] as const).map(s => (
          <div key={s} className="bg-card border border-border rounded-xl p-4 text-center">
            <div className="text-2xl font-extrabold" style={{ fontFamily: 'Nunito, sans-serif' }}>{rfidCards.filter(c => c.status === s).length}</div>
            <StatusBadge status={s} />
          </div>
        ))}
      </div>

      <div className="flex gap-1 bg-muted p-1 rounded-xl w-fit">
        {(['cards', 'events'] as const).map(tabKey => (
          <button key={tabKey} onClick={() => setTab(tabKey)} className={`px-4 py-1.5 rounded-lg text-sm font-medium transition-colors ${tab === tabKey ? 'bg-card shadow text-foreground' : 'text-muted-foreground hover:text-foreground'}`}>
            {tabKey === 'cards' ? t('rfid.cardsTab') : t('rfid.eventsTab')}
          </button>
        ))}
      </div>

      {tab === 'cards' ? (
        <DataTable data={rfidCards} columns={cardColumns} searchKeys={['cardNumber', 'memberName'] as any} pageSize={8} />
      ) : (
        <DataTable data={rfidEvents} columns={eventColumns} searchKeys={['cardNumber', 'memberName'] as any} pageSize={10} />
      )}

      <Modal open={showModal} onClose={() => setShowModal(false)} title={t('rfid.registerTitle')}>
        <form className="space-y-4" onSubmit={e => { e.preventDefault(); toast.success(t('rfid.registeredToast')); setShowModal(false); }}>
          <div>
            <label className="block text-sm font-medium mb-1">{t('rfid.cardNumber')}</label>
            <input type="text" placeholder="RF-XXX-2026" className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30 font-mono" required />
          </div>
          <div>
            <label className="block text-sm font-medium mb-1">{t('rfid.assignTo')}</label>
            <select className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30">
              <option value="">— {t('common.unassigned')} —</option>
              <option>Marcus Reed</option>
              <option>Sofia Martinez</option>
              <option>Tyler Chen</option>
            </select>
          </div>
          <div className="flex justify-end gap-3 pt-2">
            <button type="button" onClick={() => setShowModal(false)} className="px-4 py-2 rounded-lg border border-border text-sm font-medium hover:bg-muted">{t('common.cancel')}</button>
            <button type="submit" className="px-4 py-2 bg-primary text-primary-foreground rounded-lg text-sm font-medium hover:bg-primary/90">{t('rfid.register')}</button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
