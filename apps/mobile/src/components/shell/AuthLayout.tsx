import { LinearGradient } from 'expo-linear-gradient';
import type { ReactNode } from 'react';
import { KeyboardAvoidingView, Platform, ScrollView, View, useWindowDimensions } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';
import { useI18n } from '@/i18n';
import { useTheme } from '@/theme/ThemeProvider';
import { gradients } from '@/theme/tokens';
import { Txt } from '../ui/Txt';
import { LanguagePicker } from './LanguageSwitch';

/** Mockups 01–03: form panel (max 460 px) with the language pill on top; at ≥900 px a gradient brand panel fills the left side. */
export function AuthLayout({ children }: { children: ReactNode }) {
  const { width } = useWindowDimensions();
  const { colors, layout } = useTheme();
  const wide = width >= layout.wideBreakpoint;

  return (
    <View style={{ flex: 1, flexDirection: 'row', backgroundColor: colors.bg }}>
      {wide ? <BrandPanel /> : null}
      <SafeAreaView style={[{ backgroundColor: colors.bg }, wide ? { flexGrow: 0, flexShrink: 0, width: 520 } : { flex: 1 }]}>
        <KeyboardAvoidingView style={{ flex: 1 }} behavior={Platform.OS === 'ios' ? 'padding' : undefined}>
          <ScrollView contentContainerStyle={{ flexGrow: 1, justifyContent: wide ? 'center' : 'flex-start', alignItems: 'center', padding: wide ? 48 : 20, paddingTop: wide ? 48 : 24 }}
            keyboardShouldPersistTaps="handled">
            <View style={{ width: '100%', maxWidth: 460 }}>
              <View style={{ alignItems: 'flex-end', marginBottom: 12 }}><LanguagePicker compact /></View>
              {children}
            </View>
          </ScrollView>
        </KeyboardAvoidingView>
      </SafeAreaView>
    </View>
  );
}

function BrandPanel() {
  const { t } = useI18n();
  const stats = [
    [t('brand.stat1Value'), t('brand.stat1Label')],
    [t('brand.stat2Value'), t('brand.stat2Label')],
    [t('brand.stat3Value'), t('brand.stat3Label')],
  ];
  return (
    <LinearGradient colors={[...gradients.brand]} locations={[0, 0.6, 1]} start={{ x: 0, y: 0 }} end={{ x: 0.6, y: 1 }}
      style={{ flex: 1, padding: 48, justifyContent: 'flex-end' }}>
      <Txt size="sm" weight="semibold" color="onPrimary" style={{ opacity: 0.85 }}>{t('brand.tagline')}</Txt>
      <Txt weight="bold" color="onPrimary" style={{ fontSize: 34, lineHeight: 48, marginTop: 8 }}>
        {t('brand.headline1')}{'\n'}{t('brand.headline2')}
      </Txt>
      <View style={{ flexDirection: 'row', gap: 32, marginTop: 32, flexWrap: 'wrap' }}>
        {stats.map(([value, label]) => (
          <View key={label}>
            <Txt size="xl" weight="bold" color="onPrimary">{value}</Txt>
            <Txt size="sm" color="onPrimary" style={{ opacity: 0.85 }}>{label}</Txt>
          </View>
        ))}
      </View>
    </LinearGradient>
  );
}
