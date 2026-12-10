import { View, Pressable } from 'react-native';
import { useBankBatch } from '@/api/bank';
import { useSubjects } from '@/api/queries';
import { useI18n } from '@/i18n';
import { useTheme } from '@/theme/ThemeProvider';
import { Card } from '../ui/Card';
import { ErrorCard, Skeleton } from '../ui/States';
import { SubjectTile } from '../ui/SubjectTile';
import { Txt } from '../ui/Txt';

/** "By subject": the batch's subjects as a two-column grid of cards (three from 600 px). The first step of Exam. */
export function SubjectGrid({ onPick }: { onPick: (code: string) => void }) {
  const { t, name, glyph } = useI18n();
  const { colors, radius, space } = useTheme();
  const batch = useBankBatch();
  const subjects = useSubjects(batch.batchId, batch.group);
  const list = subjects.data?.subjects ?? [];

  if (subjects.isError) return <ErrorCard onRetry={() => void subjects.refetch()} />;
  return (
    <View style={{ gap: space.md }}>
      <Txt weight="bold" align="center">{t('exam.bySubject')}</Txt>
      <View style={{ flexDirection: 'row', flexWrap: 'wrap', justifyContent: 'space-between', rowGap: space.md }}>
        {subjects.isPending || batch.loading
          ? Array.from({ length: 6 }, (_, i) => <View key={i} style={{ width: '47%' }}><Skeleton height={64} radius={radius.lg} /></View>)
          : list.map((s) => (
            <Pressable key={s.code} onPress={() => onPick(s.code)} accessibilityRole="button" accessibilityLabel={name(s)}
              style={({ pressed }) => ({ width: '47%', opacity: pressed ? 0.7 : 1 })}>
              <Card tight style={{ flexDirection: 'row', alignItems: 'center', gap: space.md, minHeight: 64, borderColor: colors.border }}>
                <SubjectTile glyph={glyph(s)} colour={s.colour} size={36} />
                <Txt weight="semibold" numberOfLines={2} style={{ flex: 1 }}>{name(s)}</Txt>
              </Card>
            </Pressable>
          ))}
      </View>
    </View>
  );
}
