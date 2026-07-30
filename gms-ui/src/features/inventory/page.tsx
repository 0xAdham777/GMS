import { useState, useEffect, useMemo } from 'react';
import { useTranslation } from 'react-i18next';
import type { ColumnDef } from '@tanstack/react-table';
import { DataTable } from '@/components/common/data-table';
import { PageHeader } from '@/components/common/page-header';
import { EmptyState } from '@/components/common/empty-state';
import { ErrorState } from '@/components/common/error-state';
import { TableSkeleton } from '@/components/common/skeleton';
import { StatusBadge } from '@/components/common/status-badge';
import { Input } from '@/components/ui/input';
import { api } from '@/mock-data/services';
import { formatDate } from '@/utils/format';
import type { StockMovement } from '@/types';

export default function InventoryPage() {
  const { t } = useTranslation();
  const [data, setData] = useState<StockMovement[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(false);
  const [search, setSearch] = useState('');

  function load() { setLoading(true); setError(false); api.movements.list().then(setData).catch(() => setError(true)).finally(() => setLoading(false)); }
  useEffect(() => { load(); }, []);

  const filtered = useMemo(() => data.filter((i) => i.productName?.toLowerCase().includes(search.toLowerCase())), [data, search]);

  const columns: ColumnDef<StockMovement>[] = [
    { accessorKey: 'productName', header: t('common.name') },
    { accessorKey: 'type', header: 'Type', cell: ({ getValue }) => <span className={getValue() === 'In' ? 'text-success' : 'text-error'}>{getValue() as string}</span> },
    { accessorKey: 'quantity', header: t('product.stock') },
    { accessorKey: 'previousStock', header: 'Previous' },
    { accessorKey: 'newStock', header: 'New' },
    { accessorKey: 'date', header: 'Date', cell: ({ getValue }) => formatDate(getValue() as string) },
  ];

  if (error) return <ErrorState onRetry={load} />;

  return (
    <div>
      <PageHeader title={t('inventory.list')} description={`${data.length} movements`} />
      <div className="mb-4"><Input placeholder={t('common.search')} value={search} onChange={(e) => setSearch(e.target.value)} className="max-w-xs" /></div>
      {loading ? <TableSkeleton /> : filtered.length === 0 ? <EmptyState message={t('empty.inventory')} /> : <DataTable columns={columns} data={filtered} />}
    </div>
  );
}
