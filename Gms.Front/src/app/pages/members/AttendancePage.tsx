import { useState } from 'react';
import { useApp } from '../../context/AppContext';
import { DataTable, Column } from '../../components/ui/DataTable';
import { AttendanceRecord } from '../../data/mockData';
import { UserCheck, LogIn, LogOut } from 'lucide-react';
import { toast } from 'sonner';
import {
  BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer,
} from 'recharts';

function useAttendanceColumns(): Column<AttendanceRecord>[] {
  const { t } = useApp();
  return [
    { key: 'memberName', label: t('common.member'), sortable: true, render: v => <span className="font-semibold">{String(v)}</span> },
    { key: 'rfidCardNumber', label: t('att.colRFID'), render: v => v ? <span className="font-mono text-sm">{String(v)}</span> : <span className="text-muted-foreground">{t('common.manual')}</span> },
    {
      key: 'checkIn', label: t('att.colCheckIn'), sortable: true,
      render: v => <span className="font-mono text-sm text-emerald-600 dark:text-emerald-400">{new Date(String(v)).toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit' })}</span>,
    },
    {
      key: 'checkOut', label: t('att.colCheckOut'),
      render: v => v
        ? <span className="font-mono text-sm text-slate-500">{new Date(String(v)).toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit' })}</span>
        : <span className="text-xs font-semibold text-emerald-500 animate-pulse">● {t('common.inGym')}</span>,
    },
    {
      key: 'method', label: t('att.colMethod'),
      render: v => (
        <span className={`text-xs px-2 py-0.5 rounded-full font-semibold font-mono ${v === 'RFID' ? 'bg-blue-100 text-blue-700 dark:bg-blue-900/40 dark:text-blue-400' : 'bg-muted text-muted-foreground'}`}>
          {v === 'RFID' ? t('common.rfid') : t('common.manual')}
        </span>
      ),
    },
    { key: 'date', label: t('att.colDate'), sortable: true, render: v => <span className="font-mono text-sm">{String(v)}</span> },
  ];
}

export function AttendancePage() {
  const { attendance, t } = useApp();
  const columns = useAttendanceColumns();
  const [dateFilter, setDateFilter] = useState('2026-08-02');
  const [showCheckIn, setShowCheckIn] = useState(false);

  const filtered = dateFilter ? attendance.filter(a => a.date === dateFilter) : attendance;
  const currentInGym = attendance.filter(a => a.date === '2026-08-02' && !a.checkOut).length;

  const weeklyData = [
    { day: t('week.Mon'), count: 42 }, { day: t('week.Tue'), count: 38 }, { day: t('week.Wed'), count: 51 },
    { day: t('week.Thu'), count: 47 }, { day: t('week.Fri'), count: 55 }, { day: t('week.Sat'), count: 63 }, { day: t('week.Sun'), count: 29 },
  ];

  return (
    <div className="space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h2 style={{ fontFamily: 'Nunito, sans-serif' }}>{t('att.title')}</h2>
          <p className="text-sm text-muted-foreground">{t('att.sub', { count: attendance.length, inGym: currentInGym })}</p>
        </div>
        <button onClick={() => setShowCheckIn(true)} className="flex items-center gap-2 px-4 py-2 bg-primary text-primary-foreground rounded-lg hover:bg-primary/90 text-sm font-medium">
          <UserCheck className="w-4 h-4" /> {t('att.manualCheckIn')}
        </button>
      </div>

      {/* Stats row */}
      <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
        {[
          { label: t('dash.todayAttendance'), value: filtered.length, color: 'text-primary' },
          { label: t('dash.currentlyInGym'), value: currentInGym, color: 'text-emerald-500' },
          { label: t('att.avgDuration'), value: '1h 24m', color: 'text-blue-500' },
          { label: t('att.rfidCheckins'), value: filtered.filter(a => a.method === 'RFID').length, color: 'text-violet-500' },
        ].map(s => (
          <div key={s.label} className="bg-card border border-border rounded-xl p-4">
            <div className={`text-2xl font-extrabold ${s.color}`} style={{ fontFamily: 'Nunito, sans-serif' }}>{s.value}</div>
            <div className="text-xs text-muted-foreground mt-1">{s.label}</div>
          </div>
        ))}
      </div>

      {/* Weekly chart */}
      <div className="bg-card border border-border rounded-xl p-5">
        <h3 className="mb-4" style={{ fontFamily: 'Nunito, sans-serif' }}>{t('att.weeklyTitle')}</h3>
        <ResponsiveContainer width="100%" height={180}>
          <BarChart data={weeklyData} margin={{ top: 5, right: 5, left: -15, bottom: 5 }}>
            <CartesianGrid strokeDasharray="3 3" className="stroke-border" />
            <XAxis dataKey="day" tick={{ fontSize: 11, fill: 'var(--color-muted-foreground)' }} tickLine={false} axisLine={false} />
            <YAxis tick={{ fontSize: 11, fill: 'var(--color-muted-foreground)' }} tickLine={false} axisLine={false} />
            <Tooltip formatter={(v) => [v, 'Check-ins']} contentStyle={{ background: 'var(--color-popover)', border: '1px solid var(--color-border)', borderRadius: '0.75rem' }} />
            <Bar dataKey="count" fill="#2563eb" radius={[4, 4, 0, 0]} />
          </BarChart>
        </ResponsiveContainer>
      </div>

      {/* Filter + table */}
      <div className="flex items-center gap-4">
        <div>
          <label className="text-sm font-medium me-2">{t('att.filterByDate')}</label>
          <input type="date" value={dateFilter} onChange={e => setDateFilter(e.target.value)}
            className="px-3 py-1.5 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30 font-mono" />
        </div>
        {dateFilter && <button onClick={() => setDateFilter('')} className="text-sm text-muted-foreground hover:text-foreground">{t('att.clear')}</button>}
      </div>

      <DataTable data={filtered} columns={columns} searchKeys={['memberName', 'rfidCardNumber'] as any} pageSize={10} />

      {/* Manual check-in modal */}
      {showCheckIn && (
        <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/50 backdrop-blur-sm">
          <div className="bg-card border border-border rounded-2xl shadow-2xl w-full max-w-md p-6">
            <h3 className="font-bold text-lg mb-4" style={{ fontFamily: 'Nunito, sans-serif' }}>{t('att.checkInOutTitle')}</h3>
            <form onSubmit={e => { e.preventDefault(); toast.success(t('att.recordedToast'), { description: t('att.recordedDesc') }); setShowCheckIn(false); }} className="space-y-4">
              <div>
                <label className="block text-sm font-medium mb-1">{t('common.member')}</label>
                <select className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30">
                  <option>Marcus Reed</option><option>Sofia Martinez</option><option>Tyler Chen</option><option>Priya Sharma</option>
                </select>
              </div>
              <div>
                <label className="block text-sm font-medium mb-1">{t('att.action')}</label>
                <div className="flex gap-3">
                  <button type="button" className="flex-1 flex items-center justify-center gap-2 py-2.5 bg-emerald-500 text-white rounded-lg font-medium text-sm hover:bg-emerald-600">
                    <LogIn className="w-4 h-4" /> {t('att.checkIn')}
                  </button>
                  <button type="button" className="flex-1 flex items-center justify-center gap-2 py-2.5 bg-slate-500 text-white rounded-lg font-medium text-sm hover:bg-slate-600">
                    <LogOut className="w-4 h-4" /> {t('att.checkOut')}
                  </button>
                </div>
              </div>
              <div className="flex justify-end gap-3 pt-2">
                <button type="button" onClick={() => setShowCheckIn(false)} className="px-4 py-2 rounded-lg border border-border text-sm font-medium hover:bg-muted">{t('common.cancel')}</button>
                <button type="submit" className="px-4 py-2 bg-primary text-primary-foreground rounded-lg text-sm font-medium hover:bg-primary/90">{t('common.save')}</button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
