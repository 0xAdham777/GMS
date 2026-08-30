import { useApp } from '../../context/AppContext';
import { Notification } from '../../data/mockData';
import { Bell, AlertTriangle, Package, CheckCircle2, Calendar, Check } from 'lucide-react';
import { toast } from 'sonner';
import { formatDistanceToNow } from 'date-fns';

const typeConfig: Record<Notification['type'], { icon: React.ElementType; color: string; bg: string }> = {
  subscription_expiry: { icon: Calendar, color: 'text-amber-600 dark:text-amber-400', bg: 'bg-amber-100 dark:bg-amber-900/30' },
  low_stock: { icon: Package, color: 'text-red-600 dark:text-red-400', bg: 'bg-red-100 dark:bg-red-900/30' },
  system: { icon: CheckCircle2, color: 'text-blue-600 dark:text-blue-400', bg: 'bg-blue-100 dark:bg-blue-900/30' },
  attendance: { icon: Bell, color: 'text-emerald-600 dark:text-emerald-400', bg: 'bg-emerald-100 dark:bg-emerald-900/30' },
};

function NotificationItem({ n, onRead }: { n: Notification; onRead: () => void }) {
  const { t } = useApp();
  const cfg = typeConfig[n.type];
  const Icon = cfg.icon;
  return (
    <div className={`flex items-start gap-4 p-4 rounded-xl border transition-all ${n.isRead ? 'bg-card border-border opacity-60' : 'bg-card border-primary/20 shadow-sm'}`}>
      <div className={`${cfg.bg} rounded-xl p-2.5 shrink-0`}>
        <Icon className={`w-5 h-5 ${cfg.color}`} />
      </div>
      <div className="flex-1 min-w-0">
        <div className="flex items-start justify-between gap-2">
          <div className={`font-semibold text-sm ${n.isRead ? 'text-muted-foreground' : 'text-foreground'}`}>{n.title}</div>
          {!n.isRead && (
            <button onClick={onRead} className="shrink-0 p-1 hover:bg-muted rounded transition-colors text-muted-foreground hover:text-foreground" title={t('notif.markAsRead')}>
              <Check className="w-4 h-4" />
            </button>
          )}
        </div>
        <div className="text-sm text-muted-foreground mt-0.5">{n.message}</div>
        <div className="text-xs text-muted-foreground mt-1.5 font-mono">
          {formatDistanceToNow(new Date(n.createdAt), { addSuffix: true })}
        </div>
      </div>
      {!n.isRead && <span className="w-2 h-2 rounded-full bg-primary shrink-0 mt-1.5" />}
    </div>
  );
}

export function NotificationsPage() {
  const { notifications, markNotificationRead, markAllNotificationsRead, t } = useApp();
  const unread = notifications.filter(n => !n.isRead);
  const read = notifications.filter(n => n.isRead);

  const typeLabels: Record<Notification['type'], string> = {
    subscription_expiry: t('notif.subscription_expiry'),
    low_stock: t('notif.low_stock'),
    system: t('notif.system'),
    attendance: t('notif.attendance'),
  };

  return (
    <div className="space-y-5 max-w-3xl">
      <div className="flex items-center justify-between">
        <div>
          <h2 style={{ fontFamily: 'Nunito, sans-serif' }}>{t('notif.title')}</h2>
          <p className="text-sm text-muted-foreground">{t('notif.sub', { unread: unread.length, total: notifications.length })}</p>
        </div>
        {unread.length > 0 && (
          <button
            onClick={() => { markAllNotificationsRead(); toast.success(t('notif.markedToast')); }}
            className="flex items-center gap-2 px-4 py-2 border border-border rounded-lg text-sm font-medium hover:bg-muted transition-colors"
          >
            <Check className="w-4 h-4" /> {t('notif.markAll')}
          </button>
        )}
      </div>

      {/* Type filter summary */}
      <div className="grid grid-cols-4 gap-3">
        {(Object.keys(typeConfig) as Notification['type'][]).map(type => {
          const cfg = typeConfig[type];
          const Icon = cfg.icon;
          const count = notifications.filter(n => n.type === type).length;
          return (
            <div key={type} className="bg-card border border-border rounded-xl p-3 flex items-center gap-3">
              <div className={`${cfg.bg} rounded-lg p-2 shrink-0`}>
                <Icon className={`w-4 h-4 ${cfg.color}`} />
              </div>
              <div>
                <div className="font-bold text-lg leading-none" style={{ fontFamily: 'Nunito, sans-serif' }}>{count}</div>
                <div className="text-xs text-muted-foreground mt-0.5">{typeLabels[type]}</div>
              </div>
            </div>
          );
        })}
      </div>

      {unread.length > 0 && (
        <div>
          <div className="text-sm font-semibold text-muted-foreground uppercase tracking-wide mb-3">{t('notif.unreadSection', { count: unread.length })}</div>
          <div className="space-y-3">
            {unread.map(n => <NotificationItem key={n.id} n={n} onRead={() => { markNotificationRead(n.id); toast.success(t('notif.markedAsReadToast')); }} />)}
          </div>
        </div>
      )}

      {read.length > 0 && (
        <div>
          <div className="text-sm font-semibold text-muted-foreground uppercase tracking-wide mb-3">{t('notif.readSection', { count: read.length })}</div>
          <div className="space-y-3">
            {read.map(n => <NotificationItem key={n.id} n={n} onRead={() => {}} />)}
          </div>
        </div>
      )}
    </div>
  );
}
