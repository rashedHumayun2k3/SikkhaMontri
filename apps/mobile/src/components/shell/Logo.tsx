import { LinearGradient } from 'expo-linear-gradient';
import { View } from 'react-native';
import { useI18n } from '@/i18n';
import { useTheme } from '@/theme/ThemeProvider';
import { Txt } from '../ui/Txt';

/** "শ" mark on the primary→purple gradient, then the name. */
export function Logo() {
  const { colors } = useTheme();
  const { t } = useI18n();
  return (
    <View style={{ flexDirection: 'row', alignItems: 'center', gap: 8 }} accessibilityRole="header">
      <LinearGradient colors={[colors.primary, colors.purple]} start={{ x: 0, y: 0 }} end={{ x: 1, y: 1 }}
        style={{ width: 32, height: 32, borderRadius: 10, alignItems: 'center', justifyContent: 'center' }}>
        <Txt weight="bold" color="onPrimary" style={{ fontSize: 17, lineHeight: 22 }}>শ</Txt>
      </LinearGradient>
      <Txt weight="bold" style={{ fontSize: 18 }}>{t('common.appName')}</Txt>
    </View>
  );
}
