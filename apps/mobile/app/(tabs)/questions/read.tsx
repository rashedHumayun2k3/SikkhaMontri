import { useLocalSearchParams, useRouter } from 'expo-router';
import { useMemo, useState } from 'react';
import { ScrollView, View } from 'react-native';
import { useSubjectTree } from '@/api/queries';
import { useQuestionList, type QuestionFilter } from '@/api/questions';
import { PageScreen } from '@/components/shell/PageScreen';
import { QuestionFeed } from '@/components/question/QuestionFeed';
import { Card } from '@/components/ui/Card';
import { Chip } from '@/components/ui/Chip';
import { EmptyState } from '@/components/ui/States';
import { Txt } from '@/components/ui/Txt';
import { useI18n } from '@/i18n';
import { useAuth } from '@/store/auth';
import { useTheme } from '@/theme/ThemeProvider';

/**
 * Question read mode (mockup 08) for a chapter (with topic chips), a topic, or a subject + type. Answers stay hidden
 * until the student taps an option or "show answer".
 */
export default function ReadScreen() {
  const p = useLocalSearchParams<{ subject?: string; chapter?: string; topic?: string; type?: string; standard?: string; title?: string }>();
  const { t, d, name } = useI18n();
  const { space } = useTheme();
  const router = useRouter();
  const guest = useAuth((s) => s.status !== 'signedIn');
  const leaveGuest = useAuth((s) => s.leaveGuest);
  const [topic, setTopic] = useState<string | null>(p.topic ?? null);

  // Topic chips for a chapter come from the subject tree (subject code = chapter code before the paper number).
  const subjectCode = p.subject ?? p.chapter?.split('_')[0];
  const tree = useSubjectTree(p.chapter ? subjectCode : undefined);
  const chapter = useMemo(
    () => tree.data?.papers.flatMap((x) => x.chapters).find((c) => c.code === p.chapter),
    [tree.data, p.chapter],
  );

  const filter: QuestionFilter = topic
    ? { topic, type: p.type, standard: p.standard }
    : { subject: p.chapter ? undefined : p.subject, chapter: p.chapter, type: p.type, standard: p.standard };
  const list = useQuestionList(filter);
  const items = (list.data?.pages.flatMap((pg) => pg.items) ?? []).map((question, i) => ({ question, no: i + 1 }));

  const topics = chapter?.topics.filter((x) => x.questionCount > 0) ?? [];
  const header = (
    <View style={{ gap: space.md }}>
      {topics.length > 0 ? (
        <ScrollView horizontal showsHorizontalScrollIndicator={false} contentContainerStyle={{ gap: space.sm, paddingVertical: 2 }}>
          <Chip label={`${t('bank.allTopics')} · ${d(chapter?.questionCount ?? 0)}`} selected={topic === null} onPress={() => setTopic(null)} />
          {topics.map((x) => <Chip key={x.id} label={`${name(x)} · ${d(x.questionCount)}`} selected={topic === x.id} onPress={() => setTopic(x.id)} />)}
        </ScrollView>
      ) : null}
      <Txt size="xs" color="text3">{t('bank.readHint')}</Txt>
    </View>
  );

  const guestFooter = guest ? (
    <Card style={{ width: '100%' }}>
      <EmptyState icon="lock-open-outline" title={t('bank.guestMoreTitle')} text={t('bank.guestMoreText')}
        action={{ title: t('common.signIn'), onPress: () => { leaveGuest(); router.replace('/login'); } }} />
    </Card>
  ) : null;

  return (
    <PageScreen title={p.title ?? (chapter ? name(chapter) : t('bank.questions'))} scroll={false}>
      <QuestionFeed
        items={items}
        loading={list.isPending}
        error={list.error}
        onRetry={() => void list.refetch()}
        hasMore={list.hasNextPage}
        loadMore={() => void list.fetchNextPage()}
        loadingMore={list.isFetchingNextPage}
        header={header}
        footer={guestFooter}
        empty={{ icon: 'help-circle-outline', title: t('bank.noQuestions'), text: t('bank.noQuestionsText') }}
      />
    </PageScreen>
  );
}
