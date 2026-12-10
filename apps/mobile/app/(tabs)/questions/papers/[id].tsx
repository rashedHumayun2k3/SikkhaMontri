import { Ionicons } from '@expo/vector-icons';
import { useLocalSearchParams } from 'expo-router';
import { View } from 'react-native';
import { usePaper } from '@/api/questions';
import { PageScreen } from '@/components/shell/PageScreen';
import { QuestionFeed } from '@/components/question/QuestionFeed';
import { Badge } from '@/components/ui/Badge';
import { Card } from '@/components/ui/Card';
import { Txt } from '@/components/ui/Txt';
import { useI18n } from '@/i18n';
import { useTheme } from '@/theme/ThemeProvider';

/** One past paper in read mode: its questions in paper order. */
export default function PaperScreen() {
  const { id } = useLocalSearchParams<{ id: string }>();
  const { t, d } = useI18n();
  const { colors, space } = useTheme();
  const paper = usePaper(id);
  const p = paper.data?.paper;

  return (
    <PageScreen title={p?.titleBn ?? t('bank.papersTitle')} scroll={false} fallbackHref="/questions/papers">
      <QuestionFeed
        items={(paper.data?.questions ?? []).map((x) => ({ question: x.question, no: x.no }))}
        loading={paper.isPending}
        error={paper.error}
        onRetry={() => void paper.refetch()}
        empty={{ icon: 'document-text-outline', title: t('bank.noQuestions'), text: t('bank.noQuestionsText') }}
        header={p ? (
          <Card tight style={{ gap: space.sm }}>
            <View style={{ flexDirection: 'row', gap: 6, flexWrap: 'wrap' }}>
              <Badge label={t(`bank.kind.${p.kind}`, { defaultValue: p.kind })} tone="primary" />
              {p.totalMarks ? <Badge label={t('bank.paperMarks', { n: d(p.totalMarks) })} /> : null}
            </View>
            <View style={{ flexDirection: 'row', alignItems: 'center', gap: 6 }}>
              <Ionicons name="time-outline" size={14} color={colors.text3} />
              <Txt size="xs" color="text2">{t('bank.paperMeta', { min: d(p.durationMin ?? 0), n: d(p.questionCount) })}</Txt>
            </View>
            <Txt size="xs" color="text3">{t('bank.readHint')}</Txt>
          </Card>
        ) : null}
      />
    </PageScreen>
  );
}
