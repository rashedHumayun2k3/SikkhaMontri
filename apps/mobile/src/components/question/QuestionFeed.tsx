import type { ReactElement } from 'react';
import { ActivityIndicator, FlatList, View } from 'react-native';
import type { QuestionDto } from '@sikkhamontri/api-client';
import { errorText } from '@/api/errors';
import { useI18n } from '@/i18n';
import { useTheme } from '@/theme/ThemeProvider';
import { Card } from '../ui/Card';
import { EmptyState, ErrorCard, Skeleton } from '../ui/States';
import type { IconName } from '../ui/IconButton';
import { Txt } from '../ui/Txt';
import { QuestionCard } from './QuestionCard';

/** Readable line length for questions on wide screens; phones use the full width. */
export const FEED_MAX = 760;

export interface FeedItem {
  question: QuestionDto;
  no: number;
}

/**
 * A scrolling list of question cards with every screen state: skeletons while loading, an error card with retry,
 * an empty state, and "load more" paging. A stimulus is shown once, on the first question of its set.
 */
export function QuestionFeed({ items, loading, error, onRetry, hasMore, loadMore, loadingMore, header, footer, empty }: {
  items: FeedItem[];
  loading: boolean;
  error: unknown;
  onRetry: () => void;
  hasMore?: boolean;
  loadMore?: () => void;
  loadingMore?: boolean;
  header?: ReactElement | null;
  footer?: ReactElement | null;
  empty: { icon: IconName; title: string; text?: string; action?: { title: string; onPress: () => void } };
}) {
  const { space, colors } = useTheme();
  const { t, d } = useI18n();

  const body = loading ? (
    <View style={{ gap: space.lg }}>{[0, 1, 2].map((i) => <QuestionSkeleton key={i} />)}</View>
  ) : error && items.length === 0 ? (
    <ErrorCard message={errorText(error, t, d)} onRetry={onRetry} />
  ) : items.length === 0 ? (
    <Card><EmptyState {...empty} /></Card>
  ) : null;

  return (
    <FlatList
      data={loading || (error && items.length === 0) ? [] : items}
      keyExtractor={(x) => x.question.id}
      renderItem={({ item, index }) => (
        <View style={{ width: '100%', maxWidth: FEED_MAX, alignSelf: 'center' }}>
          <QuestionCard question={item.question} no={item.no}
            showStimulus={!!item.question.stimulus && items[index - 1]?.question.stimulus?.id !== item.question.stimulus.id} />
        </View>
      )}
      ItemSeparatorComponent={() => <View style={{ height: space.lg }} />}
      ListHeaderComponent={
        <View style={{ width: '100%', maxWidth: FEED_MAX, alignSelf: 'center', gap: space.lg, marginBottom: space.lg }}>
          {header}
          {body}
        </View>
      }
      ListFooterComponent={
        <View style={{ width: '100%', maxWidth: FEED_MAX, alignSelf: 'center', paddingVertical: space.xl, gap: space.lg, alignItems: 'center' }}>
          {loadingMore ? <ActivityIndicator color={colors.primary} /> : null}
          {!loading && items.length > 0 && !hasMore ? footer ?? <Txt size="sm" color="text3">{t('bank.endOfList')}</Txt> : null}
        </View>
      }
      onEndReached={() => { if (hasMore && !loadingMore) loadMore?.(); }}
      onEndReachedThreshold={0.6}
      contentContainerStyle={{ padding: space.lg, paddingBottom: space.xxl * 2 }}
      keyboardShouldPersistTaps="handled"
      initialNumToRender={4}
      windowSize={7}
    />
  );
}

function QuestionSkeleton() {
  const { space } = useTheme();
  return (
    <Card style={{ gap: space.md }}>
      <Skeleton width="30%" />
      <Skeleton height={14} />
      <Skeleton width="80%" height={14} />
      {[0, 1, 2, 3].map((i) => <Skeleton key={i} height={48} radius={12} />)}
    </Card>
  );
}
