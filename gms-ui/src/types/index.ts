export interface Person {
  id: string;
  firstName: string;
  lastName: string;
  fullName: string;
  phone: string;
  email?: string;
  nationalId?: string;
  dateOfBirth?: string;
  gender: number;
  picturePath?: string;
}

export interface Member {
  id: string; personId: string; code: string; photo?: string;
  fullName: string; phone: string; email: string;
  rfidTag?: string; subscriptionId?: string; subscriptionStatus?: string;
  remainingDays?: number; registeredAt: string;
}

export interface SubscriptionPlan {
  id: string; name: string; description: string; durationDays: number;
  sessions: number; price: number; discount: number; finalPrice: number; status: string;
}

export interface Subscription {
  id: string; memberId: string; planId: string; planName: string;
  startDate: string; endDate: string; status: 'Active' | 'Inactive' | 'Last Day' | 'Expired';
  remainingDays: number; price: number;
}

export interface Employee {
  id: string; fullName: string; phone: string; email: string;
  photo?: string; roleId: string; roleName: string; status: string; registeredAt: string;
}

export interface EmployeeRole {
  id: string; name: string; description: string; status: string; employeeCount: number;
}

export interface Coach {
  id: string; fullName: string; specialization: string; phone: string;
  email: string; photo?: string; status: string;
}

export interface User {
  id: string; username: string; employeeId: string; employeeName: string;
  roleId: string; roleName: string; status: string; lastLogin: string;
}

export interface UserRole {
  id: string; name: string; description: string;
}

export interface Permission {
  id: string; key: string; name: string; description: string; category: string;
}

export interface RfidCard {
  id: string; code: string; memberId?: string; memberName?: string;
  status: 'Active' | 'Inactive'; assignedAt?: string; lastAccess?: string;
}

export interface AttendanceLog {
  id: string; memberId: string; memberName: string; rfidCode: string;
  type: 'Entry' | 'Exit'; timestamp: string; status: 'Granted' | 'Denied';
  rejectionReason?: string;
}

export interface ProductCategory {
  id: string; name: string; description: string;
}

export interface Product {
  id: string; name: string; categoryId: string; categoryName: string;
  image?: string; purchasePrice: number; salePrice: number;
  profitMargin: number; quantity: number; stockStatus: 'In Stock' | 'Low Stock' | 'Out of Stock';
}

export interface StockMovement {
  id: string; productId: string; productName: string; type: 'In' | 'Out';
  quantity: number; previousStock: number; newStock: number;
  date: string; note: string;
}

export interface Purchase {
  id: string; items: PurchaseItem[]; total: number; date: string;
  supplier?: string; status: string;
}

export interface PurchaseItem {
  productId: string; productName: string; quantity: number; unitPrice: number; total: number;
}

export interface Sale {
  id: string; items: SaleItem[]; discount: number; total: number;
  paymentMethod: string; status: string; date: string; memberId?: string;
}

export interface SaleItem {
  productId: string; productName: string; quantity: number;
  unitPrice: number; total: number;
}

export interface Invoice {
  id: string; number: string; memberId?: string; memberName?: string;
  items: InvoiceItem[]; subtotal: number; tax: number; total: number;
  status: 'Paid' | 'Unpaid' | 'Partial'; date: string; dueDate: string;
}

export interface InvoiceItem {
  description: string; quantity: number; unitPrice: number; total: number;
}

export interface Payment {
  id: string; amount: number; method: string; status: string;
  date: string; reference: string; relatedId: string; relatedType: string;
}

export interface Report {
  id: string; name: string; type: string; dateRange: string;
  generatedAt: string; format: string;
}
