import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { motion } from 'framer-motion';
import { BarChart3, Users, TicketCheck, ClipboardCheck, Briefcase, Package, ShoppingCart, Store, FileText, Banknote, TrendingUp, Download, Printer } from 'lucide-react';
import { Card, CardContent } from '@/components/ui/card';
import { PageHeader } from '@/components/common/page-header';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';

const reportTypes = [
  { key: 'members', icon: Users, color: 'text-accent', bg: 'bg-accent/10' },
  { key: 'subscriptions', icon: TicketCheck, color: 'text-secondary', bg: 'bg-secondary/10' },
  { key: 'attendance', icon: ClipboardCheck, color: 'text-success', bg: 'bg-success/10' },
  { key: 'employees', icon: Briefcase, color: 'text-info', bg: 'bg-info/10' },
  { key: 'products', icon: Package, color: 'text-warning', bg: 'bg-warning/10' },
  { key: 'inventory', icon: BarChart3, color: 'text-accent', bg: 'bg-accent/10' },
  { key: 'purchases', icon: ShoppingCart, color: 'text-secondary', bg: 'bg-secondary/10' },
  { key: 'sales', icon: Store, color: 'text-success', bg: 'bg-success/10' },
  { key: 'invoices', icon: FileText, color: 'text-info', bg: 'bg-info/10' },
  { key: 'payments', icon: Banknote, color: 'text-warning', bg: 'bg-warning/10' },
  { key: 'financial', icon: TrendingUp, color: 'text-error', bg: 'bg-error/10' },
] as const;

export default function ReportsPage() {
  const { t } = useTranslation();
  const [selected, setSelected] = useState<string>('members');

  return (
    <div>
      <PageHeader title={t('report.center')} />
      <div className="flex items-center gap-4 mb-6">
        <Input type="date" className="w-40" /><span className="text-text-muted">to</span><Input type="date" className="w-40" />
        <Button size="sm" variant="outline"><Download size={14} /> {t('report.pdf')}</Button>
        <Button size="sm" variant="outline"><Download size={14} /> {t('report.excel')}</Button>
        <Button size="sm" variant="outline"><Printer size={14} /> {t('report.print')}</Button>
      </div>
      <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 xl:grid-cols-6 gap-4 mb-8">
        {reportTypes.map((r) => (
          <motion.div key={r.key} whileHover={{ y: -2 }} onClick={() => setSelected(r.key)}>
            <Card className={`cursor-pointer transition-all ${selected === r.key ? 'ring-2 ring-accent' : ''}`}>
              <CardContent className="p-4 text-center">
                <div className={`rounded-lg ${r.bg} p-3 mx-auto mb-3 w-fit`}><r.icon size={24} className={r.color} /></div>
                <p className="text-sm font-medium text-text">{t(`report.${r.key}` as any)}</p>
              </CardContent>
            </Card>
          </motion.div>
        ))}
      </div>
      <Card>
        <CardContent className="p-8 text-center">
          <BarChart3 size={48} className="text-text-dim mx-auto mb-4" />
          <h3 className="text-lg font-semibold text-text mb-2">{t(`report.${selected}` as any)}</h3>
          <p className="text-sm text-text-muted mb-6">Report preview with charts and data table will appear here.</p>
          <div className="flex justify-center gap-3">
            <Button variant="outline"><Download size={14} /> {t('report.pdf')}</Button>
            <Button variant="outline"><Download size={14} /> {t('report.excel')}</Button>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}
