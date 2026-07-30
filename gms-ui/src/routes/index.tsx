import { lazy, Suspense } from 'react';
import { createBrowserRouter, Navigate } from 'react-router-dom';
import { AppShell } from '@/components/layout/app-shell';
import { PageTransition } from '@/components/animations/page-transition';
import { Skeleton } from '@/components/common/skeleton';

function LazyPage({ Component }: { Component: React.LazyExoticComponent<React.ComponentType> }) {
  return (
    <Suspense fallback={<div className="space-y-4"><Skeleton className="h-8 w-48" /><Skeleton className="h-64 w-full" /></div>}>
      <PageTransition><Component /></PageTransition>
    </Suspense>
  );
}

function load(path: string) {
  return lazy(() => import(`@/features/${path}/page.tsx`));
}

const routes = [
  { index: true, element: <Navigate to="/login" replace /> },
  { path: 'dashboard', element: <LazyPage Component={load('dashboard')} /> },
  { path: 'persons', element: <LazyPage Component={load('persons')} /> },
  { path: 'persons/add', element: <LazyPage Component={load('persons-add')} /> },
  { path: 'members', element: <LazyPage Component={load('members')} /> },
  { path: 'members/:id', element: <LazyPage Component={load('members')} /> },
  { path: 'subscription-plans', element: <LazyPage Component={load('subscription-plans')} /> },
  { path: 'subscriptions', element: <LazyPage Component={load('subscriptions')} /> },
  { path: 'employees', element: <LazyPage Component={load('employees')} /> },
  { path: 'employees/:id', element: <LazyPage Component={load('employees')} /> },
  { path: 'employee-roles', element: <LazyPage Component={load('employee-roles')} /> },
  { path: 'coaches', element: <LazyPage Component={load('coaches')} /> },
  { path: 'users', element: <LazyPage Component={load('users')} /> },
  { path: 'user-roles', element: <LazyPage Component={load('user-roles')} /> },
  { path: 'permissions', element: <LazyPage Component={load('permissions')} /> },
  { path: 'rfid', element: <LazyPage Component={load('rfid')} /> },
  { path: 'attendance', element: <LazyPage Component={load('attendance')} /> },
  { path: 'product-categories', element: <LazyPage Component={load('product-categories')} /> },
  { path: 'products', element: <LazyPage Component={load('products')} /> },
  { path: 'inventory', element: <LazyPage Component={load('inventory')} /> },
  { path: 'purchases', element: <LazyPage Component={load('purchases')} /> },
  { path: 'sales', element: <LazyPage Component={load('sales')} /> },
  { path: 'invoices', element: <LazyPage Component={load('invoices')} /> },
  { path: 'payments', element: <LazyPage Component={load('payments')} /> },
  { path: 'reports', element: <LazyPage Component={load('reports')} /> },
  { path: 'notifications', element: <LazyPage Component={load('notifications')} /> },
  { path: 'settings', element: <LazyPage Component={load('settings')} /> },
];

export const router = createBrowserRouter([
  { path: '/login', element: <LazyPage Component={load('auth')} /> },
  { element: <AppShell />, children: routes },
]);
