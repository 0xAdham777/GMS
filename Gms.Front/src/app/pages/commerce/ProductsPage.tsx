import { useState } from 'react';
import { useApp } from '../../context/AppContext';
import { DataTable, Column } from '../../components/ui/DataTable';
import { Modal } from '../../components/ui/Modal';
import { Product } from '../../data/mockData';
import { Plus, Edit2, Trash2, AlertTriangle } from 'lucide-react';
import { toast } from 'sonner';

function useProductColumns(): Column<Product>[] {
  const { t } = useApp();
  return [
    { key: 'sku', label: t('prod.colSKU'), render: v => <span className="font-mono text-xs text-muted-foreground">{String(v)}</span> },
    { key: 'name', label: t('prod.colProduct'), sortable: true, render: (_, row) => <div><div className="font-semibold">{row.name}</div><div className="text-xs text-muted-foreground">{row.categoryName}</div></div> },
    { key: 'price', label: t('common.price'), sortable: true, render: v => <span className="font-mono font-bold text-primary">${Number(v).toFixed(2)}</span> },
    { key: 'cost', label: t('prod.colCost'), sortable: true, render: v => <span className="font-mono text-muted-foreground">${Number(v).toFixed(2)}</span> },
    {
      key: 'stock', label: t('prod.colStock'), sortable: true,
      render: (_, row) => (
        <div className="flex items-center gap-2">
          <span className={`font-mono font-bold ${row.stock < row.minStock ? 'text-red-500' : row.stock < row.minStock * 1.5 ? 'text-amber-500' : 'text-emerald-500'}`}>{row.stock}</span>
          {row.stock < row.minStock && <AlertTriangle className="w-4 h-4 text-red-500" />}
        </div>
      ),
    },
    { key: 'minStock', label: t('prod.colMinStock'), render: v => <span className="font-mono text-muted-foreground">{String(v)}</span> },
    { key: 'categoryName', label: t('prod.colCategory'), sortable: true },
  ];
}

export function ProductsPage() {
  const { products, t } = useApp();
  const columns = useProductColumns();
  const [showModal, setShowModal] = useState(false);
  const [editing, setEditing] = useState<Product | null>(null);
  const [categoryFilter, setCategoryFilter] = useState('All');

  const categories = ['All', ...Array.from(new Set(products.map(p => p.categoryName)))];
  const filtered = categoryFilter === 'All' ? products : products.filter(p => p.categoryName === categoryFilter);
  const lowStock = products.filter(p => p.stock < p.minStock);
  const inventoryValue = products.reduce((s, p) => s + p.stock * p.cost, 0);

  return (
    <div className="space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h2 style={{ fontFamily: 'Nunito, sans-serif' }}>{t('prod.title')}</h2>
          <p className="text-sm text-muted-foreground">{t('prod.sub', { count: products.length, low: lowStock.length })}</p>
        </div>
        <button onClick={() => { setEditing(null); setShowModal(true); }} className="flex items-center gap-2 px-4 py-2 bg-primary text-primary-foreground rounded-lg hover:bg-primary/90 text-sm font-medium">
          <Plus className="w-4 h-4" /> {t('prod.add')}
        </button>
      </div>

      {/* KPIs */}
      <div className="grid grid-cols-3 gap-4">
        <div className="bg-card border border-border rounded-xl p-4">
          <div className="text-2xl font-extrabold text-foreground" style={{ fontFamily: 'Nunito, sans-serif' }}>{products.length}</div>
          <div className="text-xs text-muted-foreground mt-1">{t('prod.totalProducts')}</div>
        </div>
        <div className="bg-card border border-border rounded-xl p-4">
          <div className="text-2xl font-extrabold text-primary" style={{ fontFamily: 'Nunito, sans-serif' }}>${inventoryValue.toLocaleString()}</div>
          <div className="text-xs text-muted-foreground mt-1">{t('prod.inventoryValue')}</div>
        </div>
        <div className="bg-card border border-border rounded-xl p-4">
          <div className={`text-2xl font-extrabold ${lowStock.length > 0 ? 'text-red-500' : 'text-emerald-500'}`} style={{ fontFamily: 'Nunito, sans-serif' }}>{lowStock.length}</div>
          <div className="text-xs text-muted-foreground mt-1">{t('prod.lowStockAlerts')}</div>
        </div>
      </div>

      {/* Category filter */}
      <div className="flex gap-2 flex-wrap">
        {categories.map(c => (
          <button key={c} onClick={() => setCategoryFilter(c)}
            className={`px-3 py-1.5 rounded-full text-sm font-medium transition-colors ${categoryFilter === c ? 'bg-primary text-primary-foreground' : 'bg-muted text-muted-foreground hover:bg-muted/80'}`}>
            {c === 'All' ? t('common.all') : t(`prod.category.${c}`)}
          </button>
        ))}
      </div>

      {lowStock.length > 0 && (
        <div className="flex items-start gap-3 p-4 bg-red-50 dark:bg-red-900/20 border border-red-200 dark:border-red-800/50 rounded-xl">
          <AlertTriangle className="w-5 h-5 text-red-500 shrink-0 mt-0.5" />
          <div className="text-sm">
            <span className="font-semibold text-red-700 dark:text-red-400">{t('prod.lowStockWarning')}</span>
            <span className="text-red-600 dark:text-red-400">{lowStock.map(p => p.name).join(', ')}</span>
          </div>
        </div>
      )}

      <DataTable data={filtered} columns={columns} searchKeys={['name', 'sku', 'categoryName']} pageSize={8} actions={row => (
        <>
          <button onClick={() => { setEditing(row); setShowModal(true); }} className="p-1.5 hover:bg-muted rounded transition-colors text-muted-foreground hover:text-foreground"><Edit2 className="w-4 h-4" /></button>
          <button onClick={() => toast.error(t('prod.deletedToast'))} className="p-1.5 hover:bg-muted rounded transition-colors text-muted-foreground hover:text-red-500"><Trash2 className="w-4 h-4" /></button>
        </>
      )} />

      <Modal open={showModal} onClose={() => { setShowModal(false); setEditing(null); }} title={editing ? t('prod.editTitle') : t('prod.addTitle')} size="lg">
        <form className="space-y-4" onSubmit={e => { e.preventDefault(); toast.success(t('prod.savedToast')); setShowModal(false); }}>
          <div className="grid grid-cols-2 gap-4">
            {[
              { label: t('prod.productName'), id: 'name', defaultValue: editing?.name, required: true },
              { label: t('prod.colSKU'), id: 'sku', defaultValue: editing?.sku },
              { label: t('common.price'), id: 'price', type: 'number', defaultValue: String(editing?.price ?? '') },
              { label: t('prod.colCost'), id: 'cost', type: 'number', defaultValue: String(editing?.cost ?? '') },
              { label: t('prod.colStock'), id: 'stock', type: 'number', defaultValue: String(editing?.stock ?? 0) },
              { label: t('prod.colMinStock'), id: 'minStock', type: 'number', defaultValue: String(editing?.minStock ?? 5) },
              { label: t('common.description'), id: 'desc', defaultValue: editing?.description },
            ].map(f => (
              <div key={f.id} className={f.id === 'desc' ? 'col-span-2' : ''}>
                <label className="block text-sm font-medium mb-1">{f.label}</label>
                <input type={f.type ?? 'text'} defaultValue={f.defaultValue} required={f.required}
                  className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30" />
              </div>
            ))}
            <div>
              <label className="block text-sm font-medium mb-1">{t('prod.category')}</label>
              <select className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30" defaultValue={editing?.categoryName}>
                <option>{t('prod.category.Supplements')}</option><option>{t('prod.category.Equipment')}</option><option>{t('prod.category.Apparel')}</option><option>{t('prod.category.Beverages')}</option><option>{t('prod.category.Recovery')}</option>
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
