import { BrowserRouter, Routes, Route, Navigate } from 'react-router';
import { AppProvider } from './context/AppContext';
import { Layout } from './components/layout/Layout';
import { LoginPage } from './pages/auth';
import { Dashboard } from './pages/overview';
import { MembersPage, PersonsPage, SubscriptionsPage, RFIDPage, AttendancePage } from './pages/members';
import { EmployeesPage, CoachesPage, UsersPage } from './pages/staff';
import { ProductsPage, PurchasesPage, InvoicesPage } from './pages/commerce';
import { ReportsPage, NotificationsPage, SettingsPage } from './pages/system';

export default function App() {
  return (
    <AppProvider>
      <BrowserRouter>
        <Routes>
          <Route path="/" element={<Navigate to="/login" replace />} />
          <Route path="login" element={<LoginPage />} />
          <Route element={<Layout />}>
            <Route path="dashboard" element={<Dashboard />} />
            <Route path="members" element={<MembersPage />} />
            <Route path="persons" element={<PersonsPage />} />
            <Route path="subscriptions" element={<SubscriptionsPage />} />
            <Route path="rfid" element={<RFIDPage />} />
            <Route path="attendance" element={<AttendancePage />} />
            <Route path="employees" element={<EmployeesPage />} />
            <Route path="coaches" element={<CoachesPage />} />
            <Route path="users" element={<UsersPage />} />
            <Route path="products" element={<ProductsPage />} />
            <Route path="purchases" element={<PurchasesPage />} />
            <Route path="invoices" element={<InvoicesPage />} />
            <Route path="reports" element={<ReportsPage />} />
            <Route path="notifications" element={<NotificationsPage />} />
            <Route path="settings" element={<SettingsPage />} />
          </Route>
        </Routes>
      </BrowserRouter>
    </AppProvider>
  );
}
