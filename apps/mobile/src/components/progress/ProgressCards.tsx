import { Ionicons } from '@expo/vector-icons';
import type { BadgeDto, ProgressDto, SubjectProgressDto } from '@sikkhamontri/api-client';
import { useState, type ComponentProps, type ReactNode } from 'react';
import { Pressable, View } from 'react-native';
import { Avatar } from '@/components/ui/Avatar';
import { Card } from '@/components/ui/Card';
import { ProgressBar } from '@/components/ui/States';
import { SubjectTile } from '@/components/ui/SubjectTile';
import { Txt } from '@/components/ui/Txt';
import { useI18n } from '@/i18n';
import { useTheme } from '@/theme/ThemeProvider';

type IconName = ComponentProps<typeof Ionicons>['name'];

function Arrow({ dir, onPress, disabled, label }: { dir: 'back' | 'forward'; onPress: () => void; disabled?: boolean; label: string }) {
  const { colors } = useTheme();
  return (
    <Pressable onPress={onPress} disabled={disabled} accessibilityRole="button" accessibilityLabel={label} hitSlop={6}
      style={{ width: 36, height: 36, borderRadius: 18, alignItems: 'center', justifyContent: 'center', backgroundColor: colors.surface2, opacity: disabled ? 0.35 : 1 }}>
      <Ionicons name={dir === 'back' ? 'chevron-back' : 'chevron-forward'} size={18} color={colors.text} />
    </Pressable>
  );
}

/** Name, batch line, top-right actions (settings, notifications), the four stats (points, exams, rank, streak) and "see friends". */
export function ProgressHeader({ name, avatarUrl, line, stats, actions, onFriends }: {
  name?: string | null; avatarUrl?: string | null; line: string; stats: ProgressDto['stats']; actions?: ReactNode; onFriends: () => void;
}) {
  const { t, n } = useI18n();
  const { colors, space, radius } = useTheme();
  const items: { icon: IconName; color: string; value: string; label: string }[] = [
    { icon: 'star', color: colors.accent, value: n(stats.totalPoints), label: t('progress.points') },
    { icon: 'document-text', color: colors.info, value: n(stats.examsTaken), label: t('progress.exams') },
    { icon: 'trophy', color: colors.primary, value: t('progress.rankValue', { n: n(stats.rank) }), label: t('progress.rank') },
    { icon: 'flame', color: colors.danger, value: n(stats.currentStreak), label: t('progress.streak') },
  ];
  return (
    <Card style={{ gap: space.lg }}>
      <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.md }}>
        <Avatar name={name} uri={avatarUrl} size={56} />
        <View style={{ flex: 1 }}>
          <Txt size="lg" weight="bold" numberOfLines={1}>{name ?? ''}</Txt>
          <Txt size="xs" color="text2" numberOfLines={2}>{line}</Txt>
        </View>
        {actions ? <View style={{ flexDirection: 'row', gap: space.xs, alignSelf: 'flex-start' }}>{actions}</View> : null}
      </View>
      <View style={{ flexDirection: 'row', gap: space.sm }}>
        {items.map((it) => (
          <View key={it.label} accessible accessibilityLabel={`${it.label} ${it.value}`}
            style={{ flex: 1, alignItems: 'center', paddingVertical: space.md, borderRadius: radius.md, backgroundColor: colors.surface2, gap: 2 }}>
            <Ionicons name={it.icon} size={18} color={it.color} />
            <Txt weight="bold" numberOfLines={1}>{it.value}</Txt>
            <Txt size="xs" color="text3">{it.label}</Txt>
          </View>
        ))}
      </View>
      <Pressable onPress={onFriends} accessibilityRole="button"
        style={({ pressed }) => ({ flexDirection: 'row', alignItems: 'center', justifyContent: 'center', gap: space.sm, minHeight: 44,
          borderRadius: radius.md, borderWidth: 1, borderColor: colors.border, opacity: pressed ? 0.7 : 1 })}>
        <Ionicons name="people-outline" size={18} color={colors.primary} />
        <Txt size="sm" weight="semibold" color="primary">{t('progress.seeFriends')}</Txt>
      </Pressable>
    </Card>
  );
}

/**
 * Daily points for one week (Saturday–Friday): one series, so one colour and no legend. Bars are thin, rounded at the top
 * and sit on the baseline; only the best day carries a number, and tapping a bar shows its value.
 */
export function PointsChart({ week, onPrev, onNext }: { week: ProgressDto['week']; onPrev: () => void; onNext: () => void }) {
  const { t, n } = useI18n();
  const { colors, space, radius } = useTheme();
  const [picked, setPicked] = useState<number | null>(null);
  const max = Math.max(1, ...week.days.map((d) => d.points));
  const best = week.days.reduce((bi, d, i, a) => (d.points > a[bi].points ? i : bi), 0);
  const title = week.offset === 0 ? t('progress.thisWeek') : week.offset === -1 ? t('progress.lastWeek') : t('progress.weeksAgo', { n: n(-week.offset) });
  const PLOT = 120;
  const shown = picked ?? (week.days[best].points > 0 ? best : null);
  return (
    <Card style={{ gap: space.md }}>
      <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.sm }}>
        <View style={{ flex: 1 }}>
          <Txt weight="bold">{t('progress.dailyPoints')} · {title}</Txt>
          <Txt size="xs" color="text3">{t('progress.weekTotal', { n: n(week.total) })}</Txt>
        </View>
        <Arrow dir="back" onPress={() => { setPicked(null); onPrev(); }} disabled={week.offset <= -52} label={t('progress.prevWeek')} />
        <Arrow dir="forward" onPress={() => { setPicked(null); onNext(); }} disabled={week.offset >= 0} label={t('progress.nextWeek')} />
      </View>
      <View accessibilityLabel={t('progress.chartA11y')} style={{ flexDirection: 'row', alignItems: 'flex-end', gap: 2, height: PLOT + 22, borderBottomWidth: 1, borderBottomColor: colors.border }}>
        {week.days.map((d, i) => {
          const h = d.points === 0 ? 0 : Math.max(4, Math.round((d.points / max) * PLOT));
          const day = t(`home.wd${i}`);
          return (
            <Pressable key={d.date} onPress={() => setPicked(picked === i ? null : i)} accessibilityRole="button"
              accessibilityLabel={t('progress.dayPoints', { day, n: n(d.points) })}
              style={{ flex: 1, alignItems: 'center', justifyContent: 'flex-end', height: '100%' }}>
              {shown === i ? <Txt size="xs" weight="bold" style={{ marginBottom: 2 }}>{n(d.points)}</Txt> : null}
              <View style={{ width: '56%', maxWidth: 28, height: h, backgroundColor: shown === i ? colors.primary : colors.primary50,
                borderTopLeftRadius: 4, borderTopRightRadius: 4 }} />
            </Pressable>
          );
        })}
      </View>
      <View style={{ flexDirection: 'row', gap: 2 }}>
        {week.days.map((d, i) => <Txt key={d.date} size="xs" color="text3" align="center" style={{ flex: 1 }}>{t(`home.wd${i}`)}</Txt>)}
      </View>
      <View style={{ height: 0, borderRadius: radius.sm }} />
    </Card>
  );
}

/** A month of streak days (weeks start on Saturday), with arrows and the "N দিন পড়েছো · ফ্রিজ" caption. */
export function StreakCalendar({ month, freezesLeft, onPrev, onNext, canNext }: {
  month: ProgressDto['month']; freezesLeft: number; onPrev: () => void; onNext: () => void; canNext: boolean;
}) {
  const { t, n, d, month: monthLabel } = useI18n();
  const { colors, space, radius } = useTheme();
  const status = new Map(month.days.map((x) => [Number(x.date.slice(8, 10)), x.status]));
  const daysIn = new Date(Date.UTC(month.year, month.month, 0)).getUTCDate();
  const firstDow = new Date(Date.UTC(month.year, month.month - 1, 1)).getUTCDay(); // 0 = Sunday
  const lead = (firstDow + 1) % 7; // columns before day 1 when weeks start on Saturday
  const cells: (number | null)[] = [...Array(lead).fill(null), ...Array.from({ length: daysIn }, (_, i) => i + 1)];
  while (cells.length % 7) cells.push(null);
  return (
    <Card style={{ gap: space.md }}>
      <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.sm }}>
        <Txt weight="bold" style={{ flex: 1 }}>{monthLabel(month.month)} {d(month.year)}</Txt>
        <Arrow dir="back" onPress={onPrev} label={t('progress.prevMonth')} />
        <Arrow dir="forward" onPress={onNext} disabled={!canNext} label={t('progress.nextMonth')} />
      </View>
      <View style={{ flexDirection: 'row' }}>
        {Array.from({ length: 7 }, (_, i) => <Txt key={i} size="xs" color="text3" align="center" style={{ flex: 1 }}>{t(`home.wd${i}`)}</Txt>)}
      </View>
      <View style={{ flexDirection: 'row', flexWrap: 'wrap' }}>
        {cells.map((day, i) => {
          const s = day ? status.get(day) : undefined;
          const bg = s === 'active' ? colors.primary : s === 'frozen' ? colors.info50 : 'transparent';
          return (
            <View key={i} style={{ width: `${100 / 7}%`, aspectRatio: 1, padding: 3 }}>
              {day ? (
                <View accessible accessibilityLabel={`${d(day)} ${s === 'active' ? t('progress.calendarActive') : s === 'frozen' ? t('progress.calendarFrozen') : ''}`}
                  style={{ flex: 1, borderRadius: radius.sm, alignItems: 'center', justifyContent: 'center', backgroundColor: bg,
                    borderWidth: s === 'frozen' ? 1 : 0, borderColor: colors.info }}>
                  {s === 'frozen' ? <Ionicons name="snow-outline" size={12} color={colors.info} />
                    : <Txt size="xs" weight={s ? 'bold' : 'regular'} color={s === 'active' ? 'onPrimary' : 'text2'}>{d(day)}</Txt>}
                </View>
              ) : null}
            </View>
          );
        })}
      </View>
      <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.sm }}>
        <Ionicons name="flame" size={16} color={colors.danger} />
        <Txt size="sm" color="text2">{t('progress.calendarCaption', { n: n(month.activeDays), f: n(freezesLeft) })}</Txt>
      </View>
    </Card>
  );
}

/** Accuracy per subject; a row opens to correct / wrong / skipped and a link to its mistakes. */
export function SubjectReport({ subjects, looks, onMistakes }: {
  subjects: SubjectProgressDto[]; looks: Record<string, { glyph: string; colour?: string | null }>; onMistakes: (code: string) => void;
}) {
  const { t, n, name } = useI18n();
  const { colors, space } = useTheme();
  const [open, setOpen] = useState<string | null>(null);
  const tone = (pct: number) => (pct >= 80 ? colors.success : pct >= 60 ? colors.primary : pct >= 40 ? colors.accent : colors.danger);
  return (
    <Card style={{ gap: space.xs }}>
      <View style={{ flexDirection: 'row', justifyContent: 'space-between', marginBottom: space.xs }}>
        <Txt weight="bold">{t('progress.subjects')}</Txt>
        <Txt size="xs" color="text3">{t('progress.accuracy')}</Txt>
      </View>
      {subjects.length === 0 ? <Txt size="sm" color="text3">{t('progress.noSubjects')}</Txt> : null}
      {subjects.map((s, i) => {
        const expanded = open === s.code;
        const look = looks[s.code];
        return (
          <View key={s.code} style={{ borderTopWidth: i ? 1 : 0, borderTopColor: colors.border, paddingVertical: space.sm, gap: space.sm }}>
            <Pressable onPress={() => setOpen(expanded ? null : s.code)} accessibilityRole="button" accessibilityState={{ expanded }}
              style={{ flexDirection: 'row', alignItems: 'center', gap: space.md, minHeight: 44 }}>
              <SubjectTile glyph={look?.glyph ?? name(s).slice(0, 1)} colour={look?.colour} size={36} />
              <View style={{ flex: 1, gap: 6 }}>
                <View style={{ flexDirection: 'row', justifyContent: 'space-between' }}>
                  <Txt size="sm" weight="semibold">{name(s)}</Txt>
                  <Txt size="sm" weight="bold" style={{ color: tone(s.accuracyPct) }}>{n(s.accuracyPct)}%</Txt>
                </View>
                <ProgressBar value={s.accuracyPct / 100} color={tone(s.accuracyPct)} />
              </View>
              <Ionicons name={expanded ? 'chevron-up' : 'chevron-down'} size={18} color={colors.text3} />
            </Pressable>
            {expanded ? (
              <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.md, paddingLeft: 48, flexWrap: 'wrap' }}>
                <Txt size="xs" color="success">{t('progress.correctN', { n: n(s.correct) })}</Txt>
                <Txt size="xs" color="danger">{t('progress.wrongN', { n: n(s.wrong) })}</Txt>
                <Txt size="xs" color="text3">{t('progress.skippedN', { n: n(s.skipped) })}</Txt>
                <View style={{ flex: 1 }} />
                <Pressable onPress={() => onMistakes(s.code)} accessibilityRole="link" hitSlop={6}>
                  <Txt size="xs" weight="semibold" color="primary">{t('progress.seeMistakes')}</Txt>
                </Pressable>
              </View>
            ) : null}
          </View>
        );
      })}
    </Card>
  );
}

const BADGE_ICON: Record<string, IconName> = {
  streak_7: 'flame', first_perfect: 'ribbon', questions_100: 'checkmark-done', goal_7: 'flag', exams_10: 'document-text',
  subjects_5: 'library', points_500: 'star', streak_30: 'bonfire', perfect_5: 'medal', questions_500: 'school',
  exams_50: 'trophy', points_2000: 'diamond',
};

export function Badges({ badges }: { badges: BadgeDto[] }) {
  const { t, n } = useI18n();
  const { colors, space, radius } = useTheme();
  const earned = badges.filter((b) => b.earned).length;
  return (
    <Card style={{ gap: space.md }}>
      <View style={{ flexDirection: 'row', justifyContent: 'space-between' }}>
        <Txt weight="bold">{t('progress.badges')}</Txt>
        <Txt size="sm" color="text2">{t('progress.badgesCount', { n: n(earned), total: n(badges.length) })}</Txt>
      </View>
      <View style={{ flexDirection: 'row', flexWrap: 'wrap', rowGap: space.md }}>
        {badges.map((b) => (
          <View key={b.code} accessible accessibilityLabel={`${t(`progress.badge_${b.code}`)}${b.earned ? '' : `, ${t('progress.badgeLocked')}`}`}
            style={{ width: '25%', alignItems: 'center', gap: 4, opacity: b.earned ? 1 : 0.45 }}>
            <View style={{ width: 48, height: 48, borderRadius: radius.full, alignItems: 'center', justifyContent: 'center',
              backgroundColor: b.earned ? colors.accent50 : colors.surface2 }}>
              <Ionicons name={b.earned ? BADGE_ICON[b.code] ?? 'star' : 'lock-closed'} size={22} color={b.earned ? colors.accent : colors.text3} />
            </View>
            <Txt size="xs" color={b.earned ? 'text' : 'text3'} align="center" numberOfLines={2}>{t(`progress.badge_${b.code}`)}</Txt>
          </View>
        ))}
      </View>
    </Card>
  );
}

export function ReportTeaser({ report }: { report: ProgressDto['report'] }) {
  const { t, n } = useI18n();
  const { colors, space, radius } = useTheme();
  return (
    <Card style={{ flexDirection: 'row', alignItems: 'center', gap: space.md }}>
      <View style={{ width: 44, height: 44, borderRadius: radius.md, backgroundColor: colors.primary50, alignItems: 'center', justifyContent: 'center' }}>
        <Ionicons name="analytics" size={22} color={colors.primary} />
      </View>
      <View style={{ flex: 1 }}>
        <Txt weight="bold">{t('progress.report')}</Txt>
        <Txt size="xs" color="text3">{report.unlocked ? t('progress.reportText') : t('progress.reportLocked', { count: report.examsNeeded, n: n(report.examsNeeded) })}</Txt>
      </View>
      {report.unlocked ? <Txt size="xs" color="text3">{t('common.soon')}</Txt> : <Ionicons name="lock-closed" size={18} color={colors.text3} />}
    </Card>
  );
}
