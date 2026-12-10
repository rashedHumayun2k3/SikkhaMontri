import { createContext, useContext, useMemo, type ReactNode } from 'react';
import { useColorScheme } from 'react-native';
import { useSettings } from '@/store/settings';
import { font, layout, palette, radius, space, tiles, type Colors, type ThemeName } from './tokens';

export interface Theme {
  name: ThemeName;
  colors: Colors;
  space: typeof space;
  radius: typeof radius;
  font: typeof font;
  layout: typeof layout;
  tiles: (typeof tiles)[ThemeName];
}

const ThemeContext = createContext<Theme | null>(null);

/** Light / dark from the user's setting ("system" follows the phone). */
export function ThemeProvider({ children }: { children: ReactNode }) {
  const system = useColorScheme();
  const preference = useSettings((s) => s.theme);
  const name: ThemeName = preference === 'system' ? (system === 'dark' ? 'dark' : 'light') : preference;
  const theme = useMemo<Theme>(() => ({ name, colors: palette[name], space, radius, font, layout, tiles: tiles[name] }), [name]);
  return <ThemeContext.Provider value={theme}>{children}</ThemeContext.Provider>;
}

export function useTheme(): Theme {
  const t = useContext(ThemeContext);
  if (!t) throw new Error('useTheme must be used inside ThemeProvider');
  return t;
}
