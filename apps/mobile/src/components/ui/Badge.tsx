import { View } from 'react-native';
import { useTheme } from '@/theme/ThemeProvider';
import type { ColorName } from '@/theme/tokens';
import { Txt } from './Txt';

export type BadgeTone = 'primary' | 'success' | 'danger' | 'warn' | 'info' | 'neutral';

const TONES: Record<BadgeTone, { bg: ColorName; fg: ColorName }> = {
  primary: { bg: 'primary50', fg: 'primary' },
  success: { bg: 'success50', fg: 'success' },
  danger: { bg: 'danger50', fg: 'danger' },
  warn: { bg: 'accent50', fg: 'accent' },
  info: { bg: 'info50', fg: 'info' },
  neutral: { bg: 'surface2', fg: 'text2' },
};

/** Small label: source tag (ঢাকা ২০২৫), "নতুন", marks. */
export function Badge({ label, tone = 'neutral' }: { label: string; tone?: BadgeTone }) {
  const { colors, radius } = useTheme();
  const t = TONES[tone];
  return (
    <View style={{ backgroundColor: colors[t.bg], borderRadius: radius.full, paddingHorizontal: 10, paddingVertical: 2, alignSelf: 'flex-start' }}>
      <Txt size="xs" weight="semibold" color={t.fg} numberOfLines={1}>{label}</Txt>
    </View>
  );
}
