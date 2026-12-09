import { Ionicons } from '@expo/vector-icons';
import type { ReactNode } from 'react';
import { Pressable, ScrollView, View } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';
import { useI18n } from '@/i18n';
import { useSettings } from '@/store/settings';
import { useTheme } from '@/theme/ThemeProvider';
import { Txt } from '../ui/Txt';

/** A root tab screen: top bar plus a scrolling body capped at 1080 px wide. */
export function Screen({ title, children }: { title: string; children: ReactNode }) {
  const { colors, layout, space } = useTheme();
  return (
    <SafeAreaView edges={['top']} style={{ flex: 1, backgroundColor: colors.bg }}>
      <View style={{ height: layout.topBar, flexDirection: 'row', alignItems: 'center', paddingHorizontal: space.lg, borderBottomWidth: 1, borderBottomColor: colors.border, backgroundColor: colors.surface }}>
        <Txt size="lg" weight="bold" style={{ flex: 1 }} accessibilityRole="header">{title}</Txt>
        <ThemeToggle />
      </View>
      <ScrollView contentContainerStyle={{ padding: space.lg, alignItems: 'center' }}>
        <View style={{ width: '100%', maxWidth: layout.contentMax, gap: space.lg }}>{children}</View>
      </ScrollView>
    </SafeAreaView>
  );
}

function ThemeToggle() {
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
