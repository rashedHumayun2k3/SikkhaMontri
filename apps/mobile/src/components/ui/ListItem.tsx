import { Ionicons } from '@expo/vector-icons';
import type { ReactNode } from 'react';
import { Pressable, View } from 'react-native';
import { useTheme } from '@/theme/ThemeProvider';
import { Txt } from './Txt';

/** A tappable row: left element, title, subtitle or extra content, and a chevron. At least 56 px tall for thumbs. */
export function ListItem({ left, title, subtitle, children, right, onPress, divider = true, accessibilityLabel }: {
  left?: ReactNode; title: string; subtitle?: string; children?: ReactNode; right?: ReactNode; onPress?: () => void; divider?: boolean; accessibilityLabel?: string;
}) {
  const { colors, space } = useTheme();
  return (
    <Pressable onPress={onPress} disabled={!onPress} accessibilityRole={onPress ? 'button' : undefined} accessibilityLabel={accessibilityLabel ?? title}
      style={({ pressed }) => ({ flexDirection: 'row', alignItems: 'center', gap: space.md, minHeight: 56, paddingVertical: space.md,
        borderBottomWidth: divider ? 1 : 0, borderBottomColor: colors.border, opacity: pressed ? 0.7 : 1 })}>
      {left}
      <View style={{ flex: 1, gap: 2 }}>
        <Txt size="sm" weight="semibold" numberOfLines={2}>{title}</Txt>
        {subtitle ? <Txt size="xs" color="text3" numberOfLines={1}>{subtitle}</Txt> : null}
        {children}
      </View>
      {right ?? (onPress ? <Ionicons name="chevron-forward" size={18} color={colors.text3} /> : null)}
    </Pressable>
  );
}
