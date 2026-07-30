import { mockResponse, createMockStore } from './base';
import * as data from '../members';
import type { Member, Person, SubscriptionPlan, Subscription, Employee, EmployeeRole, Coach, User, UserRole, Permission, RfidCard, AttendanceLog, ProductCategory, Product, StockMovement, Purchase, Sale, Invoice, Payment } from '@/types';

const personStore = createMockStore(data.persons);
const memberStore = createMockStore(data.members);
const planStore = createMockStore(data.subscriptionPlans);
const subStore = createMockStore(data.subscriptions);
const empStore = createMockStore(data.employees);
const empRoleStore = createMockStore(data.employeeRoles);
const coachStore = createMockStore(data.coaches);
const userStore = createMockStore(data.users);
const userRoleStore = createMockStore(data.userRoles);
const permStore = createMockStore(data.permissions);
const rfidStore = createMockStore(data.rfidCards);
const attStore = createMockStore(data.attendanceLogs);
const catStore = createMockStore(data.productCategories);
const prodStore = createMockStore(data.products);
const smStore = createMockStore(data.stockMovements);
const purchStore = createMockStore(data.purchases);
const saleStore = createMockStore(data.sales);
const invStore = createMockStore(data.invoices);
const payStore = createMockStore(data.payments);

function pick<T extends { id: string }>(store: ReturnType<typeof createMockStore<T>>) {
  return { list: () => mockResponse(store.getAll()), get: (id: string) => mockResponse(store.getById(id)), create: (item: T) => mockResponse(store.create(item)), update: (id: string, d: Partial<T>) => mockResponse(store.update(id, d)), remove: (id: string) => mockResponse(store.delete(id)) };
}

export const api = {
  persons: pick(personStore),
  members: pick(memberStore),
  plans: pick(planStore),
  subscriptions: pick(subStore),
  employees: pick(empStore),
  employeeRoles: pick(empRoleStore),
  coaches: pick(coachStore),
  users: pick(userStore),
  userRoles: pick(userRoleStore),
  permissions: pick(permStore),
  rfid: pick(rfidStore),
  attendance: pick(attStore),
  categories: pick(catStore),
  products: pick(prodStore),
  movements: pick(smStore),
  purchases: pick(purchStore),
  sales: pick(saleStore),
  invoices: pick(invStore),
  payments: pick(payStore),
};

export const dashboardStats = {
  async get() {
    const m = await api.members.list();
    const s = await api.subscriptions.list();
    const e = await api.employees.list();
    const c = await api.coaches.list();
    const u = await api.users.list();
    const att = await api.attendance.list();
    const sal = await api.sales.list();
    const prod = await api.products.list();
    return {
      totalMembers: m.length,
      activeMembers: m.filter((x) => x.subscriptionStatus === 'Active').length,
      expiredMembers: m.filter((x) => x.subscriptionStatus === 'Expired').length,
      lastDayMembers: s.filter((x) => x.status === 'Last Day').length,
      newMembers: m.filter((x) => new Date(x.registeredAt) > new Date(Date.now() - 30 * 86400000)).length,
      totalEmployees: e.length,
      totalCoaches: c.length,
      totalUsers: u.length,
      todayAttendance: att.filter((x) => new Date(x.timestamp).toDateString() === new Date().toDateString()).length,
      currentAttendance: att.filter((x) => x.type === 'Entry' && new Date(x.timestamp).toDateString() === new Date().toDateString()).length,
      todaySales: sal.filter((x) => new Date(x.date).toDateString() === new Date().toDateString()).reduce((a, b) => a + b.total, 0),
      monthlyRevenue: sal.filter((x) => new Date(x.date).getMonth() === new Date().getMonth()).reduce((a, b) => a + b.total, 0),
      inventoryValue: prod.reduce((a, b) => a + b.quantity * b.purchasePrice, 0),
      lowStockProducts: prod.filter((x) => x.stockStatus === 'Low Stock').length,
    };
  },
};
