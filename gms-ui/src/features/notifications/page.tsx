import { useTranslation } from 'react-i18next';
import { Bell, Info, AlertTriangle, CheckCircle, XCircle } from 'lucide-react';
import { PageHeader } from '@/components/common/page-header';
import { EmptyState } from '@/components/common/empty-state';
import { Button } from '@/components/ui/button';
import { Card, CardContent } from '@/components/ui/card';
import { useNotifStore } from '@/store/notifications';
import { cn } from '@/utils/cn';

const typeConfig = {
  info: { icon: Info, color: 'text-info', bg: 'bg-info/10' },
  warning: { icon: AlertTriangle, color: 'text-warning', bg: 'bg-warning/10' },
  success: { icon: CheckCircle, color: 'text-success', bg: 'bg-success/10' },
  error: { icon: XCircle, color: 'text-error', bg: 'bg-error/10' },
};

export default function NotificationsPage() {
  const { t } = useTranslation();
  const { items, unreadCount, markRead, markAllRead } = useNotifStore();

  return (
    <div>
      <PageHeader title={t('notification.center')}>
        {unreadCount > 0 && <Button variant="outline" size="sm" onClick={markAllRead}>{t('notification.markAllRead')} ({unreadCount})</Button>}
      </PageHeader>
      {items.length === 0 ? <EmptyState message={t('empty.notifications')} /> : (
        <div className="space-y-2">
          {items.map((n) => {
            const cfg = typeConfig[n.type];
            return (
              <Card key={n.id} className={cn('cursor-pointer transition-colors', n.read ? 'opacity-60' : 'border-accent/20')} onClick={() => markRead(n.id)}>
                <CardContent className="p-4 flex items-start gap-4">
                  <div className={cn('rounded-lg p-2', cfg.bg)}><cfg.icon size={18} className={cfg.color} /></div>
                  <div className="flex-1">
                    <p className="text-sm font-medium text-text">{n.title}</p>
                    <p className="text-xs text-text-muted">{n.message}</p>
                  </div>
                  {!n.read && <span className="w-2 h-2 rounded-full bg-accent mt-1.5 shrink-0" />}
                </CardContent>
              </Card>
            );
          })}
        </div>
      )}
    </div>
  );
}
