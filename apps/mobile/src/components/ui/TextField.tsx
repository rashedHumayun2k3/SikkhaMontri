import { useState, type ReactNode } from 'react';
import { TextInput, View, type TextInputProps } from 'react-native';
import { useTheme } from '@/theme/ThemeProvider';
import { Txt } from './Txt';

export interface TextFieldProps extends TextInputProps {
  label?: string;
  error?: string | null;
  /** Fixed box before the input, e.g. "+880". */
  prefix?: string;
  icon?: ReactNode;
}

export function TextField({ label, error, prefix, icon, style, ...rest }: TextFieldProps) {
  const { colors, radius, font } = useTheme();
  const [focused, setFocused] = useState(false);
  const borderColor = error ? colors.danger : focused ? colors.primary : colors.border;

  return (
    <View style={{ gap: 6 }}>
      {label ? (
        <Txt size="sm" weight="semibold" color="text2">
          {label}
        </Txt>
      ) : null}
      <View style={{ flexDirection: 'row', gap: 8 }}>
        {prefix ? (
          <View style={{ height: 48, paddingHorizontal: 14, borderRadius: radius.md, borderWidth: 1, borderColor: colors.border, backgroundColor: colors.surface2, justifyContent: 'center' }}>
            <Txt weight="semibold">{prefix}</Txt>
          </View>
        ) : null}
        <View style={{ flex: 1, flexDirection: 'row', alignItems: 'center', height: 48, borderRadius: radius.md, borderWidth: 1, borderColor, backgroundColor: colors.surface, paddingHorizontal: 14, gap: 8 }}>
          {icon}
          <TextInput
            accessibilityLabel={label}
            placeholderTextColor={colors.text3}
            onFocus={(e) => { setFocused(true); rest.onFocus?.(e); }}
            onBlur={(e) => { setFocused(false); rest.onBlur?.(e); }}
            style={[{ flex: 1, height: '100%', fontFamily: font.family.regular, fontSize: font.size.md, color: colors.text }, style]}
            {...rest}
          />
        </View>
      </View>
      {error ? (
        <Txt size="sm" color="danger" accessibilityLiveRegion="polite">
          {error}
        </Txt>
      ) : null}
    </View>
  );
}
