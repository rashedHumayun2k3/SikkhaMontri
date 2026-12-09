import { create } from 'zustand';
import { storage } from '@/lib/storage';

type ThemePref = 'light' | 'dark' | 'system';

interface SettingsState {
  theme: ThemePref;
  remindersOptIn: boolean;
  hydrate: () => Promise<void>;
  setTheme: (t: ThemePref) => void;
  setRemindersOptIn: (on: boolean) => void;
}

const KEY = 'sm.settings';

/** Device-side app settings. The server copy (/me/settings) syncs with Settings screen work in T9.3. */
export const useSettings = create<SettingsState>((set, get) => {
  const save = () => {
    const { theme, remindersOptIn } = get();
    void storage.set(KEY, JSON.stringify({ theme, remindersOptIn }));
  };
  return {
    theme: 'system',
    remindersOptIn: false,
    hydrate: async () => {
      const raw = await storage.get(KEY);
      if (raw) {
        const { theme, remindersOptIn } = JSON.parse(raw) as Partial<SettingsState>;
        set({ theme: theme ?? 'system', remindersOptIn: remindersOptIn ?? false });
      }
    },
    setTheme: (theme) => { set({ theme }); save(); },
    setRemindersOptIn: (remindersOptIn) => { set({ remindersOptIn }); save(); },
  };
});
