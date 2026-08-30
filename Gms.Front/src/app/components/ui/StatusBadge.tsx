import { useApp } from '../../context/AppContext';

interface StatusBadgeProps {
  status: string;
  variant?: 'member' | 'card' | 'invoice' | 'purchase' | 'user' | 'generic';
}

const colorMap: Record<string, string> = {
  // member statuses
  Active: 'bg-emerald-100 text-emerald-700 dark:bg-emerald-900/40 dark:text-emerald-400',
  Expired: 'bg-red-100 text-red-700 dark:bg-red-900/40 dark:text-red-400',
  'Last Day': 'bg-amber-100 text-amber-700 dark:bg-amber-900/40 dark:text-amber-400',
  // rfid
  Inactive: 'bg-slate-100 text-slate-600 dark:bg-slate-800 dark:text-slate-400',
  Lost: 'bg-orange-100 text-orange-700 dark:bg-orange-900/40 dark:text-orange-400',
  // invoice
  Paid: 'bg-emerald-100 text-emerald-700 dark:bg-emerald-900/40 dark:text-emerald-400',
  Pending: 'bg-amber-100 text-amber-700 dark:bg-amber-900/40 dark:text-amber-400',
  Overdue: 'bg-red-100 text-red-700 dark:bg-red-900/40 dark:text-red-400',
  // purchase
  Received: 'bg-emerald-100 text-emerald-700 dark:bg-emerald-900/40 dark:text-emerald-400',
  Cancelled: 'bg-red-100 text-red-700 dark:bg-red-900/40 dark:text-red-400',
  // user
  'Super Admin': 'bg-violet-100 text-violet-700 dark:bg-violet-900/40 dark:text-violet-400',
  Admin: 'bg-blue-100 text-blue-700 dark:bg-blue-900/40 dark:text-blue-400',
  Manager: 'bg-indigo-100 text-indigo-700 dark:bg-indigo-900/40 dark:text-indigo-400',
  Staff: 'bg-slate-100 text-slate-600 dark:bg-slate-800 dark:text-slate-400',
  // roles
  Trainer: 'bg-cyan-100 text-cyan-700 dark:bg-cyan-900/40 dark:text-cyan-400',
  Coach: 'bg-teal-100 text-teal-700 dark:bg-teal-900/40 dark:text-teal-400',
  Receptionist: 'bg-pink-100 text-pink-700 dark:bg-pink-900/40 dark:text-pink-400',
};

export function StatusBadge({ status }: StatusBadgeProps) {
  const { t } = useApp();
  const cls = colorMap[status] ?? 'bg-muted text-muted-foreground';
  return (
    <span className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold font-mono ${cls}`}>
      {t(`status.${status}`, undefined, status)}
    </span>
  );
}
