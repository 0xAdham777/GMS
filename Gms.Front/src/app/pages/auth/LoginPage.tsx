import { useState, type FormEvent } from 'react';
import { useNavigate } from 'react-router';
import { Dumbbell, Mail, Lock, Eye, EyeOff, LogIn, ShieldCheck, UserCheck, BarChart3, Sun, Moon } from 'lucide-react';
import { useApp } from '../../context/AppContext';
import { Button } from '../../components/ui/button';
import { Input } from '../../components/ui/input';
import { LanguageSwitcher } from '../../components/ui/LanguageSwitcher';

export function LoginPage() {
  const navigate = useNavigate();
  const { isDark, toggleTheme, t } = useApp();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [showPassword, setShowPassword] = useState(false);
  const [remember, setRemember] = useState(false);
  const [error, setError] = useState('');

  const handleSubmit = (e: FormEvent) => {
    e.preventDefault();
    if (!email.trim() || !password.trim()) {
      setError(t('login.errorRequired'));
      return;
    }
    setError('');
    navigate('/dashboard');
  };

  return (
    <div className="min-h-screen flex bg-background">
      {/* Brand panel */}
      <div className="hidden lg:flex flex-col justify-between w-[45%] p-12 text-white bg-gradient-to-br from-blue-700 via-blue-800 to-indigo-950">
        <div className="flex items-center gap-3">
          <div className="flex items-center justify-center w-11 h-11 rounded-xl bg-white/10 backdrop-blur">
            <Dumbbell className="w-6 h-6" />
          </div>
          <div>
            <div className="font-extrabold leading-none" style={{ fontFamily: 'Nunito, sans-serif', fontSize: '1.25rem' }}>
              IronPeak
            </div>
            <div className="text-xs text-white/60 mt-1">{t('common.gymManagement')}</div>
          </div>
        </div>

        <div className="space-y-6">
          <h2 className="text-3xl leading-snug font-bold" style={{ fontFamily: 'Nunito, sans-serif' }}>
            {t('login.tagline')}
          </h2>
          <p className="text-white/70 text-sm max-w-md leading-relaxed">
            {t('login.subtitle')}
          </p>
          <ul className="space-y-3 text-sm">
            {[
              { icon: UserCheck, text: t('login.feature1') },
              { icon: ShieldCheck, text: t('login.feature2') },
              { icon: BarChart3, text: t('login.feature3') },
            ].map(f => (
              <li key={f.text} className="flex items-center gap-3 text-white/85">
                <span className="flex items-center justify-center w-7 h-7 rounded-lg bg-white/10 shrink-0">
                  <f.icon className="w-4 h-4" />
                </span>
                {f.text}
              </li>
            ))}
          </ul>
        </div>

        <div className="text-xs text-white/50">{t('login.copyright')}</div>
      </div>

      {/* Form panel */}
      <div className="flex-1 flex items-center justify-center p-6 relative">
        <div className="absolute top-6 end-6 flex items-center gap-2">
          <LanguageSwitcher />
          <button
            onClick={toggleTheme}
            className="p-2.5 rounded-xl hover:bg-muted transition-colors text-muted-foreground hover:text-foreground"
            title={isDark ? t('common.lightMode') : t('common.darkMode')}
          >
            {isDark ? <Sun className="w-5 h-5" /> : <Moon className="w-5 h-5" />}
          </button>
        </div>

        <div className="w-full max-w-md">
          <div className="flex lg:hidden items-center gap-3 mb-8">
            <div className="flex items-center justify-center w-11 h-11 rounded-xl bg-primary text-primary-foreground">
              <Dumbbell className="w-6 h-6" />
            </div>
            <div>
              <div className="font-extrabold leading-none" style={{ fontFamily: 'Nunito, sans-serif', fontSize: '1.25rem' }}>
                IronPeak
              </div>
              <div className="text-xs text-muted-foreground mt-1">{t('common.gymManagement')}</div>
            </div>
          </div>

          <h1 className="text-2xl font-bold" style={{ fontFamily: 'Nunito, sans-serif' }}>{t('login.welcome')}</h1>
          <p className="text-muted-foreground text-sm mt-1.5 mb-8">{t('login.signInSub')}</p>

          <form onSubmit={handleSubmit} className="space-y-5">
            <div className="space-y-1.5">
              <label htmlFor="email" className="text-sm font-medium">{t('login.email')}</label>
              <div className="relative">
                <Mail className="w-4 h-4 absolute start-3 top-1/2 -translate-y-1/2 text-muted-foreground" />
                <Input
                  id="email"
                  type="email"
                  autoComplete="email"
                  placeholder={t('login.emailPlaceholder')}
                  value={email}
                  onChange={e => setEmail(e.target.value)}
                  className="ps-9 h-11"
                />
              </div>
            </div>

            <div className="space-y-1.5">
              <label htmlFor="password" className="text-sm font-medium">{t('login.password')}</label>
              <div className="relative">
                <Lock className="w-4 h-4 absolute start-3 top-1/2 -translate-y-1/2 text-muted-foreground" />
                <Input
                  id="password"
                  type={showPassword ? 'text' : 'password'}
                  autoComplete="current-password"
                  placeholder={t('login.passwordPlaceholder')}
                  value={password}
                  onChange={e => setPassword(e.target.value)}
                  className="ps-9 pe-10 h-11"
                />
                <button
                  type="button"
                  onClick={() => setShowPassword(s => !s)}
                  className="absolute end-3 top-1/2 -translate-y-1/2 text-muted-foreground hover:text-foreground"
                  title={showPassword ? 'Hide password' : 'Show password'}
                >
                  {showPassword ? <EyeOff className="w-4 h-4" /> : <Eye className="w-4 h-4" />}
                </button>
              </div>
            </div>

            {error && (
              <p className="text-sm font-medium text-red-500 bg-red-50 dark:bg-red-900/20 rounded-lg px-3 py-2">{error}</p>
            )}

            <div className="flex items-center justify-between text-sm">
              <label className="flex items-center gap-2 cursor-pointer select-none">
                <input
                  type="checkbox"
                  checked={remember}
                  onChange={e => setRemember(e.target.checked)}
                  className="w-4 h-4 rounded border-border accent-primary"
                />
                <span className="text-muted-foreground">{t('login.remember')}</span>
              </label>
              <a href="#" onClick={e => e.preventDefault()} className="font-medium text-primary hover:underline">
                {t('login.forgot')}
              </a>
            </div>

            <Button type="submit" size="lg" className="w-full h-11">
              <LogIn className="w-4 h-4" />
              {t('login.signIn')}
            </Button>
          </form>

          <p className="text-sm text-center text-muted-foreground mt-8">
            {t('login.noAccount')}{' '}
            <a href="#" onClick={e => e.preventDefault()} className="font-medium text-primary hover:underline">
              {t('login.contactAdmin')}
            </a>
          </p>
        </div>
      </div>
    </div>
  );
}
