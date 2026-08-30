import { useState } from 'react';
import { useApp } from '../../context/AppContext';
import { Dumbbell, Clock, DollarSign, Bell, Shield, Palette } from 'lucide-react';
import { toast } from 'sonner';

function SettingsSection({ title, icon: Icon, children }: { title: string; icon: React.ElementType; children: React.ReactNode }) {
  return (
    <div className="bg-card border border-border rounded-xl overflow-hidden">
      <div className="flex items-center gap-3 px-5 py-4 border-b border-border bg-muted/30">
        <div className="bg-primary/10 rounded-lg p-2">
          <Icon className="w-4 h-4 text-primary" />
        </div>
        <h3 style={{ fontFamily: 'Nunito, sans-serif' }}>{title}</h3>
      </div>
      <div className="p-5">{children}</div>
    </div>
  );
}

function ToggleSetting({ label, description, defaultChecked }: { label: string; description?: string; defaultChecked?: boolean }) {
  const [checked, setChecked] = useState(defaultChecked ?? false);
  return (
    <div className="flex items-center justify-between py-3 border-b border-border last:border-0">
      <div>
        <div className="text-sm font-medium">{label}</div>
        {description && <div className="text-xs text-muted-foreground mt-0.5">{description}</div>}
      </div>
      <button
        onClick={() => setChecked(!checked)}
        className={`relative inline-flex h-6 w-11 items-center rounded-full transition-colors ${checked ? 'bg-primary' : 'bg-switch-background'}`}
      >
        <span className={`inline-block h-4 w-4 rounded-full bg-white shadow transition-transform ${checked ? 'translate-x-6' : 'translate-x-1'}`} />
      </button>
    </div>
  );
}

export function SettingsPage() {
  const { isDark, toggleTheme, t } = useApp();

  const handleSave = () => {
    toast.success(t('set.savedToast'), { description: t('set.savedDesc') });
  };

  return (
    <div className="space-y-5 max-w-3xl">
      <div>
        <h2 style={{ fontFamily: 'Nunito, sans-serif' }}>{t('set.title')}</h2>
        <p className="text-sm text-muted-foreground">{t('set.sub')}</p>
      </div>

      <SettingsSection title={t('set.gymProfile')} icon={Dumbbell}>
        <div className="space-y-4">
          <div className="flex items-center gap-4 pb-4 border-b border-border">
            <div className="w-16 h-16 rounded-xl bg-primary flex items-center justify-center">
              <Dumbbell className="w-8 h-8 text-white" />
            </div>
            <div>
              <button className="text-sm text-primary font-medium hover:underline">{t('set.uploadLogo')}</button>
              <div className="text-xs text-muted-foreground mt-0.5">{t('set.logoHint')}</div>
            </div>
          </div>
          <div className="grid grid-cols-2 gap-4">
            {[
              { label: t('set.gymName'), id: 'name', defaultValue: 'IronPeak Gym' },
              { label: t('set.phone'), id: 'phone', defaultValue: '+1-512-555-0100' },
              { label: t('common.email'), id: 'email', type: 'email', defaultValue: 'admin@ironpeak.gym' },
              { label: t('set.website'), id: 'website', defaultValue: 'www.ironpeak.gym' },
              { label: t('common.address'), id: 'address', defaultValue: '123 Fitness Blvd, Austin TX 78701' },
              { label: t('set.taxId'), id: 'tax', defaultValue: '12-3456789' },
            ].map(f => (
              <div key={f.id} className={f.id === 'address' ? 'col-span-2' : ''}>
                <label className="block text-sm font-medium mb-1">{f.label}</label>
                <input type={f.type ?? 'text'} defaultValue={f.defaultValue}
                  className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30" />
              </div>
            ))}
          </div>
        </div>
      </SettingsSection>

      <SettingsSection title={t('set.notifications')} icon={Bell}>
        <ToggleSetting label={t('set.sub7')} description={t('set.sub7Desc')} defaultChecked />
        <ToggleSetting label={t('set.sub3')} description={t('set.sub3Desc')} defaultChecked />
        <ToggleSetting label={t('set.lowStock')} description={t('set.lowStockDesc')} defaultChecked />
        <ToggleSetting label={t('set.emailNotif')} description={t('set.emailNotifDesc')} defaultChecked />
        <ToggleSetting label={t('set.sms')} description={t('set.smsDesc')} />
      </SettingsSection>

    
      

      <div className="flex justify-end gap-3">
        <button className="px-6 py-2 rounded-lg border border-border text-sm font-medium hover:bg-muted transition-colors">{t('set.discard')}</button>
        <button onClick={handleSave} className="px-6 py-2 bg-primary text-primary-foreground rounded-lg text-sm font-medium hover:bg-primary/90 transition-colors">{t('set.saveSettings')}</button>
      </div>
    </div>
  );
}
