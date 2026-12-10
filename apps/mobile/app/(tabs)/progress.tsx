import { useRouter, type Href } from 'expo-router';
import type { SubjectProgressDto } from '@sikkhamontri/api-client';
import { useMemo, useState } from 'react';
import { useWindowDimensions, View } from 'react-native';
import { ApiError } from '@/api/http';
import { useProgress } from '@/api/me';
import { useMe, useSubjects } from '@/api/queries';
import { Badges, PointsChart, ProgressHeader, ReportTeaser, StreakCalendar, SubjectReport } from '@/components/progress/ProgressCards';
import { Screen } from '@/components/shell/Screen';
import { IconButton } from '@/components/ui/IconButton';
import { useAuth } from '@/store/auth';
import { toast } from '@/store/toast';
import { Card } from '@/components/ui/Card';
import { EmptyState, ErrorCard, Skeleton } from '@/components/ui/States';
import { useI18n } from '@/i18n';
import { useTheme } from '@/theme/ThemeProvider';

const pad = (v: number) => String(v).padStart(2, '0');
/** Today's year and month in Bangladesh. */
function dhakaMonth(): { y: number; m: number } {
  const dt = new Date(Date.now() + 6 * 3600_000);
  return { y: dt.getUTCFullYear(), m: dt.getUTCMonth() + 1 };
}

/**
 * Progress tab: header (stats, see friends), daily points (week arrows), subject-wise report with every subject of the
 * batch (0% until answered), streak calendar (month arrows), then badges and the report teaser.
 */
export default function ProgressScreen() {
  const { t, d, name, glyph } = useI18n();
  const { space, layout } = useTheme();
  const router = useRouter();
  const { width } = useWindowDimensions();
  const wide = width >= layout.wideBreakpoint;
  const now = dhakaMonth();
  const [weekOffset, setWeekOffset] = useState(0);
  const [ym, setYm] = useState(now);
  const month = `${ym.y}-${pad(ym.m)}`;
  const progress = useProgress(weekOffset, ym.y === now.y && ym.m === now.m ? undefined : month);
  const me = useMe();
  const status = useAuth((s) => s.status);
  const academic = me.data?.academic;
  const subjects = useSubjects(academic?.batch?.id, academic?.group?.code);
  const looks = useMemo(() => Object.fromEntries((subjects.data?.subjects ?? []).map((s) => [s.code, { glyph: glyph(s), colour: s.colour }])), [subjects.data, glyph]);
  const line = [name(academic?.batch), name(academic?.group), academic?.institutionName ? d(academic.institutionName) : ''].filter(Boolean).join(' · ');

  const shift = (delta: number) => setYm(({ y, m }) => {
    const total = y * 12 + (m - 1) + delta;
    return { y: Math.floor(total / 12), m: (total % 12) + 1 };
  });
  const canNext = ym.y * 12 + ym.m < now.y * 12 + now.m;

  let body;
  if (status !== 'signedIn') {
    body = (
      <Card>
        <EmptyState icon="stats-chart-outline" title={t('progress.signInTitle')} text={t('progress.signInText')}
          action={{ title: t('common.signIn'), onPress: () => { useAuth.getState().leaveGuest(); router.replace('/login'); } }} />
      </Card>
    );
  } else if (progress.isError) {
    body = progress.error instanceof ApiError && progress.error.code === 'not_unlocked' ? (
      <Card>
        <EmptyState icon="stats-chart-outline" title={t('progress.lockedTitle')} text={t('progress.lockedText')}
          action={{ title: t('progress.lockedAction'), onPress: () => router.push('/exam?mode=practice' as Href) }} />
      </Card>
    ) : <ErrorCard onRetry={() => void progress.refetch()} />;
  } else if (!progress.data) {
    body = <View style={{ gap: space.lg }}><Skeleton height={150} /><Skeleton height={200} /><Skeleton height={260} /></View>;
  } else {
    const p = progress.data;
    const header = (
      <ProgressHeader name={me.data?.name} avatarUrl={me.data?.avatarUrl} line={line} stats={p.stats} onFriends={() => toast(t('common.comingSoon'))}
        actions={<>
          <IconButton icon="settings-outline" label={t('profile.settings')} onPress={() => router.push('/profile' as Href)} />
          <IconButton icon="notifications-outline" label={t('profile.notifications')} onPress={() => toast(t('common.comingSoon'))} />
        </>} />
    );
    // Every subject of the batch, so a subject not practised yet shows 0% (as in the reference layout).
    const answered = new Map(p.subjects.map((s) => [s.code, s]));
    const all: SubjectProgressDto[] = [
      ...p.subjects,
      ...(subjects.data?.subjects ?? []).filter((s) => !answered.has(s.code))
        .map((s) => ({ code: s.code, nameBn: s.nameBn, nameEn: s.nameEn, correct: 0, wrong: 0, skipped: 0, accuracyPct: 0 })),
    ];
    const chart = <PointsChart week={p.week} onPrev={() => setWeekOffset((w) => w - 1)} onNext={() => setWeekOffset((w) => Math.min(0, w + 1))} />;
    const calendar = <StreakCalendar month={p.month} freezesLeft={p.stats.freezesLeft} onPrev={() => shift(-1)} onNext={() => shift(1)} canNext={canNext} />;
    const report = <SubjectReport subjects={all} looks={looks}
      onMistakes={(code) => router.push({ pathname: '/history', params: { tab: 'mistakes', subject: code } } as Href)} />;
    body = wide ? (
      <View style={{ flexDirection: 'row', gap: space.lg, alignItems: 'flex-start' }}>
        <View style={{ flex: 1.4, gap: space.lg }}>{header}{chart}{report}</View>
        <View style={{ flex: 1, gap: space.lg }}>{calendar}<Badges badges={p.badges} /><ReportTeaser report={p.report} /></View>
      </View>
    ) : (
      <>{header}{chart}{report}{calendar}<Badges badges={p.badges} /><ReportTeaser report={p.report} /></>
    );
  }

  return <Screen title={t('tabs.progress')} header={null} refreshing={progress.isRefetching} onRefresh={() => void progress.refetch()}>{body}</Screen>;
}
