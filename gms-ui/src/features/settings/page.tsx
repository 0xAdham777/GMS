import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { motion } from 'framer-motion';
import { Settings, Globe, Sun, Moon, Monitor, Bell, User, Shield, KeyRound } from 'lucide-react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { useThemeStore } from '@/store/theme';
import { useLangStore } from '@/store/language';
import { cn } from '@/utils/cn';

const sections = [
  { key: 'general', icon: Settings }, { key: 'theme', icon: Sun },
  { key: 'language', icon: Globe }, { key: 'notifications', icon: Bell },
  { key: 'profile', icon: User }, { key: 'security', icon: Shield },
  { key: 'password', icon: KeyRound },
];

export default function SettingsPage() {
  const { t, i18n } = useTranslation();
  const { theme, setTheme } = useThemeStore();
  const { lang, setLang } = useLangStore();
  const [active, setActive] = useState('general');

  return (
    <div>
      <h1 className="text-2xl font-bold text-text mb-6">{t('settings.title')}</h1>
      <div className="flex gap-2 flex-wrap mb-6">
        {sections.map((s) => (
          <Button key={s.key} variant={active === s.key ? 'default' : 'outline'} size="sm" onClick={() => setActive(s.key)}>
            <s.icon size={16} /> {t(`settings.${s.key}` as any)}
          </Button>
        ))}
      </div>
      <motion.div key={active} initial={{ opacity: 0, y: 8 }} animate={{ opacity: 1, y: 0 }}>
        {active === 'general' && (
          <Card><CardContent className="p-6 space-y-4">
            <div><label className="text-sm font-medium text-text">Application Name</label><Input defaultValue="Gym Management System" /></div>
            <div><label className="text-sm font-medium text-text">Version</label><Input defaultValue="2.0.0" disabled /></div>
            <Button>Save</Button>
          </CardContent></Card>
        )}
        {active === 'theme' && (
          <Card><CardContent className="p-6">
            <p className="text-sm text-text-muted mb-4">{t('settings.theme')}</p>
            <div className="flex gap-3">
              {(['light', 'dark', 'system'] as const).map((v) => (
                <button key={v} onClick={() => setTheme(v)} className={cn('flex items-center gap-2 rounded-lg border px-4 py-3 text-sm transition-all', theme === v ? 'border-accent bg-accent/5 text-accent' : 'border-border text-text-muted hover:border-text-dim')}>
                  {v === 'light' ? <Sun size={18} /> : v === 'dark' ? <Moon size={18} /> : <Monitor size={18} />}{t(`settings.${v}` as any)}
                </button>
              ))}
            </div>
          </CardContent></Card>
        )}
        {active === 'language' && (
          <Card><CardContent className="p-6">
            <p className="text-sm text-text-muted mb-4">{t('settings.language')}</p>
            <div className="flex gap-3">
              {(['en', 'fr'] as const).map((l) => (
                <button key={l} onClick={() => { setLang(l); i18n.changeLanguage(l); }} className={cn('rounded-lg border px-6 py-3 text-sm transition-all', lang === l ? 'border-accent bg-accent/5 text-accent font-medium' : 'border-border text-text-muted hover:border-text-dim')}>
                  {t(`language.${l}`)}
                </button>
              ))}
            </div>
          </CardContent></Card>
        )}
        {(active === 'notifications' || active === 'profile') && (
          <Card><CardContent className="p-6 text-center text-text-muted text-sm py-12">Settings section: {active}</CardContent></Card>
        )}
        {active === 'security' && (
          <Card><CardContent className="p-6 space-y-4">
            <div className="flex items-center justify-between"><span className="text-sm text-text">Two-factor authentication</span><Button variant="outline" size="sm">Enable</Button></div>
            <div className="flex items-center justify-between"><span className="text-sm text-text">Session timeout</span><Button variant="outline" size="sm">30 minutes</Button></div>
          </CardContent></Card>
        )}
        {active === 'password' && (
          <Card><CardContent className="p-6 space-y-4 max-w-sm">
            <div><label className="text-sm font-medium text-text">Current Password</label><Input type="password" /></div>
            <div><label className="text-sm font-medium text-text">New Password</label><Input type="password" /></div>
            <div><label className="text-sm font-medium text-text">Confirm Password</label><Input type="password" /></div>
            <Button>Update Password</Button>
          </CardContent></Card>
        )}
      </motion.div>
    </div>
  );
}
