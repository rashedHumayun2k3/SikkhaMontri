import { useRouter, type Href } from 'expo-router';
import { useMemo, type ReactNode } from 'react';
import { Pressable, useWindowDimensions, View } from 'react-native';
import { errorText } from '@/api/errors';
import { useStartPractice } from '@/api/exams';
import { useHome } from '@/api/home';
import { useMe, useSubjects } from '@/api/queries';
import { GuestHero, HeroCard, LeagueCard, LessonsSoonCard, RecentExams, ReportCard, ResumeCard, SetupCard, Shortcuts, StreakCard, TopStats,
  type Shortcut, type SubjectLook } from '@/components/home/HomeCards';
import { Logo } from '@/components/shell/Logo';
import { Screen } from '@/components/shell/Screen';
import { Avatar } from '@/components/ui/Avatar';
import { Card } from '@/components/ui/Card';
import { ErrorCard, Skeleton } from '@/components/ui/States';
import { useI18n } from '@/i18n';
import { useAuth } from '@/store/auth';
import { toast } from '@/store/toast';
import { useTheme } from '@/theme/ThemeProvider';

/** Home (mockup 04): one GET /home call. Phone first: one column; from 900 px the gamification cards move to a right column. */
export default function HomeTab() {
  const status = useAuth((s) => s.status);
  return status === 'signedIn' ? <StudentHome /> : <GuestHome />;
}

function useShortcuts(): Shortcut[] {
  const { t } = useI18n();
  const router = useRouter();
  return [
    { key: 'lessons', label: t('home.lessons'), icon: 'play-circle', tile: 'indigo', onPress: () => router.push('/lessons' as Href) },
    { key: 'bank', label: t('home.bank'), icon: 'library', tile: 'amber', onPress: () => router.push('/questions') },
    { key: 'exam', label: t('home.exam'), icon: 'create', tile: 'rose', onPress: () => router.push('/exam') },
    { key: 'ai', label: t('home.ai'), icon: 'sparkles', tile: 'violet', onPress: () => router.push('/ai' as Href) },
  ];
}

function StudentHome() {
  const { t, d, glyph } = useI18n();
  const { space, layout } = useTheme();
  const { width } = useWindowDimensions();
  const wide = width >= layout.wideBreakpoint;
  const router = useRouter();
  const home = useHome();
  const me = useMe();
  const shortcuts = useShortcuts();

  // Subject glyphs and colours for recent exams, from the (cached) subject list of the student's batch.
  const academic = me.data?.academic;
  const subjects = useSubjects(academic?.batch?.id, academic?.group?.code);
  const looks = useMemo<Record<string, SubjectLook>>(
    () => Object.fromEntries((subjects.data?.subjects ?? []).map((s) => [s.code, { glyph: glyph(s), colour: s.colour }])),
    [subjects.data, glyph]);

  const toPractice = () => router.push('/exam?mode=practice' as Href);
  const toMock = () => router.push('/exam?mode=mock' as Href);
  const toAttempt = (id: string) => router.push(`/exam/${id}` as Href);
  const toResult = (id: string) => router.push(`/result/${id}` as Href);
  const practice = useStartPractice();
  const practiseTopic = (topic: string) => practice.mutate({ topic }, {
    onSuccess: (a) => toAttempt(a.id),
    onError: (e) => toast(errorText(e, t, d), 'danger'),
  });

  const header = (
    <HomeHeader
      left={home.data ? <TopStats streak={home.data.stats.currentStreak} activeToday={home.data.stats.activeToday} /> : null}
      right={(
        <Pressable onPress={() => router.push('/profile' as Href)} accessibilityRole="button" accessibilityLabel={t('common.profile')} hitSlop={6}>
          <Avatar name={me.data?.name} uri={me.data?.avatarUrl} size={36} />
        </Pressable>
      )} />
  );

  let body: ReactNode;
  if (home.isPending) body = <HomeSkeleton wide={wide} />;
  else if (home.isError) body = <ErrorCard onRetry={() => void home.refetch()} />;
  else {
    const h = home.data;
    // Same order as the reference layout: main card, shortcuts, continue, today's classes, getting started, leaderboard.
    const main = (
      <>
        <HeroCard name={me.data?.name} goal={h.dailyGoal} onPractice={toPractice} onMock={toMock} />
        <Shortcuts items={shortcuts} />
        {h.resume ? <ResumeCard resume={h.resume} onPress={() => toAttempt(h.resume!.attemptId)} /> : null}
        <LessonsSoonCard />
        {wide ? <RecentExams items={h.recentExams} subjects={looks} onOpen={toResult} onStart={toPractice} /> : null}
      </>
    );
    const side = (
      <>
        <SetupCard setup={h.setup} />
        <LeagueCard league={h.league} />
        {wide ? null : <RecentExams items={h.recentExams} subjects={looks} onOpen={toResult} onStart={toPractice} />}
        <ReportCard report={h.report} onPractice={(topic) => practiseTopic(topic)} />
        <StreakCard stats={h.stats} week={h.week} />
      </>
    );
    body = wide ? (
      <View style={{ flexDirection: 'row', gap: space.lg, alignItems: 'flex-start' }}>
        <View style={{ flex: 1.6, gap: space.lg }}>{main}</View>
        <View style={{ flex: 1, gap: space.lg }}>{side}</View>
      </View>
    ) : <>{main}{side}</>;
  }

  return (
    <Screen title={t('tabs.home')} header={header} refreshing={home.isRefetching} onRefresh={() => void home.refetch()}>
      {body}
    </Screen>
  );
}

function GuestHome() {
  const { t } = useI18n();
  const router = useRouter();
  const leaveGuest = useAuth((s) => s.leaveGuest);
  const shortcuts = useShortcuts();
  const header = (
    <HomeHeader right={(
      <Pressable onPress={() => router.push('/profile' as Href)} accessibilityRole="button" accessibilityLabel={t('common.profile')} hitSlop={6}>
        <Avatar size={36} />
      </Pressable>
    )} />
  );
  return (
    <Screen title={t('tabs.home')} header={header}>
      <GuestHero onSignIn={() => { leaveGuest(); router.replace('/login'); }} />
      <Shortcuts items={shortcuts} />
      <LessonsSoonCard />
    </Screen>
  );
}

/** Who is signed in, their batch, and sign out (until Settings, T9.x, exists). */
/** Home's top bar: streak and points on the left, the logo in the middle, the avatar (profile page) on the right. */
function HomeHeader({ left, right }: { left?: ReactNode; right: ReactNode }) {
  const { colors, layout, space } = useTheme();
  return (
    <View style={{ height: layout.topBar, flexDirection: 'row', alignItems: 'center', paddingHorizontal: space.lg, backgroundColor: colors.surface,
      borderBottomWidth: 1, borderBottomColor: colors.border }}>
      <View style={{ flex: 1, flexDirection: 'row', gap: space.xs }}>{left}</View>
      <Logo />
      <View style={{ flex: 1, alignItems: 'flex-end' }}>{right}</View>
    </View>
  );
}

function HomeSkeleton({ wide }: { wide: boolean }) {
  const { space, radius } = useTheme();
  const block = (h: number) => <Card><View style={{ gap: space.sm }}><Skeleton width="50%" /><Skeleton height={h} radius={radius.md} /></View></Card>;
  const main = <><Skeleton height={150} radius={radius.xl} />{block(60)}{block(48)}</>;
  const side = <>{block(80)}{block(100)}</>;
  return wide ? (
    <View style={{ flexDirection: 'row', gap: space.lg }}>
      <View style={{ flex: 1.6, gap: space.lg }}>{main}</View>
      <View style={{ flex: 1, gap: space.lg }}>{side}</View>
    </View>
  ) : <View style={{ gap: space.lg }}>{main}{side}</View>;
}
