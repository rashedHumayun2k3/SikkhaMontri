import { Ionicons } from '@expo/vector-icons';
import type { AttemptResultDto, ReviewItemDto } from '@sikkhamontri/api-client';
import { LinearGradient } from 'expo-linear-gradient';
import { useLocalSearchParams, useRouter } from 'expo-router';
import { useMemo, useState } from 'react';
import { ActivityIndicator, ScrollView, useWindowDimensions, View } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';
import { errorText } from '@/api/errors';
import { useAttemptResult, useRetake, useStartPractice } from '@/api/exams';
import { useHome } from '@/api/home';
import { useQuestion } from '@/api/questions';
import { ExplanationPanel } from '@/components/question/ExplanationPanel';
import { MathText } from '@/components/question/MathText';
import { OptionButton, optionLetter, type OptionState } from '@/components/question/OptionButton';
import { PageScreen } from '@/components/shell/PageScreen';
import { Button } from '@/components/ui/Button';
import { Card } from '@/components/ui/Card';
import { Chip } from '@/components/ui/Chip';
import { EmptyState, ErrorCard, ProgressBar } from '@/components/ui/States';
import { Txt } from '@/components/ui/Txt';
import { useI18n } from '@/i18n';
import { toast } from '@/store/toast';
import { useTheme } from '@/theme/ThemeProvider';
import { gradients, heroOverlay } from '@/theme/tokens';

type Filter = 'all' | 'wrong' | 'skipped' | 'correct';
const statusOf = (r: ReviewItemDto): Exclude<Filter, 'all'> => (r.selected == null ? 'skipped' : r.isCorrect ? 'correct' : 'wrong');

/** Mockup 12: score, points, streak, accuracy, time, rank, the correct/wrong/skipped bar, the filtered review and topic results. */
export default function ResultScreen() {
  const { attemptId } = useLocalSearchParams<{ attemptId: string }>();
  const { t } = useI18n();
  const { colors, layout } = useTheme();
  const { width } = useWindowDimensions();
  const result = useAttemptResult(attemptId);
  const wide = width >= layout.wideBreakpoint;

  return (
    <PageScreen title={t('exam.res_title')} subtitle={result.data?.exam.title} fallbackHref="/home" scroll={false}>
      {result.isError ? (
        <View style={{ padding: 16 }}><ErrorCard message={errorText(result.error, t, (v) => String(v))} onRetry={() => void result.refetch()} /></View>
      ) : !result.data ? (
        <View style={{ flex: 1, alignItems: 'center', justifyContent: 'center' }}><ActivityIndicator color={colors.primary} /></View>
      ) : (
        <ResultBody r={result.data} wide={wide} />
      )}
    </PageScreen>
  );
}

function ResultBody({ r, wide }: { r: AttemptResultDto; wide: boolean }) {
  const { space, layout } = useTheme();
  const summary = (
    <>
      <ScoreHero r={r} />
      <StatsRow r={r} />
      <SplitBar r={r} />
      <TopicResults r={r} />
      <Actions r={r} />
    </>
  );
  return (
    <SafeAreaView edges={['bottom']} style={{ flex: 1 }}>
      <ScrollView contentContainerStyle={{ padding: space.lg, paddingBottom: space.xxl * 2, alignItems: 'center' }}>
        {wide ? (
          <View style={{ width: '100%', maxWidth: layout.contentMax, flexDirection: 'row', gap: space.lg, alignItems: 'flex-start' }}>
            <View style={{ flex: 1, gap: space.lg }}><Review r={r} /></View>
            <View style={{ width: 360, gap: space.lg }}>{summary}</View>
          </View>
        ) : (
          <View style={{ width: '100%', maxWidth: layout.contentMax, gap: space.lg }}>
            {summary}
            <Review r={r} />
          </View>
        )}
      </ScrollView>
    </SafeAreaView>
  );
}

function ScoreHero({ r }: { r: AttemptResultDto }) {
  const { t, d } = useI18n();
  const { radius, space } = useTheme();
  const home = useHome();
  const streak = home.data?.stats.currentStreak ?? 0;
  const pill = (icon: keyof typeof Ionicons.glyphMap, text: string) => (
    <View style={{ flexDirection: 'row', alignItems: 'center', gap: 6, paddingHorizontal: space.md, height: 32, borderRadius: radius.full, backgroundColor: heroOverlay.soft }}>
      <Ionicons name={icon} size={15} color={heroOverlay.solid} />
      <Txt size="sm" weight="semibold" style={{ color: heroOverlay.solid }}>{text}</Txt>
    </View>
  );
  return (
    <LinearGradient colors={[...gradients.hero]} start={{ x: 0, y: 0 }} end={{ x: 1, y: 1 }} style={{ borderRadius: radius.xl, padding: space.xl, gap: space.md, alignItems: 'center' }}>
      <Txt size="sm" style={{ color: heroOverlay.text2 }} numberOfLines={2} align="center">{r.exam.title}</Txt>
      <Txt weight="bold" style={{ color: heroOverlay.solid, fontSize: 44, lineHeight: 60 }} accessibilityRole="header">
        {t('exam.res_score', { score: d(r.score), total: d(r.totalMarks) })}
      </Txt>
      <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: space.sm, justifyContent: 'center' }}>
        {pill('star', r.pointsAwarded > 0 ? t('exam.res_points', { n: d(r.pointsAwarded) }) : t('exam.res_noPoints'))}
        {streak > 0 ? pill('flame', t('exam.res_streak', { n: d(streak) })) : null}
      </View>
      {r.pointsAwarded === 0 && r.correct > 0 ? <Txt size="xs" style={{ color: heroOverlay.text2 }} align="center">{t('exam.res_noPointsHint')}</Txt> : null}
      {r.autoSubmitted ? <Txt size="xs" style={{ color: heroOverlay.text2 }}>{t('exam.res_auto')}</Txt> : null}
    </LinearGradient>
  );
}

function StatsRow({ r }: { r: AttemptResultDto }) {
  const { t, d } = useI18n();
  const { space, colors } = useTheme();
  const m = Math.floor(r.timeTakenSec / 60);
  const s = r.timeTakenSec % 60;
  const tile = (icon: keyof typeof Ionicons.glyphMap, label: string, value: string, color: 'success' | 'info' | 'accent') => (
    <Card tight style={{ flex: 1, alignItems: 'center', gap: 2 }}>
      <Ionicons name={icon} size={20} color={colors[color]} />
      <Txt weight="bold" numberOfLines={1}>{value}</Txt>
      <Txt size="xs" color="text3">{label}</Txt>
    </Card>
  );
  return (
    <View style={{ flexDirection: 'row', gap: space.sm }}>
      {tile('analytics-outline', t('exam.res_accuracy'), `${d(Math.round(r.accuracyPct))}%`, 'success')}
      {tile('time-outline', t('exam.res_time'), t('exam.res_minSec', { m: d(m), s: d(s) }), 'info')}
      {tile('trophy-outline', t('exam.res_rank'), r.rank != null && r.participants != null ? t('exam.res_rankOf', { rank: d(r.rank), n: d(r.participants) }) : t('exam.res_noRank'), 'accent')}
    </View>
  );
}

function SplitBar({ r }: { r: AttemptResultDto }) {
  const { t, d } = useI18n();
  const { colors, space, radius } = useTheme();
  const total = Math.max(1, r.correct + r.wrong + r.skipped);
  const parts = [
    { v: r.correct, c: colors.success, label: t('exam.res_correct') },
    { v: r.wrong, c: colors.danger, label: t('exam.res_wrong') },
    { v: r.skipped, c: colors.text3, label: t('exam.res_skipped') },
  ];
  return (
    <Card style={{ gap: space.md }}>
      <View style={{ flexDirection: 'row', height: 12, borderRadius: radius.full, overflow: 'hidden', backgroundColor: colors.surface2 }}
        accessible accessibilityLabel={parts.map((p) => `${p.label} ${d(p.v)}`).join(', ')}>
        {parts.map((p) => (p.v ? <View key={p.label} style={{ width: `${(p.v / total) * 100}%`, backgroundColor: p.c }} /> : null))}
      </View>
      <View style={{ flexDirection: 'row', justifyContent: 'space-between' }}>
        {parts.map((p) => (
          <View key={p.label} style={{ flexDirection: 'row', alignItems: 'center', gap: 6 }}>
            <View style={{ width: 10, height: 10, borderRadius: 5, backgroundColor: p.c }} />
            <Txt size="sm" color="text2">{p.label}</Txt>
            <Txt size="sm" weight="bold">{d(p.v)}</Txt>
          </View>
        ))}
      </View>
    </Card>
  );
}

function TopicResults({ r }: { r: AttemptResultDto }) {
  const { t, d, name } = useI18n();
  const { colors, space } = useTheme();
  if (!r.topics.length) return null;
  return (
    <Card style={{ gap: space.md }}>
      <Txt weight="bold">{t('exam.res_topics')}</Txt>
      {r.topics.map((tp, i) => {
        const pct = tp.total ? tp.correct / tp.total : 0;
        const c = pct >= 0.8 ? colors.success : pct >= 0.5 ? colors.accent : colors.danger;
        return (
          <View key={tp.topic?.id ?? tp.chapter?.id ?? i} style={{ gap: 6 }}>
            <View style={{ flexDirection: 'row', gap: space.sm }}>
              <Txt size="sm" weight="semibold" style={{ flex: 1 }} numberOfLines={2}>{tp.topic ? name(tp.topic) : tp.chapter ? name(tp.chapter) : t('exam.res_otherTopic')}</Txt>
              <Txt size="xs" color="text2">{t('exam.res_topicLine', { correct: d(tp.correct), total: d(tp.total) })}</Txt>
            </View>
            <ProgressBar value={pct} color={c} />
          </View>
        );
      })}
    </Card>
  );
}

function Actions({ r }: { r: AttemptResultDto }) {
  const { t, d } = useI18n();
  const { space, colors } = useTheme();
  const router = useRouter();
  const retake = useRetake();
  const practice = useStartPractice();
  // Practise the topic with the most mistakes.
  const weakest = useMemo(() => [...r.topics].filter((x) => x.topic && x.wrong > 0).sort((a, b) => b.wrong - a.wrong)[0], [r.topics]);
  const open = (id: string) => router.replace(`/exam/${id}`);
  const fail = (e: unknown) => toast(errorText(e, t, d) || t('exam.res_retakeError'), 'danger');
  return (
    <View style={{ gap: space.sm }}>
      {weakest?.topic ? (
        <Button title={t('exam.res_practiceMistakes')} block variant="secondary" loading={practice.isPending}
          icon={<Ionicons name="flash-outline" size={18} color={colors.primary} />}
          onPress={() => practice.mutate({ topic: weakest.topic!.id }, { onSuccess: (a) => open(a.id), onError: fail })} />
      ) : null}
      <View style={{ flexDirection: 'row', gap: space.sm }}>
        <View style={{ flex: 1 }}><Button title={t('exam.res_home')} variant="outline" block onPress={() => router.replace('/home')} /></View>
        <View style={{ flex: 1 }}>
          <Button title={t('exam.res_retake')} block loading={retake.isPending}
            onPress={() => retake.mutate(r.exam.id, { onSuccess: (a) => open(a.id), onError: fail })} />
        </View>
      </View>
    </View>
  );
}

// ---------- review ----------

function Review({ r }: { r: AttemptResultDto }) {
  const { t, d } = useI18n();
  const { space } = useTheme();
  const [filter, setFilter] = useState<Filter>('all');
  const counts = { all: r.review.length, wrong: r.wrong, skipped: r.skipped, correct: r.correct };
  const list = filter === 'all' ? r.review : r.review.filter((x) => statusOf(x) === filter);
  const labels: Record<Filter, string> = { all: t('exam.res_all'), wrong: t('exam.res_wrong'), skipped: t('exam.res_skipped'), correct: t('exam.res_correct') };
  return (
    <>
      <View style={{ gap: space.sm }}>
        <Txt size="lg" weight="bold">{t('exam.res_review')}</Txt>
        <ScrollView horizontal showsHorizontalScrollIndicator={false} contentContainerStyle={{ gap: space.sm }}>
          {(Object.keys(labels) as Filter[]).map((f) => (
            <Chip key={f} label={`${labels[f]} · ${d(counts[f])}`} selected={filter === f} onPress={() => setFilter(f)} />
          ))}
        </ScrollView>
      </View>
      {list.length === 0 ? <Card><EmptyState icon="checkmark-done-outline" title={t('exam.res_filterEmpty')} /></Card> : null}
      {list.map((item) => <ReviewCard key={item.position} item={item} />)}
    </>
  );
}

function ReviewCard({ item }: { item: ReviewItemDto }) {
  const { t, d } = useI18n();
  const { colors, space, radius } = useTheme();
  const [explain, setExplain] = useState(false);
  const q = item.question;
  const status = statusOf(item);
  const selfCheck = q.options.length === 0;
  const full = useQuestion(q.id, explain);
  const tone = status === 'correct' ? { c: colors.success, bg: colors.success50, icon: 'checkmark-circle' as const }
    : status === 'wrong' ? { c: colors.danger, bg: colors.danger50, icon: 'close-circle' as const }
    : { c: colors.text3, bg: colors.surface2, icon: 'remove-circle' as const };
  const stateOf = (label: string, correct: boolean | null | undefined): OptionState =>
    correct ? 'correct' : label === item.selected ? 'wrong' : 'muted';

  return (
    <Card style={{ gap: space.md }}>
      <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.sm }}>
        <Txt weight="bold" color="primary">{d(item.position)}.</Txt>
        <View style={{ flexDirection: 'row', alignItems: 'center', gap: 4, paddingHorizontal: space.sm, height: 26, borderRadius: radius.full, backgroundColor: tone.bg }}>
          <Ionicons name={tone.icon} size={14} color={tone.c} />
          <Txt size="xs" weight="semibold" style={{ color: tone.c }}>
            {selfCheck ? t('exam.res_selfCheck') : t(`exam.res_status_${status}`)}
          </Txt>
        </View>
        <View style={{ flex: 1 }} />
        <Txt size="xs" color="text3">{t('exam.res_marks', { n: d(item.marksAwarded) })}</Txt>
      </View>
      {q.stimulus ? (
        <View style={{ backgroundColor: colors.surface2, borderRadius: radius.md, padding: space.md }}><MathText source={q.stimulus.body} size="sm" /></View>
      ) : null}
      <MathText source={q.body} weight="medium" />
      {q.statements.map((s) => (
        <View key={s.numeral} style={{ flexDirection: 'row', gap: space.sm, paddingLeft: space.md }}>
          <Txt size="sm" weight="semibold">{s.numeral}.</Txt>
          <View style={{ flex: 1 }}><MathText source={s.body} size="sm" /></View>
        </View>
      ))}
      {q.options.length ? (
        <View style={{ gap: space.sm }}>
          {q.options.map((o) => (
            <View key={o.label} style={{ flexDirection: 'row' }}>
              <OptionButton label={o.label} body={o.body} state={stateOf(o.label, o.isCorrect)} disabled />
            </View>
          ))}
          <Txt size="xs" color="text3">
            {t('exam.res_yourAnswer')}: {item.selected ? optionLetter(item.selected) : t('exam.res_notAnswered')}
          </Txt>
        </View>
      ) : (
        <View style={{ gap: space.sm }}>
          {q.cqParts.map((p) => (
            <View key={p.part} style={{ gap: 4, borderWidth: 1, borderColor: colors.border, borderRadius: radius.md, padding: space.md }}>
              <Txt size="sm" weight="semibold">{optionLetter(p.part)}. </Txt>
              <MathText source={p.body} size="sm" />
              {p.answer ? <View style={{ backgroundColor: colors.success50, borderRadius: radius.sm, padding: space.sm }}><MathText source={p.answer} size="sm" /></View> : null}
            </View>
          ))}
          {q.modelAnswer ? (
            <View style={{ backgroundColor: colors.success50, borderRadius: radius.md, padding: space.md, gap: 4 }}>
              <Txt size="xs" weight="bold" color="success">{t('exam.res_modelAnswer')}</Txt>
              <MathText source={q.modelAnswer} size="sm" />
            </View>
          ) : null}
        </View>
      )}
      {explain ? (
        full.data ? <ExplanationPanel questionId={q.id} part={null} state={full.data.explanation} />
          : <ActivityIndicator color={colors.primary} />
      ) : null}
      <Button title={explain ? t('exam.res_hideExplain') : t('exam.res_explain')} variant="ghost" size="sm"
        icon={<Ionicons name="bulb-outline" size={16} color={colors.primary} />} onPress={() => setExplain((v) => !v)} />
    </Card>
  );
}
