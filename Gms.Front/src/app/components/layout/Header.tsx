import { useLocation, useNavigate } from 'react-router';
import { Menu, Bell, Sun, Moon, Search, ChevronDown } from 'lucide-react';
import { useApp } from '../../context/AppContext';
import { LanguageSwitcher } from '../ui/LanguageSwitcher';

const pageTitleKeys: Record<string, string> = {
  '/dashboard': 'nav.dashboard',
  '/members': 'nav.members',
  '/persons': 'nav.persons',
  '/subscriptions': 'nav.subscriptions',
  '/rfid': 'nav.rfid',
  '/attendance': 'nav.attendance',
  '/employees': 'nav.employees',
  '/coaches': 'nav.coaches',
  '/users': 'nav.usersPermissions',
  '/products': 'nav.products',
  '/purchases': 'nav.purchases',
  '/invoices': 'nav.invoices',
  '/reports': 'nav.reports',
  '/notifications': 'nav.notifications',
  '/settings': 'nav.settings',
};

interface HeaderProps {
  onMobileMenuOpen: () => void;
}

export function Header({ onMobileMenuOpen }: HeaderProps) {
  const { isDark, toggleTheme, unreadCount, t } = useApp();
  const location = useLocation();
  const navigate = useNavigate();
  const title = t(pageTitleKeys[location.pathname] ?? 'GMS');

  return (
    <header className="h-14 bg-card border-b border-border flex items-center gap-3 px-4 shrink-0 sticky top-0 z-30">
      {/* Mobile menu trigger */}
      <button
        onClick={onMobileMenuOpen}
        className="lg:hidden p-2 rounded-lg hover:bg-muted transition-colors"
      >
        <Menu className="w-5 h-5" />
      </button>

      {/* Page title */}
      <h1 className="me-auto" style={{ fontFamily: 'Nunito, sans-serif' }}>{title}</h1>

      

      {/* Language switcher */}
      <LanguageSwitcher />

      {/* Theme toggle */}
      <button
        onClick={toggleTheme}
        className="p-2 rounded-lg hover:bg-muted transition-colors text-muted-foreground hover:text-foreground"
        title={isDark ? t('common.lightMode') : t('common.darkMode')}
      >
        {isDark ? <Sun className="w-4 h-4" /> : <Moon className="w-4 h-4" />}
      </button>

      {/* Notifications */}
      <button
        onClick={() => navigate('/notifications')}
        className="relative p-2 rounded-lg hover:bg-muted transition-colors text-muted-foreground hover:text-foreground"
      >
        <Bell className="w-4 h-4" />
        {unreadCount > 0 && (
          <span className="absolute top-1 end-1 w-4 h-4 flex items-center justify-center rounded-full bg-red-500 text-white text-[10px] font-mono font-bold leading-none">
            {unreadCount > 9 ? '9+' : unreadCount}
          </span>
        )}
      </button>

      {/* User menu */}
      <div className="flex items-center gap-2 ps-2 border-s border-border">
        <div className="w-8 h-8 rounded-full bg-primary flex items-center justify-center text-primary-foreground font-bold text-sm">
          SA
        </div>
        <div className="hidden md:block">
          <div className="text-sm font-medium leading-none">{t('status.Super Admin')}</div>
          <div className="text-xs text-muted-foreground mt-0.5">admin@ironpeak.gym</div>
        </div>
        <ChevronDown className="w-3 h-3 text-muted-foreground hidden md:block" />
      </div>
    </header>
  );
}
