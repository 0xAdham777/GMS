import { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import { motion } from 'framer-motion';
import { Users, UserCheck, UserX, Clock, TrendingUp, DollarSign, Package, AlertTriangle, Dumbbell, Briefcase, UserCog, Activity } from 'lucide-react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { StaggerChildren, FadeUp } from '@/components/animations/stagger';
import { Skeleton } from '@/components/common/skeleton';
import { ErrorState } from '@/components/common/error-state';
import { dashboardStats } from '@/mock-data/services';
import { formatCurrency, formatNumber } from '@/utils/format';
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, LineChart, Line, PieChart, Pie, Cell } from 'recharts';

const revenueData = [
  { month: 'Jan', revenue: 45000 }, { month: 'Feb', revenue: 52000 }, { month: 'Mar', revenue: 48000 },
  { month: 'Apr', revenue: 58000 }, { month: 'May', revenue: 62000 }, { month: 'Jun', revenue: 55000 },
  { month: 'Jul', revenue: 68000 },
];
const memberGrowthData = [
  { month: 'Jan', members: 80 }, { month: 'Feb', members: 95 }, { month: 'Mar', members: 110 },
  { month: 'Apr', members: 125 }, { month: 'May', members: 140 }, { month: 'Jun', members: 155 },
  { month: 'Jul', members: 170 },
];
const subscriptionStatusData = [
  { name: 'Active', value: 8, color: '#10B981' }, { name: 'Last Day', value: 1, color: '#F59E0B' },
  { name: 'Expired', value: 3, color: '#EF4444' },
];
const productSalesData = [
  { name: 'Whey Protein', value: 35 }, { name: 'Drinks', value: 25 },
  { name: 'Apparel', value: 20 }, { name: 'Equipment', value: 15 }, { name: 'Vitamins', value: 5 },
];

export default function DashboardPage() {
  const { t } = useTranslation();
  const [stats, setStats] = useState<Record<string, number>>({});
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(false);

  function load() {
    setLoading(true); setError(false);
    dashboardStats.get().then(setStats).catch(() => setError(true)).finally(() => setLoading(false));
  }
  useEffect(() => { load(); }, []);

  if (error) return <ErrorState onRetry={load} />;

  const kpis = [
    { key: 'totalMembers', label: t('dashboard.totalMembers'), icon: Users, value: stats.totalMembers, color: 'text-accent', bg: 'bg-accent/10' },
    { key: 'activeMembers', label: t('dashboard.activeMembers'), icon: UserCheck, value: stats.activeMembers, color: 'text-success', bg: 'bg-success/10' },
    { key: 'expiredMembers', label: t('dashboard.expiredMembers'), icon: UserX, value: stats.expiredMembers, color: 'text-error', bg: 'bg-error/10' },
    { key: 'lastDayMembers', label: t('dashboard.lastDayMembers'), icon: Clock, value: stats.lastDayMembers, color: 'text-warning', bg: 'bg-warning/10' },
    { key: 'newMembers', label: t('dashboard.newMembers'), icon: TrendingUp, value: stats.newMembers, color: 'text-info', bg: 'bg-info/10' },
    { key: 'totalEmployees', label: t('dashboard.totalEmployees'), icon: Briefcase, value: stats.totalEmployees, color: 'text-accent', bg: 'bg-accent/10' },
    { key: 'totalCoaches', label: t('dashboard.totalCoaches'), icon: Dumbbell, value: stats.totalCoaches, color: 'text-secondary', bg: 'bg-secondary/10' },
    { key: 'totalUsers', label: t('dashboard.totalUsers'), icon: UserCog, value: stats.totalUsers, color: 'text-info', bg: 'bg-info/10' },
    { key: 'todayAttendance', label: t('dashboard.todayAttendance'), icon: Activity, value: stats.todayAttendance, color: 'text-success', bg: 'bg-success/10' },
    { key: 'currentAttendance', label: t('dashboard.currentAttendance'), icon: Users, value: stats.currentAttendance, color: 'text-accent', bg: 'bg-accent/10' },
    { key: 'todaySales', label: t('dashboard.todaySales'), icon: DollarSign, value: formatCurrency(stats.todaySales || 0), color: 'text-success', bg: 'bg-success/10' },
    { key: 'monthlyRevenue', label: t('dashboard.monthlyRevenue'), icon: TrendingUp, value: formatCurrency(stats.monthlyRevenue || 0), color: 'text-accent', bg: 'bg-accent/10' },
    { key: 'inventoryValue', label: t('dashboard.inventoryValue'), icon: Package, value: formatCurrency(stats.inventoryValue || 0), color: 'text-info', bg: 'bg-info/10' },
    { key: 'lowStockProducts', label: t('dashboard.lowStockProducts'), icon: AlertTriangle, value: stats.lowStockProducts, color: 'text-warning', bg: 'bg-warning/10' },
  ];

  return (
    <StaggerChildren className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-text">{t('dashboard.title')}</h1>
          <p className="text-sm text-text-muted">Real-time overview of your gym</p>
        </div>
        <Button variant="outline" size="sm" onClick={load}>Refresh</Button>
      </div>

      <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 xl:grid-cols-7 gap-4">
        {kpis.map((kpi) => (
          <FadeUp key={kpi.key}>
            <motion.div whileHover={{ y: -2 }} className="rounded-lg border border-border bg-surface p-4 shadow-sm">
              <div className="flex items-center gap-2 mb-2">
                <div className={`rounded-md p-1.5 ${kpi.bg}`}><kpi.icon size={16} className={kpi.color} /></div>
                <span className="text-xs text-text-muted truncate">{kpi.label}</span>
              </div>
              {loading ? <Skeleton className="h-6 w-16" /> : <p className="text-xl font-bold text-text">{kpi.value}</p>}
            </motion.div>
          </FadeUp>
        ))}
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        <FadeUp>
          <Card><CardHeader><CardTitle>{t('dashboard.revenueChart')}</CardTitle></CardHeader>
            <CardContent><ResponsiveContainer width="100%" height={300}>
              <LineChart data={revenueData}><CartesianGrid strokeDasharray="3 3" stroke="var(--color-border)" /><XAxis dataKey="month" stroke="var(--color-text-dim)" /><YAxis stroke="var(--color-text-dim)" /><Tooltip /><Line type="monotone" dataKey="revenue" stroke="#0066FF" strokeWidth={2} /></LineChart>
            </ResponsiveContainer></CardContent>
          </Card>
        </FadeUp>
        <FadeUp>
          <Card><CardHeader><CardTitle>{t('dashboard.memberGrowth')}</CardTitle></CardHeader>
            <CardContent><ResponsiveContainer width="100%" height={300}>
              <BarChart data={memberGrowthData}><CartesianGrid strokeDasharray="3 3" stroke="var(--color-border)" /><XAxis dataKey="month" stroke="var(--color-text-dim)" /><YAxis stroke="var(--color-text-dim)" /><Tooltip /><Bar dataKey="members" fill="#0066FF" radius={[4, 4, 0, 0]} /></BarChart>
            </ResponsiveContainer></CardContent>
          </Card>
        </FadeUp>
        <FadeUp>
          <Card><CardHeader><CardTitle>{t('dashboard.subscriptionStatus')}</CardTitle></CardHeader>
            <CardContent><ResponsiveContainer width="100%" height={300}>
              <PieChart><Pie data={subscriptionStatusData} dataKey="value" nameKey="name" cx="50%" cy="50%" outerRadius={100} label>
                {subscriptionStatusData.map((e, i) => <Cell key={i} fill={e.color} />)}</Pie><Tooltip /></PieChart>
            </ResponsiveContainer></CardContent>
          </Card>
        </FadeUp>
        <FadeUp>
          <Card><CardHeader><CardTitle>Product Sales</CardTitle></CardHeader>
            <CardContent><ResponsiveContainer width="100%" height={300}>
              <BarChart data={productSalesData} layout="vertical"><CartesianGrid strokeDasharray="3 3" stroke="var(--color-border)" /><XAxis type="number" stroke="var(--color-text-dim)" /><YAxis dataKey="name" type="category" stroke="var(--color-text-dim)" /><Tooltip /><Bar dataKey="value" fill="#0066FF" radius={[0, 4, 4, 0]} /></BarChart>
            </ResponsiveContainer></CardContent>
          </Card>
        </FadeUp>
      </div>
    </StaggerChildren>
  );
}
