import { Ionicons } from '@expo/vector-icons';
import { useRouter } from 'expo-router';
import { useMemo, useState } from 'react';
import { Pressable, View } from 'react-native';
import type { TopicProgressDto } from '@sikkhamontri/api-client';
import { useBankBatch } from '@/api/bank';
import { errorText } from '@/api/errors';
import { usePracticeProgress, useStartPractice } from '@/api/exams';
import { ApiError } from '@/api/http';
import { useSubjects, useSubjectTree } from '@/api/queries';
import { useI18n } from '@/i18n';
import { toast } from '@/store/toast';
import { useTheme } from '@/theme/ThemeProvider';
import { Button } from '../ui/Button';
import { Card } from '../ui/Card';
import { Chip } from '../ui/Chip';
import { Segmented } from '../ui/Segmented';
import { EmptyState, ErrorCard, ProgressBar, Skeleton } from '../ui/States';
import { Txt } from '../ui/Txt';

/** Mockup 10: subject → paper → chapters with each topic's progress and a start / continue button. Drills are 10 questions with instant feedback. */
export function PracticeList({ initialSubject }: { initialSubject?: string }) {
  const { t, name } = useI18n();
  const { space, colors, radius } = useTheme();
  const batch = useBankBatch();
  const subjects = useSubjects(batch.batchId, batch.group);
  // Every subject is offered: counts in the cached catalogue can be a day old, and the server says if a scope is empty.
  const list = useMemo(() => subjects.data?.subjects ?? [], [subjects.data]);
  const [active, setActive] = useState<string | undefined>(initialSubject);
  const current = active ?? list[0]?.code;

  if (subjects.isError) return <ErrorCard onRetry={() => void subjects.refetch()} />;
  return (
    <>
      <View style={{ flexDirection: 'row', gap: space.sm, backgroundColor: colors.primary50, borderRadius: radius.md, padding: space.md }}>
        <Ionicons name="flash-outline" size={18} color={colors.primary} />
        <Txt size="sm" color="text2" style={{ flex: 1 }}>{t('exam.practiceIntro')}</Txt>
      </View>
      {subjects.isPending || batch.loading ? <Skeleton height={40} /> : (
        <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: space.sm }}>
          {list.map((s) => <Chip key={s.code} label={name(s)} selected={s.code === current} onPress={() => setActive(s.code)} />)}
        </View>
      )}
      {current ? <SubjectPractice subject={current} /> : null}
    </>
  );
}

function SubjectPractice({ subject }: { subject: string }) {
  const { t, d, name } = useI18n();
  const { space } = useTheme();
  const tree = useSubjectTree(subject);
  const progress = usePracticeProgress(subject);
  const [paper, setPaper] = useState<string | undefined>();
  const [open, setOpen] = useState<string | null>(null);

  const byTopic = useMemo(() => {
    const m = new Map<string, TopicProgressDto>();
    for (const p of progress.data?.topics ?? []) m.set(p.topic, p);
    return m;
  }, [progress.data]);
  const mastered = progress.data?.masteredPct ?? 80;

  if (tree.isError) return <ErrorCard onRetry={() => void tree.refetch()} />;
  if (tree.isPending) return <View style={{ gap: space.md }}><Skeleton height={40} /><Skeleton height={120} /><Skeleton height={120} /></View>;

  const papers = tree.data!.papers;
  const currentPaper = papers.find((p) => p.code === paper) ?? papers[0];
  // Chapters with questions; the most recently practised chapter opens first.
  const chapters = currentPaper?.chapters ?? [];
  const recentChapter = progress.data?.topics[0]?.chapter;
  const openCode = open ?? (chapters.some((c) => c.code === recentChapter) ? recentChapter! : chapters[0]?.code ?? null);

  return (
    <>
      {papers.length > 1 ? (
        <Segmented options={papers.map((p) => {
          const tops = p.chapters.flatMap((c) => c.topics);
          const pct = tops.length ? Math.round(tops.reduce((sum, tp) => sum + (byTopic.get(tp.id)?.progressPct ?? 0), 0) / tops.length) : 0;
          return { value: p.code, label: `${name(p)} · ${d(pct)}%` };
        })} value={currentPaper?.code ?? ''} onChange={setPaper} />
      ) : null}
      {chapters.length === 0 ? (
        <Card><EmptyState icon="flash-outline" title={t('exam.noPracticeTopics')} /></Card>
      ) : chapters.map((c) => (
        <ChapterCard key={c.code} chapter={c} expanded={openCode === c.code} onToggle={() => setOpen(openCode === c.code ? '' : c.code)}
          byTopic={byTopic} mastered={mastered} />
      ))}
    </>
  );
}

type Chapter = NonNullable<ReturnType<typeof useSubjectTree>['data']>['papers'][number]['chapters'][number];

function ChapterCard({ chapter: c, expanded, onToggle, byTopic, mastered }: {
  chapter: Chapter; expanded: boolean; onToggle: () => void; byTopic: Map<string, TopicProgressDto>; mastered: number;
}) {
  const { t, d, name } = useI18n();
  const { space, colors } = useTheme();
  const router = useRouter();
  const start = useStartPractice();
  const [starting, setStarting] = useState<string | null>(null);
  const topics = c.topics;
  const pct = topics.length ? Math.round(topics.reduce((s, tp) => s + (byTopic.get(tp.id)?.progressPct ?? 0), 0) / topics.length) : 0;

  const go = (target: { topic?: string; chapter?: string }, id: string) => {
    setStarting(id);
    start.mutate(target, {
      onSuccess: (attempt) => router.push(`/exam/${attempt.id}`),
      onError: (e) => toast(e instanceof ApiError && e.code === 'validation_failed' ? t('exam.noQuestionsTitle') : errorText(e, t, d), 'danger'),
      onSettled: () => setStarting(null),
    });
  };

  return (
    <Card style={{ gap: space.md }}>
      <Pressable onPress={onToggle} accessibilityRole="button" accessibilityState={{ expanded }} style={{ flexDirection: 'row', alignItems: 'center', gap: space.md, minHeight: 44 }}>
        <View style={{ flex: 1, gap: 2 }}>
          <Txt size="xs" color="text3">{t('exam.chapterNo', { n: d(c.chapterNo) })} · {t('exam.topicsN', { n: d(topics.length) })}</Txt>
          <Txt weight="bold" numberOfLines={2}>{name(c)}</Txt>
        </View>
        <Txt size="sm" weight="bold" color={pct >= mastered ? 'success' : 'primary'}>{d(pct)}%</Txt>
        <Ionicons name={expanded ? 'chevron-up' : 'chevron-down'} size={20} color={colors.text2} />
      </Pressable>
      <ProgressBar value={pct / 100} color={pct >= mastered ? colors.success : colors.primary} />
      {expanded ? (
        <View style={{ gap: space.xs }}>
          {topics.map((tp) => {
            const p = byTopic.get(tp.id);
            const v = p?.progressPct ?? 0;
            const done = v >= mastered;
            return (
              <View key={tp.id} style={{ flexDirection: 'row', alignItems: 'center', gap: space.md, paddingVertical: space.sm, borderTopWidth: 1, borderTopColor: colors.border }}>
                <View style={{ flex: 1, gap: 6 }}>
                  <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.xs }}>
                    {done ? <Ionicons name="checkmark-circle" size={16} color={colors.success} /> : null}
                    <Txt size="sm" weight="semibold" numberOfLines={2} style={{ flex: 1 }}>{name(tp)}</Txt>
                  </View>
                  <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.sm }}>
                    <View style={{ flex: 1 }}><ProgressBar value={v / 100} height={5} color={done ? colors.success : colors.primary} /></View>
                    <Txt size="xs" color={done ? 'success' : 'text3'} style={{ minWidth: 34 }}>{done ? t('exam.mastered') : `${d(v)}%`}</Txt>
                  </View>
                </View>
                <Button title={p ? t('exam.continue') : t('exam.begin')} size="sm" variant={p ? 'secondary' : 'primary'}
                  loading={starting === tp.id} disabled={!!starting} onPress={() => go({ topic: tp.id }, tp.id)} />
              </View>
            );
          })}
          <Button title={t('exam.practiceChapter')} variant="outline" block loading={starting === c.code} disabled={!!starting}
            icon={<Ionicons name="layers-outline" size={18} color={colors.text} />} onPress={() => go({ chapter: c.code }, c.code)} />
        </View>
      ) : null}
    </Card>
  );
}
