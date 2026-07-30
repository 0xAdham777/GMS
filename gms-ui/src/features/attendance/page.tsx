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
import { formatDate, formatTime } from '@/utils/format';
import type { AttendanceLog } from '@/types';

export default function AttendancePage() {
  const { t } = useTranslation();
  const [data, setData] = useState<AttendanceLog[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(false);
  const [search, setSearch] = useState('');

  function load() { setLoading(true); setError(false); api.attendance.list().then(setData).catch(() => setError(true)).finally(() => setLoading(false)); }
  useEffect(() => { load(); }, []);

  const filtered = useMemo(() => data.filter((a) => a.memberName?.toLowerCase().includes(search.toLowerCase())), [data, search]);

  const columns: ColumnDef<AttendanceLog>[] = [
    { accessorKey: 'memberName', header: t('member.name') },
    { accessorKey: 'timestamp', header: 'Date', cell: ({ getValue }) => formatDate(getValue() as string) },
    { accessorKey: 'timestamp', header: 'Time', cell: ({ getValue }) => formatTime(getValue() as string) },
    { accessorKey: 'type', header: 'Type', cell: ({ getValue }) => <span className={getValue() === 'Entry' ? 'text-success' : 'text-warning'}>{getValue() as string}</span> },
    { accessorKey: 'status', header: t('common.status'), cell: ({ getValue }) => <StatusBadge status={getValue() as string} /> },
  ];

  if (error) return <ErrorState onRetry={load} />;

  return (
    <div>
      <PageHeader title={t('attendance.list')} description={`${data.length} records`} />
      <div className="mb-4"><Input placeholder={t('common.search')} value={search} onChange={(e) => setSearch(e.target.value)} className="max-w-xs" /></div>
      {loading ? <TableSkeleton /> : filtered.length === 0 ? <EmptyState message={t('empty.attendance')} /> : <DataTable columns={columns} data={filtered} />}
    </div>
  );
}
