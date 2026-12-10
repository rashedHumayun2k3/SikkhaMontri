import { Ionicons } from '@expo/vector-icons';
import type { BottomTabBarProps } from '@react-navigation/bottom-tabs';
import { useRouter, type Href } from 'expo-router';
import { Pressable, ScrollView, View } from 'react-native';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { useMe } from '@/api/queries';
import { useI18n } from '@/i18n';
import { useAuth } from '@/store/auth';
import { useTheme } from '@/theme/ThemeProvider';
import { Avatar } from '../ui/Avatar';
import { MORE_LINKS } from './moreLinks';
import { Logo } from './Logo';
import { Txt } from '../ui/Txt';

type IconName = keyof typeof Ionicons.glyphMap;

const TABS: Record<string, { label: string; icon: IconName; active: IconName }> = {
  home: { label: 'tabs.home', icon: 'home-outline', active: 'home' },
  questions: { label: 'tabs.questions', icon: 'library-outline', active: 'library' },
  exam: { label: 'tabs.exam', icon: 'create-outline', active: 'create' },
  history: { label: 'tabs.history', icon: 'bookmarks-outline', active: 'bookmarks' },
  progress: { label: 'tabs.progress', icon: 'speedometer-outline', active: 'speedometer' },
};

/** Rail order: the five tabs, then the other pages (lessons, AI, leaderboard …) from MORE_LINKS. */
const RAIL_ORDER = ['home', 'questions', 'exam', 'history', 'progress'];


/** Bottom tab bar under 900 px, side rail at 900 px and up. */
export function AppTabBar(props: BottomTabBarProps & { wide: boolean }) {
  return props.wide ? <SideRail {...props} /> : <BottomBar {...props} />;
}

function useTabNav({ state, navigation }: BottomTabBarProps) {
  return (name: string) => {
    const route = state.routes.find((r) => r.name === name);
    if (!route) return;
    const focused = state.routes[state.index]?.name === name;
    const event = navigation.emit({ type: 'tabPress', target: route.key, canPreventDefault: true });
    if (!focused && !event.defaultPrevented) navigation.navigate(route.name);
  };
}

function BottomBar(props: BottomTabBarProps) {
  const { colors, layout } = useTheme();
  const { t } = useI18n();
  const insets = useSafeAreaInsets();
  const go = useTabNav(props);
  const current = props.state.routes[props.state.index]?.name;

  return (
    <View style={{ flexDirection: 'row', height: layout.tabBar + insets.bottom, paddingBottom: insets.bottom, backgroundColor: colors.surface, borderTopWidth: 1, borderTopColor: colors.border }}
      accessibilityRole="tablist">
      {Object.keys(TABS).map((name) => {
        const tab = TABS[name];
        const focused = current === name;
        return (
          <Pressable key={name} onPress={() => go(name)} accessibilityRole="tab" accessibilityState={{ selected: focused }}
            style={{ flex: 1, alignItems: 'center', justifyContent: 'center', gap: 2, minHeight: layout.touchMin }}>
            <View style={{ paddingHorizontal: 16, paddingVertical: 3, borderRadius: 16, backgroundColor: focused ? colors.primary50 : 'transparent' }}>
              <Ionicons name={focused ? tab.active : tab.icon} size={22} color={focused ? colors.primary : colors.text3} />
            </View>
            <Txt size="xs" weight={focused ? 'semibold' : 'medium'} color={focused ? 'primary' : 'text3'}>{t(tab.label)}</Txt>
          </Pressable>
        );
      })}
    </View>
  );
}

function SideRail(props: BottomTabBarProps) {
  const { colors, radius, space } = useTheme();
  const { t } = useI18n();
  const go = useTabNav(props);
  const router = useRouter();
  const current = props.state.routes[props.state.index]?.name;

  return (
    <View style={{ width: 248, backgroundColor: colors.surface, borderRightWidth: 1, borderRightColor: colors.border, paddingVertical: space.lg }}>
      <ScrollView contentContainerStyle={{ paddingHorizontal: space.md, gap: 2 }}>
        <View style={{ paddingHorizontal: space.sm, paddingBottom: space.lg }}>
          <Logo />
        </View>
        {RAIL_ORDER.map((name) => {
          const tab = TABS[name];
          const focused = current === name;
          return (
            <Pressable key={name} onPress={() => go(name)} accessibilityRole="tab" accessibilityState={{ selected: focused }}
              style={{ flexDirection: 'row', alignItems: 'center', gap: space.md, height: 44, paddingHorizontal: space.md, borderRadius: radius.md, backgroundColor: focused ? colors.primary50 : 'transparent' }}>
              <Ionicons name={focused ? tab.active : tab.icon} size={20} color={focused ? colors.primary : colors.text2} />
              <Txt weight={focused ? 'semibold' : 'medium'} color={focused ? 'primary' : 'text2'}>{t(tab.label)}</Txt>
            </Pressable>
          );
        })}
        <View style={{ height: 1, backgroundColor: colors.border, marginVertical: space.sm }} />
        {MORE_LINKS.map((item) => item.href ? (
          <Pressable key={item.label} onPress={() => router.push(item.href as Href)} accessibilityRole="link"
            style={({ pressed }) => ({ flexDirection: 'row', alignItems: 'center', gap: space.md, height: 44, paddingHorizontal: space.md, borderRadius: radius.md, opacity: pressed ? 0.7 : 1 })}>
            <Ionicons name={item.icon} size={20} color={colors.text2} />
            <Txt weight="medium" color="text2" style={{ flex: 1 }}>{t(item.label)}</Txt>
          </Pressable>
        ) : (
          <View key={item.label} style={{ flexDirection: 'row', alignItems: 'center', gap: space.md, height: 44, paddingHorizontal: space.md, opacity: 0.5 }}
            accessibilityState={{ disabled: true }}>
            <Ionicons name={item.icon} size={20} color={colors.text3} />
            <Txt weight="medium" color="text3" style={{ flex: 1 }}>{t(item.label)}</Txt>
            <Txt size="xs" color="text3">{t('common.soon')}</Txt>
          </View>
        ))}
      </ScrollView>
      <UserCard />
    </View>
  );
}


function UserCard() {
  const { colors, radius, space } = useTheme();
  const { t, name } = useI18n();
  const status = useAuth((s) => s.status);
  const leaveGuest = useAuth((s) => s.leaveGuest);
  const router = useRouter();
  const me = useMe().data;

  if (status !== 'signedIn') {
    return (
      <Pressable onPress={() => { leaveGuest(); router.replace('/login'); }}
        style={{ margin: space.md, padding: space.md, borderRadius: radius.md, backgroundColor: colors.primary50, alignItems: 'center' }}>
        <Txt weight="semibold" color="primary">{t('common.signIn')}</Txt>
      </Pressable>
    );
  }
  const batch = me?.academic?.batch;
  return (
    <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.sm, margin: space.md, padding: space.sm, borderRadius: radius.md, backgroundColor: colors.surface2 }}>
      <Avatar name={me?.name} uri={me?.avatarUrl} size={36} />
      <View style={{ flex: 1 }}>
        <Txt size="sm" weight="semibold" numberOfLines={1}>{me?.name ?? ''}</Txt>
        {batch ? <Txt size="xs" color="text2" numberOfLines={1}>{name(batch)}</Txt> : null}
      </View>
    </View>
  );
}
