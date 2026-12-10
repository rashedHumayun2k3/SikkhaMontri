import { Ionicons } from '@expo/vector-icons';
import { useLocalSearchParams, useRouter } from 'expo-router';
import { useState } from 'react';
import { ActivityIndicator, FlatList, ScrollView, View, useWindowDimensions } from 'react-native';
import type { PaperSummaryDto } from '@sikkhamontri/api-client';
import { errorText } from '@/api/errors';
import { usePapers } from '@/api/questions';
import { PageScreen } from '@/components/shell/PageScreen';
import { Badge } from '@/components/ui/Badge';
import { Button } from '@/components/ui/Button';
import { Card } from '@/components/ui/Card';
import { Chip } from '@/components/ui/Chip';
import { Segmented } from '@/components/ui/Segmented';
import { EmptyState, ErrorCard, Skeleton } from '@/components/ui/States';
import { Txt } from '@/components/ui/Txt';
import { useI18n } from '@/i18n';
import { toast } from '@/store/toast';
import { useTheme } from '@/theme/ThemeProvider';

type Tab = 'mcq' | 'cq' | 'admission';
const TAB_KIND: Record<Tab, string | undefined> = { mcq: 'board_mcq', cq: 'board_cq', admission: undefined };
const FILTERS = ['board', 'college', 'madrasa'] as const;
const NEW_YEAR = new Date().getFullYear();

/**
 * Past papers (mockup 07): MCQ / creative / admission tabs and board-college-madrasa chips. Opened from an institution,
 * it lists that institution's papers of every kind instead.
 */
export default function PapersScreen() {
  const params = useLocalSearchParams<{ tab?: Tab; institution?: string; title?: string }>();
  const { t, d } = useI18n();
  const { space, layout } = useTheme();
  const { width } = useWindowDimensions();
  const [tab, setTab] = useState<Tab>(params.tab ?? 'mcq');
  const [filter, setFilter] = useState<(typeof FILTERS)[number] | null>(null);
  const byInstitution = !!params.institution;

  const query = usePapers(byInstitution
    ? { institution: params.institution }
    : { kind: TAB_KIND[tab], filter: tab === 'admission' ? undefined : filter ?? undefined });
  const all = query.data?.pages.flatMap((p) => p.items) ?? [];
  const items = !byInstitution && tab === 'admission' ? all.filter((p) => p.kind.startsWith('admission')) : all;
  const twoCols = width >= 900;

  const header = (
    <View style={{ gap: space.md, marginBottom: space.lg }}>
      {!byInstitution ? (
        <>
          <Segmented value={tab} onChange={(v) => { setTab(v); setFilter(null); }}
            options={[{ value: 'mcq', label: t('bank.tabMcq') }, { value: 'cq', label: t('bank.tabCq') }, { value: 'admission', label: t('bank.tabAdmission') }]} />
          {tab !== 'admission' ? (
            <ScrollView horizontal showsHorizontalScrollIndicator={false} contentContainerStyle={{ gap: space.sm, paddingVertical: 2 }}>
              <Chip label={t('bank.all')} selected={filter === null} onPress={() => setFilter(null)} />
              {FILTERS.map((f) => <Chip key={f} label={t(`bank.filter.${f}`)} selected={filter === f} onPress={() => setFilter(f)} />)}
            </ScrollView>
          ) : null}
        </>
      ) : null}
      {query.isPending ? [0, 1, 2].map((i) => <Card key={i} tight style={{ gap: 8 }}><Skeleton width="60%" /><Skeleton width="40%" height={12} /><Skeleton height={40} radius={10} /></Card>) : null}
      {query.isError ? <ErrorCard message={errorText(query.error, t, d)} onRetry={() => void query.refetch()} /> : null}
      {!query.isPending && !query.isError && items.length === 0 ? (
        <Card><EmptyState icon="document-text-outline" title={t('bank.noPapers')} text={byInstitution ? undefined : t('bank.noPapersText')} /></Card>
      ) : null}
    </View>
  );

  return (
    <PageScreen title={params.title ?? t('bank.papersTitle')} scroll={false}>
      <FlatList
        key={twoCols ? 'two' : 'one'}
        data={query.isPending || query.isError ? [] : items}
        numColumns={twoCols ? 2 : 1}
        keyExtractor={(p) => p.id}
        columnWrapperStyle={twoCols ? { gap: space.lg } : undefined}
        renderItem={({ item }) => <View style={{ flex: 1 }}><PaperCard paper={item} /></View>}
        ItemSeparatorComponent={() => <View style={{ height: space.md }} />}
        ListHeaderComponent={header}
        ListFooterComponent={query.isFetchingNextPage ? <ActivityIndicator style={{ margin: space.lg }} /> : null}
        onEndReached={() => { if (query.hasNextPage && !query.isFetchingNextPage) void query.fetchNextPage(); }}
        contentContainerStyle={{ padding: space.lg, paddingBottom: space.xxl * 2, width: '100%', maxWidth: layout.contentMax, alignSelf: 'center' }}
      />
    </PageScreen>
  );
}

function PaperCard({ paper: p }: { paper: PaperSummaryDto }) {
  const { t, d, name } = useI18n();
  const { colors, space } = useTheme();
  const router = useRouter();
  const sub = [p.subject ? name(p.subject) : null, t(`bank.kind.${p.kind}`, { defaultValue: '' })].filter(Boolean).join(' · ');
  return (
    <Card tight style={{ gap: space.sm }}>
      <View style={{ flexDirection: 'row', gap: space.sm, alignItems: 'flex-start' }}>
        <View style={{ flex: 1, gap: 2 }}>
          <Txt weight="bold" numberOfLines={2}>{p.titleBn}</Txt>
          {sub ? <Txt size="xs" color="text3" numberOfLines={1}>{sub}</Txt> : null}
        </View>
        {p.year >= NEW_YEAR ? <Badge label={t('bank.new')} tone="success" /> : p.totalMarks ? <Badge label={t('bank.paperMarks', { n: d(p.totalMarks) })} /> : null}
      </View>
      <View style={{ flexDirection: 'row', alignItems: 'center', gap: 6 }}>
        <Ionicons name="time-outline" size={14} color={colors.text3} />
        <Txt size="xs" color="text2">{t('bank.paperMeta', { min: d(p.durationMin ?? 0), n: d(p.questionCount) })}</Txt>
      </View>
      <View style={{ flexDirection: 'row', gap: space.sm }}>
        <Button title={t('bank.viewQuestions')} size="sm" style={{ flex: 1 }}
          icon={<Ionicons name="eye-outline" size={16} color={colors.onPrimary} />}
          onPress={() => router.push({ pathname: '/questions/papers/[id]', params: { id: p.id } })} />
        <Button title={t('bank.takeExam')} size="sm" variant="outline" style={{ flex: 1 }} onPress={() => toast(t('bank.examSoon'))} />
      </View>
    </Card>
  );
}
