import { useState, useEffect, useMemo } from 'react';
import { useTranslation } from 'react-i18next';
import type { ColumnDef } from '@tanstack/react-table';
import { Eye, TrendingUp, DollarSign, ShoppingCart, Package } from 'lucide-react';
import { DataTable } from '@/components/common/data-table';
import { PageHeader } from '@/components/common/page-header';
import { EmptyState } from '@/components/common/empty-state';
import { ErrorState } from '@/components/common/error-state';
import { TableSkeleton } from '@/components/common/skeleton';
import { StatusBadge } from '@/components/common/status-badge';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Dialog } from '@/components/ui/dialog';
import { Card, CardContent } from '@/components/ui/card';
import { api } from '@/mock-data/services';
import { formatDate, formatCurrency } from '@/utils/format';
import type { Sale } from '@/types';

export default function SalesPage() {
  const { t } = useTranslation();
  const [data, setData] = useState<Sale[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(false);
  const [search, setSearch] = useState('');
  const [viewId, setViewId] = useState<string | null>(null);

  function load() { setLoading(true); setError(false); api.sales.list().then(setData).catch(() => setError(true)).finally(() => setLoading(false)); }
  useEffect(() => { load(); }, []);

  const filtered = useMemo(() => data.filter((s) => s.id.includes(search) || s.paymentMethod.includes(search)), [data, search]);

  const totalRevenue = useMemo(() => data.reduce((sum, s) => s.status === 'Completed' ? sum + s.total : sum, 0), [data]);
  const totalSales = useMemo(() => data.filter((s) => s.status === 'Completed').length, [data]);
  const totalItems = useMemo(() => data.reduce((sum, s) => sum + (s.items?.length || 0), 0), [data]);

  const columns: ColumnDef<Sale>[] = [
    { accessorKey: 'id', header: t('member.code'), cell: ({ getValue }) => `SALE-${(getValue() as string).slice(0, 8)}` },
    { accessorKey: 'date', header: 'Date', cell: ({ getValue }) => formatDate(getValue() as string) },
    { accessorKey: 'paymentMethod', header: 'Payment' },
    { accessorKey: 'items', header: t('product.items'), cell: ({ getValue }) => (getValue() as any[]).length },
    { accessorKey: 'total', header: 'Total', cell: ({ getValue }) => formatCurrency(getValue() as number) },
    { accessorKey: 'status', header: t('common.status'), cell: ({ getValue }) => <StatusBadge status={getValue() as string} /> },
    { id: 'actions', header: '', cell: ({ row }) => (
      <div className="flex gap-1 justify-end">
        <Button variant="ghost" size="icon" onClick={() => setViewId(row.original.id)}><Eye size={14} /></Button>
      </div>
    )},
  ];

  if (error) return <ErrorState onRetry={load} />;

  const sale = data.find((s) => s.id === viewId);

  return (
    <div>
      <PageHeader title={t('sale.list')} description={`${data.length} sales`} />
      <div className="grid grid-cols-1 md:grid-cols-3 gap-4 mb-6">
        <Card><CardContent className="p-4 flex items-center gap-4"><div className="p-3 bg-accent/10 rounded-lg"><DollarSign size={24} className="text-accent" /></div><div><p className="text-sm text-text-muted">Revenue</p><p className="text-2xl font-bold text-text">{formatCurrency(totalRevenue)}</p></div></CardContent></Card>
        <Card><CardContent className="p-4 flex items-center gap-4"><div className="p-3 bg-success/10 rounded-lg"><ShoppingCart size={24} className="text-success" /></div><div><p className="text-sm text-text-muted">Completed Sales</p><p className="text-2xl font-bold text-text">{totalSales}</p></div></CardContent></Card>
        <Card><CardContent className="p-4 flex items-center gap-4"><div className="p-3 bg-warning/10 rounded-lg"><Package size={24} className="text-warning" /></div><div><p className="text-sm text-text-muted">Items Sold</p><p className="text-2xl font-bold text-text">{totalItems}</p></div></CardContent></Card>
      </div>
      <div className="mb-4"><Input placeholder={t('common.search')} value={search} onChange={(e) => setSearch(e.target.value)} className="max-w-xs" /></div>
      {loading ? <TableSkeleton /> : filtered.length === 0 ? <EmptyState message={t('empty.sales')} /> : <DataTable columns={columns} data={filtered} />}
      <Dialog open={!!viewId} onClose={() => setViewId(null)} title={`Sale ${sale?.id.slice(0, 8)}`} className="max-w-xl">
        {sale && (
          <div className="space-y-4 text-sm">
            <div className="grid grid-cols-2 gap-4">
              {[['Date', formatDate(sale.date)], ['Payment', sale.paymentMethod], ['Total', formatCurrency(sale.total)], ['Status', sale.status]].map(([l, v]) => (<div key={l}><span className="text-text-muted">{l}</span><p className="text-text font-medium">{v}</p></div>))}
            </div>
            {sale.items && sale.items.length > 0 && <div><h4 className="font-medium text-text mb-2">Items</h4><div className="space-y-2">{sale.items.map((item: any, i: number) => (<div key={i} className="flex justify-between border-b border-border pb-1"><span>{item.productName}</span><span className="text-text-muted">x{item.quantity} - {formatCurrency(item.total)}</span></div>))}</div></div>}
          </div>
        )}
      </Dialog>
    </div>
  );
}
