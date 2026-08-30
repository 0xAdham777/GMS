import { useApp } from '../../context/AppContext';
import { revenueChartData, memberGrowthData } from '../../data/mockData';
import {
  LineChart, Line, BarChart, Bar, XAxis, YAxis, CartesianGrid,
  Tooltip, Legend, ResponsiveContainer,
} from 'recharts';
import {
  Users, UserCheck, UserX, Clock, UserPlus, Briefcase,
  Award, Shield, Activity, Dumbbell, DollarSign, TrendingUp,
  Package, AlertTriangle, RefreshCw,
} from 'lucide-react';
import { toast } from 'sonner';

interface StatCardProps {
  label: string;
  value: string | number;
  icon: React.ElementType;
  iconBg: string;
  iconColor: string;
  trend?: string;
  trendUp?: boolean;
}

function StatCard({ label, value, icon: Icon, iconBg, iconColor, trend, trendUp }: StatCardProps) {
  return (
    <div className="bg-card border border-border rounded-xl p-5 flex items-start gap-4 hover:shadow-md transition-shadow">
      <div className={`${iconBg} rounded-xl p-3 shrink-0`}>
        <Icon className={`w-5 h-5 ${iconColor}`} />
      </div>
      <div className="min-w-0">
        <div className="text-2xl font-extrabold text-foreground leading-none mb-1" style={{ fontFamily: 'Nunito, sans-serif' }}>
          {value}
        </div>
        <div className="text-xs text-muted-foreground font-medium truncate">{label}</div>
        {trend && (
          <div className={`text-xs mt-1 font-semibold ${trendUp ? 'text-emerald-500' : 'text-red-500'}`}>
            {trendUp ? '▲' : '▼'} {trend}
          </div>
        )}
      </div>
    </div>
  );
}

const CustomTooltip = ({ active, payload, label }: any) => {
  if (!active || !payload?.length) return null;
  return (
    <div className="bg-popover border border-border rounded-xl p-3 shadow-xl text-sm">
      <div className="font-semibold mb-2 text-foreground">{label}</div>
      {payload.map((p: any) => (
        <div key={p.dataKey} className="flex items-center gap-2">
          <span className="w-2.5 h-2.5 rounded-full shrink-0" style={{ backgroundColor: p.color }} />
          <span className="text-muted-foreground">{p.name}:</span>
          <span className="font-semibold text-foreground">
            {p.name?.toLowerCase().includes('revenue') || p.name?.toLowerCase().includes('expenses')
              ? `$${p.value.toLocaleString()}`
              : p.value}
          </span>
        </div>
      ))}
    </div>
  );
};

export function Dashboard() {
  const { members, employees, coaches, users, products, attendance, invoices, refreshAll, t } = useApp();

  const activeMembers = members.filter(m => m.status === 'Active').length;
  const expiredMembers = members.filter(m => m.status === 'Expired').length;
  const lastDayMembers = members.filter(m => m.status === 'Last Day').length;
  const todayAttendance = attendance.filter(a => a.date === '2026-08-02').length;
  const currentInGym = attendance.filter(a => a.date === '2026-08-02' && !a.checkOut).length;
  const todaySales = invoices.filter(inv => inv.issuedDate === '2026-08-02' && inv.status === 'Paid')
    .reduce((sum, inv) => sum + inv.total, 0);
  const monthlyRevenue = revenueChartData[revenueChartData.length - 1].revenue;
  const inventoryValue = products.reduce((sum, p) => sum + p.stock * p.cost, 0);
  const lowStockCount = products.filter(p => p.stock < p.minStock).length;

  const newMembersThisMonth = memberGrowthData[memberGrowthData.length - 1].newMembers;

  const handleRefresh = () => {
    refreshAll();
    toast.success(t('dash.refreshToast'), { description: t('dash.refreshDesc') });
  };

  return (
    <div className="space-y-6">
      {/* Heading */}
      <div className="flex items-center justify-between">
        <div>
          <h2 style={{ fontFamily: 'Nunito, sans-serif' }}>{t('dash.welcome')}</h2>
          <p className="text-muted-foreground text-sm mt-0.5">{t('dash.subtitle')}</p>
        </div>
        <button
          onClick={handleRefresh}
          className="flex items-center gap-2 px-4 py-2 bg-primary text-primary-foreground rounded-lg hover:bg-primary/90 transition-colors text-sm font-medium"
        >
          <RefreshCw className="w-4 h-4" />
          {t('dash.refresh')}
        </button>
      </div>

      {/* Stat cards row 1 */}
      <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
        <StatCard label={t('dash.totalMembers')} value={members.length} icon={Users} iconBg="bg-blue-100 dark:bg-blue-900/30" iconColor="text-blue-600 dark:text-blue-400" trend={t('dash.trendThisMonth')} trendUp />
   
        <StatCard label={t('dash.expired')} value={expiredMembers} icon={UserX} iconBg="bg-red-100 dark:bg-red-900/30" iconColor="text-red-500 dark:text-red-400" />
        <StatCard label={t('dash.lastDay')} value={lastDayMembers} icon={Clock} iconBg="bg-amber-100 dark:bg-amber-900/30" iconColor="text-amber-600 dark:text-amber-400" />
      </div>

      {/* Stat cards row 2 */}
      <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
        <StatCard label={t('dash.todayAttendance')} value={todayAttendance} icon={Clock} iconBg="bg-amber-100 dark:bg-amber-900/30" iconColor="text-amber-600 dark:text-amber-400" />
        <StatCard label={t('dash.currentlyInGym')} value={currentInGym} icon={Activity} iconBg="bg-emerald-100 dark:bg-emerald-900/30" iconColor="text-emerald-600 dark:text-emerald-400" />
        <StatCard label={t('dash.todaySales')} value={`$${todaySales.toLocaleString()}`} icon={DollarSign} iconBg="bg-violet-100 dark:bg-violet-900/30" iconColor="text-violet-600 dark:text-violet-400" />
      </div>

      

      {/* Charts */}
      <div className="grid grid-cols-1 xl:grid-cols-2 gap-6">
        {/* Revenue chart */}
        <div className="bg-card border border-border rounded-xl p-5">
          <div className="mb-4">
            <h3 style={{ fontFamily: 'Nunito, sans-serif' }}>{t('dash.revenueTitle')}</h3>
            <p className="text-sm text-muted-foreground mt-0.5">{t('dash.revenueSub')}</p>
          </div>
          <ResponsiveContainer width="100%" height={280}>
            <LineChart data={revenueChartData} margin={{ top: 5, right: 5, left: -10, bottom: 5 }}>
              <CartesianGrid strokeDasharray="3 3" className="stroke-border" />
              <XAxis dataKey="month" tick={{ fontSize: 11, fill: 'var(--color-muted-foreground)' }} tickLine={false} axisLine={false} />
              <YAxis tick={{ fontSize: 11, fill: 'var(--color-muted-foreground)' }} tickLine={false} axisLine={false} tickFormatter={v => `$${(v / 1000).toFixed(0)}k`} />
              <Tooltip content={<CustomTooltip />} />
              <Legend wrapperStyle={{ fontSize: 12 }} />
              <Line type="monotone" dataKey="revenue" name={t('dash.revenue')} stroke="#2563eb" strokeWidth={2.5} dot={false} activeDot={{ r: 5 }} />
              <Line type="monotone" dataKey="expenses" name={t('dash.expenses')} stroke="#06b6d4" strokeWidth={2} strokeDasharray="4 2" dot={false} activeDot={{ r: 4 }} />
            </LineChart>
          </ResponsiveContainer>
        </div>

        {/* Member growth chart */}
        <div className="bg-card border border-border rounded-xl p-5">
          <div className="mb-4">
            <h3 style={{ fontFamily: 'Nunito, sans-serif' }}>{t('dash.growthTitle')}</h3>
            <p className="text-sm text-muted-foreground mt-0.5">{t('dash.growthSub')}</p>
          </div>
          <ResponsiveContainer width="100%" height={280}>
            <BarChart data={memberGrowthData} margin={{ top: 5, right: 5, left: -10, bottom: 5 }} barGap={2}>
              <CartesianGrid strokeDasharray="3 3" className="stroke-border" />
              <XAxis dataKey="month" tick={{ fontSize: 11, fill: 'var(--color-muted-foreground)' }} tickLine={false} axisLine={false} />
              <YAxis tick={{ fontSize: 11, fill: 'var(--color-muted-foreground)' }} tickLine={false} axisLine={false} />
              <Tooltip content={<CustomTooltip />} />
              <Legend wrapperStyle={{ fontSize: 12 }} />
              <Bar dataKey="newMembers" name={t('dash.newMembersLegend')} fill="#2563eb" radius={[3, 3, 0, 0]} />
              <Bar dataKey="churned" name={t('dash.churned')} fill="#ef4444" radius={[3, 3, 0, 0]} opacity={0.7} />
            </BarChart>
          </ResponsiveContainer>
        </div>
      </div>

      {/* Bottom row */}
      
    </div>
  );
}
