import { Ionicons } from '@expo/vector-icons';
import type { MistakeItemDto, MyAttemptItemDto, SubjectCountDto } from '@sikkhamontri/api-client';
import { useLocalSearchParams, useRouter, type Href } from 'expo-router';
import { useState, type ReactNode } from 'react';
import { Pressable, ScrollView, View } from 'react-native';
import { errorText } from '@/api/errors';
import { useAttemptList, useBookmarkList, useMistakeList, useStartRevision } from '@/api/me';
import { ExamQuestion } from '@/components/exam/ExamParts';
import { IconTile } from '@/components/home/HomeCards';
import { QuestionCard } from '@/components/question/QuestionCard';
import { Screen } from '@/components/shell/Screen';
import { Button } from '@/components/ui/Button';
import { Card } from '@/components/ui/Card';
import { Chip } from '@/components/ui/Chip';
import { Sheet } from '@/components/ui/Sheet';
import { EmptyState, ErrorCard, Skeleton } from '@/components/ui/States';
import { Txt } from '@/components/ui/Txt';
import { UnderlineTabs } from '@/components/ui/UnderlineTabs';
import { optionLetter } from '@/components/question/OptionButton';
import { useI18n } from '@/i18n';
import { useAuth } from '@/store/auth';
import { toast } from '@/store/toast';
import { useTheme } from '@/theme/ThemeProvider';
import type { TileName } from '@/theme/tokens';

type Tab = 'bookmarks' | 'mistakes' | 'attempts';
const TABS: Tab[] = ['bookmarks', 'mistakes', 'attempts'];
const KINDS = ['mock', 'quick_practice', 'source_paper'] as const;
type Kind = (typeof KINDS)[number];

/**
 * History tab: three lists under underline tabs, as in the reference layout. Bookmarks and past mistakes have subject chips;
 * exams have "total" and an exam-type filter. `?tab=mistakes&subject=phys` opens a list directly (Progress links here).
 */
export default function HistoryTab() {
  const { t } = useI18n();
  const params = useLocalSearchParams<{ tab?: string; subject?: string }>();
  const [tab, setTab] = useState<Tab>(TABS.includes(params.tab as Tab) ? (params.tab as Tab) : 'bookmarks');
  const [subject, setSubject] = useState<string | undefined>(params.subject || undefined);
  const signedIn = useAuth((s) => s.status === 'signedIn');
  const router = useRouter();

  const header = (
    <UnderlineTabs<Tab> value={tab} onChange={(v) => setTab(v)}
      options={TABS.map((v) => ({ value: v, label: t(`history.${v}`) }))} />
  );

  let body: ReactNode;
  if (!signedIn) {
    body = (
      <Card>
        <EmptyState icon="bookmarks-outline" title={t('history.signInTitle')} text={t('history.signInText')}
          action={{ title: t('common.signIn'), onPress: () => { useAuth.getState().leaveGuest(); router.replace('/login'); } }} />
      </Card>
    );
  } else if (tab === 'bookmarks') body = <Bookmarks subject={subject} setSubject={setSubject} />;
  else if (tab === 'mistakes') body = <Mistakes subject={subject} setSubject={setSubject} />;
  else body = <Attempts />;

  return <Screen title={t('tabs.history')} header={header}>{body}</Screen>;
}

// ---------- shared ----------

function SubjectChips({ subjects, value, onChange }: {
  subjects: { code: string; nameBn: string; nameEn: string; count: number }[]; value?: string; onChange: (v?: string) => void;
}) {
  const { t, name, d } = useI18n();
  const { space } = useTheme();
  if (subjects.length === 0) return null;
  return (
    <ScrollView horizontal showsHorizontalScrollIndicator={false} contentContainerStyle={{ gap: space.sm }}>
      <Chip label={t('history.allSubjects')} selected={!value} onPress={() => onChange(undefined)} />
      {subjects.map((s) => (
        <Chip key={s.code} label={`${name(s)} · ${d(s.count)}`} selected={value === s.code} onPress={() => onChange(s.code)} />
      ))}
    </ScrollView>
  );
}

function ListState({ pending, error, onRetry, empty, emptyIcon, emptyTitle, emptyText, action }: {
  pending: boolean; error: unknown; onRetry: () => void; empty: boolean;
  emptyIcon: 'bookmark-outline' | 'close-circle-outline' | 'document-text-outline'; emptyTitle: string; emptyText: string;
  action?: { title: string; onPress: () => void };
}) {
  const { space } = useTheme();
  if (pending) return <View style={{ gap: space.md }}><Skeleton height={40} /><Skeleton height={160} /><Skeleton height={160} /></View>;
  if (error) return <ErrorCard onRetry={onRetry} />;
  if (empty) return <Card><EmptyState icon={emptyIcon} title={emptyTitle} text={emptyText} action={action} /></Card>;
  return null;
}

function MoreButton({ show, loading, onPress }: { show: boolean; loading: boolean; onPress: () => void }) {
  const { t } = useI18n();
  if (!show) return null;
  return <Button title={t('history.loadMore')} variant="outline" loading={loading} onPress={onPress} />;
}

// ---------- bookmarks ----------

function Bookmarks({ subject, setSubject }: { subject?: string; setSubject: (s?: string) => void }) {
  const { t } = useI18n();
  const relative = useRelative();
  const { space } = useTheme();
  const router = useRouter();
  const list = useBookmarkList(subject);
  const first = list.data?.pages[0]?.data;
  const items = list.data?.pages.flatMap((p) => p.data.items) ?? [];
  return (
    <>
      {first ? <SubjectChips subjects={first.subjects} value={subject} onChange={setSubject} /> : null}
      <ListState pending={list.isPending} error={list.error} onRetry={() => void list.refetch()} empty={items.length === 0}
        emptyIcon="bookmark-outline" emptyTitle={t('history.emptyBookmarks')} emptyText={t('history.emptyBookmarksText')}
        action={{ title: t('tabs.questions'), onPress: () => router.push('/questions') }} />
      {items.map((b, i) => (
        <View key={b.question.id} style={{ gap: space.xs }}>
          <Txt size="xs" color="text3">{t('history.savedAgo', { when: relative(b.savedAt) })}</Txt>
          <QuestionCard question={b.question} no={i + 1} />
        </View>
      ))}
      <MoreButton show={!!list.hasNextPage} loading={list.isFetchingNextPage} onPress={() => void list.fetchNextPage()} />
    </>
  );
}

// ---------- mistakes ----------

function Mistakes({ subject, setSubject }: { subject?: string; setSubject: (s?: string) => void }) {
  const { t, n, d } = useI18n();
  const { space } = useTheme();
  const router = useRouter();
  const list = useMistakeList(subject);
  const revision = useStartRevision();
  const first = list.data?.pages[0]?.data;
  const items = list.data?.pages.flatMap((p) => p.data.items) ?? [];
  const start = () => revision.mutate(subject, {
    onSuccess: (a) => router.push(`/exam/${a.id}` as Href),
    onError: (e) => toast(errorText(e, t, d), 'danger'),
  });
  return (
    <>
      {first ? <SubjectChips subjects={first.subjects} value={subject} onChange={setSubject} /> : null}
      {first && first.total > 0 ? (
        <Card style={{ flexDirection: 'row', alignItems: 'center', gap: space.md }}>
          <IconTile icon="refresh" tile="rose" />
          <View style={{ flex: 1 }}>
            <Txt weight="bold">{t('history.revisionTitle', { n: n(first.total) })}</Txt>
            <Txt size="xs" color="text2">{t('history.revisionText')}</Txt>
          </View>
          <Button title={t('history.revisionStart')} size="sm" loading={revision.isPending} onPress={start} />
        </Card>
      ) : null}
      <ListState pending={list.isPending} error={list.error} onRetry={() => void list.refetch()} empty={items.length === 0}
        emptyIcon="close-circle-outline" emptyTitle={t('history.emptyMistakes')} emptyText={t('history.emptyMistakesText')}
        action={{ title: t('history.startPractice'), onPress: () => router.push('/exam?mode=practice' as Href) }} />
      {items.map((m, i) => <MistakeCard key={m.question.id} item={m} no={i + 1} />)}
      <MoreButton show={!!list.hasNextPage} loading={list.isFetchingNextPage} onPress={() => void list.fetchNextPage()} />
    </>
  );
}

function MistakeCard({ item, no }: { item: MistakeItemDto; no: number }) {
  const { t, n, name } = useI18n();
  const { space } = useTheme();
  const relative = useRelative();
  const right = item.question.options.filter((o) => o.isCorrect).map((o) => o.label);
  const rightText = right.map((l) => optionLetter(l)).join(', ');
  return (
    <View style={{ gap: space.xs }}>
      <View style={{ flexDirection: 'row', justifyContent: 'space-between', gap: space.sm }}>
        <Txt size="xs" color="text3" numberOfLines={1} style={{ flex: 1 }}>
          {[item.topic ? name(item.topic) : null, relative(item.lastAttemptedAt)].filter(Boolean).join(' · ')}
        </Txt>
        <Txt size="xs" weight="semibold" color="danger">{t('history.wrongTimes', { n: n(item.wrongCount) })}</Txt>
      </View>
      <ExamQuestion question={item.question} no={no} selected={item.selected ?? undefined} locked onChoose={() => undefined}
        feedback={{ questionId: item.question.id, selected: item.selected ?? '', isCorrect: false, correctOptions: right }} />
      <Txt size="xs" color="text2">
        {item.selected ? t('history.yourVsRight', { mine: optionLetter(item.selected), right: rightText }) : t('history.skippedLast', { right: rightText })}
      </Txt>
    </View>
  );
}

// ---------- exams ----------

const KIND_LOOK: Record<string, { icon: 'create' | 'flash' | 'document-text'; tile: TileName }> = {
  mock: { icon: 'create', tile: 'rose' },
  quick_practice: { icon: 'flash', tile: 'amber' },
  source_paper: { icon: 'document-text', tile: 'sky' },
};

function Attempts() {
  const { t, n } = useI18n();
  const { colors, space, radius } = useTheme();
  const router = useRouter();
  const [kind, setKind] = useState<Kind | undefined>();
  const [pick, setPick] = useState(false);
  const list = useAttemptList(undefined, kind);
  const first = list.data?.pages[0]?.data;
  const items = list.data?.pages.flatMap((p) => p.data.items) ?? [];
  const kindLabel = (k?: Kind) => (k ? t(`history.kind_${k}`) : t('history.kindAll'));
  return (
    <>
      <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.md }}>
        <Txt weight="bold" style={{ flex: 1 }}>{t('history.totalExams', { n: n(first?.total ?? 0) })}</Txt>
        <Pressable onPress={() => setPick(true)} accessibilityRole="button" accessibilityLabel={t('history.kindTitle')}
          style={{ flexDirection: 'row', alignItems: 'center', gap: space.sm, minHeight: 40, paddingHorizontal: space.md, borderRadius: radius.md,
            borderWidth: 1, borderColor: colors.border, backgroundColor: colors.surface }}>
          <Txt size="sm" weight="medium">{kindLabel(kind)}</Txt>
          <Ionicons name="chevron-down" size={16} color={colors.text2} />
        </Pressable>
      </View>
      <ListState pending={list.isPending} error={list.error} onRetry={() => void list.refetch()} empty={items.length === 0}
        emptyIcon="document-text-outline" emptyTitle={t('history.emptyAttempts')} emptyText={t('history.emptyAttemptsText')}
        action={{ title: t('history.startPractice'), onPress: () => router.push('/exam?mode=practice' as Href) }} />
      {items.map((a) => <AttemptCard key={a.attempt.attemptId} item={a} onPress={() => router.push(`/result/${a.attempt.attemptId}` as Href)} />)}
      <MoreButton show={!!list.hasNextPage} loading={list.isFetchingNextPage} onPress={() => void list.fetchNextPage()} />

      <Sheet open={pick} title={t('history.kindTitle')} onClose={() => setPick(false)}>
        <View style={{ gap: space.sm }}>
          {[undefined, ...KINDS].map((k) => (
            <Pressable key={k ?? 'all'} onPress={() => { setKind(k); setPick(false); }} accessibilityRole="radio" accessibilityState={{ checked: kind === k }}
              style={{ flexDirection: 'row', alignItems: 'center', minHeight: 48, paddingHorizontal: space.md, borderRadius: radius.md,
                backgroundColor: kind === k ? colors.primary50 : colors.surface2 }}>
              <Txt weight={kind === k ? 'bold' : 'medium'} color={kind === k ? 'primary' : 'text'} style={{ flex: 1 }}>{kindLabel(k)}</Txt>
              {kind === k ? <Ionicons name="checkmark" size={18} color={colors.primary} /> : null}
            </Pressable>
          ))}
        </View>
      </Sheet>
    </>
  );
}

/** Exam card: type and date, subject, chapter chips with question counts, then total marks on a tinted footer. */
function AttemptCard({ item, onPress }: { item: MyAttemptItemDto; onPress: () => void }) {
  const { t, d, n, name, date } = useI18n();
  const { colors, space, radius } = useTheme();
  const a = item.attempt;
  const look = KIND_LOOK[a.kind] ?? KIND_LOOK.mock;
  const good = a.accuracyPct >= 60;
  // The generated client types this list as unknown[] (.NET's OpenAPI output reuses SubjectCountDto oddly); it is SubjectCountDto[].
  const subjects = (item.subjects as SubjectCountDto[]).map((s) => name(s)).join(', ');
  return (
    <Pressable onPress={onPress} accessibilityRole="button" accessibilityLabel={`${a.title}, ${date(a.submittedAt)}`}>
      <Card style={{ padding: 0, overflow: 'hidden' }}>
        <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.md, padding: space.md, borderBottomWidth: 1, borderBottomColor: colors.border }}>
          <IconTile icon={look.icon} tile={look.tile} size={36} />
          <Txt weight="bold" style={{ flex: 1 }} numberOfLines={1}>{a.kind === 'mock' ? t('exam.tabMock') : a.kind === 'quick_practice' ? t('exam.tabPractice') : t(`history.kind_${a.kind}`, { defaultValue: a.kind })}</Txt>
          <Txt size="xs" color="text3">{date(a.submittedAt)}</Txt>
        </View>
        <View style={{ padding: space.md, gap: space.sm }}>
          <Txt weight="semibold" numberOfLines={2}>{subjects || a.heading}</Txt>
          {a.kind !== 'mock' && a.heading !== subjects ? <Txt size="xs" color="text3" numberOfLines={1}>{a.title}</Txt> : null}
          {item.chapters.length > 0 ? (
            <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: space.sm }}>
              {item.chapters.map((c) => (
                <View key={c.code} style={{ flexDirection: 'row', alignItems: 'center', gap: 6, paddingLeft: space.md, paddingRight: 4, paddingVertical: 4,
                  borderRadius: radius.full, borderWidth: 1, borderColor: colors.border }}>
                  <Txt size="xs" numberOfLines={1}>{name(c)}</Txt>
                  <View style={{ minWidth: 22, height: 22, borderRadius: 11, paddingHorizontal: 6, alignItems: 'center', justifyContent: 'center', backgroundColor: colors.surface2 }}>
                    <Txt size="xs" weight="bold">{d(c.count)}</Txt>
                  </View>
                </View>
              ))}
            </View>
          ) : null}
        </View>
        <View style={{ flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', paddingHorizontal: space.md, paddingVertical: space.sm + 2,
          backgroundColor: good ? colors.success50 : colors.surface2 }}>
          <Txt size="sm" weight="semibold" color={good ? 'success' : 'text2'}>{t('history.totalMarks')}</Txt>
          <Txt size="sm" weight="bold" color={good ? 'success' : 'text'}>{`${n(Number(a.score))}/${n(Number(a.totalMarks))}`}</Txt>
        </View>
      </Card>
    </Pressable>
  );
}

/** "আজ" / "today", "গতকাল", "৩ দিন আগে" for history rows. */
function useRelative() {
  const { t, n } = useI18n();
  return (iso: string) => {
    const day = (ms: number) => Math.floor((ms + 6 * 3600_000) / 86_400_000);
    const diff = day(Date.now()) - day(new Date(iso).getTime());
    if (diff <= 0) return t('history.today');
    if (diff === 1) return t('history.yesterday');
    return t('history.daysAgo', { n: n(diff) });
  };
}
