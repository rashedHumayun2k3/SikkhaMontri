import { useRouter } from 'expo-router';
import { View } from 'react-native';
import { logout, useMe } from '@/api/queries';
import { Screen } from '@/components/shell/Screen';
import { Avatar } from '@/components/ui/Avatar';
import { Button } from '@/components/ui/Button';
import { Card } from '@/components/ui/Card';
import { EmptyState, ErrorCard, Skeleton } from '@/components/ui/States';
import { Txt } from '@/components/ui/Txt';
import { useI18n } from '@/i18n';
import { useAuth } from '@/store/auth';
import { useTheme } from '@/theme/ThemeProvider';
import { useQueryClient } from '@tanstack/react-query';

/** Home placeholder (the real Home is T6.4): who is signed in and their batch, or a sign-in prompt for guests. */
export default function HomeTab() {
  const { t } = useI18n();
  const status = useAuth((s) => s.status);
  return (
    <Screen title={t('tabs.home')}>
      {status === 'signedIn' ? <ProfileCard /> : <GuestCard />}
      <Card>
        <EmptyState icon="home-outline" title={t('home.soonTitle')} text={t('home.soonText')} />
      </Card>
    </Screen>
  );
}

function ProfileCard() {
  const { t, d } = useI18n();
  const { space } = useTheme();
  const me = useMe();
  const clear = useAuth((s) => s.clear);
  const qc = useQueryClient();

  if (me.isPending) {
    return (
      <Card style={{ flexDirection: 'row', gap: space.md, alignItems: 'center' }}>
        <Skeleton width={56} height={56} radius={28} />
        <View style={{ flex: 1, gap: 8 }}><Skeleton width="60%" /><Skeleton width="40%" height={12} /></View>
      </Card>
    );
  }
  if (me.isError) return <ErrorCard onRetry={() => void me.refetch()} />;

  const batch = me.data.academic?.batch;
  const signOut = async () => {
    await logout().catch(() => undefined); // signing out locally works even offline
    await clear();
    qc.clear();
  };

  return (
    <Card style={{ flexDirection: 'row', gap: space.md, alignItems: 'center' }}>
      <Avatar name={me.data.name} uri={me.data.avatarUrl} size={56} />
      <View style={{ flex: 1 }}>
        <Txt size="lg" weight="bold">{me.data.name ? t('home.hello', { name: me.data.name }) : t('home.helloNoName')}</Txt>
        {batch ? <Txt color="text2">{t('home.batch', { batch: d(batch.nameBn) })}</Txt> : null}
      </View>
      <Button title={t('common.signOut')} variant="outline" size="sm" onPress={signOut} />
    </Card>
  );
}

function GuestCard() {
  const { t } = useI18n();
  const leaveGuest = useAuth((s) => s.leaveGuest);
  const router = useRouter();
  return (
    <Card>
      <EmptyState icon="person-circle-outline" title={t('home.guestTitle')} text={t('home.guestText')}
        action={{ title: t('common.signIn'), onPress: () => { leaveGuest(); router.replace('/login'); } }} />
    </Card>
  );
}
