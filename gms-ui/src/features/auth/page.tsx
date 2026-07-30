import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { motion, type Variants } from 'framer-motion';
import { useThemeStore } from '@/store/theme';
import { useLangStore } from '@/store/language';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Dumbbell, Eye, EyeOff, Sun, Moon, Globe, ArrowRight, Sparkles } from 'lucide-react';

export default function LoginPage() {
  const { i18n } = useTranslation();
  const navigate = useNavigate();
  const { theme, setTheme } = useThemeStore();
  const { lang, setLang } = useLangStore();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [showPwd, setShowPwd] = useState(false);
  const [loading, setLoading] = useState(false);

  function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setLoading(true);
    setTimeout(() => { setLoading(false); navigate('/dashboard'); }, 1200);
  }

  function toggleLang() {
    const next = lang === 'en' ? 'fr' : 'en';
    setLang(next);
    i18n.changeLanguage(next);
  }

  const container: Variants = {
    hidden: { opacity: 0 },
    show: { opacity: 1, transition: { staggerChildren: 0.08, delayChildren: 0.2 } },
  };

  const item: Variants = {
    hidden: { opacity: 0, y: 20 },
    show: { opacity: 1, y: 0, transition: { type: 'spring', stiffness: 120, damping: 14 } },
  };

  return (
    <div className="min-h-screen flex bg-surface-muted overflow-hidden">
      <div className="hidden lg:flex lg:w-1/2 relative overflow-hidden bg-primary">
        <div className="absolute inset-0 bg-gradient-to-br from-accent/20 via-secondary/10 to-transparent" />
        <div className="absolute inset-0 bg-[radial-gradient(ellipse_at_top_right,_var(--color-accent)_0%,_transparent_60%)] opacity-20" />
        <div className="absolute inset-0 bg-[radial-gradient(ellipse_at_bottom_left,_var(--color-secondary)_0%,_transparent_60%)] opacity-15" />
        <div className="absolute top-0 right-0 w-[500px] h-[500px] bg-accent/10 rounded-full blur-3xl" />
        <div className="absolute bottom-0 left-0 w-[400px] h-[400px] bg-secondary/10 rounded-full blur-3xl" />
        <motion.div className="relative z-10 flex flex-col justify-between p-12 w-full" initial={{ opacity: 0 }} animate={{ opacity: 1 }} transition={{ duration: 0.8 }}>
          <div className="flex items-center gap-3">
            <div className="flex items-center justify-center w-10 h-10 rounded-xl bg-accent shadow-lg shadow-accent/30">
              <Dumbbell size={20} className="text-white" />
            </div>
            <span className="text-lg font-bold text-white tracking-tight">PRIME<span className="text-accent">FIT</span></span>
          </div>
          <div className="space-y-6">
            <motion.div initial={{ opacity: 0, x: -30 }} animate={{ opacity: 1, x: 0 }} transition={{ delay: 0.4, duration: 0.7 }}>
              <h1 className="text-4xl lg:text-5xl font-bold text-white leading-tight">Transform Your<br /><span className="text-accent">Body</span>, Transform<br />Your <span className="text-accent">Life</span></h1>
            </motion.div>
            <motion.p className="text-white/60 text-lg max-w-md" initial={{ opacity: 0 }} animate={{ opacity: 1 }} transition={{ delay: 0.6, duration: 0.7 }}>
              Premium gym management platform built for modern fitness centers. Track members, manage subscriptions, and grow your business.
            </motion.p>
            <motion.div className="flex flex-wrap gap-4" initial={{ opacity: 0, y: 20 }} animate={{ opacity: 1, y: 0 }} transition={{ delay: 0.8, duration: 0.5 }}>
              {['500+ Members', 'Real-time Analytics', 'Smart RFID', 'Multi-language'].map((tag, i) => (
                <span key={tag} className="px-3 py-1.5 rounded-full text-xs font-medium bg-white/5 text-white/70 border border-white/10 backdrop-blur-sm">
                  {tag}
                </span>
              ))}
            </motion.div>
          </div>
          <motion.div className="flex items-center gap-4 text-white/40 text-xs" initial={{ opacity: 0 }} animate={{ opacity: 1 }} transition={{ delay: 1, duration: 0.5 }}>
            <span>© 2026 PrimeFit</span>
            <span className="w-1 h-1 rounded-full bg-white/20" />
            <span>All rights reserved</span>
          </motion.div>
        </motion.div>
      </div>
      <div className="w-full lg:w-1/2 flex items-center justify-center p-6 relative">
        <div className="absolute top-4 right-4 flex items-center gap-2">
          <button onClick={() => setTheme(theme === 'dark' ? 'light' : 'dark')} className="p-2 rounded-lg hover:bg-surface-alt text-text-muted hover:text-text transition-colors">
            {theme === 'dark' ? <Sun size={18} /> : <Moon size={18} />}
          </button>
          <button onClick={toggleLang} className="p-2 rounded-lg hover:bg-surface-alt text-text-muted hover:text-text transition-colors">
            <Globe size={18} />
          </button>
        </div>
        <motion.div className="w-full max-w-sm" variants={container} initial="hidden" animate="show">
          <motion.div variants={item} className="mb-8">
            <div className="flex items-center gap-2 mb-1">
              <h2 className="text-2xl font-bold text-text">Welcome back</h2>
              <Sparkles size={20} className="text-warning" />
            </div>
            <p className="text-text-muted">Sign in to your account to continue</p>
          </motion.div>
          <form onSubmit={handleSubmit}>
            <motion.div variants={item} className="space-y-4">
              <div>
                <label className="block text-sm font-medium text-text mb-1.5">Email</label>
                <Input type="email" placeholder="you@example.com" value={email} onChange={(e) => setEmail(e.target.value)} className="h-11" required />
              </div>
              <div>
                <label className="block text-sm font-medium text-text mb-1.5">Password</label>
                <div className="relative">
                  <Input type={showPwd ? 'text' : 'password'} placeholder="••••••••" value={password} onChange={(e) => setPassword(e.target.value)} className="h-11 pr-10" required />
                  <button type="button" onClick={() => setShowPwd(!showPwd)} className="absolute right-3 top-1/2 -translate-y-1/2 text-text-muted hover:text-text">
                    {showPwd ? <EyeOff size={18} /> : <Eye size={18} />}
                  </button>
                </div>
              </div>
              <div className="flex items-center">
                <label className="flex items-center gap-2 text-sm text-text-muted cursor-pointer">
                  <input type="checkbox" className="rounded border-border bg-surface text-accent focus:ring-accent h-4 w-4" />
                  Remember me
                </label>
              </div>
            </motion.div>
            <motion.div variants={item} className="mt-6 space-y-4">
              <Button type="submit" className="w-full h-11 text-base font-semibold" disabled={loading}>
                {loading ? (
                  <span className="flex items-center gap-2"><span className="w-4 h-4 border-2 border-white/30 border-t-white rounded-full animate-spin" />Signing in...</span>
                ) : (
                  <span className="flex items-center gap-2">Sign in <ArrowRight size={16} /></span>
                )}
              </Button>
            </motion.div>
          </form>

        </motion.div>
      </div>
    </div>
  );
}
