import { Ionicons } from '@expo/vector-icons';
import { useQueryClient } from '@tanstack/react-query';
import { useRouter, type Href } from 'expo-router';
import { useState, type ComponentProps } from 'react';
import { Pressable, ScrollView, View } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';
import type { TileName } from '@/theme/tokens';
import { logout, useMe } from '@/api/queries';
import { IconTile } from '@/components/home/HomeCards';
import { LanguagePicker } from '@/components/shell/LanguageSwitch';
import { ThemeToggle } from '@/components/shell/Screen';
import { Avatar } from '@/components/ui/Avatar';
import { Badge } from '@/components/ui/Badge';
import { Button } from '@/components/ui/Button';
import { Card } from '@/components/ui/Card';
import { ListItem } from '@/components/ui/ListItem';
import { Segmented } from '@/components/ui/Segmented';
import { Sheet } from '@/components/ui/Sheet';
import { Txt } from '@/components/ui/Txt';
import { useI18n } from '@/i18n';
import { displayPhone, localPart } from '@/lib/phone';
import { useAuth } from '@/store/auth';
import { useSettings } from '@/store/settings';
import { toast } from '@/store/toast';
import { useTheme } from '@/theme/ThemeProvider';

type IconName = ComponentProps<typeof Ionicons>['name'];
type Row = { key: string; icon: IconName; tile: TileName; label: string; href?: string; onPress?: () => void; danger?: boolean };

/**
 * Profile page (opened from the avatar on Home): photo, name and batch, a "complete your profile" card, then one menu
 * with everything about the account: history, upgrade, notifications, support, legal pages, app settings (language and
 * theme), account deletion and sign out. Rows for screens not built yet say "শীঘ্রই".
 */
export default function ProfileScreen() {
  const { t, name, d } = useI18n();
  const { colors, space, layout } = useTheme();
  const router = useRouter();
  const qc = useQueryClient();
  const status = useAuth((s) => s.status);
  const clear = useAuth((s) => s.clear);
  const leaveGuest = useAuth((s) => s.leaveGuest);
  const me = useMe();
  const [sheet, setSheet] = useState<'settings' | 'terms' | 'privacy' | null>(null);

  const back = () => (router.canGoBack() ? router.back() : router.replace('/home'));
  const signOut = async () => {
    await logout().catch(() => undefined); // signing out locally works even offline
    await clear();
    qc.clear();
  };
  const soon = () => toast(t('common.comingSoon'));

  const signedIn = status === 'signedIn';
  const data = me.data;
  const batch = data?.academic?.batch;
  const incomplete = signedIn && !!data && (!data.avatarUrl || !data.academic?.institutionName);

  const rows: Row[] = [
    { key: 'personal', icon: 'person', tile: 'emerald', label: t('profile.personal') },
    { key: 'avatar', icon: 'brush', tile: 'pink', label: t('profile.avatar') },
    { key: 'history', icon: 'bookmark', tile: 'emerald', label: t('profile.history'), href: '/history' },
    { key: 'upgrade', icon: 'diamond', tile: 'orange', label: t('profile.upgrade') },
    { key: 'subscription', icon: 'card', tile: 'sky', label: t('profile.subscription') },
    { key: 'notifications', icon: 'notifications', tile: 'rose', label: t('profile.notifications') },
    { key: 'reported', icon: 'flag', tile: 'rose', label: t('profile.reported') },
    { key: 'support', icon: 'headset', tile: 'teal', label: t('profile.support') },
    { key: 'about', icon: 'information-circle', tile: 'violet', label: t('profile.about') },
    { key: 'terms', icon: 'document-text', tile: 'pink', label: t('profile.terms'), onPress: () => setSheet('terms') },
    { key: 'privacy', icon: 'lock-closed', tile: 'teal', label: t('profile.privacy'), onPress: () => setSheet('privacy') },
    { key: 'settings', icon: 'settings', tile: 'sky', label: t('profile.appSettings'), onPress: () => setSheet('settings') },
    ...(signedIn ? [
      { key: 'delete', icon: 'trash', tile: 'rose', label: t('profile.deleteAccount'), danger: true } as Row,
      { key: 'logout', icon: 'log-out', tile: 'slate', label: t('common.signOut'), onPress: () => void signOut() } as Row,
    ] : []),
  ];

  return (
    <SafeAreaView edges={['top']} style={{ flex: 1, backgroundColor: colors.bg }}>
      <View style={{ height: layout.topBar, flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', paddingHorizontal: space.sm }}>
        <Pressable onPress={back} accessibilityRole="button" accessibilityLabel={t('a11y.back')} hitSlop={4}
          style={{ width: 44, height: 44, borderRadius: 22, alignItems: 'center', justifyContent: 'center' }}>
          <Ionicons name="arrow-back" size={22} color={colors.text} />
        </Pressable>
        <ThemeToggle />
      </View>
      <ScrollView contentContainerStyle={{ padding: space.lg, paddingTop: 0, alignItems: 'center' }}>
        <View style={{ width: '100%', maxWidth: 640, gap: space.lg }}>
          <View style={{ alignItems: 'center', gap: space.sm }}>
            <Avatar name={data?.name} uri={data?.avatarUrl} size={96} />
            <Txt size="xl" weight="bold" accessibilityRole="header">{signedIn ? data?.name ?? '' : t('profile.guestTitle')}</Txt>
            {batch ? <View style={{ alignSelf: 'center' }}><Badge label={name(batch)} tone="primary" /></View> : null}
            {data?.phone ? <Txt size="sm" color="text3">{localPart(data.phone) ? displayPhone(localPart(data.phone)!) : d(data.phone)}</Txt> : null}
          </View>

          {!signedIn ? (
            <Card style={{ gap: space.md, alignItems: 'center' }}>
              <Txt color="text2" align="center">{t('profile.guestText')}</Txt>
              <Button title={t('common.signIn')} onPress={() => { leaveGuest(); router.replace('/login'); }} />
            </Card>
          ) : null}

          {incomplete ? (
            <Pressable onPress={soon} accessibilityRole="button">
              <Card style={{ flexDirection: 'row', alignItems: 'center', gap: space.md, backgroundColor: colors.primary50, borderColor: colors.primary50 }}>
                <IconTile icon="person-add" tile="violet" />
                <View style={{ flex: 1 }}>
                  <Txt weight="bold">{t('profile.completeTitle')}</Txt>
                  <Txt size="xs" color="text2">{t('profile.completeText')}</Txt>
                </View>
                <Ionicons name="chevron-forward" size={18} color={colors.primary} />
              </Card>
            </Pressable>
          ) : null}

          <Card style={{ paddingVertical: 0 }}>
            {rows.map((r, i) => (
              <ListItem key={r.key} title={r.label} divider={i < rows.length - 1}
                left={<IconTile icon={r.icon} tile={r.tile} size={36} />}
                right={r.href || r.onPress ? undefined : <Txt size="xs" color="text3">{t('common.soon')}</Txt>}
                onPress={r.href ? () => router.push(r.href as Href) : r.onPress ?? soon} />
            ))}
          </Card>

          <Txt size="xs" color="text3" align="center" style={{ paddingBottom: space.xl }}>
            {t('profile.copyright', { year: d(new Date().getFullYear()) })}
          </Txt>
        </View>
      </ScrollView>

      <SettingsSheet open={sheet === 'settings'} onClose={() => setSheet(null)} />
      <Sheet open={sheet === 'terms' || sheet === 'privacy'} title={sheet === 'privacy' ? t('profile.privacy') : t('profile.terms')} onClose={() => setSheet(null)}>
        <Txt color="text2">{sheet === 'privacy' ? t('login.privacyBody') : t('login.termsBody')}</Txt>
      </Sheet>
    </SafeAreaView>
  );
}

/** App settings: language (বাংলা | English) and theme. The full Settings screen (mockup 24) adds sounds, reminders and WhatsApp. */
function SettingsSheet({ open, onClose }: { open: boolean; onClose: () => void }) {
  const { t } = useI18n();
  const { space } = useTheme();
  const theme = useSettings((s) => s.theme);
  const setTheme = useSettings((s) => s.setTheme);
  return (
    <Sheet open={open} title={t('profile.appSettings')} onClose={onClose}>
      <View style={{ gap: space.lg }}>
        <LanguagePicker />
        <View style={{ gap: space.sm }}>
          <Txt size="sm" weight="semibold" color="text2">{t('profile.theme')}</Txt>
          <Segmented value={theme} onChange={setTheme}
            options={[{ value: 'light', label: t('profile.themeLight') }, { value: 'dark', label: t('profile.themeDark') }, { value: 'system', label: t('profile.themeSystem') }]} />
        </View>
      </View>
    </Sheet>
  );
}
