import { create } from 'zustand';

export interface NotificationItem {
  id: string;
  title: string;
  message: string;
  type: 'info' | 'warning' | 'success' | 'error';
  read: boolean;
  createdAt: Date;
}

interface NotifStore {
  items: NotificationItem[];
  unreadCount: number;
  add: (n: Omit<NotificationItem, 'id' | 'read' | 'createdAt'>) => void;
  markRead: (id: string) => void;
  markAllRead: () => void;
}

export const useNotifStore = create<NotifStore>((set) => ({
  items: [],
  unreadCount: 0,
  add: (n) =>
    set((s) => {
      const item: NotificationItem = {
        ...n,
        id: crypto.randomUUID(),
        read: false,
        createdAt: new Date(),
      };
      return { items: [item, ...s.items], unreadCount: s.unreadCount + 1 };
    }),
  markRead: (id) =>
    set((s) => ({
      items: s.items.map((i) => (i.id === id ? { ...i, read: true } : i)),
      unreadCount: Math.max(0, s.unreadCount - 1),
    })),
  markAllRead: () =>
    set((s) => ({
      items: s.items.map((i) => ({ ...i, read: true })),
      unreadCount: 0,
    })),
}));
