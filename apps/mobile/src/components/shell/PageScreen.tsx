import { Ionicons } from '@expo/vector-icons';
import { useRouter } from 'expo-router';
import type { ReactNode } from 'react';
import { Pressable, ScrollView, View } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';
import { useI18n } from '@/i18n';
import { useTheme } from '@/theme/ThemeProvider';
import { Txt } from '../ui/Txt';

/**
 * A pushed screen: back button + title (+ optional right element), then a scrolling body capped at the content width.
 * With `scroll={false}` the child manages its own list (FlatList) and gets the full height.
 */
export function PageScreen({ title, subtitle, right, children, scroll = true, fallbackHref = '/questions' }: {
  title: string; subtitle?: string; right?: ReactNode; children: ReactNode; scroll?: boolean; fallbackHref?: string;
}) {
  const { colors, layout, space } = useTheme();
  const { t } = useI18n();
  const router = useRouter();
  const back = () => (router.canGoBack() ? router.back() : router.replace(fallbackHref as never));
  return (
    <SafeAreaView edges={['top']} style={{ flex: 1, backgroundColor: colors.bg }}>
      <View style={{ height: layout.topBar, flexDirection: 'row', alignItems: 'center', gap: space.sm, paddingHorizontal: space.sm, borderBottomWidth: 1, borderBottomColor: colors.border, backgroundColor: colors.surface }}>
        <Pressable onPress={back} accessibilityRole="button" accessibilityLabel={t('a11y.back')} hitSlop={4}
          style={{ width: 44, height: 44, borderRadius: 22, alignItems: 'center', justifyContent: 'center' }}>
          <Ionicons name="arrow-back" size={22} color={colors.text} />
        </Pressable>
        <View style={{ flex: 1 }}>
          <Txt size="lg" weight="bold" numberOfLines={1} accessibilityRole="header">{title}</Txt>
          {subtitle ? <Txt size="xs" color="text3" numberOfLines={1}>{subtitle}</Txt> : null}
        </View>
        {right}
      </View>
      {scroll ? (
        <ScrollView contentContainerStyle={{ padding: space.lg, paddingBottom: space.xxl * 2, alignItems: 'center' }} keyboardShouldPersistTaps="handled">
          <View style={{ width: '100%', maxWidth: layout.contentMax, gap: space.lg }}>{children}</View>
        </ScrollView>
      ) : (
        <View style={{ flex: 1 }}>{children}</View>
      )}
    </SafeAreaView>
  );
}
