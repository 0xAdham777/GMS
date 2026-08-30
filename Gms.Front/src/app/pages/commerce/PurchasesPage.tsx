import { useState } from 'react';
import { useApp } from '../../context/AppContext';
import { DataTable, Column } from '../../components/ui/DataTable';
import { StatusBadge } from '../../components/ui/StatusBadge';
import { Modal } from '../../components/ui/Modal';
import { Purchase } from '../../data/mockData';
import { Plus, Eye } from 'lucide-react';
import { toast } from 'sonner';

function usePurchaseColumns(): Column<Purchase>[] {
  const { t } = useApp();
  return [
    { key: 'invoiceNumber', label: t('purch.colInvoice'), render: v => <span className="font-mono font-semibold">{String(v)}</span> },
    { key: 'supplierName', label: t('purch.colSupplier'), sortable: true, render: v => <span className="font-semibold">{String(v)}</span> },
    { key: 'purchaseDate', label: t('common.date'), sortable: true, render: v => <span className="font-mono text-sm">{String(v)}</span> },
    { key: 'totalAmount', label: t('common.total'), sortable: true, render: v => <span className="font-mono font-bold text-primary">${Number(v).toFixed(2)}</span> },
    { key: 'status', label: t('common.status'), sortable: true, render: v => <StatusBadge status={String(v)} /> },
  ];
}

export function PurchasesPage() {
  const { purchases, t } = useApp();
  const columns = usePurchaseColumns();
  const [showDetail, setShowDetail] = useState(false);
  const [showNew, setShowNew] = useState(false);
  const [selected, setSelected] = useState<Purchase | null>(null);

  const totalSpent = purchases.filter(p => p.status === 'Received').reduce((s, p) => s + p.totalAmount, 0);

  return (
    <div className="space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h2 style={{ fontFamily: 'Nunito, sans-serif' }}>{t('purch.title')}</h2>
          <p className="text-sm text-muted-foreground">{t('purch.sub', { count: purchases.length, total: `$${totalSpent.toLocaleString()}` })}</p>
        </div>
        <button onClick={() => setShowNew(true)} className="flex items-center gap-2 px-4 py-2 bg-primary text-primary-foreground rounded-lg hover:bg-primary/90 text-sm font-medium">
          <Plus className="w-4 h-4" /> {t('purch.newPO')}
        </button>
      </div>

      <div className="grid grid-cols-3 gap-4">
        {[
          { label: t('purch.totalOrders'), value: purchases.length, color: 'text-foreground' },
          { label: t('purch.totalSpent'), value: `$${totalSpent.toFixed(0)}`, color: 'text-primary' },
          { label: t('purch.pending'), value: purchases.filter(p => p.status === 'Pending').length, color: 'text-amber-500' },
        ].map(s => (
          <div key={s.label} className="bg-card border border-border rounded-xl p-4">
            <div className={`text-2xl font-extrabold ${s.color}`} style={{ fontFamily: 'Nunito, sans-serif' }}>{s.value}</div>
            <div className="text-xs text-muted-foreground mt-1">{s.label}</div>
          </div>
        ))}
      </div>

      <DataTable data={purchases} columns={columns} searchKeys={['invoiceNumber', 'supplierName']} pageSize={8} actions={row => (
        <button onClick={() => { setSelected(row); setShowDetail(true); }} className="p-1.5 hover:bg-muted rounded transition-colors text-muted-foreground hover:text-foreground"><Eye className="w-4 h-4" /></button>
      )} />

      {/* Detail */}
      <Modal open={showDetail} onClose={() => setShowDetail(false)} title={t('purch.detailTitle')} size="lg">
        {selected && (
          <div className="space-y-4">
            <div className="grid grid-cols-2 gap-4 text-sm">
              {[
                [t('purch.colInvoice'), selected.invoiceNumber],
                [t('purch.colSupplier'), selected.supplierName],
                [t('common.date'), selected.purchaseDate],
                [t('common.status'), selected.status],
              ].map(([l, v]) => (
                <div key={l}><div className="text-xs text-muted-foreground uppercase tracking-wide mb-0.5">{l}</div>
                  <div className="font-semibold font-mono">{String(v)}</div></div>
              ))}
            </div>
            <div>
              <div className="font-semibold mb-2">{t('purch.items')}</div>
              <table className="w-full text-sm">
                <thead><tr className="border-b border-border"><th className="text-start py-2">{t('prod.colProduct')}</th><th className="text-end py-2">{t('purch.colQty')}</th><th className="text-end py-2">{t('purch.colUnitCost')}</th><th className="text-end py-2">{t('common.total')}</th></tr></thead>
                <tbody>
                  {selected.items.map(item => (
                    <tr key={item.productId} className="border-b border-border last:border-0">
                      <td className="py-2">{item.productName}</td>
                      <td className="py-2 text-end font-mono">{item.quantity}</td>
                      <td className="py-2 text-end font-mono">${item.unitCost.toFixed(2)}</td>
                      <td className="py-2 text-end font-mono font-bold">${item.total.toFixed(2)}</td>
                    </tr>
                  ))}
                  <tr><td colSpan={3} className="py-2 text-end font-semibold">{t('common.total')}</td><td className="py-2 text-end font-mono font-bold text-primary">${selected.totalAmount.toFixed(2)}</td></tr>
                </tbody>
              </table>
            </div>
          </div>
        )}
      </Modal>

      {/* New PO */}
      <Modal open={showNew} onClose={() => setShowNew(false)} title={t('purch.newPO')} size="lg">
        <form className="space-y-4" onSubmit={e => { e.preventDefault(); toast.success(t('purch.createdToast')); setShowNew(false); }}>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-sm font-medium mb-1">{t('purch.supplier')}</label>
              <select className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30">
                <option>NutriCore Wholesale</option><option>FitGear Pro</option><option>ActiveWear Co.</option>
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium mb-1">{t('purch.invoiceNumber')}</label>
              <input type="text" placeholder="SUPP-2026-0001" className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30 font-mono" />
            </div>
            <div className="col-span-2">
              <label className="block text-sm font-medium mb-2">{t('purch.items')}</label>
              <div className="space-y-2">
                {['Whey Protein 5lb', 'Pre-Workout Blast'].map(p => (
                  <div key={p} className="flex gap-3 items-center">
                    <span className="flex-1 text-sm">{p}</span>
                    <input type="number" defaultValue={10} min={1} className="w-20 px-2 py-1.5 bg-input-background border border-border rounded-lg text-sm outline-none text-center font-mono" />
                    <span className="text-sm text-muted-foreground">{t('purch.units')}</span>
                  </div>
                ))}
              </div>
            </div>
          </div>
          <div className="flex justify-end gap-3 pt-2">
            <button type="button" onClick={() => setShowNew(false)} className="px-4 py-2 rounded-lg border border-border text-sm font-medium hover:bg-muted">{t('common.cancel')}</button>
            <button type="submit" className="px-4 py-2 bg-primary text-primary-foreground rounded-lg text-sm font-medium hover:bg-primary/90">{t('purch.createOrder')}</button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
