import { Ionicons } from '@expo/vector-icons';
import { Pressable } from 'react-native';
import { useTheme } from '@/theme/ThemeProvider';
import type { ColorName } from '@/theme/tokens';

export type IconName = keyof typeof Ionicons.glyphMap;

/** 40 px round icon button with a 44 px touch area. `active` tints it (bookmarked, flagged). */
export function IconButton({ icon, label, onPress, active, activeColor = 'primary', size = 40, disabled }: {
  icon: IconName; label: string; onPress?: () => void; active?: boolean; activeColor?: ColorName; size?: number; disabled?: boolean;
}) {
  const { colors } = useTheme();
  return (
    <Pressable onPress={onPress} disabled={disabled} accessibilityRole="button" accessibilityLabel={label} accessibilityState={{ selected: !!active, disabled: !!disabled }}
      hitSlop={(44 - size) / 2 > 0 ? (44 - size) / 2 : 0}
      style={({ pressed }) => ({
        width: size, height: size, borderRadius: size / 2, alignItems: 'center', justifyContent: 'center',
        backgroundColor: active ? colors.primary50 : colors.surface2, opacity: disabled ? 0.4 : pressed ? 0.7 : 1,
      })}>
      <Ionicons name={icon} size={size * 0.5} color={active ? colors[activeColor] : colors.text2} />
    </Pressable>
  );
}
