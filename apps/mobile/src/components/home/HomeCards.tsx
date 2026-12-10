import { Ionicons } from '@expo/vector-icons';
import type { HomeDto, LeagueCardDto, RecentAttempt, StreakDayDto } from '@sikkhamontri/api-client';
import { LinearGradient } from 'expo-linear-gradient';
import type { ComponentProps, ReactNode } from 'react';
import { Pressable, View } from 'react-native';
import { Avatar } from '@/components/ui/Avatar';
import { Badge } from '@/components/ui/Badge';
import { Card } from '@/components/ui/Card';
import { ProgressRing } from '@/components/ui/ProgressRing';
import { EmptyState, ProgressBar } from '@/components/ui/States';
import { SubjectTile } from '@/components/ui/SubjectTile';
import { Txt } from '@/components/ui/Txt';
import { useI18n } from '@/i18n';
import { useTheme } from '@/theme/ThemeProvider';
import { gradients, heroOverlay, type TileName } from '@/theme/tokens';

type IconName = ComponentProps<typeof Ionicons>['name'];

const DAY = 24 * 60 * 60 * 1000;
const DHAKA = 6 * 60 * 60 * 1000;
const dhakaDay = (ms: number) => Math.floor((ms + DHAKA) / DAY);

/** "সুপ্রভাত" … by the hour in Bangladesh. */
export function greetingKey(now = Date.now()): string {
  const h = new Date(now + DHAKA).getUTCHours();
  if (h >= 5 && h < 12) return 'home.greetMorning';
  if (h >= 12 && h < 15) return 'home.greetNoon';
  if (h >= 15 && h < 18) return 'home.greetAfternoon';
  if (h >= 18 && h < 21) return 'home.greetEvening';
  return 'home.greetNight';
}

/** আজ / গতকাল / ৩ দিন আগে, by Bangladesh calendar days. */
export function useRelativeDay() {
  const { t, n } = useI18n();
  return (iso: string, now = Date.now()) => {
    const diff = dhakaDay(now) - dhakaDay(new Date(iso).getTime());
    if (diff <= 0) return t('home.today');
    if (diff === 1) return t('home.yesterday');
    return t('home.daysAgo', { n: n(diff) });
  };
}

function SectionHead({ title, right }: { title: string; right?: ReactNode }) {
  return (
    <View style={{ flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between' }}>
      <Txt size="lg" weight="bold" accessibilityRole="header">{title}</Txt>
      {right}
    </View>
  );
}

export function IconTile({ icon, tile, size = 40 }: { icon: IconName; tile: TileName; size?: number }) {
  const { tiles, radius } = useTheme();
  return (
    <View style={{ width: size, height: size, borderRadius: radius.md, backgroundColor: tiles[tile].bg, alignItems: 'center', justifyContent: 'center' }}>
      <Ionicons name={icon} size={size * 0.5} color={tiles[tile].fg} />
    </View>
  );
}

// ---------- top bar ----------

/** Streak and points pills for the top bar (mockup 04). */
/** Streak pill (and points when given) for Home's top bar. */
export function TopStats({ streak, points, activeToday }: { streak: number; points?: number; activeToday: boolean }) {
  const { tiles, radius, space } = useTheme();
  const { t, n } = useI18n();
  const pill = (icon: IconName, tile: TileName, value: string, label: string) => (
    <View accessible accessibilityLabel={label}
      style={{ flexDirection: 'row', alignItems: 'center', gap: 4, paddingHorizontal: space.sm + 2, height: 32, borderRadius: radius.full, backgroundColor: tiles[tile].bg }}>
      <Ionicons name={icon} size={16} color={tiles[tile].fg} />
      <Txt size="sm" weight="bold" style={{ color: tiles[tile].fg }}>{value}</Txt>
    </View>
  );
  return (
    <>
      {pill(activeToday ? 'flame' : 'flame-outline', 'orange', n(streak), t('home.statStreak', { n: n(streak) }))}
      {points === undefined ? null : pill('star', 'amber', n(points), t('home.statPoints', { n: n(points) }))}
    </>
  );
}

// ---------- hero ----------

/** The day's single most useful action first: daily goal ring, quick practice, mock (mockup 04 hero). */
export function HeroCard({ name, goal, onPractice, onMock }: {
  name?: string | null; goal: HomeDto['dailyGoal']; onPractice: () => void; onMock: () => void;
}) {
  const { radius, space, colors } = useTheme();
  const { t, n } = useI18n();
  const greet = t(greetingKey());
  const first = name?.trim().split(/\s+/)[0];
  const left = Math.max(0, goal.target - goal.answered);
  return (
    <LinearGradient colors={[...gradients.hero]} start={{ x: 0, y: 0 }} end={{ x: 1, y: 1 }} style={{ borderRadius: radius.xl, padding: space.lg + 2, gap: space.lg }}>
      <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.md }}>
        <View style={{ flex: 1, gap: 2 }}>
          <Txt size="sm" style={{ color: heroOverlay.text2 }}>{first ? t('home.greeting', { greet, name: first }) : t('home.greetingNoName', { greet })}</Txt>
          <Txt size="lg" weight="bold" style={{ color: heroOverlay.solid }}>{t('home.goalTitle', { n: n(goal.target) })}</Txt>
          <Txt size="xs" style={{ color: heroOverlay.text2 }}>
            {goal.met ? t('home.goalDone', { bonus: n(goal.bonus) }) : t('home.goalLeft', { n: n(left), bonus: n(goal.bonus) })}
          </Txt>
        </View>
        <View accessible accessibilityLabel={t('home.goalA11y', { done: n(goal.answered), target: n(goal.target) })}>
          <ProgressRing value={goal.target ? goal.answered / goal.target : 0} size={60} stroke={6} color={heroOverlay.solid} track={heroOverlay.track}>
            {goal.met
              ? <Ionicons name="checkmark" size={26} color={heroOverlay.solid} />
              : <Txt size="lg" weight="bold" style={{ color: heroOverlay.solid }}>{n(goal.answered)}</Txt>}
          </ProgressRing>
        </View>
      </View>
      <View style={{ flexDirection: 'row', gap: space.sm }}>
        <Pressable onPress={onPractice} accessibilityRole="button"
          style={({ pressed }) => ({ flex: 1, height: 44, borderRadius: radius.md, backgroundColor: heroOverlay.solid, flexDirection: 'row', gap: 6, alignItems: 'center', justifyContent: 'center', opacity: pressed ? 0.85 : 1 })}>
          <Ionicons name="flash" size={18} color={colors.primary} />
          <Txt weight="bold" style={{ color: colors.primary }}>{t('home.quickPractice')}</Txt>
        </Pressable>
        <Pressable onPress={onMock} accessibilityRole="button"
          style={({ pressed }) => ({ flex: 1, height: 44, borderRadius: radius.md, backgroundColor: heroOverlay.soft, alignItems: 'center', justifyContent: 'center', opacity: pressed ? 0.85 : 1 })}>
          <Txt weight="bold" style={{ color: heroOverlay.solid }}>{t('home.mockExam')}</Txt>
        </Pressable>
      </View>
    </LinearGradient>
  );
}

/** Guest hero: what signing in gives, with the sign-in button. */
export function GuestHero({ onSignIn }: { onSignIn: () => void }) {
  const { radius, space, colors } = useTheme();
  const { t } = useI18n();
  return (
    <LinearGradient colors={[...gradients.hero]} start={{ x: 0, y: 0 }} end={{ x: 1, y: 1 }} style={{ borderRadius: radius.xl, padding: space.lg + 2, gap: space.md }}>
      <Txt size="xl" weight="bold" style={{ color: heroOverlay.solid }}>{t('home.guestTitle')}</Txt>
      <Txt style={{ color: heroOverlay.text2 }}>{t('home.guestText')}</Txt>
      <Pressable onPress={onSignIn} accessibilityRole="button"
        style={({ pressed }) => ({ alignSelf: 'flex-start', height: 44, paddingHorizontal: space.xl, borderRadius: radius.md, backgroundColor: heroOverlay.solid, justifyContent: 'center', opacity: pressed ? 0.85 : 1 })}>
        <Txt weight="bold" style={{ color: colors.primary }}>{t('common.signIn')}</Txt>
      </Pressable>
    </LinearGradient>
  );
}

// ---------- shortcuts ----------

export interface Shortcut { key: string; label: string; icon: IconName; tile: TileName; onPress: () => void }

/** Four big shortcuts: question bank, exam, lessons, AI tutor. */
export function Shortcuts({ items }: { items: Shortcut[] }) {
  const { space } = useTheme();
  return (
    <Card style={{ flexDirection: 'row', justifyContent: 'space-between', paddingHorizontal: space.md }}>
      {items.map((s) => (
        <Pressable key={s.key} onPress={s.onPress} accessibilityRole="button" accessibilityLabel={s.label}
          style={({ pressed }) => ({ flex: 1, alignItems: 'center', gap: 6, opacity: pressed ? 0.7 : 1 })}>
          <IconTile icon={s.icon} tile={s.tile} size={52} />
          <Txt size="xs" weight="semibold" align="center" numberOfLines={1}>{s.label}</Txt>
        </Pressable>
      ))}
    </Card>
  );
}

// ---------- resume ----------

export function ResumeCard({ resume, onPress }: { resume: NonNullable<HomeDto['resume']>; onPress: () => void }) {
  const { colors, space } = useTheme();
  const { t, n } = useI18n();
  return (
    <Pressable onPress={onPress} accessibilityRole="button">
      <Card style={{ gap: space.md, borderColor: colors.primary }}>
        <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.md }}>
          <IconTile icon="play" tile="indigo" />
          <View style={{ flex: 1 }}>
            <Txt size="xs" color="primary" weight="semibold">{t('home.resumeTitle')}</Txt>
            <Txt weight="bold" numberOfLines={1}>{resume.title}</Txt>
          </View>
          <Txt size="sm" weight="bold" color="primary">{t('home.resumeAction')}</Txt>
          <Ionicons name="chevron-forward" size={18} color={colors.primary} />
        </View>
        <ProgressBar value={resume.questionCount ? resume.answered / resume.questionCount : 0} />
        <Txt size="xs" color="text3">{t('home.resumeProgress', { done: n(resume.answered), total: n(resume.questionCount) })}</Txt>
      </Card>
    </Pressable>
  );
}

// ---------- lessons (M5) ----------

export function LessonsSoonCard() {
  const { space } = useTheme();
  const { t } = useI18n();
  return (
    <Card style={{ flexDirection: 'row', alignItems: 'center', gap: space.md }}>
      <IconTile icon="videocam" tile="teal" size={44} />
      <View style={{ flex: 1, gap: 2 }}>
        <Txt weight="bold">{t('home.lessonsTitle')}</Txt>
        <Txt size="xs" color="text2">{t('home.lessonsSoon')}</Txt>
      </View>
      <Badge label={t('home.soon')} tone="info" />
    </Card>
  );
}

// ---------- recent exams ----------

export interface SubjectLook { glyph: string; colour?: string | null }

export function RecentExams({ items, subjects, onOpen, onStart }: {
  items: RecentAttempt[]; subjects: Record<string, SubjectLook>; onOpen: (attemptId: string) => void; onStart: () => void;
}) {
  const { colors, space } = useTheme();
  const { t, n } = useI18n();
  const relative = useRelativeDay();
  return (
    <View style={{ gap: space.md }}>
      <SectionHead title={t('home.recentTitle')} />
      {items.length === 0 ? (
        <Card><EmptyState icon="document-text-outline" title={t('home.recentEmptyTitle')} text={t('home.recentEmptyText')} action={{ title: t('home.quickPractice'), onPress: onStart }} /></Card>
      ) : items.map((r) => {
        const look = (r.subjectCode && subjects[r.subjectCode]) || { glyph: r.heading.charAt(0) };
        const tone = r.accuracyPct >= 80 ? colors.success : r.accuracyPct >= 50 ? colors.accent : colors.danger;
        return (
          <Pressable key={r.attemptId} onPress={() => onOpen(r.attemptId)} accessibilityRole="button">
            <Card tight style={{ flexDirection: 'row', alignItems: 'center', gap: space.md }}>
              <SubjectTile glyph={look.glyph} colour={look.colour} size={44} />
              <View style={{ flex: 1, gap: 2 }}>
                <Txt size="sm" weight="bold" numberOfLines={1}>{r.heading}</Txt>
                <Txt size="xs" color="text3" numberOfLines={1}>{[r.detail, relative(r.submittedAt)].filter(Boolean).join(' · ')}</Txt>
              </View>
              <View style={{ alignItems: 'flex-end' }}>
                <Txt weight="bold" style={{ color: tone }}>{`${n(r.correct)}/${n(r.questionCount)}`}</Txt>
                <Txt size="xs" color="text3">{`${n(r.accuracyPct)}%`}</Txt>
              </View>
            </Card>
          </Pressable>
        );
      })}
    </View>
  );
}

// ---------- league ----------

export function LeagueCard({ league }: { league: LeagueCardDto }) {
  const { colors, space, radius } = useTheme();
  const { t, n, pick } = useI18n();
  const subtitle = !league.unlocked ? t('home.leagueLocked', { n: n(league.examsNeeded) })
    : league.pointsToPromotion > 0 && league.nextNameBn ? t('home.leagueToPromote', { league: pick(league.nextNameBn, league.nextNameEn), n: n(league.pointsToPromotion) })
    : league.nextNameBn ? t('home.leagueInZone') : t('home.leagueTop');
  const progress = !league.unlocked ? 0 : league.pointsToPromotion > 0 ? league.weekPoints / (league.weekPoints + league.pointsToPromotion) : 1;
  return (
    <Card style={{ gap: space.md }}>
      <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.md }}>
        <IconTile icon={league.unlocked ? 'trophy' : 'lock-closed'} tile="slate" size={40} />
        <View style={{ flex: 1 }}>
          <Txt weight="bold">{pick(league.nameBn, league.nameEn)}</Txt>
          <Txt size="xs" color="text3">{subtitle}</Txt>
        </View>
      </View>
      <ProgressBar value={progress} color={colors.accent} />
      {league.unlocked && league.rank ? (
        <Txt size="xs" color="text2">{t('home.leagueRank', { rank: n(league.rank), members: n(league.members) })}</Txt>
      ) : null}
      {league.rows.map((r) => (
        <View key={r.rank} style={{
          flexDirection: 'row', alignItems: 'center', gap: space.md, paddingVertical: space.sm, paddingHorizontal: space.sm,
          marginHorizontal: -space.sm, borderRadius: radius.md, backgroundColor: r.isMe ? colors.primary50 : 'transparent',
        }}>
          <Txt size="sm" weight="bold" color={r.isMe ? 'primary' : 'text2'} style={{ width: 28 }}>{n(r.rank)}</Txt>
          <Avatar name={r.name} uri={r.avatarUrl} size={32} />
          <Txt size="sm" weight={r.isMe ? 'bold' : 'regular'} style={{ flex: 1 }} numberOfLines={1}>{r.isMe ? t('home.you') : r.name}</Txt>
          <Txt size="sm" weight="bold">{n(r.points)}</Txt>
        </View>
      ))}
    </Card>
  );
}

// ---------- streak ----------

export function StreakCard({ stats, week }: { stats: HomeDto['stats']; week: StreakDayDto[] }) {
  const { colors, space, tiles } = useTheme();
  const { t, n } = useI18n();
  const dot = (d: StreakDayDto, i: number) => {
    const look: Record<string, { bg: string; fg: string; icon?: IconName; border?: string }> = {
      active: { bg: tiles.orange.bg, fg: tiles.orange.fg, icon: 'flame' },
      frozen: { bg: tiles.sky.bg, fg: tiles.sky.fg, icon: 'snow' },
      today: { bg: colors.surface, fg: colors.primary, border: colors.primary },
      missed: { bg: colors.surface2, fg: colors.text3, icon: 'close' },
      upcoming: { bg: colors.surface2, fg: colors.text3 },
    };
    const l = look[d.status] ?? look.upcoming;
    return (
      <View key={d.date} style={{ alignItems: 'center', gap: 4 }}>
        <View style={{ width: 32, height: 32, borderRadius: 16, backgroundColor: l.bg, alignItems: 'center', justifyContent: 'center', borderWidth: l.border ? 2 : 0, borderColor: l.border, borderStyle: 'dashed' }}>
          {l.icon ? <Ionicons name={l.icon} size={16} color={l.fg} /> : null}
        </View>
        <Txt size="xs" color={d.status === 'today' ? 'primary' : 'text3'} weight={d.status === 'today' ? 'bold' : 'regular'}>{t(`home.wd${i}`)}</Txt>
      </View>
    );
  };
  return (
    <Card style={{ gap: space.md }}>
      <View style={{ flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between' }}>
        <Txt weight="bold">{t('home.streakTitle')}</Txt>
        {stats.freezesLeft > 0 ? <Badge label={t('home.freezes', { n: n(stats.freezesLeft) })} tone="info" /> : null}
      </View>
      <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.sm }}>
        <Ionicons name="flame" size={30} color={tiles.orange.fg} />
        <Txt size="xxl" weight="bold">{t('home.streakDays', { count: stats.currentStreak, n: n(stats.currentStreak) })}</Txt>
      </View>
      <View style={{ flexDirection: 'row', justifyContent: 'space-between' }}>{week.map(dot)}</View>
      <Txt size="xs" color={stats.activeToday ? 'success' : 'text2'}>{stats.activeToday ? t('home.streakDone') : t('home.streakPending')}</Txt>
    </Card>
  );
}

// ---------- setup checklist ----------

export function SetupCard({ setup }: { setup: HomeDto['setup'] }) {
  const { colors, space } = useTheme();
  const { t, n } = useI18n();
  if (setup.percent >= 100) return null;
  return (
    <Card style={{ gap: space.md }}>
      <View style={{ flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between' }}>
        <Txt weight="bold">{t('home.setupTitle')}</Txt>
        <Txt size="sm" weight="bold" color="primary">{`${n(setup.percent)}%`}</Txt>
      </View>
      <ProgressBar value={setup.percent / 100} />
      {setup.tasks.map((task) => (
        <View key={task.code} style={{ flexDirection: 'row', alignItems: 'center', gap: space.sm }}>
          <Ionicons name={task.done ? 'checkmark-circle' : 'ellipse-outline'} size={20} color={task.done ? colors.success : colors.text3} />
          <Txt size="sm" color={task.done ? 'text3' : 'text'} style={{ flex: 1, textDecorationLine: task.done ? 'line-through' : 'none' }}>
            {t(`home.setup_${task.code}`, { n: n(task.target) })}
          </Txt>
          {!task.done && task.target > 1 ? <Txt size="xs" color="text3">{`${n(task.progress)}/${n(task.target)}`}</Txt> : null}
        </View>
      ))}
    </Card>
  );
}

// ---------- personalised report ----------

export function ReportCard({ report, onPractice }: { report: HomeDto['report']; onPractice: (topicId: string, title: string) => void }) {
  const { space } = useTheme();
  const { t, n, pick } = useI18n();
  return (
    <Card style={{ gap: space.md }}>
      <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.md }}>
        <IconTile icon={report.unlocked ? 'analytics' : 'lock-closed'} tile="violet" size={40} />
        <View style={{ flex: 1 }}>
          <Txt weight="bold">{t('home.reportTitle')}</Txt>
          <Txt size="xs" color="text3">
            {!report.unlocked ? t('home.reportLocked', { count: report.examsNeeded, n: n(report.examsNeeded) }) : report.weakTopics.length ? t('home.reportReady') : t('home.reportEmpty')}
          </Txt>
        </View>
      </View>
      {report.weakTopics.map((w) => (
        <View key={w.topicId} style={{ flexDirection: 'row', alignItems: 'center', gap: space.sm }}>
          <View style={{ flex: 1 }}>
            <Txt size="sm" weight="semibold" numberOfLines={1}>{pick(w.topicBn, w.topicEn)}</Txt>
            {w.chapterBn ? <Txt size="xs" color="text3" numberOfLines={1}>{pick(w.chapterBn, w.chapterEn)}</Txt> : null}
          </View>
          <Badge label={t('home.accuracy', { n: n(w.accuracyPct) })} tone={w.accuracyPct < 50 ? 'danger' : 'warn'} />
          <Pressable onPress={() => onPractice(w.topicId, pick(w.topicBn, w.topicEn))} accessibilityRole="button" hitSlop={8}>
            <Txt size="sm" weight="bold" color="primary">{t('home.practice')}</Txt>
          </Pressable>
        </View>
      ))}
    </Card>
  );
}
