import { create } from 'zustand';
import i18n, { type Lang } from '@/i18n';
import { storage } from '@/lib/storage';

type ThemePref = 'light' | 'dark' | 'system';

interface SettingsState {
  theme: ThemePref;
  remindersOptIn: boolean;
  /** UI language; Bangla until the student picks English. */
  language: Lang;
  /** True once the student picked a language on this device (then it wins over the server copy). */
  languageChosen: boolean;
  hydrate: () => Promise<void>;
  setTheme: (t: ThemePref) => void;
  setRemindersOptIn: (on: boolean) => void;
  /** chosen = the student picked it (false when adopting the language saved on the account). */
  setLanguage: (lang: Lang, chosen?: boolean) => void;
}

const KEY = 'sm.settings';

/** Device-side app settings (theme, reminders, language). The server copy (/me/settings) syncs with Settings screen work in T9.3. */
export const useSettings = create<SettingsState>((set, get) => {
  const save = () => {
    const { theme, remindersOptIn, language, languageChosen } = get();
    void storage.set(KEY, JSON.stringify({ theme, remindersOptIn, language, languageChosen }));
  };
  return {
    theme: 'system',
    remindersOptIn: false,
    language: 'bn',
    languageChosen: false,
    hydrate: async () => {
      const raw = await storage.get(KEY);
      if (raw) {
        const { theme, remindersOptIn, language, languageChosen } = JSON.parse(raw) as Partial<SettingsState>;
        const lang: Lang = language === 'en' ? 'en' : 'bn';
        set({ theme: theme ?? 'system', remindersOptIn: remindersOptIn ?? false, language: lang, languageChosen: languageChosen ?? false });
        await i18n.changeLanguage(lang);
      }
    },
    setTheme: (theme) => { set({ theme }); save(); },
    setRemindersOptIn: (remindersOptIn) => { set({ remindersOptIn }); save(); },
    setLanguage: (language, chosen = true) => {
      set({ language, languageChosen: get().languageChosen || chosen });
      save();
      void i18n.changeLanguage(language);
    },
  };
});
