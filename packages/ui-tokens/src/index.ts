// Design tokens copied from the CSS variables in docs/ux-screens (see docs/ux-technical.md "Design tokens").
// Shared by the mobile app and the admin panel. Components read colours only through the theme, never hex values.

export const palette = {
  light: {
    primary: '#4F46E5', primary600: '#4338CA', primary50: '#EEF0FF', onPrimary: '#FFFFFF',
    accent: '#F59E0B', accent50: '#FFF6E5',
    success: '#10B981', success50: '#E7F8F1',
    danger: '#EF4444', danger50: '#FDECEC',
    info: '#0EA5E9', info50: '#E6F5FD',
    purple: '#8B5CF6', pink: '#EC4899', teal: '#14B8A6',
    bg: '#F5F6FA', surface: '#FFFFFF', surface2: '#F0F2F7', border: '#E3E6EE',
    text: '#0F172A', text2: '#475569', text3: '#94A3B8',
  },
  dark: {
    primary: '#6D6AF6', primary600: '#5B57F0', primary50: 'rgba(109,106,246,0.16)', onPrimary: '#FFFFFF',
    accent: '#F59E0B', accent50: 'rgba(245,158,11,0.14)',
    success: '#10B981', success50: 'rgba(16,185,129,0.14)',
    danger: '#EF4444', danger50: 'rgba(239,68,68,0.14)',
    info: '#0EA5E9', info50: 'rgba(14,165,233,0.14)',
    purple: '#8B5CF6', pink: '#EC4899', teal: '#14B8A6',
    bg: '#0B1020', surface: '#121A2E', surface2: '#1A2440', border: '#26324D',
    text: '#E8ECF5', text2: '#A9B3C7', text3: '#6C7791',
  },
} as const;

export type ColorName = keyof typeof palette.light;
export type Colors = Record<ColorName, string>;
export type ThemeName = keyof typeof palette;

export const space = { xs: 4, sm: 8, md: 12, lg: 16, xl: 24, xxl: 32 } as const;
export const radius = { sm: 8, md: 12, lg: 16, xl: 24, full: 999 } as const;
export const font = {
  family: {
    regular: 'HindSiliguri_400Regular',
    medium: 'HindSiliguri_500Medium',
    semibold: 'HindSiliguri_600SemiBold',
    bold: 'HindSiliguri_700Bold',
  },
  size: { xs: 12, sm: 13.5, md: 15, lg: 17, xl: 22, xxl: 30 },
  lineHeight: 1.5,
} as const;
export const layout = { topBar: 56, tabBar: 68, touchMin: 44, wideBreakpoint: 900, contentMax: 1080 } as const;

/** The hero / wide-login gradient used in the mockups (primary → purple → pink). */
export const gradients = {
  hero: ['#4F46E5', '#8B5CF6'],
  brand: ['#4F46E5', '#7C3AED', '#DB2777'],
} as const;

/** Subject tile colour pairs (catalogue `colour` → background + glyph colour), light and dark. Unknown names fall back to `slate`. */
export const tiles = {
  light: {
    indigo: { bg: '#EEF0FF', fg: '#4F46E5' }, emerald: { bg: '#E7F8F1', fg: '#059669' }, amber: { bg: '#FFF6E5', fg: '#D97706' },
    rose: { bg: '#FDECEF', fg: '#E11D48' }, violet: { bg: '#F3EEFF', fg: '#7C3AED' }, sky: { bg: '#E6F5FD', fg: '#0284C7' },
    teal: { bg: '#E6F7F5', fg: '#0D9488' }, orange: { bg: '#FFF0E6', fg: '#EA580C' }, pink: { bg: '#FDEEF6', fg: '#DB2777' },
    slate: { bg: '#F0F2F7', fg: '#475569' },
  },
  dark: {
    indigo: { bg: 'rgba(109,106,246,0.18)', fg: '#A5A3FF' }, emerald: { bg: 'rgba(16,185,129,0.16)', fg: '#34D399' },
    amber: { bg: 'rgba(245,158,11,0.16)', fg: '#FBBF24' }, rose: { bg: 'rgba(244,63,94,0.16)', fg: '#FB7185' },
    violet: { bg: 'rgba(139,92,246,0.18)', fg: '#C4B5FD' }, sky: { bg: 'rgba(14,165,233,0.16)', fg: '#38BDF8' },
    teal: { bg: 'rgba(20,184,166,0.16)', fg: '#2DD4BF' }, orange: { bg: 'rgba(249,115,22,0.16)', fg: '#FB923C' },
    pink: { bg: 'rgba(236,72,153,0.16)', fg: '#F472B6' }, slate: { bg: '#1A2440', fg: '#A9B3C7' },
  },
} as const;
export type TileName = keyof typeof tiles.light;

/** White overlays for text and controls on the hero gradient (same in light and dark). */
export const heroOverlay = { soft: 'rgba(255,255,255,0.18)', track: 'rgba(255,255,255,0.28)', text2: 'rgba(255,255,255,0.86)', solid: '#FFFFFF' } as const;
