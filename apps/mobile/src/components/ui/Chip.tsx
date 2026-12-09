import { Pressable } from 'react-native';
import { useTheme } from '@/theme/ThemeProvider';
import { Txt } from './Txt';

export function Chip({ label, selected, onPress, disabled }: { label: string; selected?: boolean; onPress?: () => void; disabled?: boolean }) {
  const { colors, radius } = useTheme();
  return (
    <Pressable
      accessibilityRole="button"
      accessibilityState={{ selected: !!selected, disabled: !!disabled }}
      disabled={disabled}
      onPress={onPress}
      hitSlop={4}
      style={{
        minHeight: 40,
        paddingHorizontal: 14,
        borderRadius: radius.full,
        borderWidth: 1,
        justifyContent: 'center',
        borderColor: selected ? colors.primary : colors.border,
        backgroundColor: selected ? colors.primary50 : colors.surface,
        opacity: disabled ? 0.5 : 1,
      }}
    >
      <Txt size="sm" weight={selected ? 'semibold' : 'medium'} color={selected ? 'primary' : 'text2'}>
        {label}
      </Txt>
    </Pressable>
  );
}
