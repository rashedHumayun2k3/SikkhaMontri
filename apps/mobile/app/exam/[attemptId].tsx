import { Ionicons } from '@expo/vector-icons';
import { useLocalSearchParams, useNavigation, useRouter } from 'expo-router';
import { useCallback, useEffect, useMemo, useRef, useState } from 'react';
import { ActivityIndicator, Pressable, ScrollView, useWindowDimensions, View } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';
import { errorText } from '@/api/errors';
import { newIdempotencyKey, useAttempt, useSubmitAttempt } from '@/api/exams';
import { BottomBar } from '@/components/exam/Controls';
import { CountTile, ExamQuestion, Palette, TimerPill, type PaletteStatus } from '@/components/exam/ExamParts';
import { Button } from '@/components/ui/Button';
import { Card } from '@/components/ui/Card';
import { Sheet } from '@/components/ui/Sheet';
import { ErrorCard } from '@/components/ui/States';
import { Txt } from '@/components/ui/Txt';
import { useCountdown, useExamSession } from '@/features/exam/useExamSession';
import { useI18n } from '@/i18n';
import { toast } from '@/store/toast';
import { useTheme } from '@/theme/ThemeProvider';

/**
 * Mockup 11: the sitting, full screen (no tab bar). Answers are kept on the phone and synced in batches; the timer follows
 * the server deadline; at zero the exam submits itself. Leaving asks first and the exam keeps running.
 * Quick practice is the same screen without a timer, with the answer shown after each tap.
 */
export default function ExamScreen() {
  const { attemptId } = useLocalSearchParams<{ attemptId: string }>();
  const router = useRouter();
  const navigation = useNavigation();
  const { t, d, countdown } = useI18n();
  const { colors, space, radius, layout } = useTheme();
  const { width } = useWindowDimensions();
  const wide = width >= layout.wideBreakpoint;

  const attempt = useAttempt(attemptId);
  const a = attempt.data;
  const leaving = useRef(false);
  const toResult = useCallback(() => {
    leaving.current = true;
    router.replace(`/result/${attemptId}`);
  }, [router, attemptId]);
  const session = useExamSession(a?.status === 'in_progress' ? a : undefined, toResult);
  const left = useCountdown(a?.deadlineAt, session.serverNow);
  const submit = useSubmitAttempt();
  const submitKey = useMemo(() => newIdempotencyKey(), [attemptId]); // eslint-disable-line react-hooks/exhaustive-deps

  const [index, setIndex] = useState(0);
  const [visited, setVisited] = useState<Set<number>>(() => new Set([0]));
  const [paletteOpen, setPaletteOpen] = useState(false);
  const [submitOpen, setSubmitOpen] = useState(false);
  const [exitOpen, setExitOpen] = useState(false);
  const warned = useRef(false);
  const autoSent = useRef(false);

  // Already closed (opened from a link after submit): show the result.
  useEffect(() => { if (a?.status === 'submitted') toResult(); }, [a?.status, toResult]);

  const items = useMemo(() => a?.items ?? [], [a]);
  const total = items.length;
  const item = items[index];

  const doSubmit = useCallback((auto = false) => {
    if (!attemptId || submit.isPending) return;
    submit.mutate({ attemptId, key: submitKey, answers: session.allAnswers }, {
      onSuccess: () => { session.clearLocal(); setSubmitOpen(false); toResult(); },
      onError: (e) => {
        // Offline at the deadline: the server closes the sitting with the answers it has.
        toast(auto ? t('exam.offline') : errorText(e, t, d), 'danger');
      },
    });
  }, [attemptId, submit, submitKey, session, toResult, t, d]);

  // 1-minute warning and auto-submit at zero.
  useEffect(() => {
    if (left == null || !session.ready) return;
    if (left <= 60 && left > 0 && !warned.current) { warned.current = true; toast(t('exam.oneMinute'), 'danger'); }
    if (left === 0 && !autoSent.current) { autoSent.current = true; toast(t('exam.timeUp')); doSubmit(true); }
  }, [left, session.ready, doSubmit, t]);

  // Back gesture / hardware back / browser back: ask first (the exam keeps running).
  useEffect(() => navigation.addListener('beforeRemove', (e) => {
    if (leaving.current) return;
    e.preventDefault();
    setExitOpen(true);
  }), [navigation]);

  const go = (i: number) => {
    if (i < 0 || i >= total) return;
    void session.flush(); // send on question change
    setIndex(i);
    setVisited((v) => new Set(v).add(i));
    setPaletteOpen(false);
  };

  const statuses: PaletteStatus[] = useMemo(() => items.map((it, i) =>
    session.answers[it.question.id] ? 'answered' : visited.has(i) && i !== index ? 'skipped' : 'left'), [items, session.answers, visited, index]);
  const answered = statuses.filter((s) => s === 'answered').length;
  const skipped = statuses.filter((s) => s === 'skipped').length;
  const remaining = total - answered - skipped;

  const leave = () => {
    leaving.current = true;
    setExitOpen(false);
    void session.flush();
    if (router.canGoBack()) router.back();
    else router.replace('/home');
  };

  if (attempt.isError) {
    return (
      <SafeAreaView style={{ flex: 1, backgroundColor: colors.bg, padding: space.lg, justifyContent: 'center' }}>
        <ErrorCard message={t('exam.loadError')} onRetry={() => void attempt.refetch()} />
        <Button title={t('exam.res_home')} variant="ghost" onPress={() => { leaving.current = true; router.replace('/home'); }} />
      </SafeAreaView>
    );
  }
  if (!a || !session.ready || !item) {
    return <View style={{ flex: 1, alignItems: 'center', justifyContent: 'center', backgroundColor: colors.bg }}><ActivityIndicator color={colors.primary} /></View>;
  }

  const practice = session.practice;
  const isLast = index === total - 1;
  const allPracticeDone = practice && answered === total;
  const syncLabel = session.sync === 'offline' ? t('exam.offline') : session.sync === 'saving' ? t('exam.saving') : t('exam.saved');

  return (
    <SafeAreaView edges={['top']} style={{ flex: 1, backgroundColor: colors.bg }}>
      {/* top bar */}
      <View style={{ height: layout.topBar, flexDirection: 'row', alignItems: 'center', gap: space.sm, paddingHorizontal: space.sm,
        borderBottomWidth: 1, borderBottomColor: colors.border, backgroundColor: colors.surface }}>
        <Pressable onPress={() => setExitOpen(true)} accessibilityRole="button" accessibilityLabel={t('a11y.back')} hitSlop={4}
          style={{ width: 44, height: 44, borderRadius: 22, alignItems: 'center', justifyContent: 'center' }}>
          <Ionicons name="arrow-back" size={22} color={colors.text} />
        </Pressable>
        <View style={{ flex: 1 }}>
          <Txt weight="bold" numberOfLines={1}>{t('exam.header', { n: d(index + 1), total: d(total) })}</Txt>
          <View style={{ flexDirection: 'row', alignItems: 'center', gap: 4 }}>
            <Ionicons name={session.sync === 'offline' ? 'cloud-offline-outline' : 'cloud-done-outline'} size={12}
              color={session.sync === 'offline' ? colors.danger : colors.text3} />
            <Txt size="xs" color={session.sync === 'offline' ? 'danger' : 'text3'} numberOfLines={1} style={{ flex: 1 }}>
              {practice ? a.exam.title : syncLabel}
            </Txt>
          </View>
        </View>
        <TimerPill seconds={left} />
        {!wide ? (
          <Pressable onPress={() => setPaletteOpen(true)} accessibilityRole="button" accessibilityLabel={t('exam.palette')} hitSlop={4}
            style={{ width: 44, height: 44, borderRadius: 22, alignItems: 'center', justifyContent: 'center' }}>
            <Ionicons name="grid-outline" size={21} color={colors.text} />
          </Pressable>
        ) : null}
      </View>
      {/* thin progress line */}
      <View style={{ height: 3, backgroundColor: colors.surface2 }}>
        <View style={{ width: `${(answered / Math.max(total, 1)) * 100}%`, height: 3, backgroundColor: colors.primary }} />
      </View>

      <View style={{ flex: 1, flexDirection: 'row', justifyContent: 'center' }}>
        <ScrollView style={{ flex: 1 }} contentContainerStyle={{ padding: space.lg, paddingBottom: space.xxl, alignItems: 'center' }}>
          <View style={{ width: '100%', maxWidth: 760, gap: space.lg }}>
            <Card>
              <ExamQuestion question={item.question} no={index + 1} selected={session.answers[item.question.id]}
                feedback={session.feedback[item.question.id]} onChoose={(o) => session.choose(item.question.id, o)} />
            </Card>
            {!practice && session.answers[item.question.id] ? (
              <Button title={t('common.clear')} variant="ghost" size="sm" onPress={() => session.choose(item.question.id, null)} />
            ) : null}
          </View>
        </ScrollView>
        {wide ? (
          <View style={{ width: 320, borderLeftWidth: 1, borderLeftColor: colors.border, backgroundColor: colors.surface, padding: space.lg, gap: space.lg }}>
            <Txt weight="bold">{t('exam.palette')}</Txt>
            <Palette statuses={statuses} current={index} onJump={go} />
            <Button title={practice ? t('exam.seeResult') : t('exam.submit')} block onPress={() => (practice ? doSubmit() : setSubmitOpen(true))} loading={submit.isPending} />
          </View>
        ) : null}
      </View>

      {/* আগের / স্কিপ / পরের (শেষ) */}
      <BottomBar>
        <Button title={t('exam.prev')} variant="outline" onPress={() => go(index - 1)} disabled={index === 0}
          icon={<Ionicons name="chevron-back" size={18} color={colors.text} />} />
        <View style={{ flex: 1 }}>
          {!practice && !session.answers[item.question.id] && !isLast ? (
            <Button title={t('exam.skip')} variant="ghost" block onPress={() => go(index + 1)} />
          ) : null}
        </View>
        {isLast || allPracticeDone ? (
          <Button title={practice ? t('exam.seeResult') : t('exam.finish')} loading={submit.isPending} testID="exam-finish"
            onPress={() => (practice ? doSubmit() : setSubmitOpen(true))} />
        ) : (
          <Button title={t('exam.next')} onPress={() => go(index + 1)} testID="exam-next" />
        )}
      </BottomBar>

      <Sheet open={paletteOpen} title={t('exam.palette')} onClose={() => setPaletteOpen(false)}
        footer={<Button title={practice ? t('exam.seeResult') : t('exam.submit')} block onPress={() => { setPaletteOpen(false); if (practice) doSubmit(); else setSubmitOpen(true); }} />}>
        <Palette statuses={statuses} current={index} onJump={go} />
      </Sheet>

      <Sheet open={submitOpen} title={t('exam.submitTitle')} onClose={() => setSubmitOpen(false)}
        footer={
          <View style={{ flexDirection: 'row', gap: space.sm }}>
            <View style={{ flex: 1 }}><Button title={t('exam.stay')} variant="outline" block onPress={() => setSubmitOpen(false)} /></View>
            <View style={{ flex: 1 }}><Button title={t('exam.submit')} block loading={submit.isPending} onPress={() => doSubmit()} testID="exam-submit" /></View>
          </View>
        }>
        <View style={{ flexDirection: 'row', gap: space.sm }}>
          <CountTile value={answered} label={t('exam.submitAnswered')} color="primary" />
          <CountTile value={skipped} label={t('exam.submitSkipped')} color="accent" />
          <CountTile value={remaining} label={t('exam.submitLeft')} color="text3" />
        </View>
        {left != null ? <Txt size="sm" color="text2" align="center">{t('exam.submitTimeLeft', { t: countdown(left) })}</Txt> : null}
        <View style={{ flexDirection: 'row', gap: space.sm, backgroundColor: colors.accent50, padding: space.md, borderRadius: radius.md }}>
          <Ionicons name="alert-circle-outline" size={18} color={colors.accent} />
          <Txt size="xs" color="text2" style={{ flex: 1 }}>{t('exam.submitWarn')}</Txt>
        </View>
      </Sheet>

      <Sheet open={exitOpen} title={t('exam.exitTitle')} onClose={() => setExitOpen(false)}
        footer={
          <View style={{ flexDirection: 'row', gap: space.sm }}>
            <View style={{ flex: 1 }}><Button title={t('exam.leave')} variant="danger" block onPress={leave} /></View>
            <View style={{ flex: 1 }}><Button title={t('exam.keepGoing')} block onPress={() => setExitOpen(false)} /></View>
          </View>
        }>
        <Txt color="text2">{practice ? t('exam.exitPracticeText') : t('exam.exitText')}</Txt>
      </Sheet>
    </SafeAreaView>
  );
}
