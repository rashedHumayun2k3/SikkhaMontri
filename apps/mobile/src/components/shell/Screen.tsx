import { Ionicons } from '@expo/vector-icons';
import type { ReactNode, Ref } from 'react';
import { Pressable, RefreshControl, ScrollView, View } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';
import { useI18n } from '@/i18n';
import { useSettings } from '@/store/settings';
import { useTheme } from '@/theme/ThemeProvider';
import { Txt } from '../ui/Txt';
import { LanguageToggle } from './LanguageSwitch';

/**
 * A root tab screen: top bar plus a scrolling body capped at 1080 px wide.
 * `header` replaces the default bar (title, `actions`, language and theme buttons) with the tab's own top area: Home's
 * streak · logo · avatar row, the question bank's search box, the underline tabs of Exam and History. `onRefresh` turns on
 * pull-to-refresh; `footer` stays pinned under the scrolling body (the mock builder's summary bar).
 */
export function Screen({ title, children, actions, header, refreshing, onRefresh, footer, scrollRef }: {
  title: string; children: ReactNode; actions?: ReactNode; header?: ReactNode; refreshing?: boolean; onRefresh?: () => void; footer?: ReactNode;
  scrollRef?: Ref<ScrollView>;
}) {
  const { colors, layout, space } = useTheme();
  return (
    <SafeAreaView edges={['top']} style={{ flex: 1, backgroundColor: colors.bg }}>
      {header !== undefined ? header : (
        <View style={{ height: layout.topBar, flexDirection: 'row', alignItems: 'center', paddingHorizontal: space.lg, borderBottomWidth: 1, borderBottomColor: colors.border, backgroundColor: colors.surface }}>
          <Txt size="lg" weight="bold" style={{ flex: 1 }} accessibilityRole="header" numberOfLines={1}>{title}</Txt>
          {actions ? <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.sm, marginRight: space.sm }}>{actions}</View> : null}
          <View style={{ flexDirection: 'row', gap: space.sm }}><LanguageToggle /><ThemeToggle /></View>
        </View>
      )}
      <ScrollView ref={scrollRef} contentContainerStyle={{ padding: space.lg, alignItems: 'center' }}
        refreshControl={onRefresh ? <RefreshControl refreshing={!!refreshing} onRefresh={onRefresh} tintColor={colors.primary} colors={[colors.primary]} /> : undefined}>
        <View style={{ width: '100%', maxWidth: layout.contentMax, gap: space.lg }}>{children}</View>
      </ScrollView>
      {footer}
    </SafeAreaView>
  );
}

export function ThemeToggle() {
  const { colors, name } = useTheme();
  const { t } = useI18n();
  const setTheme = useSettings((s) => s.setTheme);
  return (
    <Pressable onPress={() => setTheme(name === 'dark' ? 'light' : 'dark')} accessibilityRole="button" accessibilityLabel={t('a11y.toggleTheme')}
      hitSlop={6} style={{ width: 40, height: 40, borderRadius: 20, alignItems: 'center', justifyContent: 'center', backgroundColor: colors.surface2 }}>
      <Ionicons name={name === 'dark' ? 'sunny-outline' : 'moon-outline'} size={20} color={colors.text2} />
    </Pressable>
  );
}
