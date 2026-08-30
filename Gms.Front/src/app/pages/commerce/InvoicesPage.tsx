import { useState } from 'react';
import { useApp } from '../../context/AppContext';
import { DataTable, Column } from '../../components/ui/DataTable';
import { StatusBadge } from '../../components/ui/StatusBadge';
import { Modal } from '../../components/ui/Modal';
import { Invoice } from '../../data/mockData';
import { Plus, Eye, Printer, Download } from 'lucide-react';
import { toast } from 'sonner';

function useInvoiceColumns(): Column<Invoice>[] {
  const { t } = useApp();
  return [
    { key: 'invoiceNumber', label: t('inv.colInvoice'), render: v => <span className="font-mono font-semibold text-primary">{String(v)}</span> },
    { key: 'clientName', label: t('inv.colClient'), sortable: true, render: v => <span className="font-semibold">{String(v)}</span> },
    { key: 'issuedDate', label: t('inv.colIssued'), sortable: true, render: v => <span className="font-mono text-sm">{String(v)}</span> },
    { key: 'dueDate', label: t('inv.colDue'), sortable: true, render: v => <span className="font-mono text-sm">{String(v)}</span> },
    { key: 'total', label: t('common.total'), sortable: true, render: v => <span className="font-mono font-bold">${Number(v).toFixed(2)}</span> },
    { key: 'paymentMethod', label: t('inv.colMethod'), render: v => <span className="font-mono text-xs text-muted-foreground">{String(v)}</span> },
    { key: 'status', label: t('common.status'), sortable: true, render: v => <StatusBadge status={String(v)} /> },
  ];
}

export function InvoicesPage() {
  const { invoices, t } = useApp();
  const columns = useInvoiceColumns();
  const [showDetail, setShowDetail] = useState(false);
  const [showNew, setShowNew] = useState(false);
  const [selected, setSelected] = useState<Invoice | null>(null);

  const totalPaid = invoices.filter(i => i.status === 'Paid').reduce((s, i) => s + i.total, 0);
  const totalPending = invoices.filter(i => i.status === 'Pending').reduce((s, i) => s + i.total, 0);

  return (
    <div className="space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h2 style={{ fontFamily: 'Nunito, sans-serif' }}>{t('inv.title')}</h2>
          <p className="text-sm text-muted-foreground">{t('inv.sub', { count: invoices.length, collected: `$${totalPaid.toFixed(0)}` })}</p>
        </div>
        <button onClick={() => setShowNew(true)} className="flex items-center gap-2 px-4 py-2 bg-primary text-primary-foreground rounded-lg hover:bg-primary/90 text-sm font-medium">
          <Plus className="w-4 h-4" /> {t('inv.new')}
        </button>
      </div>

      <div className="grid grid-cols-3 gap-4">
        {[
          { label: t('inv.paid'), value: `$${totalPaid.toFixed(0)}`, color: 'text-emerald-500' },
          { label: t('status.Pending'), value: `$${totalPending.toFixed(0)}`, color: 'text-amber-500' },
          { label: t('inv.overdue'), value: `$${invoices.filter(i => i.status === 'Overdue').reduce((s, i) => s + i.total, 0).toFixed(0)}`, color: 'text-red-500' },
        ].map(s => (
          <div key={s.label} className="bg-card border border-border rounded-xl p-4">
            <div className={`text-2xl font-extrabold ${s.color}`} style={{ fontFamily: 'Nunito, sans-serif' }}>{s.value}</div>
            <div className="text-xs text-muted-foreground mt-1">{s.label}</div>
          </div>
        ))}
      </div>

      <DataTable data={invoices} columns={columns} searchKeys={['invoiceNumber', 'clientName']} pageSize={8} actions={row => (
        <>
          <button onClick={() => { setSelected(row); setShowDetail(true); }} className="p-1.5 hover:bg-muted rounded transition-colors text-muted-foreground hover:text-foreground" title={t('common.view')}><Eye className="w-4 h-4" /></button>
          <button onClick={() => toast.info(t('inv.printToast'))} className="p-1.5 hover:bg-muted rounded transition-colors text-muted-foreground hover:text-foreground" title={t('inv.print')}><Printer className="w-4 h-4" /></button>
          <button onClick={() => toast.info(t('inv.downloadToast'))} className="p-1.5 hover:bg-muted rounded transition-colors text-muted-foreground hover:text-foreground" title={t('inv.exportPdf')}><Download className="w-4 h-4" /></button>
        </>
      )} />

      {/* Invoice detail */}
      <Modal open={showDetail} onClose={() => setShowDetail(false)} title={t('inv.detailTitle', { number: selected?.invoiceNumber ?? '' })} size="lg">
        {selected && (
          <div className="space-y-5 text-sm">
            <div className="flex justify-between items-start">
              <div>
                <div className="font-extrabold text-xl" style={{ fontFamily: 'Nunito, sans-serif' }}>IronPeak Gym</div>
                <div className="text-muted-foreground text-xs">123 Fitness Blvd, Austin TX · admin@ironpeak.gym</div>
              </div>
              <StatusBadge status={selected.status} />
            </div>
            <div className="grid grid-cols-2 gap-4">
              <div><div className="text-xs text-muted-foreground uppercase tracking-wide mb-1">{t('inv.billTo')}</div>
                <div className="font-semibold">{selected.clientName}</div>
                <div className="font-mono text-xs">{selected.clientPhone}</div>
              </div>
              <div className="text-end">
                <div className="text-xs text-muted-foreground">{t('inv.invoiceLabel')} <span className="font-mono font-bold">{selected.invoiceNumber}</span></div>
                <div className="text-xs text-muted-foreground">{t('inv.issuedLabel')} <span className="font-mono">{selected.issuedDate}</span></div>
                <div className="text-xs text-muted-foreground">{t('inv.dueLabel')} <span className="font-mono">{selected.dueDate}</span></div>
                <div className="text-xs text-muted-foreground mt-1">{t('inv.paymentLabel')} <span className="font-mono">{selected.paymentMethod}</span></div>
              </div>
            </div>
            <table className="w-full">
              <thead><tr className="border-b border-border text-muted-foreground text-xs uppercase tracking-wide">
                <th className="text-start py-2">{t('inv.colDescription')}</th>
                <th className="text-end py-2">{t('purch.colQty')}</th>
                <th className="text-end py-2">{t('inv.colUnitPrice')}</th>
                <th className="text-end py-2">{t('common.total')}</th>
              </tr></thead>
              <tbody>
                {selected.items.map((item, i) => (
                  <tr key={i} className="border-b border-border last:border-0">
                    <td className="py-2.5">{item.description}</td>
                    <td className="py-2.5 text-end font-mono">{item.quantity}</td>
                    <td className="py-2.5 text-end font-mono">${item.unitPrice.toFixed(2)}</td>
                    <td className="py-2.5 text-end font-mono font-bold">${item.total.toFixed(2)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
            <div className="border-t border-border pt-3 space-y-1 text-end">
              <div className="text-muted-foreground">{t('inv.subtotal')} <span className="font-mono">${selected.subtotal.toFixed(2)}</span></div>
              <div className="text-muted-foreground">{t('inv.tax')} <span className="font-mono">${selected.tax.toFixed(2)}</span></div>
              <div className="font-bold text-lg">{t('inv.totalLabel')} <span className="font-mono text-primary">${selected.total.toFixed(2)}</span></div>
            </div>
          </div>
        )}
      </Modal>

      {/* New invoice */}
      <Modal open={showNew} onClose={() => setShowNew(false)} title={t('inv.createTitle')} size="lg">
        <form className="space-y-4" onSubmit={e => { e.preventDefault(); toast.success(t('inv.createdToast')); setShowNew(false); }}>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-sm font-medium mb-1">{t('inv.clientName')}</label>
              <input type="text" required className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30" />
            </div>
            <div>
              <label className="block text-sm font-medium mb-1">{t('inv.clientPhone')}</label>
              <input type="text" className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30 font-mono" />
            </div>
            <div>
              <label className="block text-sm font-medium mb-1">{t('inv.paymentMethod')}</label>
              <select className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30">
                <option>{t('status.Cash')}</option><option>{t('status.Card')}</option><option>{t('status.Bank Transfer')}</option>
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium mb-1">{t('inv.dueDate')}</label>
              <input type="date" className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30 font-mono" />
            </div>
            <div className="col-span-2">
              <label className="block text-sm font-medium mb-1">{t('inv.colDescription')}</label>
              <input type="text" placeholder={t('inv.descPlaceholder')} className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30" />
            </div>
            <div>
              <label className="block text-sm font-medium mb-1">{t('inv.amount')}</label>
              <input type="number" step="0.01" className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30 font-mono" />
            </div>
          </div>
          <div className="flex justify-end gap-3 pt-2">
            <button type="button" onClick={() => setShowNew(false)} className="px-4 py-2 rounded-lg border border-border text-sm font-medium hover:bg-muted">{t('common.cancel')}</button>
            <button type="submit" className="px-4 py-2 bg-primary text-primary-foreground rounded-lg text-sm font-medium hover:bg-primary/90">{t('inv.issue')}</button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
