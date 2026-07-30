import { useState, useEffect, useMemo } from 'react';
import { useTranslation } from 'react-i18next';
import type { ColumnDef } from '@tanstack/react-table';
import { DataTable } from '@/components/common/data-table';
import { PageHeader } from '@/components/common/page-header';
import { EmptyState } from '@/components/common/empty-state';
import { ErrorState } from '@/components/common/error-state';
import { TableSkeleton } from '@/components/common/skeleton';
import { StatusBadge } from '@/components/common/status-badge';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Dialog } from '@/components/ui/dialog';
import { api } from '@/mock-data/services';
import { formatDate, formatCurrency } from '@/utils/format';
import type { Purchase } from '@/types';

export default function PurchasesPage() {
  const { t } = useTranslation();
  const [data, setData] = useState<Purchase[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(false);
  const [search, setSearch] = useState('');
  const [showForm, setShowForm] = useState(false);

  function load() { setLoading(true); setError(false); api.purchases.list().then(setData).catch(() => setError(true)).finally(() => setLoading(false)); }
  useEffect(() => { load(); }, []);

  const filtered = useMemo(() => data.filter((p) => p.supplier?.toLowerCase().includes(search.toLowerCase())), [data, search]);

  const columns: ColumnDef<Purchase>[] = [
    { accessorKey: 'id', header: t('member.code'), cell: ({ getValue }) => `PO-${(getValue() as string).slice(0, 8)}` },
    { accessorKey: 'supplier', header: t('purchase.supplier') },
    { accessorKey: 'date', header: 'Date', cell: ({ getValue }) => formatDate(getValue() as string) },
    { accessorKey: 'total', header: 'Total', cell: ({ getValue }) => formatCurrency(getValue() as number) },
    { accessorKey: 'status', header: t('common.status'), cell: ({ getValue }) => <StatusBadge status={getValue() as string} /> },
  ];

  if (error) return <ErrorState onRetry={load} />;

  return (
    <div>
      <PageHeader title={t('purchase.list')} description={`${data.length} purchases`} onAdd={() => setShowForm(true)} addLabel={t('common.add')} />
      <div className="mb-4"><Input placeholder={t('common.search')} value={search} onChange={(e) => setSearch(e.target.value)} className="max-w-xs" /></div>
      {loading ? <TableSkeleton /> : filtered.length === 0 ? <EmptyState message={t('empty.purchases')} action={{ label: t('common.add'), onClick: () => setShowForm(true) }} /> : <DataTable columns={columns} data={filtered} />}
      <Dialog open={showForm} onClose={() => setShowForm(false)} title="Add Purchase">
        <p className="text-text-muted text-sm">Purchase form TBD</p>
        <div className="flex justify-end pt-2"><Button onClick={() => setShowForm(false)}>Close</Button></div>
      </Dialog>
    </div>
  );
}
