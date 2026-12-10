import { Ionicons } from '@expo/vector-icons';
import { useRouter } from 'expo-router';
import { useEffect, useMemo, useState } from 'react';
import { Pressable, View } from 'react-native';
import type { CreateMockRequest } from '@sikkhamontri/api-client';
import { useBankBatch } from '@/api/bank';
import { errorText } from '@/api/errors';
import { newIdempotencyKey, useCreateMock } from '@/api/exams';
import { ApiError } from '@/api/http';
import { useSubjects, useSubjectTree } from '@/api/queries';
import { useStandards } from '@/api/questions';
import { useI18n } from '@/i18n';
import { toast } from '@/store/toast';
import { useTheme } from '@/theme/ThemeProvider';
import { Button } from '../ui/Button';
import { Card } from '../ui/Card';
import { Chip } from '../ui/Chip';
import { Segmented } from '../ui/Segmented';
import { Sheet } from '../ui/Sheet';
import { ErrorCard, Skeleton } from '../ui/States';
import { SubjectTile } from '../ui/SubjectTile';
import { Txt } from '../ui/Txt';
import { BottomBar, Check, Field, NumberStepper, StepHeader, ToggleRow } from './Controls';

type QType = 'mcq' | 'cq' | 'written';

/** A chosen chapter: all its topics (null) or some of them. Names are kept for the summary. */
interface Scope { subject: string; chapterName: string; topics: string[] | null; topicNames: Record<string, string> }

const RANGE: Record<QType, { min: number; max: number; step: number; def: number }> = {
  mcq: { min: 5, max: 100, step: 5, def: 25 },
  cq: { min: 1, max: 10, step: 1, def: 2 },
  written: { min: 1, max: 30, step: 1, def: 10 },
};
/** Suggested minutes: 1 per MCQ, 25 per creative question, 5 per written one (the student can change it). */
const suggestMinutes = (type: QType, count: number) => Math.min(300, type === 'mcq' ? count : type === 'cq' ? count * 25 : count * 5);

/** Mockup 09: step 1 chapters and topics, step 2 settings, step 3 confirm; the summary bar stays at the bottom. */
export function useMockBuilder() {
  const [step, setStep] = useState(1);
  /** The subject picked on the "By subject" grid; undefined shows the grid. */
  const [subject, setSubject] = useState<string | undefined>();
  const [scopes, setScopes] = useState<Record<string, Scope>>({});
  const [standards, setStandards] = useState<string[]>([]);
  const [syllabus, setSyllabus] = useState<'full' | 'short'>('full');
  const [type, setType] = useState<QType>('mcq');
  const [count, setCount] = useState(RANGE.mcq.def);
  const [minutes, setMinutes] = useState(suggestMinutes('mcq', RANGE.mcq.def));
  const [minutesTouched, setMinutesTouched] = useState(false);
  const [negative, setNegative] = useState(false);
  const [mistakes, setMistakes] = useState(false);

  useEffect(() => { if (!minutesTouched) setMinutes(suggestMinutes(type, count)); }, [type, count, minutesTouched]);

  const changeType = (t: QType) => { setType(t); setCount(RANGE[t].def); };
  const body: CreateMockRequest = useMemo(() => ({
    scopes: Object.entries(scopes).map(([chapter, s]) => ({ chapter, topics: s.topics })),
    standards: standards.length ? standards : null,
    syllabus, questionType: type, questionCount: count, durationMin: minutes,
    negativeMarking: type === 'mcq' && negative, includePastMistakes: type === 'mcq' && mistakes,
  }), [scopes, standards, syllabus, type, count, minutes, negative, mistakes]);

  return {
    step, setStep, subject, setSubject, scopes, setScopes, standards, setStandards, syllabus, setSyllabus, type, changeType, count, setCount,
    minutes, setMinutes: (m: number) => { setMinutesTouched(true); setMinutes(m); }, negative, setNegative, mistakes, setMistakes, body,
  };
}

export type MockBuilderState = ReturnType<typeof useMockBuilder>;

export function MockBuilderBody({ b }: { b: MockBuilderState }) {
  const { t } = useI18n();
  return (
    <>
      <Card tight><StepHeader step={b.step} labels={[t('exam.step1'), t('exam.step2'), t('exam.step3')]} onStep={b.setStep} /></Card>
      {b.step === 1 ? <ChapterStep b={b} /> : b.step === 2 ? <SettingsStep b={b} /> : <ConfirmStep b={b} />}
    </>
  );
}

// ---------- step 1: subjects → paper → chapters (→ topics) ----------

function ChapterStep({ b }: { b: MockBuilderState }) {
  const { t, d, name } = useI18n();
  const { space } = useTheme();
  const batch = useBankBatch();
  const subjects = useSubjects(batch.batchId, batch.group);
  // Every subject is offered: counts in the cached catalogue can be a day old, and the server says if a scope is empty.
  const list = useMemo(() => subjects.data?.subjects ?? [], [subjects.data]);
  const current = b.subject ?? list[0]?.code;
  const setActive = b.setSubject;
  const perSubject = useMemo(() => {
    const m: Record<string, number> = {};
    for (const s of Object.values(b.scopes)) m[s.subject] = (m[s.subject] ?? 0) + 1;
    return m;
  }, [b.scopes]);

  if (subjects.isError) return <ErrorCard onRetry={() => void subjects.refetch()} />;
  return (
    <>
      <Card>
        <Field label={t('exam.subjects')} hint={t('exam.subjectsHint')}>
          {subjects.isPending || batch.loading ? <Skeleton height={40} /> : (
            <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: space.sm }}>
              {list.map((s) => (
                <Chip key={s.code} selected={s.code === current} onPress={() => setActive(s.code)}
                  label={perSubject[s.code] ? `${name(s)} · ${d(perSubject[s.code])}` : name(s)} />
              ))}
            </View>
          )}
        </Field>
      </Card>
      {current ? <ChapterPicker subject={current} b={b} /> : null}
    </>
  );
}

function ChapterPicker({ subject, b }: { subject: string; b: MockBuilderState }) {
  const { t, d, name, glyph } = useI18n();
  const { colors, space, radius } = useTheme();
  const tree = useSubjectTree(subject);
  const [paper, setPaper] = useState<string | undefined>();
  const [open, setOpen] = useState<string | null>(null);
  const papers = tree.data?.papers ?? [];
  const currentPaper = papers.find((p) => p.code === paper) ?? papers[0];

  if (tree.isError) return <ErrorCard onRetry={() => void tree.refetch()} />;
  if (tree.isPending) return <Card><View style={{ gap: space.md }}><Skeleton height={40} /><Skeleton height={56} /><Skeleton height={56} /></View></Card>;

  const chapters = currentPaper?.chapters ?? [];
  const toggleChapter = (code: string, name: string) => b.setScopes((cur) => {
    const next = { ...cur };
    if (next[code]) delete next[code];
    else next[code] = { subject, chapterName: name, topics: null, topicNames: {} };
    return next;
  });
  const toggleTopic = (chapterCode: string, chapterName: string, topicId: string | null, topicName?: string) => b.setScopes((cur) => {
    const next = { ...cur };
    const s = next[chapterCode];
    if (topicId === null) { // "সব টপিক"
      next[chapterCode] = { subject, chapterName, topics: null, topicNames: {} };
      return next;
    }
    const chosen = s?.topics ?? [];
    const has = !!s && s.topics !== null && chosen.includes(topicId);
    const topics = has ? chosen.filter((x) => x !== topicId) : [...(s?.topics ?? []), topicId];
    if (topics.length === 0) delete next[chapterCode];
    else next[chapterCode] = { subject, chapterName, topics, topicNames: { ...(s?.topicNames ?? {}), [topicId]: topicName ?? '' } };
    return next;
  });

  const allOn = chapters.length > 0 && chapters.every((c) => b.scopes[c.code]);
  const selectAll = () => b.setScopes((cur) => {
    const next = { ...cur };
    for (const c of chapters) {
      if (allOn) delete next[c.code];
      else if (!next[c.code]) next[c.code] = { subject, chapterName: name(c), topics: null, topicNames: {} };
    }
    return next;
  });

  return (
    <Card style={{ gap: space.md }}>
      <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.md }}>
        <SubjectTile glyph={glyph(tree.data!.subject)} colour={tree.data!.subject.colour} size={40} />
        <View style={{ flex: 1 }}>
          <Txt weight="bold">{name(tree.data!.subject)}</Txt>
          <Txt size="xs" color="text3">{t('exam.chapters')}</Txt>
        </View>
        <Button title={allOn ? t('exam.clearAll') : t('exam.selectAll')} size="sm" variant="ghost" onPress={selectAll} />
      </View>
      {papers.length > 1 ? (
        <Segmented options={papers.map((p) => ({ value: p.code, label: name(p) }))} value={currentPaper?.code ?? ''} onChange={setPaper} />
      ) : null}
      <View style={{ gap: space.sm }}>
        {chapters.map((c) => {
          const s = b.scopes[c.code];
          const empty = c.questionCount === 0;
          const expanded = open === c.code;
          return (
            <View key={c.code} style={{ borderWidth: 1, borderColor: s ? colors.primary : colors.border, borderRadius: radius.md, backgroundColor: s ? colors.primary50 : colors.surface, opacity: empty ? 0.55 : 1 }}>
              <View style={{ flexDirection: 'row', alignItems: 'center' }}>
                <Pressable onPress={() => toggleChapter(c.code, name(c))} accessibilityRole="checkbox" accessibilityState={{ checked: !!s }}
                  style={{ flex: 1, flexDirection: 'row', alignItems: 'center', gap: space.md, padding: space.md, minHeight: 56 }}>
                  <Check on={!!s && s.topics === null} partial={!!s && s.topics !== null} />
                  <View style={{ flex: 1 }}>
                    <Txt weight="semibold" numberOfLines={2}>{name(c)}</Txt>
                    <Txt size="xs" color="text3">
                      {t('exam.chapterNo', { n: d(c.chapterNo) })} · {empty ? t('exam.noQuestionsYet') : t('exam.questionsN', { n: d(c.questionCount) })}
                      {s?.topics ? ` · ${t('exam.selectedN', { n: d(s.topics.length) })}` : ''}
                    </Txt>
                  </View>
                </Pressable>
                {c.topics.length > 0 ? (
                  <Pressable onPress={() => setOpen(expanded ? null : c.code)} accessibilityRole="button" accessibilityLabel={t('exam.topicsN', { n: d(c.topics.length) })}
                    accessibilityState={{ expanded }} style={{ width: 48, height: 56, alignItems: 'center', justifyContent: 'center' }}>
                    <Ionicons name={expanded ? 'chevron-up' : 'chevron-down'} size={20} color={colors.text2} />
                  </Pressable>
                ) : null}
              </View>
              {expanded ? (
                <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: space.sm, paddingHorizontal: space.md, paddingBottom: space.md }}>
                  <Chip label={t('exam.allTopics')} selected={!!s && s.topics === null} onPress={() => toggleTopic(c.code, name(c), null)} />
                  {c.topics.map((tp) => (
                    <Chip key={tp.id} label={name(tp)}
                      selected={!!s?.topics?.includes(tp.id)} onPress={() => toggleTopic(c.code, name(c), tp.id, name(tp))} />
                  ))}
                </View>
              ) : null}
            </View>
          );
        })}
      </View>
    </Card>
  );
}

// ---------- step 2: standards, syllabus, type, count, time, toggles ----------

function SettingsStep({ b }: { b: MockBuilderState }) {
  const { t, name } = useI18n();
  const { space, colors } = useTheme();
  const standards = useStandards();
  const r = RANGE[b.type];
  const toggleStandard = (code: string) => b.setStandards((cur) => (cur.includes(code) ? cur.filter((x) => x !== code) : [...cur, code]));
  return (
    <>
      <Card style={{ gap: space.lg }}>
        <Field label={t('exam.standards')} hint={t('exam.standardsHint')}>
          {standards.isPending ? <Skeleton height={40} /> : (
            <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: space.sm }}>
              {(standards.data?.standards ?? []).map((s) => (
                <Chip key={s.code} label={name(s)} selected={b.standards.includes(s.code)} onPress={() => toggleStandard(s.code)} />
              ))}
            </View>
          )}
        </Field>
        <Field label={t('exam.syllabus')}>
          <Segmented options={[{ value: 'full', label: t('exam.syllabusFull') }, { value: 'short', label: t('exam.syllabusShort') }]} value={b.syllabus} onChange={b.setSyllabus} />
        </Field>
        <Field label={t('exam.type')}>
          <Segmented options={[{ value: 'mcq', label: t('exam.typeMcq') }, { value: 'cq', label: t('exam.typeCq') }, { value: 'written', label: t('exam.typeWritten') }]}
            value={b.type} onChange={b.changeType} />
          {b.type !== 'mcq' ? <Txt size="xs" color="text3">{t('exam.cqNote')}</Txt> : null}
        </Field>
      </Card>
      <Card style={{ gap: space.lg }}>
        <View style={{ flexDirection: 'row', gap: space.md }}>
          <View style={{ flex: 1, gap: space.sm }}>
            <Txt weight="semibold">{t('exam.count')}</Txt>
            <View style={{ flexDirection: 'row' }}><NumberStepper label={t('exam.count')} value={b.count} min={r.min} max={r.max} step={r.step} onChange={b.setCount} /></View>
          </View>
          <View style={{ flex: 1, gap: space.sm }}>
            <Txt weight="semibold">{t('exam.minutes')}</Txt>
            <View style={{ flexDirection: 'row' }}><NumberStepper label={t('exam.minutes')} value={b.minutes} min={5} max={300} step={5} onChange={b.setMinutes} /></View>
          </View>
        </View>
        {b.type === 'mcq' ? (
          <View style={{ borderTopWidth: 1, borderTopColor: colors.border, paddingTop: space.sm, gap: space.xs }}>
            <ToggleRow title={t('exam.negative')} hint={t('exam.negativeHint')} value={b.negative} onChange={b.setNegative} />
            <ToggleRow title={t('exam.mistakes')} hint={t('exam.mistakesHint')} value={b.mistakes} onChange={b.setMistakes} />
          </View>
        ) : null}
      </Card>
    </>
  );
}

// ---------- step 3: summary ----------

function ConfirmStep({ b }: { b: MockBuilderState }) {
  const { t, d, name } = useI18n();
  const { space, colors, radius } = useTheme();
  const standards = useStandards();
  const names = new Map((standards.data?.standards ?? []).map((s) => [s.code, name(s)]));
  const typeLabel = { mcq: t('exam.typeMcq'), cq: t('exam.typeCq'), written: t('exam.typeWritten') }[b.type];
  const line = (icon: keyof typeof Ionicons.glyphMap, text: string) => (
    <View style={{ flexDirection: 'row', gap: space.sm, alignItems: 'center' }}>
      <Ionicons name={icon} size={18} color={colors.primary} />
      <Txt size="sm" style={{ flex: 1 }}>{text}</Txt>
    </View>
  );
  return (
    <>
      <Card style={{ gap: space.md }}>
        <Txt weight="bold">{t('exam.summaryTopics')}</Txt>
        {Object.entries(b.scopes).map(([code, s]) => (
          <View key={code} style={{ backgroundColor: colors.surface2, borderRadius: radius.md, padding: space.md, gap: 2 }}>
            <Txt weight="semibold" size="sm">{s.chapterName}</Txt>
            <Txt size="xs" color="text3">{s.topics ? s.topics.map((x) => s.topicNames[x]).filter(Boolean).join(', ') : t('exam.summaryAll')}</Txt>
          </View>
        ))}
      </Card>
      <Card style={{ gap: space.md }}>
        <Txt weight="bold">{t('exam.summarySettings')}</Txt>
        {line('ribbon-outline', b.standards.length ? b.standards.map((c) => names.get(c) ?? c).join(', ') : t('exam.summaryStandardsAll'))}
        {line('book-outline', `${t('exam.syllabus')}: ${b.syllabus === 'full' ? t('exam.syllabusFull') : t('exam.syllabusShort')} · ${typeLabel}`)}
        {line('help-circle-outline', `${t('exam.count')}: ${d(b.count)}`)}
        {line('time-outline', `${t('exam.minutes')}: ${d(b.minutes)}`)}
        {b.type === 'mcq' && b.negative ? line('remove-circle-outline', t('exam.negativeHint')) : null}
        {b.type === 'mcq' && b.mistakes ? line('refresh-outline', t('exam.mistakes')) : null}
      </Card>
      <View style={{ flexDirection: 'row', gap: space.sm, backgroundColor: colors.info50, borderRadius: radius.md, padding: space.md }}>
        <Ionicons name="information-circle-outline" size={18} color={colors.info} />
        <Txt size="xs" color="text2" style={{ flex: 1 }}>{t('exam.freeNote')}</Txt>
      </View>
    </>
  );
}

// ---------- pinned bar ----------

/** "২টি অধ্যায় · ২৫ প্রশ্ন / আনুমানিক ২৫ মিনিট" + next / start. Builds and starts the mock on the last step. */
export function MockBuilderBar({ b }: { b: MockBuilderState }) {
  const { t, d } = useI18n();
  const { colors } = useTheme();
  const router = useRouter();
  const create = useCreateMock();
  const [limitOpen, setLimitOpen] = useState(false);
  const chapters = Object.keys(b.scopes).length;
  // One key per exact request: a retried tap returns the same exam; a changed form is a new exam.
  const bodyKey = JSON.stringify(b.body);
  const key = useMemo(() => newIdempotencyKey(), [bodyKey]); // eslint-disable-line react-hooks/exhaustive-deps

  const next = () => {
    if (b.step < 3) return b.setStep(b.step + 1);
    create.mutate({ body: b.body, key }, {
      onSuccess: ({ exam, attempt }) => {
        if (exam.mocksLeftToday != null) toast(t('exam.mocksLeft', { n: d(exam.mocksLeftToday) }));
        router.push(`/exam/${attempt.id}`);
      },
      onError: (e) => {
        if (e instanceof ApiError && e.code === 'limit_reached') setLimitOpen(true);
        else if (e instanceof ApiError && e.code === 'validation_failed') toast(t('exam.noQuestionsTitle'), 'danger');
        else toast(errorText(e, t, d), 'danger');
      },
    });
  };

  return (
    <>
      <BottomBar>
        <View style={{ flex: 1 }}>
          <Txt size="sm" weight="bold" numberOfLines={1}>
            {chapters ? t('exam.barSummary', { chapters: d(chapters), count: d(b.count) }) : t('exam.pickChapter')}
          </Txt>
          <Txt size="xs" color="text3">{t('exam.barTime', { n: d(b.minutes) })}</Txt>
        </View>
        {b.step > 1 ? (
          <Pressable onPress={() => b.setStep(b.step - 1)} accessibilityRole="button" accessibilityLabel={t('exam.back')} hitSlop={4}
            style={({ pressed }) => ({ width: 44, height: 44, borderRadius: 22, borderWidth: 1, borderColor: colors.border, alignItems: 'center', justifyContent: 'center', opacity: pressed ? 0.7 : 1 })}>
            <Ionicons name="chevron-back" size={20} color={colors.text} />
          </Pressable>
        ) : null}
        <Button title={b.step < 3 ? t('common.next') : t('exam.start')} onPress={next} disabled={chapters === 0} loading={create.isPending} testID="mock-next" />
      </BottomBar>
      <Sheet open={limitOpen} title={t('exam.mockLimitTitle')} onClose={() => setLimitOpen(false)}>
        <Txt color="text2">{t('exam.mockLimitText')}</Txt>
      </Sheet>
    </>
  );
}
