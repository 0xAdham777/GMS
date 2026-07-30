import { create } from 'zustand';

export type Lang = 'en' | 'fr';

interface LangStore {
  lang: Lang;
  setLang: (l: Lang) => void;
}

function getInitialLang(): Lang {
  if (typeof window === 'undefined') return 'en';
  return (localStorage.getItem('gms-lang') as Lang) || 'en';
}

export const useLangStore = create<LangStore>((set) => ({
  lang: getInitialLang(),
  setLang: (l) => {
    localStorage.setItem('gms-lang', l);
    set({ lang: l });
  },
}));
