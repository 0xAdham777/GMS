import { Badge } from '@/components/ui/badge';

const statusMap: Record<string, 'success' | 'warning' | 'error' | 'default' | 'info'> = {
  Active: 'success', active: 'success', Paid: 'success', Completed: 'success', Granted: 'success',
  Inactive: 'default', inactive: 'default', Unpaid: 'warning', 'Last Day': 'warning', 'Low Stock': 'warning',
  Expired: 'error', expired: 'error', Denied: 'error', 'Out of Stock': 'error',
  Pending: 'warning', Partial: 'info',
};

export function StatusBadge({ status }: { status: string }) {
  return <Badge variant={statusMap[status] || 'default'}>{status}</Badge>;
}
