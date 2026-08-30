import { Languages } from 'lucide-react';
import { useApp } from '../../context/AppContext';
import { Lang } from '../../i18n/translations';

const options: { value: Lang; label: string }[] = [
  { value: 'en', label: 'EN' },
  { value: 'fr', label: 'FR' },
  { value: 'ar', label: 'AR' },
];

export function LanguageSwitcher() {
  const { lang, setLang, t } = useApp();
  return (
    <div className="flex items-center gap-2">
      
      <select
        value={lang}
        onChange={e => setLang(e.target.value as Lang)}
        aria-label={t('login.language')}
        className="bg-muted rounded-lg px-2 py-1.5 text-sm font-medium outline-none cursor-pointer hover:bg-muted/80 transition-colors text-foreground"
      >
        {options.map(o => (
          <option key={o.value} value={o.value}>{o.label}</option>
        ))}
      </select>
    </div>
  );
}
