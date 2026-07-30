import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { motion } from 'framer-motion';
import { Search, Bell, Sun, Moon, Monitor, Globe, Menu, User } from 'lucide-react';
import { Input } from '@/components/ui/input';
import { Button } from '@/components/ui/button';
import { cn } from '@/utils/cn';
import { useThemeStore } from '@/store/theme';
import { useLangStore } from '@/store/language';
import { useNotifStore, type NotificationItem } from '@/store/notifications';

export function TopNav({ onMenuClick }: { onMenuClick: () => void }) {
  const { t, i18n } = useTranslation();
  const { theme, setTheme } = useThemeStore();
  const { lang, setLang } = useLangStore();
  const { items, unreadCount, markAllRead } = useNotifStore();
  const [showLang, setShowLang] = useState(false);
  const [showNotif, setShowNotif] = useState(false);
  const [showUser, setShowUser] = useState(false);

  function switchLang() {
    const next: 'en' | 'fr' = lang === 'en' ? 'fr' : 'en';
    setLang(next);
    i18n.changeLanguage(next);
  }

  function ThemeIcon() {
    const Icon = theme === 'dark' ? Moon : theme === 'light' ? Sun : Monitor;
    return <Icon size={18} />;
  }

  return (
    <header className="flex items-center gap-4 h-14 px-4 border-b border-border bg-surface shrink-0">
      <button onClick={onMenuClick} className="lg:hidden text-text-muted hover:text-text"><Menu size={20} /></button>
      <div className="relative flex-1 max-w-sm">
        <Search size={16} className="absolute left-3 top-1/2 -translate-y-1/2 text-text-muted" />
        <Input placeholder={t('common.search')} className="pl-9 h-8 text-sm" />
      </div>
      <div className="flex items-center gap-1 ml-auto">
        <button onClick={() => setTheme(theme === 'light' ? 'dark' : theme === 'dark' ? 'system' : 'light')} className="rounded-md p-2 text-text-muted hover:text-text hover:bg-surface-muted transition-colors" title={t(`theme.${theme}` as any)}>
          <ThemeIcon />
        </button>

        <div className="relative">
          <button onClick={() => setShowLang(!showLang)} className="flex items-center gap-1 rounded-md px-2 py-1.5 text-sm text-text-muted hover:text-text hover:bg-surface-muted transition-colors">
            <Globe size={16} /><span className="uppercase font-medium">{lang}</span>
          </button>
          {showLang && (
            <>
              <div className="fixed inset-0 z-10" onClick={() => setShowLang(false)} />
              <motion.div initial={{ opacity: 0, y: -4 }} animate={{ opacity: 1, y: 0 }} className="absolute right-0 top-full mt-1 z-20 w-32 rounded-lg border border-border bg-surface shadow-lg p-1">
                {(['en', 'fr'] as const).map((l) => (
                  <button key={l} onClick={() => { setLang(l); i18n.changeLanguage(l); setShowLang(false); }} className={cn('flex items-center gap-2 w-full rounded-md px-3 h-8 text-sm transition-colors', lang === l ? 'bg-accent/10 text-accent' : 'text-text hover:bg-surface-muted')}>
                    {t(`language.${l}`)}
                  </button>
                ))}
              </motion.div>
            </>
          )}
        </div>

        <div className="relative">
          <button onClick={() => setShowNotif(!showNotif)} className="relative rounded-md p-2 text-text-muted hover:text-text hover:bg-surface-muted transition-colors">
            <Bell size={18} />
            {unreadCount > 0 && <span className="absolute top-1.5 right-1.5 w-2 h-2 rounded-full bg-error" />}
          </button>
          {showNotif && (
            <>
              <div className="fixed inset-0 z-10" onClick={() => setShowNotif(false)} />
              <motion.div initial={{ opacity: 0, y: -4 }} animate={{ opacity: 1, y: 0 }} className="absolute right-0 top-full mt-1 z-20 w-80 rounded-lg border border-border bg-surface shadow-lg">
                <div className="flex items-center justify-between px-4 py-3 border-b border-border">
                  <span className="text-sm font-medium text-text">{t('notification.center')}</span>
                  {unreadCount > 0 && <button onClick={markAllRead} className="text-xs text-accent hover:underline">{t('notification.markAllRead')}</button>}
                </div>
                <div className="max-h-64 overflow-y-auto">
                  {items.length === 0 ? (
                    <p className="text-sm text-text-muted text-center py-8">{t('notification.noNotifications')}</p>
                  ) : items.slice(0, 10).map((n) => <NotifItem key={n.id} item={n} />)}
                </div>
              </motion.div>
            </>
          )}
        </div>

        <div className="relative">
          <button onClick={() => setShowUser(!showUser)} className="flex items-center gap-2 rounded-md px-2 py-1.5 hover:bg-surface-muted transition-colors">
            <div className="w-7 h-7 rounded-full bg-accent/10 flex items-center justify-center"><User size={14} className="text-accent" /></div>
            <span className="text-sm text-text hidden sm:block">Admin</span>
          </button>
          {showUser && (
            <>
              <div className="fixed inset-0 z-10" onClick={() => setShowUser(false)} />
              <motion.div initial={{ opacity: 0, y: -4 }} animate={{ opacity: 1, y: 0 }} className="absolute right-0 top-full mt-1 z-20 w-48 rounded-lg border border-border bg-surface shadow-lg p-1">
                <button className="w-full text-left rounded-md px-3 h-8 text-sm text-text hover:bg-surface-muted">Profile</button>
                <button className="w-full text-left rounded-md px-3 h-8 text-sm text-text hover:bg-surface-muted">{t('settings.title')}</button>
                <hr className="my-1 border-border" />
                <button className="w-full text-left rounded-md px-3 h-8 text-sm text-error hover:bg-error/5">Logout</button>
              </motion.div>
            </>
          )}
        </div>
      </div>
    </header>
  );
}

function NotifItem({ item }: { item: NotificationItem }) {
  const markRead = useNotifStore((s) => s.markRead);
  const colors = { info: 'bg-info/10 text-info', warning: 'bg-warning/10 text-warning', success: 'bg-success/10 text-success', error: 'bg-error/10 text-error' };
  return (
    <div onClick={() => markRead(item.id)} className={cn('flex items-start gap-3 px-4 py-3 border-b border-border last:border-0 cursor-pointer transition-colors', item.read ? 'opacity-60' : 'bg-accent/[0.02]')}>
      <div className={cn('w-2 h-2 rounded-full mt-1.5 shrink-0', item.read ? 'bg-transparent' : 'bg-accent')} />
      <div className="flex-1 min-w-0">
        <p className="text-sm font-medium text-text truncate">{item.title}</p>
        <p className="text-xs text-text-muted truncate">{item.message}</p>
      </div>
    </div>
  );
}
