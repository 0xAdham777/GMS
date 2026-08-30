import { NavLink, useLocation } from 'react-router';
import {
  LayoutDashboard, Users, UserCheck, CreditCard, Wifi, CalendarCheck,
  Briefcase, Award, Shield, Package, ShoppingCart, FileText, BarChart3,
  Bell, Settings, ChevronLeft, ChevronRight, Dumbbell, X,
} from 'lucide-react';
import { useApp } from '../../context/AppContext';

const navGroups = [
  {
    key: 'nav.overview',
    items: [
      { to: '/dashboard', icon: LayoutDashboard, key: 'nav.dashboard' },
    ],
  },
  {
    key: 'nav.members',
    items: [
      { to: '/members', icon: UserCheck, key: 'nav.members' },
      
      { to: '/subscriptions', icon: CreditCard, key: 'nav.subscriptions' },
      { to: '/rfid', icon: Wifi, key: 'nav.rfid' },
      { to: '/attendance', icon: CalendarCheck, key: 'nav.attendance' },
    ],
  },
  {
    key: 'nav.staff',
    items: [
      { to: '/employees', icon: Briefcase, key: 'nav.employees' },
      { to: '/coaches', icon: Award, key: 'nav.coaches' },
      { to: '/users', icon: Shield, key: 'nav.users' },
    ],
  },
  {
    key: 'nav.commerce',
    items: [
      { to: '/products', icon: Package, key: 'nav.products' },
      { to: '/purchases', icon: ShoppingCart, key: 'nav.purchases' },
      { to: '/invoices', icon: FileText, key: 'nav.invoices' },
    ],
  },
  {
    key: 'nav.system',
    items: [
      { to: '/reports', icon: BarChart3, key: 'nav.reports' },
      
      { to: '/settings', icon: Settings, key: 'nav.settings' },
    ],
  },
];

interface SidebarProps {
  mobileOpen: boolean;
  onMobileClose: () => void;
}

export function Sidebar({ mobileOpen, onMobileClose }: SidebarProps) {
  const { sidebarCollapsed, setSidebarCollapsed, unreadCount, t } = useApp();
  const location = useLocation();

  const sidebarContent = (
    <div className="flex flex-col h-full bg-sidebar text-sidebar-foreground">
      {/* Logo */}
      <div className="flex items-center gap-3 px-4 py-5 border-b border-sidebar-border shrink-0">
        <div className="flex items-center justify-center w-9 h-9 rounded-lg bg-sidebar-primary shrink-0">
          <Dumbbell className="w-5 h-5 text-white" />
        </div>
        {!sidebarCollapsed && (
          <div className="overflow-hidden">
            <div className="font-extrabold text-white leading-none truncate" style={{ fontFamily: 'Nunito, sans-serif', fontSize: '1.1rem' }}>
              IronPeak
            </div>
            <div className="text-xs text-sidebar-foreground/50 truncate">{t('common.gymManagement')}</div>
          </div>
        )}
      </div>

      {/* Nav */}
      <nav className="flex-1 overflow-y-auto py-3 scrollbar-none">
        {navGroups.map(group => (
          <div key={group.key} className="mb-1">
            {!sidebarCollapsed && (
              <div className="px-4 py-1.5 text-xs font-semibold uppercase tracking-widest text-sidebar-foreground/30 select-none">
                {t(group.key)}
              </div>
            )}
            {group.items.map(item => {
              const isActive = location.pathname === item.to || location.pathname.startsWith(`${item.to}/`);
              const showBadge = item.to === '/notifications' && unreadCount > 0;
              return (
                <NavLink
                  key={item.to}
                  to={item.to}
                  onClick={onMobileClose}
                  className={`
                    flex items-center gap-3 mx-2 px-3 py-2.5 rounded-lg text-sm transition-all duration-150
                    ${isActive
                      ? 'bg-sidebar-primary text-white font-semibold shadow-sm'
                      : 'text-sidebar-foreground/70 hover:bg-sidebar-accent hover:text-sidebar-accent-foreground'
                    }
                    ${sidebarCollapsed ? 'justify-center' : ''}
                  `}
                  title={sidebarCollapsed ? t(item.key) : undefined}
                >
                  <item.icon className="w-4 h-4 shrink-0" />
                  {!sidebarCollapsed && (
                    <span className="flex-1 truncate">{t(item.key)}</span>
                  )}
                  {showBadge && (
                    <span className={`
                      flex items-center justify-center rounded-full bg-red-500 text-white font-mono leading-none
                      ${sidebarCollapsed ? 'absolute top-1 end-1 w-4 h-4 text-[10px]' : 'w-5 h-5 text-xs'}
                    `}>
                      {unreadCount}
                    </span>
                  )}
                </NavLink>
              );
            })}
          </div>
        ))}
      </nav>

      {/* Collapse toggle */}
      <div className="px-3 py-3 border-t border-sidebar-border shrink-0">
        <button
          onClick={() => setSidebarCollapsed(!sidebarCollapsed)}
          className="w-full flex items-center justify-center gap-2 py-2 rounded-lg text-sidebar-foreground/50 hover:text-sidebar-foreground hover:bg-sidebar-accent transition-colors text-sm"
        >
          {sidebarCollapsed ? <ChevronRight className="w-4 h-4" /> : <ChevronLeft className="w-4 h-4" />}
          {!sidebarCollapsed && <span>{t('common.collapse')}</span>}
        </button>
      </div>
    </div>
  );

  return (
    <>
      {/* Desktop sidebar */}
      <aside
        className={`hidden lg:flex flex-col shrink-0 transition-all duration-300 ease-in-out ${sidebarCollapsed ? 'w-16' : 'w-60'}`}
        style={{ height: '100vh', position: 'sticky', top: 0 }}
      >
        {sidebarContent}
      </aside>

      {/* Mobile sidebar overlay */}
      {mobileOpen && (
        <div className="fixed inset-0 z-50 lg:hidden flex">
          <div
            className="fixed inset-0 bg-black/60 backdrop-blur-sm"
            onClick={onMobileClose}
          />
          <aside className="relative z-10 w-60 flex flex-col shadow-2xl">
            {sidebarContent}
            <button
              onClick={onMobileClose}
              className="absolute top-4 end-4 text-sidebar-foreground/50 hover:text-white"
            >
              <X className="w-5 h-5" />
            </button>
          </aside>
        </div>
      )}
    </>
  );
}
