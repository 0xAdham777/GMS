import { useState, useEffect, useMemo } from 'react';
import { useTranslation } from 'react-i18next';
import type { ColumnDef } from '@tanstack/react-table';
import { Eye, Download } from 'lucide-react';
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
import type { Invoice } from '@/types';

export default function InvoicesPage() {
  const { t } = useTranslation();
  const [data, setData] = useState<Invoice[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(false);
  const [search, setSearch] = useState('');
  const [viewId, setViewId] = useState<string | null>(null);

  function load() { setLoading(true); setError(false); api.invoices.list().then(setData).catch(() => setError(true)).finally(() => setLoading(false)); }
  useEffect(() => { load(); }, []);

  const filtered = useMemo(() => data.filter((i) => i.memberName?.toLowerCase().includes(search.toLowerCase()) || i.number.includes(search)), [data, search]);

  const columns: ColumnDef<Invoice>[] = [
    { accessorKey: 'number', header: t('member.code') },
    { accessorKey: 'memberName', header: t('member.name') },
    { accessorKey: 'date', header: 'Date', cell: ({ getValue }) => formatDate(getValue() as string) },
    { accessorKey: 'dueDate', header: 'Due Date', cell: ({ getValue }) => formatDate(getValue() as string) },
    { accessorKey: 'total', header: 'Total', cell: ({ getValue }) => formatCurrency(getValue() as number) },
    { accessorKey: 'status', header: t('common.status'), cell: ({ getValue }) => <StatusBadge status={getValue() as string} /> },
    { id: 'actions', header: '', cell: ({ row }) => (
      <div className="flex gap-1 justify-end">
        <Button variant="ghost" size="icon" onClick={() => setViewId(row.original.id)}><Eye size={14} /></Button>
        <Button variant="ghost" size="icon"><Download size={14} /></Button>
      </div>
    )},
  ];

  if (error) return <ErrorState onRetry={load} />;

  const invoice = data.find((i) => i.id === viewId);

  return (
    <div>
      <PageHeader title={t('invoice.list')} description={`${data.length} invoices`} />
      <div className="mb-4"><Input placeholder={t('common.search')} value={search} onChange={(e) => setSearch(e.target.value)} className="max-w-xs" /></div>
      {loading ? <TableSkeleton /> : filtered.length === 0 ? <EmptyState message={t('empty.invoices')} /> : <DataTable columns={columns} data={filtered} />}
      <Dialog open={!!viewId} onClose={() => setViewId(null)} title={`Invoice ${invoice?.number}`} className="max-w-xl">
        {invoice && <div className="space-y-4 text-sm"><div className="grid grid-cols-2 gap-4">{[['Member', invoice.memberName], ['Date', formatDate(invoice.date)], ['Due Date', formatDate(invoice.dueDate)], ['Total', formatCurrency(invoice.total)], ['Status', invoice.status]].map(([l, v]) => (<div key={l}><span className="text-text-muted">{l}</span><p className="text-text font-medium">{v}</p></div>))}</div></div>}
      </Dialog>
    </div>
  );
}
