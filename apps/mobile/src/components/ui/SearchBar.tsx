import { Ionicons } from '@expo/vector-icons';
import { Pressable, TextInput, View } from 'react-native';
import { useI18n } from '@/i18n';
import { useTheme } from '@/theme/ThemeProvider';
import { Txt } from './Txt';

/**
 * Search box. With `onPress` it is a button that opens the search screen (the bank tab); otherwise an input.
 */
export function SearchBar({ value, onChangeText, placeholder, onPress, autoFocus, onSubmit }: {
  value?: string; onChangeText?: (v: string) => void; placeholder: string; onPress?: () => void; autoFocus?: boolean; onSubmit?: () => void;
}) {
  const { colors, radius, font, space } = useTheme();
  const { t } = useI18n();
  const box = { flexDirection: 'row' as const, alignItems: 'center' as const, gap: space.sm, height: 48, paddingHorizontal: 14,
    borderRadius: radius.md, borderWidth: 1, borderColor: colors.border, backgroundColor: colors.surface };
  if (onPress) {
    return (
      <Pressable onPress={onPress} accessibilityRole="search" accessibilityLabel={placeholder} style={({ pressed }) => [box, { opacity: pressed ? 0.8 : 1 }]}>
        <Ionicons name="search" size={20} color={colors.text3} />
        <Txt color="text3" style={{ flex: 1 }} numberOfLines={1}>{placeholder}</Txt>
      </Pressable>
    );
  }
  return (
    <View style={box}>
      <Ionicons name="search" size={20} color={colors.text3} />
      <TextInput value={value} onChangeText={onChangeText} placeholder={placeholder} placeholderTextColor={colors.text3} autoFocus={autoFocus}
        returnKeyType="search" onSubmitEditing={onSubmit} accessibilityLabel={placeholder} autoCorrect={false}
        style={{ flex: 1, height: '100%', fontFamily: font.family.regular, fontSize: font.size.md, color: colors.text }} />
      {value ? (
        <Pressable onPress={() => onChangeText?.('')} accessibilityRole="button" accessibilityLabel={t('common.clear')} hitSlop={10}>
          <Ionicons name="close-circle" size={20} color={colors.text3} />
        </Pressable>
      ) : null}
    </View>
  );
}
