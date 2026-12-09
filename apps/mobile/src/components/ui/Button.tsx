import type { ReactNode } from 'react';
import { ActivityIndicator, Pressable, View, type StyleProp, type ViewStyle } from 'react-native';
import { useTheme } from '@/theme/ThemeProvider';
import type { ColorName } from '@/theme/tokens';
import { Txt } from './Txt';

type Variant = 'primary' | 'secondary' | 'outline' | 'ghost' | 'danger';

export interface ButtonProps {
  title: string;
  onPress?: () => void;
  variant?: Variant;
  size?: 'md' | 'lg' | 'sm';
  loading?: boolean;
  disabled?: boolean;
  icon?: ReactNode;
  block?: boolean;
  style?: StyleProp<ViewStyle>;
  testID?: string;
}

/** Shows a spinner and blocks taps while loading, so a request is never sent twice. */
export function Button({ title, onPress, variant = 'primary', size = 'md', loading, disabled, icon, block, style, testID }: ButtonProps) {
  const { colors, radius } = useTheme();
  const look: Record<Variant, { bg: string; fg: ColorName; border: string }> = {
    primary: { bg: colors.primary, fg: 'onPrimary', border: colors.primary },
    secondary: { bg: colors.primary50, fg: 'primary', border: colors.primary50 },
    outline: { bg: colors.surface, fg: 'text', border: colors.border },
    ghost: { bg: 'transparent', fg: 'primary', border: 'transparent' },
    danger: { bg: colors.danger50, fg: 'danger', border: colors.danger50 },
  };
  const l = look[variant];
  const height = size === 'lg' ? 52 : size === 'sm' ? 34 : 44;
  const inactive = disabled || loading;

  return (
    <Pressable
      testID={testID}
      accessibilityRole="button"
      accessibilityState={{ disabled: !!inactive, busy: !!loading }}
      disabled={inactive}
      onPress={onPress}
      style={({ pressed }) => [
        {
          height,
          minHeight: 44,
          paddingHorizontal: size === 'sm' ? 12 : 18,
          borderRadius: size === 'lg' ? 14 : size === 'sm' ? 10 : radius.md,
          backgroundColor: l.bg,
          borderWidth: 1,
          borderColor: l.border,
          alignItems: 'center',
          justifyContent: 'center',
          flexDirection: 'row',
          alignSelf: block ? 'stretch' : 'auto',
          opacity: disabled && !loading ? 0.45 : pressed ? 0.85 : 1,
        },
        style,
      ]}
    >
      {loading ? (
        <ActivityIndicator color={colors[l.fg]} />
      ) : (
        <View style={{ flexDirection: 'row', alignItems: 'center', gap: 8 }}>
          {icon}
          <Txt weight="semibold" size={size === 'lg' ? 'lg' : size === 'sm' ? 'sm' : 'md'} color={l.fg}>
            {title}
          </Txt>
        </View>
      )}
    </Pressable>
  );
}
