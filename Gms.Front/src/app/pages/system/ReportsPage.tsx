import { useState } from 'react';
import { useApp } from '../../context/AppContext';
import { revenueChartData, memberGrowthData } from '../../data/mockData';
import {
  LineChart, Line, BarChart, Bar, PieChart, Pie, Cell,
  XAxis, YAxis, CartesianGrid, Tooltip, Legend, ResponsiveContainer,
} from 'recharts';
import { Download, FileSpreadsheet } from 'lucide-react';
import { toast } from 'sonner';

const attendanceMonthly = [
  { month: 'Sep 25', visits: 840 }, { month: 'Oct 25', visits: 910 }, { month: 'Nov 25', visits: 880 },
  { month: 'Dec 25', visits: 760 }, { month: 'Jan 26', visits: 1100 }, { month: 'Feb 26', visits: 1050 },
  { month: 'Mar 26', visits: 1200 }, { month: 'Apr 26', visits: 1180 }, { month: 'May 26', visits: 1350 },
  { month: 'Jun 26', visits: 1420 }, { month: 'Jul 26', visits: 1390 }, { month: 'Aug 26', visits: 520 },
];

const memberStatusData = [
  { name: 'Active', value: 5, color: '#10b981' },
  { name: 'Expired', value: 2, color: '#ef4444' },
  { name: 'Last Day', value: 1, color: '#f59e0b' },
];

const planBreakdownData = [
  { plan: 'Monthly Basic', count: 2 }, { plan: 'Monthly Premium', count: 3 },
  { plan: 'Quarterly', count: 1 }, { plan: 'Semi-Annual', count: 1 }, { plan: 'Annual Elite', count: 2 },
];

function CustomTooltip({ active, payload, label }: any) {
  const { t } = useApp();
  if (!active || !payload?.length) return null;
  return (
    <div className="bg-popover border border-border rounded-xl p-3 shadow-xl text-sm">
      <div className="font-semibold mb-1 text-foreground">{label}</div>
      {payload.map((p: any) => (
        <div key={p.dataKey} className="flex items-center gap-2">
          <span className="w-2.5 h-2.5 rounded-full shrink-0" style={{ backgroundColor: p.color }} />
          <span className="text-muted-foreground">{p.name}:</span>
          <span className="font-semibold">{typeof p.value === 'number' && (p.name?.toLowerCase().includes('revenue') || p.name?.toLowerCase().includes('expenses')) ? `$${p.value.toLocaleString()}` : p.value}</span>
        </div>
      ))}
    </div>
  );
}

type Tab = 'revenue' | 'members' | 'attendance';

export function ReportsPage() {
  const { t } = useApp();
  const [tab, setTab] = useState<Tab>('revenue');
  const [period, setPeriod] = useState('monthly');

  const tabLabels: Record<Tab, string> = {
    revenue: t('rep.revenue'),
    members: t('rep.members'),
    attendance: t('rep.attendance'),
  };

  const handleExport = (format: 'excel' | 'pdf') => {
    toast.info(t('rep.exportingToast', { tab: tabLabels[tab], format: format.toUpperCase() }), { description: t('rep.exportingDesc') });
  };

  return (
    <div className="space-y-5">
      <div className="flex items-center justify-between flex-wrap gap-3">
        <div>
          <h2 style={{ fontFamily: 'Nunito, sans-serif' }}>{t('rep.title')}</h2>
          <p className="text-sm text-muted-foreground">{t('rep.sub')}</p>
        </div>
        <div className="flex gap-2">
          <button onClick={() => handleExport('excel')} className="flex items-center gap-2 px-4 py-2 bg-emerald-600 text-white rounded-lg hover:bg-emerald-700 text-sm font-medium">
            <FileSpreadsheet className="w-4 h-4" /> {t('rep.exportExcel')}
          </button>
          <button onClick={() => handleExport('pdf')} className="flex items-center gap-2 px-4 py-2 bg-red-500 text-white rounded-lg hover:bg-red-600 text-sm font-medium">
            <Download className="w-4 h-4" /> {t('rep.exportPDF')}
          </button>
        </div>
      </div>

      {/* Period + tab selector */}
      <div className="flex items-center justify-between flex-wrap gap-3">
        <div className="flex gap-1 bg-muted p-1 rounded-xl">
          {(Object.keys(tabLabels) as Tab[]).map(key => (
            <button key={key} onClick={() => setTab(key)} className={`px-4 py-1.5 rounded-lg text-sm font-medium transition-colors ${tab === key ? 'bg-card shadow text-foreground' : 'text-muted-foreground hover:text-foreground'}`}>{tabLabels[key]}</button>
          ))}
        </div>
        <div className="flex gap-1 bg-muted p-1 rounded-lg">
          {(['monthly', 'quarterly', 'yearly'] as const).map(p => (
            <button key={p} onClick={() => setPeriod(p)} className={`px-3 py-1 rounded text-sm font-medium capitalize transition-colors ${period === p ? 'bg-card shadow text-foreground' : 'text-muted-foreground hover:text-foreground'}`}>
              {p === 'monthly' ? t('rep.monthly') : p === 'quarterly' ? t('rep.quarterly') : t('rep.yearly')}
            </button>
          ))}
        </div>
      </div>

      {tab === 'revenue' && (
        <div className="space-y-5">
          {/* KPI row */}
          <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
            {[
              { label: t('rep.totalRevenueYTD'), value: '$168,750', color: 'text-primary' },
              { label: t('rep.totalExpensesYTD'), value: '$59,800', color: 'text-blue-500' },
              { label: t('rep.netProfit'), value: '$108,950', color: 'text-emerald-500' },
              { label: t('rep.avgMonthly'), value: '$14,063', color: 'text-foreground' },
            ].map(s => (
              <div key={s.label} className="bg-card border border-border rounded-xl p-4">
                <div className={`text-2xl font-extrabold ${s.color}`} style={{ fontFamily: 'Nunito, sans-serif' }}>{s.value}</div>
                <div className="text-xs text-muted-foreground mt-1">{s.label}</div>
              </div>
            ))}
          </div>
          <div className="bg-card border border-border rounded-xl p-5">
            <h3 className="mb-4" style={{ fontFamily: 'Nunito, sans-serif' }}>{t('rep.revenueVsExpenses')}</h3>
            <ResponsiveContainer width="100%" height={300}>
              <LineChart data={revenueChartData} margin={{ top: 5, right: 5, left: -10, bottom: 5 }}>
                <CartesianGrid strokeDasharray="3 3" className="stroke-border" />
                <XAxis dataKey="month" tick={{ fontSize: 11, fill: 'var(--color-muted-foreground)' }} tickLine={false} axisLine={false} />
                <YAxis tick={{ fontSize: 11, fill: 'var(--color-muted-foreground)' }} tickLine={false} axisLine={false} tickFormatter={v => `$${(v/1000).toFixed(0)}k`} />
                <Tooltip content={<CustomTooltip />} />
                <Legend wrapperStyle={{ fontSize: 12 }} />
                <Line type="monotone" dataKey="revenue" name="Revenue" stroke="#2563eb" strokeWidth={2.5} dot={false} />
                <Line type="monotone" dataKey="expenses" name="Expenses" stroke="#06b6d4" strokeWidth={2} strokeDasharray="4 2" dot={false} />
              </LineChart>
            </ResponsiveContainer>
          </div>
        </div>
      )}

      {tab === 'members' && (
        <div className="space-y-5">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-5">
            <div className="bg-card border border-border rounded-xl p-5">
              <h3 className="mb-4" style={{ fontFamily: 'Nunito, sans-serif' }}>{t('rep.memberGrowth')}</h3>
              <ResponsiveContainer width="100%" height={260}>
                <BarChart data={memberGrowthData} margin={{ top: 5, right: 5, left: -10, bottom: 5 }}>
                  <CartesianGrid strokeDasharray="3 3" className="stroke-border" />
                  <XAxis dataKey="month" tick={{ fontSize: 11, fill: 'var(--color-muted-foreground)' }} tickLine={false} axisLine={false} />
                  <YAxis tick={{ fontSize: 11, fill: 'var(--color-muted-foreground)' }} tickLine={false} axisLine={false} />
                  <Tooltip content={<CustomTooltip />} />
                  <Legend wrapperStyle={{ fontSize: 12 }} />
                  <Bar dataKey="newMembers" name={t('rep.newMembers')} fill="#2563eb" radius={[3, 3, 0, 0]} />
                  <Bar dataKey="churned" name={t('rep.churned')} fill="#ef4444" radius={[3, 3, 0, 0]} opacity={0.7} />
                </BarChart>
              </ResponsiveContainer>
            </div>
            <div className="bg-card border border-border rounded-xl p-5">
              <h3 className="mb-4" style={{ fontFamily: 'Nunito, sans-serif' }}>{t('rep.memberStatusBreakdown')}</h3>
              <ResponsiveContainer width="100%" height={260}>
                <PieChart>
                  <Pie data={memberStatusData} cx="50%" cy="50%" outerRadius={90} dataKey="value" label={({ name, percent }) => `${t(`status.${name}`)} ${(percent * 100).toFixed(0)}%`} labelLine={false}>
                    {memberStatusData.map((entry, i) => <Cell key={i} fill={entry.color} />)}
                  </Pie>
                  <Tooltip />
                </PieChart>
              </ResponsiveContainer>
            </div>
          </div>
          <div className="bg-card border border-border rounded-xl p-5">
            <h3 className="mb-4" style={{ fontFamily: 'Nunito, sans-serif' }}>{t('rep.subscriptionsByPlan')}</h3>
            <ResponsiveContainer width="100%" height={220}>
              <BarChart data={planBreakdownData} layout="vertical" margin={{ top: 5, right: 5, left: 80, bottom: 5 }}>
                <CartesianGrid strokeDasharray="3 3" className="stroke-border" horizontal={false} />
                <XAxis type="number" tick={{ fontSize: 11, fill: 'var(--color-muted-foreground)' }} tickLine={false} axisLine={false} />
                <YAxis dataKey="plan" type="category" tick={{ fontSize: 11, fill: 'var(--color-muted-foreground)' }} tickLine={false} axisLine={false} />
                <Tooltip />
                <Bar dataKey="count" name={t('rep.membersLegend')} fill="#3b82f6" radius={[0, 4, 4, 0]} />
              </BarChart>
            </ResponsiveContainer>
          </div>
        </div>
      )}

      {tab === 'attendance' && (
        <div className="space-y-5">
          <div className="grid grid-cols-3 gap-4">
            {[
              { label: t('rep.totalVisitsYTD'), value: '12,600', color: 'text-primary' },
              { label: t('rep.avgDailyVisits'), value: '42', color: 'text-blue-500' },
              { label: t('rep.peakDay'), value: t('week.Saturday'), color: 'text-emerald-500' },
            ].map(s => (
              <div key={s.label} className="bg-card border border-border rounded-xl p-4">
                <div className={`text-2xl font-extrabold ${s.color}`} style={{ fontFamily: 'Nunito, sans-serif' }}>{s.value}</div>
                <div className="text-xs text-muted-foreground mt-1">{s.label}</div>
              </div>
            ))}
          </div>
          <div className="bg-card border border-border rounded-xl p-5">
            <h3 className="mb-4" style={{ fontFamily: 'Nunito, sans-serif' }}>{t('rep.monthlyAttendance')}</h3>
            <ResponsiveContainer width="100%" height={300}>
              <BarChart data={attendanceMonthly} margin={{ top: 5, right: 5, left: -10, bottom: 5 }}>
                <CartesianGrid strokeDasharray="3 3" className="stroke-border" />
                <XAxis dataKey="month" tick={{ fontSize: 11, fill: 'var(--color-muted-foreground)' }} tickLine={false} axisLine={false} />
                <YAxis tick={{ fontSize: 11, fill: 'var(--color-muted-foreground)' }} tickLine={false} axisLine={false} />
                <Tooltip />
                <Bar dataKey="visits" name={t('rep.totalVisits')} fill="#8b5cf6" radius={[3, 3, 0, 0]} />
              </BarChart>
            </ResponsiveContainer>
          </div>
        </div>
      )}
    </div>
  );
}
