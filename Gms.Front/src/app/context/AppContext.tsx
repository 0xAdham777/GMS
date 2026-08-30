import React, { createContext, useContext, useState, useCallback, useEffect } from 'react';
import {
  mockMembers, mockPersons, mockPlans, mockRFIDCards, mockAttendance,
  mockEmployees, mockCoaches, mockUsers, mockProducts, mockPurchases,
  mockInvoices, mockNotifications, Member, Person, SubscriptionPlan,
  RFIDCard, AttendanceRecord, Employee, Coach, User, Product, Purchase,
  Invoice, Notification,
} from '../data/mockData';
import { translate, Lang } from '../i18n/translations';

interface AppState {
  members: Member[];
  persons: Person[];
  plans: SubscriptionPlan[];
  rfidCards: RFIDCard[];
  attendance: AttendanceRecord[];
  employees: Employee[];
  coaches: Coach[];
  users: User[];
  products: Product[];
  purchases: Purchase[];
  invoices: Invoice[];
  notifications: Notification[];
  sidebarCollapsed: boolean;
  isDark: boolean;
}

interface AppContextValue extends AppState {
  setSidebarCollapsed: (v: boolean) => void;
  toggleTheme: () => void;
  markNotificationRead: (id: string) => void;
  markAllNotificationsRead: () => void;
  unreadCount: number;
  lowStockCount: number;
  refreshAll: () => void;
  lang: Lang;
  setLang: (l: Lang) => void;
  isRTL: boolean;
  t: (key: string, vars?: Record<string, string | number>, fallback?: string) => string;
}

const AppContext = createContext<AppContextValue | null>(null);

export function AppProvider({ children }: { children: React.ReactNode }) {
  const [members, setMembers] = useState(mockMembers);
  const [persons] = useState(mockPersons);
  const [plans] = useState(mockPlans);
  const [rfidCards] = useState(mockRFIDCards);
  const [attendance] = useState(mockAttendance);
  const [employees] = useState(mockEmployees);
  const [coaches] = useState(mockCoaches);
  const [users] = useState(mockUsers);
  const [products] = useState(mockProducts);
  const [purchases] = useState(mockPurchases);
  const [invoices] = useState(mockInvoices);
  const [notifications, setNotifications] = useState(mockNotifications);
  const [sidebarCollapsed, setSidebarCollapsed] = useState(false);
  const [isDark, setIsDark] = useState(false);
  const [lang, setLang] = useState<Lang>('en');
  const isRTL = lang === 'ar';

  const t = useCallback(
    (key: string, vars?: Record<string, string | number>, fallback?: string) =>
      translate(lang, key, vars, fallback),
    [lang],
  );

  useEffect(() => {
    document.documentElement.lang = lang;
    document.documentElement.dir = isRTL ? 'rtl' : 'ltr';
  }, [lang, isRTL]);

  const toggleTheme = useCallback(() => {
    setIsDark(prev => {
      const next = !prev;
      document.documentElement.classList.toggle('dark', next);
      return next;
    });
  }, []);

  const markNotificationRead = useCallback((id: string) => {
    setNotifications(ns => ns.map(n => n.id === id ? { ...n, isRead: true } : n));
  }, []);

  const markAllNotificationsRead = useCallback(() => {
    setNotifications(ns => ns.map(n => ({ ...n, isRead: true })));
  }, []);

  const refreshAll = useCallback(() => {
    setMembers([...mockMembers]);
  }, []);

  const unreadCount = notifications.filter(n => !n.isRead).length;
  const lowStockCount = products.filter(p => p.stock < p.minStock).length;

  return (
    <AppContext.Provider value={{
      members, persons, plans, rfidCards, attendance, employees, coaches,
      users, products, purchases, invoices, notifications,
      sidebarCollapsed, setSidebarCollapsed,
      isDark, toggleTheme,
      markNotificationRead, markAllNotificationsRead,
      unreadCount, lowStockCount, refreshAll,
      lang, setLang, isRTL, t,
    }}>
      {children}
    </AppContext.Provider>
  );
}

export function useApp() {
  const ctx = useContext(AppContext);
  if (!ctx) throw new Error('useApp must be used within AppProvider');
  return ctx;
}
