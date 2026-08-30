export type Gender = 'Male' | 'Female' | 'Other';
export type MemberStatus = 'Active' | 'Expired' | 'Last Day';
export type CardStatus = 'Active' | 'Inactive' | 'Lost';
export type EmployeeRole = 'Manager' | 'Receptionist' | 'Trainer' | 'Coach';
export type UserRole = 'Super Admin' | 'Admin' | 'Manager' | 'Staff';
export type PaymentMethod = 'Cash' | 'Card' | 'Bank Transfer';
export type NotificationType = 'subscription_expiry' | 'low_stock' | 'system' | 'attendance';

export interface Person {
  id: string;
  firstName: string;
  lastName: string;
  phone: string;
  email: string;
  gender: Gender;
  dateOfBirth: string;
  address: string;
  photo?: string;
  createdAt: string;
  deletedAt?: string;
}

export interface SubscriptionPlan {
  id: string;
  name: string;
  duration: number;
  price: number;
  description: string;
  isActive: boolean;
  createdAt: string;
}

export interface Subscription {
  id: string;
  memberId: string;
  planId: string;
  planName: string;
  startDate: string;
  endDate: string;
  price: number;
  isAutoRenew: boolean;
  createdAt: string;
}

export interface RFIDCard {
  id: string;
  cardNumber: string;
  memberId?: string;
  memberName?: string;
  status: CardStatus;
  assignedAt?: string;
  createdAt: string;
}

export interface Member {
  id: string;
  personId: string;
  person: Person;
  status: MemberStatus;
  joinDate: string;
  subscriptionEndDate: string;
  rfidCardId?: string;
  rfidCard?: RFIDCard;
  subscriptions: Subscription[];
  createdAt: string;
}

export interface AttendanceRecord {
  id: string;
  memberId: string;
  memberName: string;
  rfidCardNumber?: string;
  checkIn: string;
  checkOut?: string;
  method: 'Manual' | 'RFID';
  date: string;
}

export interface Employee {
  id: string;
  personId: string;
  person: Person;
  role: EmployeeRole;
  salary: number;
  hireDate: string;
  schedule: string;
  isActive: boolean;
  createdAt: string;
}

export interface Coach {
  id: string;
  employeeId?: string;
  personId: string;
  person: Person;
  specializations: string[];
  certifications: string[];
  assignedMembers: string[];
  isActive: boolean;
  createdAt: string;
}

export interface User {
  id: string;
  username: string;
  email: string;
  role: UserRole;
  permissions: Record<string, ('view' | 'create' | 'edit' | 'delete')[]>;
  isActive: boolean;
  lastLogin: string;
  createdAt: string;
}

export interface ProductCategory {
  id: string;
  name: string;
  description: string;
}

export interface Product {
  id: string;
  name: string;
  categoryId: string;
  categoryName: string;
  price: number;
  cost: number;
  stock: number;
  minStock: number;
  sku: string;
  description: string;
  imageUrl?: string;
  createdAt: string;
}

export interface Supplier {
  id: string;
  name: string;
  contact: string;
  email: string;
  phone: string;
  address: string;
}

export interface PurchaseItem {
  productId: string;
  productName: string;
  quantity: number;
  unitCost: number;
  total: number;
}

export interface Purchase {
  id: string;
  supplierId: string;
  supplierName: string;
  items: PurchaseItem[];
  totalAmount: number;
  invoiceNumber: string;
  purchaseDate: string;
  status: 'Pending' | 'Received' | 'Cancelled';
  createdAt: string;
}

export interface InvoiceItem {
  description: string;
  quantity: number;
  unitPrice: number;
  total: number;
}

export interface Invoice {
  id: string;
  invoiceNumber: string;
  clientName: string;
  clientPhone: string;
  memberId?: string;
  items: InvoiceItem[];
  subtotal: number;
  tax: number;
  total: number;
  paymentMethod: PaymentMethod;
  status: 'Paid' | 'Pending' | 'Overdue';
  issuedDate: string;
  dueDate: string;
  createdAt: string;
}

export interface Notification {
  id: string;
  type: NotificationType;
  title: string;
  message: string;
  isRead: boolean;
  createdAt: string;
}

// ── Mock Persons ──────────────────────────────────────────────────────────────
export const mockPersons: Person[] = [
  { id: 'p1', firstName: 'Marcus', lastName: 'Reed', phone: '+1-555-0101', email: 'marcus.reed@email.com', gender: 'Male', dateOfBirth: '1990-04-15', address: '42 Oak Street, Austin TX', photo: 'https://i.pravatar.cc/150?img=1', createdAt: '2023-01-10' },
  { id: 'p2', firstName: 'Sofia', lastName: 'Martinez', phone: '+1-555-0102', email: 'sofia.martinez@email.com', gender: 'Female', dateOfBirth: '1995-08-22', address: '17 Maple Ave, Austin TX', photo: 'https://i.pravatar.cc/150?img=5', createdAt: '2023-01-15' },
  { id: 'p3', firstName: 'Jordan', lastName: 'Blake', phone: '+1-555-0103', email: 'jordan.blake@email.com', gender: 'Male', dateOfBirth: '1988-11-30', address: '89 Pine Rd, Austin TX', photo: 'https://i.pravatar.cc/150?img=3', createdAt: '2023-02-01' },
  { id: 'p4', firstName: 'Aisha', lastName: 'Washington', phone: '+1-555-0104', email: 'aisha.w@email.com', gender: 'Female', dateOfBirth: '1993-03-08', address: '55 Cedar Ln, Austin TX', photo: 'https://i.pravatar.cc/150?img=6', createdAt: '2023-02-14' },
  { id: 'p5', firstName: 'Tyler', lastName: 'Chen', phone: '+1-555-0105', email: 'tyler.chen@email.com', gender: 'Male', dateOfBirth: '1992-07-19', address: '23 Elm St, Austin TX', photo: 'https://i.pravatar.cc/150?img=8', createdAt: '2023-03-05' },
  { id: 'p6', firstName: 'Priya', lastName: 'Sharma', phone: '+1-555-0106', email: 'priya.sharma@email.com', gender: 'Female', dateOfBirth: '1997-12-05', address: '67 Birch Blvd, Austin TX', photo: 'https://i.pravatar.cc/150?img=9', createdAt: '2023-03-20' },
  { id: 'p7', firstName: 'Derek', lastName: 'Johnson', phone: '+1-555-0107', email: 'derek.j@email.com', gender: 'Male', dateOfBirth: '1985-09-14', address: '11 Walnut Way, Austin TX', photo: 'https://i.pravatar.cc/150?img=11', createdAt: '2023-04-02' },
  { id: 'p8', firstName: 'Layla', lastName: 'Hassan', phone: '+1-555-0108', email: 'layla.h@email.com', gender: 'Female', dateOfBirth: '1999-01-25', address: '34 Spruce St, Austin TX', photo: 'https://i.pravatar.cc/150?img=13', createdAt: '2023-04-18' },
  { id: 'p9', firstName: 'Carlos', lastName: 'Rivera', phone: '+1-555-0109', email: 'carlos.r@email.com', gender: 'Male', dateOfBirth: '1991-06-30', address: '78 Willow Ave, Austin TX', photo: 'https://i.pravatar.cc/150?img=15', createdAt: '2023-05-01' },
  { id: 'p10', firstName: 'Emma', lastName: 'Thompson', phone: '+1-555-0110', email: 'emma.t@email.com', gender: 'Female', dateOfBirth: '1994-10-11', address: '56 Ash Dr, Austin TX', photo: 'https://i.pravatar.cc/150?img=16', createdAt: '2023-05-15' },
  { id: 'p11', firstName: 'Noah', lastName: 'Kim', phone: '+1-555-0111', email: 'noah.kim@email.com', gender: 'Male', dateOfBirth: '1989-02-28', address: '90 Poplar Rd, Austin TX', photo: 'https://i.pravatar.cc/150?img=17', createdAt: '2023-06-01' },
  { id: 'p12', firstName: 'Zara', lastName: 'Patel', phone: '+1-555-0112', email: 'zara.patel@email.com', gender: 'Female', dateOfBirth: '1996-05-17', address: '45 Hickory Ln, Austin TX', photo: 'https://i.pravatar.cc/150?img=20', createdAt: '2023-06-10' },
];

// ── Mock Subscription Plans ───────────────────────────────────────────────────
export const mockPlans: SubscriptionPlan[] = [
  { id: 'plan1', name: 'Monthly Basic', duration: 30, price: 49.99, description: 'Full gym access, Mon–Fri', isActive: true, createdAt: '2023-01-01' },
  { id: 'plan2', name: 'Monthly Premium', duration: 30, price: 79.99, description: 'Full access + classes + locker', isActive: true, createdAt: '2023-01-01' },
  { id: 'plan3', name: 'Quarterly', duration: 90, price: 129.99, description: '3-month access, all features', isActive: true, createdAt: '2023-01-01' },
  { id: 'plan4', name: 'Semi-Annual', duration: 180, price: 229.99, description: '6-month membership', isActive: true, createdAt: '2023-01-01' },
  { id: 'plan5', name: 'Annual Elite', duration: 365, price: 399.99, description: 'Best value — unlimited access + PT sessions', isActive: true, createdAt: '2023-01-01' },
  { id: 'plan6', name: 'Day Pass', duration: 1, price: 15.00, description: 'Single-day access', isActive: true, createdAt: '2023-01-01' },
];

// ── Mock RFID Cards ───────────────────────────────────────────────────────────
export const mockRFIDCards: RFIDCard[] = [
  { id: 'rfid1', cardNumber: 'RF-001-2024', memberId: 'm1', memberName: 'Marcus Reed', status: 'Active', assignedAt: '2024-01-10', createdAt: '2024-01-01' },
  { id: 'rfid2', cardNumber: 'RF-002-2024', memberId: 'm2', memberName: 'Sofia Martinez', status: 'Active', assignedAt: '2024-01-15', createdAt: '2024-01-05' },
  { id: 'rfid3', cardNumber: 'RF-003-2024', memberId: 'm3', memberName: 'Jordan Blake', status: 'Active', assignedAt: '2024-02-01', createdAt: '2024-01-20' },
  { id: 'rfid4', cardNumber: 'RF-004-2024', status: 'Inactive', createdAt: '2024-02-01' },
  { id: 'rfid5', cardNumber: 'RF-005-2024', memberId: 'm4', memberName: 'Aisha Washington', status: 'Lost', assignedAt: '2024-02-14', createdAt: '2024-02-10' },
  { id: 'rfid6', cardNumber: 'RF-006-2024', memberId: 'm5', memberName: 'Tyler Chen', status: 'Active', assignedAt: '2024-03-05', createdAt: '2024-03-01' },
  { id: 'rfid7', cardNumber: 'RF-007-2024', status: 'Inactive', createdAt: '2024-03-15' },
  { id: 'rfid8', cardNumber: 'RF-008-2024', memberId: 'm6', memberName: 'Priya Sharma', status: 'Active', assignedAt: '2024-03-20', createdAt: '2024-03-18' },
];

// ── Mock Members ──────────────────────────────────────────────────────────────
export const mockMembers: Member[] = [
  {
    id: 'm1', personId: 'p1', person: mockPersons[0], status: 'Active',
    joinDate: '2024-01-10', subscriptionEndDate: '2026-08-30',
    rfidCardId: 'rfid1', rfidCard: mockRFIDCards[0],
    subscriptions: [
      { id: 's1', memberId: 'm1', planId: 'plan5', planName: 'Annual Elite', startDate: '2024-01-10', endDate: '2025-01-10', price: 399.99, isAutoRenew: true, createdAt: '2024-01-10' },
      { id: 's1b', memberId: 'm1', planId: 'plan5', planName: 'Annual Elite', startDate: '2025-01-10', endDate: '2026-08-30', price: 399.99, isAutoRenew: true, createdAt: '2025-01-10' },
    ],
    createdAt: '2024-01-10',
  },
  {
    id: 'm2', personId: 'p2', person: mockPersons[1], status: 'Active',
    joinDate: '2024-01-15', subscriptionEndDate: '2026-09-15',
    rfidCardId: 'rfid2', rfidCard: mockRFIDCards[1],
    subscriptions: [
      { id: 's2', memberId: 'm2', planId: 'plan2', planName: 'Monthly Premium', startDate: '2026-08-15', endDate: '2026-09-15', price: 79.99, isAutoRenew: true, createdAt: '2026-08-15' },
    ],
    createdAt: '2024-01-15',
  },
  {
    id: 'm3', personId: 'p3', person: mockPersons[2], status: 'Expired',
    joinDate: '2023-06-01', subscriptionEndDate: '2026-07-01',
    rfidCardId: 'rfid3', rfidCard: mockRFIDCards[2],
    subscriptions: [
      { id: 's3', memberId: 'm3', planId: 'plan3', planName: 'Quarterly', startDate: '2026-04-01', endDate: '2026-07-01', price: 129.99, isAutoRenew: false, createdAt: '2026-04-01' },
    ],
    createdAt: '2023-06-01',
  },
  {
    id: 'm4', personId: 'p4', person: mockPersons[3], status: 'Last Day',
    joinDate: '2024-02-14', subscriptionEndDate: '2026-08-02',
    subscriptions: [
      { id: 's4', memberId: 'm4', planId: 'plan1', planName: 'Monthly Basic', startDate: '2026-07-02', endDate: '2026-08-02', price: 49.99, isAutoRenew: false, createdAt: '2026-07-02' },
    ],
    createdAt: '2024-02-14',
  },
  {
    id: 'm5', personId: 'p5', person: mockPersons[4], status: 'Active',
    joinDate: '2024-03-05', subscriptionEndDate: '2026-12-31',
    rfidCardId: 'rfid6', rfidCard: mockRFIDCards[5],
    subscriptions: [
      { id: 's5', memberId: 'm5', planId: 'plan4', planName: 'Semi-Annual', startDate: '2026-07-01', endDate: '2026-12-31', price: 229.99, isAutoRenew: true, createdAt: '2026-07-01' },
    ],
    createdAt: '2024-03-05',
  },
  {
    id: 'm6', personId: 'p6', person: mockPersons[5], status: 'Active',
    joinDate: '2024-03-20', subscriptionEndDate: '2026-09-05',
    rfidCardId: 'rfid8', rfidCard: mockRFIDCards[7],
    subscriptions: [
      { id: 's6', memberId: 'm6', planId: 'plan2', planName: 'Monthly Premium', startDate: '2026-08-05', endDate: '2026-09-05', price: 79.99, isAutoRenew: true, createdAt: '2026-08-05' },
    ],
    createdAt: '2024-03-20',
  },
  {
    id: 'm7', personId: 'p7', person: mockPersons[6], status: 'Expired',
    joinDate: '2023-04-02', subscriptionEndDate: '2026-06-15',
    subscriptions: [
      { id: 's7', memberId: 'm7', planId: 'plan1', planName: 'Monthly Basic', startDate: '2026-05-15', endDate: '2026-06-15', price: 49.99, isAutoRenew: false, createdAt: '2026-05-15' },
    ],
    createdAt: '2023-04-02',
  },
  {
    id: 'm8', personId: 'p8', person: mockPersons[7], status: 'Active',
    joinDate: '2025-01-25', subscriptionEndDate: '2026-09-10',
    subscriptions: [
      { id: 's8', memberId: 'm8', planId: 'plan2', planName: 'Monthly Premium', startDate: '2026-08-10', endDate: '2026-09-10', price: 79.99, isAutoRenew: true, createdAt: '2026-08-10' },
    ],
    createdAt: '2025-01-25',
  },
];

// ── Mock Attendance ───────────────────────────────────────────────────────────
const today = '2026-08-02';
export const mockAttendance: AttendanceRecord[] = [
  { id: 'a1', memberId: 'm1', memberName: 'Marcus Reed', rfidCardNumber: 'RF-001-2024', checkIn: '2026-08-02T06:15:00', checkOut: '2026-08-02T07:45:00', method: 'RFID', date: today },
  { id: 'a2', memberId: 'm2', memberName: 'Sofia Martinez', rfidCardNumber: 'RF-002-2024', checkIn: '2026-08-02T07:00:00', checkOut: '2026-08-02T08:30:00', method: 'RFID', date: today },
  { id: 'a3', memberId: 'm5', memberName: 'Tyler Chen', rfidCardNumber: 'RF-006-2024', checkIn: '2026-08-02T08:00:00', method: 'RFID', date: today },
  { id: 'a4', memberId: 'm6', memberName: 'Priya Sharma', rfidCardNumber: 'RF-008-2024', checkIn: '2026-08-02T09:00:00', checkOut: '2026-08-02T10:30:00', method: 'RFID', date: today },
  { id: 'a5', memberId: 'm8', memberName: 'Layla Hassan', checkIn: '2026-08-02T10:00:00', method: 'Manual', date: today },
  { id: 'a6', memberId: 'm1', memberName: 'Marcus Reed', rfidCardNumber: 'RF-001-2024', checkIn: '2026-08-01T06:10:00', checkOut: '2026-08-01T07:50:00', method: 'RFID', date: '2026-08-01' },
  { id: 'a7', memberId: 'm2', memberName: 'Sofia Martinez', rfidCardNumber: 'RF-002-2024', checkIn: '2026-08-01T07:30:00', checkOut: '2026-08-01T09:00:00', method: 'RFID', date: '2026-08-01' },
  { id: 'a8', memberId: 'm3', memberName: 'Jordan Blake', rfidCardNumber: 'RF-003-2024', checkIn: '2026-08-01T08:00:00', checkOut: '2026-08-01T09:30:00', method: 'RFID', date: '2026-08-01' },
];

// ── Mock Employees ────────────────────────────────────────────────────────────
export const mockEmployees: Employee[] = [
  { id: 'e1', personId: 'p9', person: mockPersons[8], role: 'Manager', salary: 5500, hireDate: '2022-01-15', schedule: 'Mon–Fri 8am–5pm', isActive: true, createdAt: '2022-01-15' },
  { id: 'e2', personId: 'p10', person: mockPersons[9], role: 'Receptionist', salary: 2800, hireDate: '2022-06-01', schedule: 'Mon–Sat 6am–2pm', isActive: true, createdAt: '2022-06-01' },
  { id: 'e3', personId: 'p11', person: mockPersons[10], role: 'Trainer', salary: 3500, hireDate: '2023-03-10', schedule: 'Mon–Fri 2pm–10pm', isActive: true, createdAt: '2023-03-10' },
  { id: 'e4', personId: 'p12', person: mockPersons[11], role: 'Coach', salary: 4200, hireDate: '2023-07-20', schedule: 'Tue/Thu/Sat 7am–3pm', isActive: true, createdAt: '2023-07-20' },
];

// ── Mock Coaches ──────────────────────────────────────────────────────────────
export const mockCoaches: Coach[] = [
  { id: 'c1', employeeId: 'e4', personId: 'p12', person: mockPersons[11], specializations: ['Yoga', 'Pilates', 'Stretching'], certifications: ['ACE Certified PT', 'RYT-200 Yoga'], assignedMembers: ['m2', 'm6', 'm8'], isActive: true, createdAt: '2023-07-20' },
  { id: 'c2', employeeId: 'e3', personId: 'p11', person: mockPersons[10], specializations: ['Strength Training', 'HIIT', 'Bodybuilding'], certifications: ['NASM CPT', 'CSCS'], assignedMembers: ['m1', 'm5'], isActive: true, createdAt: '2023-03-10' },
];

// ── Mock Users ────────────────────────────────────────────────────────────────
export const mockUsers: User[] = [
  { id: 'u1', username: 'superadmin', email: 'admin@ironpeak.gym', role: 'Super Admin', permissions: { members: ['view','create','edit','delete'], employees: ['view','create','edit','delete'], products: ['view','create','edit','delete'] }, isActive: true, lastLogin: '2026-08-02T09:00:00', createdAt: '2022-01-01' },
  { id: 'u2', username: 'jsmith_mgr', email: 'j.smith@ironpeak.gym', role: 'Manager', permissions: { members: ['view','create','edit'], employees: ['view'], products: ['view','create','edit'] }, isActive: true, lastLogin: '2026-08-02T08:30:00', createdAt: '2022-01-15' },
  { id: 'u3', username: 'reception01', email: 'front@ironpeak.gym', role: 'Staff', permissions: { members: ['view','create'], attendance: ['view','create'] }, isActive: true, lastLogin: '2026-08-02T06:15:00', createdAt: '2022-06-01' },
  { id: 'u4', username: 'trainer_noah', email: 'noah@ironpeak.gym', role: 'Staff', permissions: { members: ['view'], attendance: ['view'] }, isActive: false, lastLogin: '2026-07-28T14:00:00', createdAt: '2023-03-10' },
];

// ── Mock Product Categories ────────────────────────────────────────────────────
export const mockCategories: ProductCategory[] = [
  { id: 'cat1', name: 'Supplements', description: 'Protein, pre-workout, vitamins' },
  { id: 'cat2', name: 'Equipment', description: 'Weights, bands, accessories' },
  { id: 'cat3', name: 'Apparel', description: 'Gym clothing and footwear' },
  { id: 'cat4', name: 'Beverages', description: 'Energy drinks, water, shakes' },
  { id: 'cat5', name: 'Recovery', description: 'Foam rollers, massage tools, ice packs' },
];

// ── Mock Products ─────────────────────────────────────────────────────────────
export const mockProducts: Product[] = [
  { id: 'prod1', name: 'Whey Protein 5lb', categoryId: 'cat1', categoryName: 'Supplements', price: 59.99, cost: 32.00, stock: 24, minStock: 10, sku: 'SUPP-001', description: 'Vanilla flavor, 25g protein per scoop', createdAt: '2024-01-01' },
  { id: 'prod2', name: 'Pre-Workout Blast', categoryId: 'cat1', categoryName: 'Supplements', price: 39.99, cost: 18.00, stock: 6, minStock: 8, sku: 'SUPP-002', description: 'Blue raspberry, 300mg caffeine', createdAt: '2024-01-01' },
  { id: 'prod3', name: 'Resistance Bands Set', categoryId: 'cat2', categoryName: 'Equipment', price: 29.99, cost: 12.00, stock: 15, minStock: 5, sku: 'EQUIP-001', description: '5-pack, varying resistance levels', createdAt: '2024-01-15' },
  { id: 'prod4', name: 'Lifting Gloves', categoryId: 'cat2', categoryName: 'Equipment', price: 19.99, cost: 8.00, stock: 3, minStock: 10, sku: 'EQUIP-002', description: 'Full palm grip, unisex', createdAt: '2024-01-15' },
  { id: 'prod5', name: 'IronPeak Training Tee', categoryId: 'cat3', categoryName: 'Apparel', price: 34.99, cost: 14.00, stock: 20, minStock: 10, sku: 'APP-001', description: 'Moisture-wicking, S/M/L/XL', createdAt: '2024-02-01' },
  { id: 'prod6', name: 'Energy Drink (12-pack)', categoryId: 'cat4', categoryName: 'Beverages', price: 24.99, cost: 12.00, stock: 4, minStock: 12, sku: 'BEV-001', description: 'Zero sugar, citrus blast', createdAt: '2024-02-01' },
  { id: 'prod7', name: 'Foam Roller', categoryId: 'cat5', categoryName: 'Recovery', price: 22.99, cost: 9.00, stock: 8, minStock: 5, sku: 'REC-001', description: '36" high-density EVA foam', createdAt: '2024-02-15' },
  { id: 'prod8', name: 'Creatine Monohydrate', categoryId: 'cat1', categoryName: 'Supplements', price: 29.99, cost: 14.00, stock: 18, minStock: 8, sku: 'SUPP-003', description: 'Unflavored, 500g', createdAt: '2024-03-01' },
];

// ── Mock Suppliers ─────────────────────────────────────────────────────────────
export const mockSuppliers: Supplier[] = [
  { id: 'sup1', name: 'NutriCore Wholesale', contact: 'Sarah Gibbs', email: 'orders@nutricore.com', phone: '+1-800-555-0201', address: '500 Commerce Dr, Dallas TX' },
  { id: 'sup2', name: 'FitGear Pro', contact: 'Mike Torres', email: 'sales@fitgearpro.com', phone: '+1-800-555-0202', address: '12 Industrial Blvd, Houston TX' },
  { id: 'sup3', name: 'ActiveWear Co.', contact: 'Lisa Park', email: 'wholesale@activewear.co', phone: '+1-800-555-0203', address: '88 Fashion Row, LA CA' },
];

// ── Mock Purchases ─────────────────────────────────────────────────────────────
export const mockPurchases: Purchase[] = [
  {
    id: 'pur1', supplierId: 'sup1', supplierName: 'NutriCore Wholesale',
    items: [
      { productId: 'prod1', productName: 'Whey Protein 5lb', quantity: 20, unitCost: 32.00, total: 640.00 },
      { productId: 'prod8', productName: 'Creatine Monohydrate', quantity: 15, unitCost: 14.00, total: 210.00 },
    ],
    totalAmount: 850.00, invoiceNumber: 'NC-2026-0712', purchaseDate: '2026-07-12', status: 'Received', createdAt: '2026-07-12',
  },
  {
    id: 'pur2', supplierId: 'sup2', supplierName: 'FitGear Pro',
    items: [
      { productId: 'prod4', productName: 'Lifting Gloves', quantity: 25, unitCost: 8.00, total: 200.00 },
      { productId: 'prod3', productName: 'Resistance Bands Set', quantity: 10, unitCost: 12.00, total: 120.00 },
    ],
    totalAmount: 320.00, invoiceNumber: 'FG-2026-0720', purchaseDate: '2026-07-20', status: 'Received', createdAt: '2026-07-20',
  },
  {
    id: 'pur3', supplierId: 'sup1', supplierName: 'NutriCore Wholesale',
    items: [
      { productId: 'prod2', productName: 'Pre-Workout Blast', quantity: 20, unitCost: 18.00, total: 360.00 },
      { productId: 'prod6', productName: 'Energy Drink (12-pack)', quantity: 15, unitCost: 12.00, total: 180.00 },
    ],
    totalAmount: 540.00, invoiceNumber: 'NC-2026-0801', purchaseDate: '2026-08-01', status: 'Pending', createdAt: '2026-08-01',
  },
];

// ── Mock Invoices ─────────────────────────────────────────────────────────────
export const mockInvoices: Invoice[] = [
  {
    id: 'inv1', invoiceNumber: 'INV-2026-0001', clientName: 'Marcus Reed', clientPhone: '+1-555-0101', memberId: 'm1',
    items: [{ description: 'Annual Elite Membership', quantity: 1, unitPrice: 399.99, total: 399.99 }],
    subtotal: 399.99, tax: 32.00, total: 431.99, paymentMethod: 'Card', status: 'Paid',
    issuedDate: '2026-01-10', dueDate: '2026-01-10', createdAt: '2026-01-10',
  },
  {
    id: 'inv2', invoiceNumber: 'INV-2026-0042', clientName: 'Sofia Martinez', clientPhone: '+1-555-0102', memberId: 'm2',
    items: [
      { description: 'Monthly Premium Membership', quantity: 1, unitPrice: 79.99, total: 79.99 },
      { description: 'Whey Protein 5lb', quantity: 1, unitPrice: 59.99, total: 59.99 },
    ],
    subtotal: 139.98, tax: 11.20, total: 151.18, paymentMethod: 'Cash', status: 'Paid',
    issuedDate: '2026-08-01', dueDate: '2026-08-01', createdAt: '2026-08-01',
  },
  {
    id: 'inv3', invoiceNumber: 'INV-2026-0043', clientName: 'Jordan Blake', clientPhone: '+1-555-0103', memberId: 'm3',
    items: [{ description: 'Quarterly Membership Renewal', quantity: 1, unitPrice: 129.99, total: 129.99 }],
    subtotal: 129.99, tax: 10.40, total: 140.39, paymentMethod: 'Bank Transfer', status: 'Pending',
    issuedDate: '2026-08-02', dueDate: '2026-08-09', createdAt: '2026-08-02',
  },
  {
    id: 'inv4', invoiceNumber: 'INV-2026-0044', clientName: 'Priya Sharma', clientPhone: '+1-555-0106', memberId: 'm6',
    items: [{ description: 'Monthly Premium Membership', quantity: 1, unitPrice: 79.99, total: 79.99 }],
    subtotal: 79.99, tax: 6.40, total: 86.39, paymentMethod: 'Card', status: 'Paid',
    issuedDate: '2026-08-02', dueDate: '2026-08-02', createdAt: '2026-08-02',
  },
];

// ── Mock Notifications ─────────────────────────────────────────────────────────
export const mockNotifications: Notification[] = [
  { id: 'n1', type: 'subscription_expiry', title: 'Subscription Expiring Soon', message: 'Aisha Washington\'s membership expires today (Aug 2)', isRead: false, createdAt: '2026-08-02T07:00:00' },
  { id: 'n2', type: 'subscription_expiry', title: 'Membership Expiring in 7 Days', message: 'Sofia Martinez\'s subscription ends on Aug 9. Consider renewal.', isRead: false, createdAt: '2026-08-02T07:01:00' },
  { id: 'n3', type: 'low_stock', title: 'Low Stock Alert', message: 'Pre-Workout Blast is below minimum stock (6 units, min: 8)', isRead: false, createdAt: '2026-08-02T08:00:00' },
  { id: 'n4', type: 'low_stock', title: 'Low Stock Alert', message: 'Lifting Gloves critically low (3 units, min: 10)', isRead: true, createdAt: '2026-08-01T09:00:00' },
  { id: 'n5', type: 'low_stock', title: 'Low Stock Alert', message: 'Energy Drink 12-pack low stock (4 units, min: 12)', isRead: false, createdAt: '2026-08-02T08:05:00' },
  { id: 'n6', type: 'system', title: 'System Backup Complete', message: 'Daily database backup completed successfully at 3:00 AM', isRead: true, createdAt: '2026-08-02T03:00:00' },
  { id: 'n7', type: 'attendance', title: 'High Attendance Day', message: 'Today\'s attendance (47 check-ins) is above average.', isRead: false, createdAt: '2026-08-01T20:00:00' },
];

// ── Dashboard Chart Data ───────────────────────────────────────────────────────
export const revenueChartData = [
  { month: 'Sep 25', revenue: 8420, expenses: 3200 },
  { month: 'Oct 25', revenue: 9150, expenses: 3400 },
  { month: 'Nov 25', revenue: 8800, expenses: 3100 },
  { month: 'Dec 25', revenue: 11200, expenses: 4200 },
  { month: 'Jan 26', revenue: 13500, expenses: 4800 },
  { month: 'Feb 26', revenue: 12400, expenses: 4100 },
  { month: 'Mar 26', revenue: 14800, expenses: 5000 },
  { month: 'Apr 26', revenue: 13200, expenses: 4500 },
  { month: 'May 26', revenue: 15600, expenses: 5200 },
  { month: 'Jun 26', revenue: 16900, expenses: 5500 },
  { month: 'Jul 26', revenue: 15200, expenses: 5100 },
  { month: 'Aug 26', revenue: 14800, expenses: 4900 },
];

export const memberGrowthData = [
  { month: 'Sep 25', newMembers: 18, churned: 4, total: 142 },
  { month: 'Oct 25', newMembers: 22, churned: 3, total: 161 },
  { month: 'Nov 25', newMembers: 15, churned: 6, total: 170 },
  { month: 'Dec 25', newMembers: 30, churned: 5, total: 195 },
  { month: 'Jan 26', newMembers: 45, churned: 7, total: 233 },
  { month: 'Feb 26', newMembers: 28, churned: 8, total: 253 },
  { month: 'Mar 26', newMembers: 34, churned: 6, total: 281 },
  { month: 'Apr 26', newMembers: 26, churned: 9, total: 298 },
  { month: 'May 26', newMembers: 38, churned: 7, total: 329 },
  { month: 'Jun 26', newMembers: 41, churned: 10, total: 360 },
  { month: 'Jul 26', newMembers: 35, churned: 12, total: 383 },
  { month: 'Aug 26', newMembers: 12, churned: 3, total: 392 },
];

// ── RFID Event Log ─────────────────────────────────────────────────────────────
export const rfidEvents = [
  { id: 'ev1', cardNumber: 'RF-001-2024', memberName: 'Marcus Reed', event: 'Entry', timestamp: '2026-08-02T06:15:00' },
  { id: 'ev2', cardNumber: 'RF-002-2024', memberName: 'Sofia Martinez', event: 'Entry', timestamp: '2026-08-02T07:00:00' },
  { id: 'ev3', cardNumber: 'RF-001-2024', memberName: 'Marcus Reed', event: 'Exit', timestamp: '2026-08-02T07:45:00' },
  { id: 'ev4', cardNumber: 'RF-006-2024', memberName: 'Tyler Chen', event: 'Entry', timestamp: '2026-08-02T08:00:00' },
  { id: 'ev5', cardNumber: 'RF-002-2024', memberName: 'Sofia Martinez', event: 'Exit', timestamp: '2026-08-02T08:30:00' },
  { id: 'ev6', cardNumber: 'RF-008-2024', memberName: 'Priya Sharma', event: 'Entry', timestamp: '2026-08-02T09:00:00' },
  { id: 'ev7', cardNumber: 'RF-008-2024', memberName: 'Priya Sharma', event: 'Exit', timestamp: '2026-08-02T10:30:00' },
];
