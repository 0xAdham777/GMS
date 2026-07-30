import { useState } from 'react';
import { useLocation, useNavigate } from 'react-router-dom';
import { motion, AnimatePresence } from 'framer-motion';
import { useTranslation } from 'react-i18next';
import { cn } from '@/utils/cn';
import {
  LayoutDashboard, Users, UserCircle, ScrollText, TicketCheck, Briefcase, Shuffle,
  Dumbbell, UserCog, ShieldCheck, KeyRound, CreditCard, ClipboardCheck, Tag,
  Package, Warehouse, ShoppingCart, Store, FileText, Banknote, BarChart3,
  Bell, Settings, ChevronDown, LogOut, PanelLeftClose, PanelLeft, Dumbbell as LogoIcon,
} from 'lucide-react';

interface NavItem { key: string; label: string; icon: React.ReactNode; path?: string; children?: { key: string; label: string; path: string }[]; }

const navItems: NavItem[] = [
  { key: 'dashboard', label: 'nav.dashboard', icon: <LayoutDashboard size={20} />, path: '/dashboard' },
  { key: 'persons', label: 'nav.persons', icon: <UserCircle size={20} />, path: '/persons' },
  { key: 'members', label: 'nav.members', icon: <Users size={20} />, path: '/members' },
  { key: 'subscriptions', label: 'nav.subscriptions', icon: <TicketCheck size={20} />, children: [
    { key: 'plans', label: 'nav.subscriptionPlans', path: '/subscription-plans' },
    { key: 'list', label: 'nav.subscriptions', path: '/subscriptions' },
  ]},
  { key: 'rfid', label: 'nav.rfid', icon: <CreditCard size={20} />, path: '/rfid' },
  { key: 'attendance', label: 'nav.attendance', icon: <ClipboardCheck size={20} />, path: '/attendance' },
  { key: 'employees', label: 'nav.employees', icon: <Briefcase size={20} />, children: [
    { key: 'emp', label: 'nav.employees', path: '/employees' },
    { key: 'roles', label: 'nav.employeeRoles', path: '/employee-roles' },
    { key: 'coaches', label: 'nav.coaches', path: '/coaches' },
  ]},
  { key: 'users', label: 'nav.users', icon: <UserCog size={20} />, children: [
    { key: 'usr', label: 'nav.users', path: '/users' },
    { key: 'uroles', label: 'nav.userRoles', path: '/user-roles' },
    { key: 'perms', label: 'nav.permissions', path: '/permissions' },
  ]},
  { key: 'products', label: 'nav.products', icon: <Package size={20} />, children: [
    { key: 'cats', label: 'nav.productCategories', path: '/product-categories' },
    { key: 'prods', label: 'nav.products', path: '/products' },
    { key: 'inv', label: 'nav.inventory', path: '/inventory' },
  ]},
  { key: 'operations', label: 'nav.purchases', icon: <ShoppingCart size={20} />, children: [
    { key: 'purch', label: 'nav.purchases', path: '/purchases' },
    { key: 'sales', label: 'nav.sales', path: '/sales' },
  ]},
  { key: 'finance', label: 'nav.invoices', icon: <Banknote size={20} />, children: [
    { key: 'inv', label: 'nav.invoices', path: '/invoices' },
    { key: 'pay', label: 'nav.payments', path: '/payments' },
  ]},
  { key: 'reports', label: 'nav.reports', icon: <BarChart3 size={20} />, path: '/reports' },
  { key: 'notifications', label: 'nav.notifications', icon: <Bell size={20} />, path: '/notifications' },
  { key: 'settings', label: 'nav.settings', icon: <Settings size={20} />, path: '/settings' },
];

export function Sidebar({ collapsed, onToggle }: { collapsed: boolean; onToggle: () => void }) {
  const { t } = useTranslation();
  const location = useLocation();
  const navigate = useNavigate();
  const [expanded, setExpanded] = useState<string[]>(() => navItems.filter((n) => n.children?.some((c) => location.pathname.startsWith(c.path))).map((n) => n.key));

  function isActive(path: string) { return location.pathname === path; }
  function isParentActive(item: NavItem) {
    if (item.path && isActive(item.path)) return true;
    if (item.children) return item.children.some((c) => location.pathname.startsWith(c.path));
    return false;
  }
  function toggleExpand(key: string) {
    setExpanded((prev) => prev.includes(key) ? prev.filter((k) => k !== key) : [...prev, key]);
  }

  return (
    <aside className={cn('flex flex-col border-r border-border bg-surface transition-all duration-300', collapsed ? 'w-16' : 'w-60')}>
      <div className="flex items-center gap-3 px-4 h-14 border-b border-border shrink-0">
        <LogoIcon size={28} className="text-accent shrink-0" />
        {!collapsed && <span className="font-bold text-text text-sm truncate">{t('app.name')}</span>}
        <button onClick={onToggle} className="ml-auto text-text-muted hover:text-text transition-colors">
          {collapsed ? <PanelLeft size={18} /> : <PanelLeftClose size={18} />}
        </button>
      </div>

      <nav className="flex-1 overflow-y-auto py-2 px-2 space-y-1">
        {navItems.map((item) => (
          <div key={item.key}>
            {item.children ? (
              <>
                <button onClick={() => toggleExpand(item.key)} className={cn('flex items-center gap-3 w-full rounded-md px-3 h-9 text-sm transition-colors', isParentActive(item) ? 'bg-accent/10 text-accent font-medium' : 'text-text-muted hover:text-text hover:bg-surface-muted')}>
                  <span className="shrink-0">{item.icon}</span>
                  {!collapsed && <><span className="flex-1 text-left truncate">{t(item.label)}</span><ChevronDown size={16} className={cn('transition-transform', expanded.includes(item.key) && 'rotate-180')} /></>}
                </button>
                <AnimatePresence>
                  {!collapsed && expanded.includes(item.key) && (
                    <motion.div initial={{ height: 0, opacity: 0 }} animate={{ height: 'auto', opacity: 1 }} exit={{ height: 0, opacity: 0 }} className="overflow-hidden pl-9 space-y-1">
                      {item.children.map((child) => (
                        <button key={child.key} onClick={() => navigate(child.path)} className={cn('flex items-center gap-2 w-full rounded-md px-3 h-8 text-sm transition-colors', isActive(child.path) ? 'bg-accent/10 text-accent font-medium' : 'text-text-muted hover:text-text hover:bg-surface-muted')}>
                          <span className="w-1 h-1 rounded-full bg-current shrink-0" />
                          <span className="truncate">{t(child.label)}</span>
                        </button>
                      ))}
                    </motion.div>
                  )}
                </AnimatePresence>
              </>
            ) : (
              <button onClick={() => item.path && navigate(item.path)} className={cn('flex items-center gap-3 w-full rounded-md px-3 h-9 text-sm transition-colors', isActive(item.path!) ? 'bg-accent/10 text-accent font-medium' : 'text-text-muted hover:text-text hover:bg-surface-muted')}>
                <span className="shrink-0">{item.icon}</span>
                {!collapsed && <span className="truncate">{t(item.label)}</span>}
              </button>
            )}
          </div>
        ))}
      </nav>

      <div className="border-t border-border p-3 shrink-0">
        <button className="flex items-center gap-3 w-full rounded-md px-3 h-9 text-sm text-text-muted hover:text-text hover:bg-surface-muted transition-colors">
          <LogOut size={20} />
          {!collapsed && <span>Logout</span>}
        </button>
      </div>
    </aside>
  );
}
