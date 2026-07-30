import type { Member, Person, SubscriptionPlan, Subscription, Employee, EmployeeRole, Coach, User, UserRole, Permission, RfidCard, AttendanceLog, ProductCategory, Product, StockMovement, Purchase, Sale, Invoice, Payment } from '@/types';

const now = new Date();
const d = (offset: number) => new Date(now.getTime() + offset * 86400000).toISOString();

function p(id: string, firstName: string, lastName: string, phone: string, email: string | undefined, gender: number, dateOfBirth?: string, nationalId?: string): Person {
  return { id, firstName, lastName, fullName: `${firstName} ${lastName}`, phone, email, gender, dateOfBirth, nationalId };
}

export const persons: Person[] = [
  p('p1', 'Ahmed', 'Benali', '+213 555 123 456', 'ahmed@email.com', 0, '1990-05-15', 'ID-001'),
  p('p2', 'Sarah', 'Mansouri', '+213 555 789 012', 'sarah@email.com', 1, '1995-08-22', 'ID-002'),
  p('p3', 'Karim', 'Hadj', '+213 555 345 678', 'karim@email.com', 0, '1988-11-03', 'ID-003'),
  p('p4', 'Leila', 'Boumediene', '+213 555 901 234', 'leila@email.com', 1, '1992-02-18', 'ID-004'),
  p('p5', 'Rachid', 'Ouali', '+213 555 567 890', 'rachid@email.com', 0, '1985-07-30', 'ID-005'),
  p('p6', 'Nadia', 'Cherif', '+213 555 234 567', 'nadia@email.com', 1, '1998-12-10', 'ID-006'),
  p('p7', 'Mohamed', 'Khelifi', '+213 555 678 901', 'mohamed@email.com', 0, '1993-04-25', 'ID-007'),
  p('p8', 'Amira', 'Bensalem', '+213 555 432 109', 'amira@email.com', 1, '1996-09-14', 'ID-008'),
  p('p9', 'Yacine', 'Ferhat', '+213 555 876 543', 'yacine@email.com', 0, '1991-06-08', 'ID-009'),
  p('p10', 'Ines', 'Djemai', '+213 555 210 987', 'ines@email.com', 1, '1994-01-20', 'ID-010'),
  p('p11', 'Tarek', 'Belkacem', '+213 555 654 321', 'tarek@email.com', 0, '1987-10-05', 'ID-011'),
  p('p12', 'Meriem', 'Bouzid', '+213 555 098 765', 'meriem@email.com', 1, '1999-03-15', 'ID-012'),
];

export const members: Member[] = [
  { id: 'm1', personId: 'p1', code: 'M-001', fullName: 'Ahmed Benali', phone: '+213 555 123 456', email: 'ahmed@email.com', subscriptionStatus: 'Active', remainingDays: 45, registeredAt: d(-120) },
  { id: 'm2', personId: 'p2', code: 'M-002', fullName: 'Sarah Mansouri', phone: '+213 555 789 012', email: 'sarah@email.com', subscriptionStatus: 'Active', remainingDays: 120, registeredAt: d(-90) },
  { id: 'm3', personId: 'p3', code: 'M-003', fullName: 'Karim Hadj', phone: '+213 555 345 678', email: 'karim@email.com', subscriptionStatus: 'Last Day', remainingDays: 1, registeredAt: d(-60) },
  { id: 'm4', personId: 'p4', code: 'M-004', fullName: 'Leila Boumediene', phone: '+213 555 901 234', email: 'leila@email.com', subscriptionStatus: 'Expired', remainingDays: 0, registeredAt: d(-200) },
  { id: 'm5', personId: 'p5', code: 'M-005', fullName: 'Rachid Ouali', phone: '+213 555 567 890', email: 'rachid@email.com', subscriptionStatus: 'Active', remainingDays: 30, registeredAt: d(-30) },
  { id: 'm6', personId: 'p6', code: 'M-006', fullName: 'Nadia Cherif', phone: '+213 555 234 567', email: 'nadia@email.com', subscriptionStatus: 'Active', remainingDays: 90, registeredAt: d(-45) },
  { id: 'm7', personId: 'p7', code: 'M-007', fullName: 'Mohamed Khelifi', phone: '+213 555 678 901', email: 'mohamed@email.com', subscriptionStatus: 'Active', remainingDays: 60, registeredAt: d(-100) },
  { id: 'm8', personId: 'p8', code: 'M-008', fullName: 'Amira Bensalem', phone: '+213 555 432 109', email: 'amira@email.com', subscriptionStatus: 'Expired', remainingDays: 0, registeredAt: d(-180) },
  { id: 'm9', personId: 'p9', code: 'M-009', fullName: 'Yacine Ferhat', phone: '+213 555 876 543', email: 'yacine@email.com', subscriptionStatus: 'Active', remainingDays: 15, registeredAt: d(-15) },
  { id: 'm10', personId: 'p10', code: 'M-010', fullName: 'Ines Djemai', phone: '+213 555 210 987', email: 'ines@email.com', subscriptionStatus: 'Active', remainingDays: 75, registeredAt: d(-80) },
  { id: 'm11', personId: 'p11', code: 'M-011', fullName: 'Tarek Belkacem', phone: '+213 555 654 321', email: 'tarek@email.com', subscriptionStatus: 'Active', remainingDays: 180, registeredAt: d(-50) },
  { id: 'm12', personId: 'p12', code: 'M-012', fullName: 'Meriem Bouzid', phone: '+213 555 098 765', email: 'meriem@email.com', subscriptionStatus: 'Active', remainingDays: 365, registeredAt: d(-10) },
];

export const subscriptionPlans: SubscriptionPlan[] = [
  { id: 'sp1', name: 'Basic Monthly', description: 'Access to gym equipment only', durationDays: 30, sessions: 30, price: 5000, discount: 0, finalPrice: 5000, status: 'Active' },
  { id: 'sp2', name: 'Standard Monthly', description: 'Full access including classes', durationDays: 30, sessions: 30, price: 8000, discount: 500, finalPrice: 7500, status: 'Active' },
  { id: 'sp3', name: 'Premium Monthly', description: 'Full access + personal trainer', durationDays: 30, sessions: 30, price: 12000, discount: 1000, finalPrice: 11000, status: 'Active' },
  { id: 'sp4', name: 'Basic Quarterly', description: '3 months equipment access', durationDays: 90, sessions: 90, price: 13500, discount: 1500, finalPrice: 12000, status: 'Active' },
  { id: 'sp5', name: 'Premium Annual', description: 'Best value full access yearly', durationDays: 365, sessions: 365, price: 48000, discount: 8000, finalPrice: 40000, status: 'Active' },
  { id: 'sp6', name: 'Student Plan', description: 'Discounted for students', durationDays: 30, sessions: 20, price: 3500, discount: 0, finalPrice: 3500, status: 'Active' },
  { id: 'sp7', name: '10 Sessions Card', description: 'Flexible 10 visit pass', durationDays: 60, sessions: 10, price: 4000, discount: 0, finalPrice: 4000, status: 'Active' },
  { id: 'sp8', name: 'VIP Gold', description: 'Everything included + spa + pool', durationDays: 365, sessions: 365, price: 96000, discount: 12000, finalPrice: 84000, status: 'Active' },
];

export const subscriptions: Subscription[] = [
  { id: 's1', memberId: 'm1', planId: 'sp1', planName: 'Basic Monthly', startDate: d(-90), endDate: d(45), status: 'Active', remainingDays: 45, price: 5000 },
  { id: 's2', memberId: 'm2', planId: 'sp3', planName: 'Premium Monthly', startDate: d(-60), endDate: d(120), status: 'Active', remainingDays: 120, price: 11000 },
  { id: 's3', memberId: 'm3', planId: 'sp1', planName: 'Basic Monthly', startDate: d(-29), endDate: d(1), status: 'Last Day', remainingDays: 1, price: 5000 },
  { id: 's4', memberId: 'm4', planId: 'sp4', planName: 'Basic Quarterly', startDate: d(-200), endDate: d(-110), status: 'Expired', remainingDays: 0, price: 12000 },
  { id: 's5', memberId: 'm5', planId: 'sp2', planName: 'Standard Monthly', startDate: d(-30), endDate: d(30), status: 'Active', remainingDays: 30, price: 7500 },
  { id: 's6', memberId: 'm6', planId: 'sp5', planName: 'Premium Annual', startDate: d(-45), endDate: d(90), status: 'Active', remainingDays: 90, price: 40000 },
  { id: 's7', memberId: 'm7', planId: 'sp3', planName: 'Premium Monthly', startDate: d(-100), endDate: d(60), status: 'Active', remainingDays: 60, price: 11000 },
  { id: 's8', memberId: 'm8', planId: 'sp9', planName: 'Student Plan', startDate: d(-210), endDate: d(-180), status: 'Expired', remainingDays: 0, price: 3500 },
  { id: 's9', memberId: 'm9', planId: 'sp7', planName: '10 Sessions Card', startDate: d(-15), endDate: d(15), status: 'Active', remainingDays: 15, price: 4000 },
  { id: 's10', memberId: 'm10', planId: 'sp2', planName: 'Standard Monthly', startDate: d(-80), endDate: d(75), status: 'Active', remainingDays: 75, price: 7500 },
  { id: 's11', memberId: 'm11', planId: 'sp5', planName: 'Premium Annual', startDate: d(-50), endDate: d(180), status: 'Active', remainingDays: 180, price: 40000 },
  { id: 's12', memberId: 'm12', planId: 'sp8', planName: 'VIP Gold', startDate: d(-10), endDate: d(365), status: 'Active', remainingDays: 365, price: 84000 },
];

export const employees: Employee[] = [
  { id: 'e1', fullName: 'Hassan Rahmani', phone: '+213 555 111 222', email: 'hassan@gym.com', roleId: 'er1', roleName: 'Manager', status: 'Active', registeredAt: d(-365) },
  { id: 'e2', fullName: 'Fatima Zidane', phone: '+213 555 333 444', email: 'fatima@gym.com', roleId: 'er2', roleName: 'Receptionist', status: 'Active', registeredAt: d(-200) },
  { id: 'e3', fullName: 'Sami Boudiaf', phone: '+213 555 555 666', email: 'sami@gym.com', roleId: 'er3', roleName: 'Trainer', status: 'Active', registeredAt: d(-150) },
  { id: 'e4', fullName: 'Nora Kacem', phone: '+213 555 777 888', email: 'nora@gym.com', roleId: 'er2', roleName: 'Receptionist', status: 'Active', registeredAt: d(-100) },
  { id: 'e5', fullName: 'Lamine Ouahab', phone: '+213 555 999 000', email: 'lamine@gym.com', roleId: 'er4', roleName: 'Cleaner', status: 'Inactive', registeredAt: d(-300) },
  { id: 'e6', fullName: 'Djamila Saidi', phone: '+213 555 222 333', email: 'djamila@gym.com', roleId: 'er1', roleName: 'Manager', status: 'Active', registeredAt: d(-180) },
];

export const employeeRoles: EmployeeRole[] = [
  { id: 'er1', name: 'Manager', description: 'Oversees gym operations', status: 'Active', employeeCount: 2 },
  { id: 'er2', name: 'Receptionist', description: 'Front desk and member check-in', status: 'Active', employeeCount: 2 },
  { id: 'er3', name: 'Trainer', description: 'Personal training and classes', status: 'Active', employeeCount: 1 },
  { id: 'er4', name: 'Cleaner', description: 'Cleaning and maintenance', status: 'Active', employeeCount: 1 },
  { id: 'er5', name: 'Security', description: 'Gym security and access control', status: 'Active', employeeCount: 0 },
];

export const coaches: Coach[] = [
  { id: 'c1', fullName: 'Sami Boudiaf', specialization: 'Bodybuilding', phone: '+213 555 555 666', email: 'sami@gym.com', status: 'Active' },
  { id: 'c2', fullName: 'Ines Mekki', specialization: 'Yoga', phone: '+213 555 444 555', email: 'ines@gym.com', status: 'Active' },
  { id: 'c3', fullName: 'Rabeh Ghozali', specialization: 'CrossFit', phone: '+213 555 666 777', email: 'rabeh@gym.com', status: 'Active' },
  { id: 'c4', fullName: 'Lydia Boukhadra', specialization: 'Zumba', phone: '+213 555 888 999', email: 'lydia@gym.com', status: 'Active' },
  { id: 'c5', fullName: 'Farid Meftah', specialization: 'Boxing', phone: '+213 555 111 333', email: 'farid@gym.com', status: 'Inactive' },
  { id: 'c6', fullName: 'Soraya Lounis', specialization: 'Pilates', phone: '+213 555 222 444', email: 'soraya@gym.com', status: 'Active' },
];

export const users: User[] = [
  { id: 'u1', username: 'hassan_admin', employeeId: 'e1', employeeName: 'Hassan Rahmani', roleId: 'ur1', roleName: 'Admin', status: 'Active', lastLogin: d(-1) },
  { id: 'u2', username: 'fatima_rec', employeeId: 'e2', employeeName: 'Fatima Zidane', roleId: 'ur2', roleName: 'Staff', status: 'Active', lastLogin: d(0) },
  { id: 'u3', username: 'sami_trainer', employeeId: 'e3', employeeName: 'Sami Boudiaf', roleId: 'ur3', roleName: 'Trainer', status: 'Active', lastLogin: d(-2) },
  { id: 'u4', username: 'nora_reception', employeeId: 'e4', employeeName: 'Nora Kacem', roleId: 'ur2', roleName: 'Staff', status: 'Active', lastLogin: d(0) },
  { id: 'u5', username: 'djamila_mgr', employeeId: 'e6', employeeName: 'Djamila Saidi', roleId: 'ur1', roleName: 'Admin', status: 'Active', lastLogin: d(-7) },
];

export const userRoles: UserRole[] = [
  { id: 'ur1', name: 'Admin', description: 'Full system access' },
  { id: 'ur2', name: 'Staff', description: 'Daily operations access' },
  { id: 'ur3', name: 'Trainer', description: 'Training and member management' },
  { id: 'ur4', name: 'Viewer', description: 'Read-only access' },
];

export const permissions: Permission[] = [
  { id: 'perm1', key: 'members.view', name: 'View Members', description: 'Can view member list', category: 'Members' },
  { id: 'perm2', key: 'members.create', name: 'Create Members', description: 'Can add new members', category: 'Members' },
  { id: 'perm3', key: 'members.edit', name: 'Edit Members', description: 'Can edit member details', category: 'Members' },
  { id: 'perm4', key: 'members.delete', name: 'Delete Members', description: 'Can delete members', category: 'Members' },
  { id: 'perm5', key: 'subscriptions.view', name: 'View Subscriptions', description: 'Can view subscriptions', category: 'Subscriptions' },
  { id: 'perm6', key: 'subscriptions.create', name: 'Create Subscriptions', description: 'Can create subscriptions', category: 'Subscriptions' },
  { id: 'perm7', key: 'subscriptions.edit', name: 'Edit Subscriptions', description: 'Can edit subscriptions', category: 'Subscriptions' },
  { id: 'perm8', key: 'employees.view', name: 'View Employees', description: 'Can view employees', category: 'Employees' },
  { id: 'perm9', key: 'employees.create', name: 'Create Employees', description: 'Can add employees', category: 'Employees' },
  { id: 'perm10', key: 'employees.edit', name: 'Edit Employees', description: 'Can edit employees', category: 'Employees' },
  { id: 'perm11', key: 'products.view', name: 'View Products', description: 'Can view products', category: 'Products' },
  { id: 'perm12', key: 'products.create', name: 'Create Products', description: 'Can add products', category: 'Products' },
  { id: 'perm13', key: 'products.edit', name: 'Edit Products', description: 'Can edit products', category: 'Products' },
  { id: 'perm14', key: 'sales.create', name: 'Create Sales', description: 'Can process sales', category: 'Sales' },
  { id: 'perm15', key: 'reports.view', name: 'View Reports', description: 'Can view reports', category: 'Reports' },
  { id: 'perm16', key: 'settings.edit', name: 'Edit Settings', description: 'Can change settings', category: 'Settings' },
  { id: 'perm17', key: 'users.manage', name: 'Manage Users', description: 'Can manage users', category: 'Users' },
  { id: 'perm18', key: 'rfid.manage', name: 'Manage RFID', description: 'Can manage RFID cards', category: 'RFID' },
  { id: 'perm19', key: 'attendance.view', name: 'View Attendance', description: 'Can view attendance', category: 'Attendance' },
  { id: 'perm20', key: 'inventory.manage', name: 'Manage Inventory', description: 'Can manage inventory', category: 'Inventory' },
];

export const rfidCards: RfidCard[] = [
  { id: 'rf1', code: 'RF-001-A2B3', memberId: 'm1', memberName: 'Ahmed Benali', status: 'Active', assignedAt: d(-90), lastAccess: d(0) },
  { id: 'rf2', code: 'RF-002-C4D5', memberId: 'm2', memberName: 'Sarah Mansouri', status: 'Active', assignedAt: d(-85), lastAccess: d(-1) },
  { id: 'rf3', code: 'RF-003-E6F7', memberId: 'm3', memberName: 'Karim Hadj', status: 'Active', assignedAt: d(-60), lastAccess: d(0) },
  { id: 'rf4', code: 'RF-004-G8H9', memberId: 'm5', memberName: 'Rachid Ouali', status: 'Active', assignedAt: d(-30), lastAccess: d(-2) },
  { id: 'rf5', code: 'RF-005-I1J2', memberId: 'm6', memberName: 'Nadia Cherif', status: 'Active', assignedAt: d(-45), lastAccess: d(-1) },
  { id: 'rf6', code: 'RF-006-K3L4', memberId: 'm7', memberName: 'Mohamed Khelifi', status: 'Active', assignedAt: d(-95), lastAccess: d(0) },
  { id: 'rf7', code: 'RF-007-M5N6', memberId: 'm10', memberName: 'Ines Djemai', status: 'Active', assignedAt: d(-75), lastAccess: d(-3) },
  { id: 'rf8', code: 'RF-008-O7P8', status: 'Inactive' },
  { id: 'rf9', code: 'RF-009-Q9R1', memberId: 'm9', memberName: 'Yacine Ferhat', status: 'Active', assignedAt: d(-12), lastAccess: d(0) },
  { id: 'rf10', code: 'RF-010-S2T3', status: 'Inactive' },
];

export const attendanceLogs: AttendanceLog[] = [
  { id: 'a1', memberId: 'm1', memberName: 'Ahmed Benali', rfidCode: 'RF-001-A2B3', type: 'Entry', timestamp: d(0), status: 'Granted' },
  { id: 'a2', memberId: 'm1', memberName: 'Ahmed Benali', rfidCode: 'RF-001-A2B3', type: 'Exit', timestamp: d(0), status: 'Granted' },
  { id: 'a3', memberId: 'm2', memberName: 'Sarah Mansouri', rfidCode: 'RF-002-C4D5', type: 'Entry', timestamp: d(0), status: 'Granted' },
  { id: 'a4', memberId: 'm3', memberName: 'Karim Hadj', rfidCode: 'RF-003-E6F7', type: 'Entry', timestamp: d(0), status: 'Granted' },
  { id: 'a5', memberId: 'm6', memberName: 'Nadia Cherif', rfidCode: 'RF-005-I1J2', type: 'Entry', timestamp: d(0), status: 'Granted' },
  { id: 'a6', memberId: 'm7', memberName: 'Mohamed Khelifi', rfidCode: 'RF-006-K3L4', type: 'Entry', timestamp: d(0), status: 'Granted' },
  { id: 'a7', memberId: 'm5', memberName: 'Rachid Ouali', rfidCode: 'RF-004-G8H9', type: 'Entry', timestamp: d(-1), status: 'Granted' },
  { id: 'a8', memberId: 'm5', memberName: 'Rachid Ouali', rfidCode: 'RF-004-G8H9', type: 'Exit', timestamp: d(-1), status: 'Granted' },
  { id: 'a9', memberId: 'm9', memberName: 'Yacine Ferhat', rfidCode: 'RF-009-Q9R1', type: 'Entry', timestamp: d(0), status: 'Granted' },
  { id: 'a10', memberId: 'm4', memberName: 'Leila Boumediene', rfidCode: 'RF-UNKNOWN', type: 'Entry', timestamp: d(-1), status: 'Denied', rejectionReason: 'Expired Subscription' },
  { id: 'a11', memberId: 'm8', memberName: 'Amira Bensalem', rfidCode: 'RF-UNKNOWN', type: 'Entry', timestamp: d(-2), status: 'Denied', rejectionReason: 'Expired Subscription' },
  { id: 'a12', memberId: 'm10', memberName: 'Ines Djemai', rfidCode: 'RF-007-M5N6', type: 'Entry', timestamp: d(-1), status: 'Granted' },
  { id: 'a13', memberId: 'm10', memberName: 'Ines Djemai', rfidCode: 'RF-007-M5N6', type: 'Exit', timestamp: d(-1), status: 'Granted' },
  { id: 'a14', memberId: 'm2', memberName: 'Sarah Mansouri', rfidCode: 'RF-002-C4D5', type: 'Exit', timestamp: d(0), status: 'Granted' },
  { id: 'a15', memberId: 'm9', memberName: 'Yacine Ferhat', rfidCode: 'RF-009-Q9R1', type: 'Exit', timestamp: d(0), status: 'Granted' },
];

export const productCategories: ProductCategory[] = [
  { id: 'pc1', name: 'Sports Drinks', description: 'Energy drinks and hydration' },
  { id: 'pc2', name: 'Protein Supplements', description: 'Whey protein and bars' },
  { id: 'pc3', name: 'Vitamins', description: 'Vitamins and minerals' },
  { id: 'pc4', name: 'Apparel', description: 'Gym clothing and accessories' },
  { id: 'pc5', name: 'Equipment', description: 'Small fitness equipment' },
];

export const products: Product[] = [
  { id: 'pr1', name: 'Whey Protein Chocolate', categoryId: 'pc2', categoryName: 'Protein Supplements', purchasePrice: 2000, salePrice: 3500, profitMargin: 75, quantity: 45, stockStatus: 'In Stock' },
  { id: 'pr2', name: 'Isotonic Drink 500ml', categoryId: 'pc1', categoryName: 'Sports Drinks', purchasePrice: 80, salePrice: 150, profitMargin: 87.5, quantity: 200, stockStatus: 'In Stock' },
  { id: 'pr3', name: 'Vitamin B12 Complex', categoryId: 'pc3', categoryName: 'Vitamins', purchasePrice: 800, salePrice: 1500, profitMargin: 87.5, quantity: 5, stockStatus: 'Low Stock' },
  { id: 'pr4', name: 'Gym Tank Top', categoryId: 'pc4', categoryName: 'Apparel', purchasePrice: 500, salePrice: 1200, profitMargin: 140, quantity: 30, stockStatus: 'In Stock' },
  { id: 'pr5', name: 'Resistance Bands Set', categoryId: 'pc5', categoryName: 'Equipment', purchasePrice: 300, salePrice: 800, profitMargin: 166.7, quantity: 15, stockStatus: 'In Stock' },
  { id: 'pr6', name: 'Whey Protein Vanilla', categoryId: 'pc2', categoryName: 'Protein Supplements', purchasePrice: 2000, salePrice: 3500, profitMargin: 75, quantity: 0, stockStatus: 'Out of Stock' },
  { id: 'pr7', name: 'Energy Gel Pack', categoryId: 'pc1', categoryName: 'Sports Drinks', purchasePrice: 300, salePrice: 600, profitMargin: 100, quantity: 3, stockStatus: 'Low Stock' },
  { id: 'pr8', name: 'Yoga Mat Premium', categoryId: 'pc5', categoryName: 'Equipment', purchasePrice: 800, salePrice: 2000, profitMargin: 150, quantity: 10, stockStatus: 'In Stock' },
  { id: 'pr9', name: 'Gym Shorts', categoryId: 'pc4', categoryName: 'Apparel', purchasePrice: 600, salePrice: 1500, profitMargin: 150, quantity: 20, stockStatus: 'In Stock' },
  { id: 'pr10', name: 'Weight Lifting Gloves', categoryId: 'pc5', categoryName: 'Equipment', purchasePrice: 400, salePrice: 1000, profitMargin: 150, quantity: 2, stockStatus: 'Low Stock' },
];

export const stockMovements: StockMovement[] = [
  { id: 'sm1', productId: 'pr1', productName: 'Whey Protein Chocolate', type: 'In', quantity: 50, previousStock: 0, newStock: 50, date: d(-30), note: 'Initial stock' },
  { id: 'sm2', productId: 'pr1', productName: 'Whey Protein Chocolate', type: 'Out', quantity: 5, previousStock: 50, newStock: 45, date: d(-5), note: 'Sale' },
  { id: 'sm3', productId: 'pr3', productName: 'Vitamin B12 Complex', type: 'In', quantity: 10, previousStock: 0, newStock: 10, date: d(-60), note: 'Initial stock' },
  { id: 'sm4', productId: 'pr3', productName: 'Vitamin B12 Complex', type: 'Out', quantity: 5, previousStock: 10, newStock: 5, date: d(-10), note: 'Sale' },
  { id: 'sm5', productId: 'pr6', productName: 'Whey Protein Vanilla', type: 'Out', quantity: 20, previousStock: 20, newStock: 0, date: d(-3), note: 'Sold out' },
];

export const purchases: Purchase[] = [
  { id: 'pu1', items: [{ productId: 'pr1', productName: 'Whey Protein Chocolate', quantity: 50, unitPrice: 2000, total: 100000 }], total: 100000, date: d(-30), status: 'Completed' },
  { id: 'pu2', items: [{ productId: 'pr2', productName: 'Isotonic Drink 500ml', quantity: 200, unitPrice: 80, total: 16000 }], total: 16000, date: d(-15), status: 'Completed' },
  { id: 'pu3', items: [{ productId: 'pr8', productName: 'Yoga Mat Premium', quantity: 15, unitPrice: 800, total: 12000 }, { productId: 'pr5', productName: 'Resistance Bands Set', quantity: 30, unitPrice: 300, total: 9000 }], total: 21000, date: d(-7), status: 'Completed' },
];

export const sales: Sale[] = [
  { id: 'sa1', items: [{ productId: 'pr1', productName: 'Whey Protein Chocolate', quantity: 2, unitPrice: 3500, total: 7000 }], discount: 0, total: 7000, paymentMethod: 'Cash', status: 'Completed', date: d(-5) },
  { id: 'sa2', items: [{ productId: 'pr2', productName: 'Isotonic Drink 500ml', quantity: 3, unitPrice: 150, total: 450 }], discount: 0, total: 450, paymentMethod: 'Card', status: 'Completed', date: d(-3) },
  { id: 'sa3', items: [{ productId: 'pr4', productName: 'Gym Tank Top', quantity: 1, unitPrice: 1200, total: 1200 }, { productId: 'pr9', productName: 'Gym Shorts', quantity: 1, unitPrice: 1500, total: 1500 }], discount: 200, total: 2500, paymentMethod: 'Cash', status: 'Completed', date: d(-2) },
];

export const invoices: Invoice[] = [
  { id: 'i1', number: 'INV-001', memberId: 'm1', memberName: 'Ahmed Benali', items: [{ description: 'Basic Monthly Subscription', quantity: 1, unitPrice: 5000, total: 5000 }], subtotal: 5000, tax: 0, total: 5000, status: 'Paid', date: d(-90), dueDate: d(-60) },
  { id: 'i2', number: 'INV-002', memberId: 'm2', memberName: 'Sarah Mansouri', items: [{ description: 'Premium Monthly Subscription', quantity: 1, unitPrice: 11000, total: 11000 }], subtotal: 11000, tax: 0, total: 11000, status: 'Paid', date: d(-60), dueDate: d(-30) },
  { id: 'i3', number: 'INV-003', memberId: 'm5', memberName: 'Rachid Ouali', items: [{ description: 'Standard Monthly Subscription', quantity: 1, unitPrice: 7500, total: 7500 }], subtotal: 7500, tax: 0, total: 7500, status: 'Unpaid', date: d(-30), dueDate: d(15) },
  { id: 'i4', number: 'INV-004', items: [{ description: 'Whey Protein Chocolate x2', quantity: 2, unitPrice: 3500, total: 7000 }], subtotal: 7000, tax: 0, total: 7000, status: 'Paid', date: d(-5), dueDate: d(-5) },
  { id: 'i5', number: 'INV-005', items: [{ description: 'Gym Tank Top', quantity: 1, unitPrice: 1200, total: 1200 }, { description: 'Gym Shorts', quantity: 1, unitPrice: 1500, total: 1500 }], subtotal: 2700, tax: 0, total: 2500, status: 'Paid', date: d(-2), dueDate: d(-2) },
];

export const payments: Payment[] = [
  { id: 'pay1', amount: 5000, method: 'Cash', status: 'Completed', date: d(-90), reference: 'REC-001', relatedId: 'i1', relatedType: 'Invoice' },
  { id: 'pay2', amount: 11000, method: 'Card', status: 'Completed', date: d(-60), reference: 'REC-002', relatedId: 'i2', relatedType: 'Invoice' },
  { id: 'pay3', amount: 7000, method: 'Cash', status: 'Completed', date: d(-5), reference: 'REC-003', relatedId: 'i4', relatedType: 'Invoice' },
  { id: 'pay4', amount: 2500, method: 'Cash', status: 'Completed', date: d(-2), reference: 'REC-004', relatedId: 'i5', relatedType: 'Invoice' },
];

export const notifications = [
  { id: 'n1', title: 'New Member', message: 'Meriem Bouzid registered', type: 'success' as const },
  { id: 'n2', title: 'Expiring Subscription', message: 'Karim Hadj subscription ends today', type: 'warning' as const },
  { id: 'n3', title: 'Low Stock', message: 'Vitamin B12 Complex is low', type: 'warning' as const },
  { id: 'n4', title: 'Failed Access', message: 'Invalid RFID attempt by unknown card', type: 'error' as const },
  { id: 'n5', title: 'Expired Subscription', message: 'Leila Boumediene subscription expired', type: 'error' as const },
];
