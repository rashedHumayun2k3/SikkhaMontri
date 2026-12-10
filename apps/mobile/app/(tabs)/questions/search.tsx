import { useEffect, useState } from 'react';
import { View } from 'react-native';
import { useQuestionSearch } from '@/api/questions';
import { PageScreen } from '@/components/shell/PageScreen';
import { QuestionFeed } from '@/components/question/QuestionFeed';
import { SearchBar } from '@/components/ui/SearchBar';
import { Txt } from '@/components/ui/Txt';
import { useI18n } from '@/i18n';
import { useTheme } from '@/theme/ThemeProvider';

/** Text search across the question bank (QB-08). Searches 350 ms after the student stops typing. */
export default function SearchScreen() {
  const { t, d } = useI18n();
  const { space } = useTheme();
  const [text, setText] = useState('');
  const [q, setQ] = useState('');
  useEffect(() => {
    const id = setTimeout(() => setQ(text.trim()), 350);
    return () => clearTimeout(id);
  }, [text]);

  const ready = q.length >= 2;
  const search = useQuestionSearch(q);
  const items = (search.data?.pages.flatMap((p) => p.items) ?? []).map((question, i) => ({ question, no: i + 1 }));
  const count = items.length;

  return (
    <PageScreen title={t('bank.searchTitle')} scroll={false}>
      <QuestionFeed
        items={ready ? items : []}
        loading={ready && search.isPending}
        error={ready ? search.error : null}
        onRetry={() => void search.refetch()}
        hasMore={search.hasNextPage}
        loadMore={() => void search.fetchNextPage()}
        loadingMore={search.isFetchingNextPage}
        header={
          <View style={{ gap: space.sm }}>
            <SearchBar value={text} onChangeText={setText} placeholder={t('bank.searchPlaceholder')} autoFocus onSubmit={() => setQ(text.trim())} />
            {ready && count > 0 ? (
              <Txt size="xs" color="text3">{search.hasNextPage ? t('bank.resultsMore', { n: d(count) }) : t('bank.results', { n: d(count) })}</Txt>
            ) : null}
          </View>
        }
        empty={ready
          ? { icon: 'search-outline', title: t('bank.searchEmpty'), text: t('bank.searchEmptyText') }
          : { icon: 'search-outline', title: t('bank.searchTitle'), text: t('bank.searchHint') }}
      />
    </PageScreen>
  );
}
