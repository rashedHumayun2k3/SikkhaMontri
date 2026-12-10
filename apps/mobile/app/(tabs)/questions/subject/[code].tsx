import { Ionicons } from '@expo/vector-icons';
import { useLocalSearchParams, useRouter } from 'expo-router';
import { useEffect, useMemo, useState } from 'react';
import { Pressable, ScrollView, View, useWindowDimensions } from 'react-native';
import type { ChapterNode } from '@sikkhamontri/api-client';
import { errorText } from '@/api/errors';
import { useSubjectTree } from '@/api/queries';
import { useStandards } from '@/api/questions';
import { PageScreen } from '@/components/shell/PageScreen';
import { Card } from '@/components/ui/Card';
import { Chip } from '@/components/ui/Chip';
import { Segmented } from '@/components/ui/Segmented';
import { EmptyState, ErrorCard, ProgressBar, Skeleton } from '@/components/ui/States';
import { SubjectTile } from '@/components/ui/SubjectTile';
import { Txt } from '@/components/ui/Txt';
import { useI18n } from '@/i18n';
import { useTheme } from '@/theme/ThemeProvider';

const TYPES = [
  { type: 'mcq', icon: 'list-outline', tone: 'primary' },
  { type: 'cq', icon: 'document-text-outline', tone: 'success' },
  { type: 'knowledge', icon: 'bulb-outline', tone: 'accent' },
  { type: 'comprehension', icon: 'chatbubble-ellipses-outline', tone: 'info' },
] as const;

/** Subject (mockup 06): paper switch, question types, standard chips and the chapter list with solved / total. */
export default function SubjectScreen() {
  const { code } = useLocalSearchParams<{ code: string }>();
  const { t, d, name, glyph } = useI18n();
  const router = useRouter();
  const { space } = useTheme();
  const tree = useSubjectTree(code);
  const standards = useStandards();
  const [paper, setPaper] = useState<string | null>(null);
  const [standard, setStandard] = useState<string | null>(null);

  const papers = useMemo(() => tree.data?.papers ?? [], [tree.data]);
  useEffect(() => {
    if (!paper && papers.length) setPaper(papers[0].code);
  }, [paper, papers]);

  const subject = tree.data?.subject;
  const current = papers.find((p) => p.code === paper) ?? papers[0];
  const totalQuestions = papers.reduce((n, p) => n + p.chapters.reduce((m, c) => m + c.questionCount, 0), 0);
  const totalChapters = papers.reduce((n, p) => n + p.chapters.length, 0);

  const read = (params: Record<string, string>) =>
    router.push({ pathname: '/questions/read', params: { ...params, ...(standard ? { standard } : {}) } });

  return (
    <PageScreen title={subject ? name(subject) : t('bank.subjects')} subtitle={subject ? t('bank.subjectHeader', { questions: d(totalQuestions), chapters: d(totalChapters) }) : undefined}
      right={subject ? <View style={{ paddingRight: space.sm }}><SubjectTile glyph={glyph(subject)} colour={subject.colour} size={36} /></View> : null}>
      {tree.isPending ? (
        <View style={{ gap: space.md }}>
          <Skeleton height={44} radius={12} />
          {[0, 1, 2, 3, 4].map((i) => <Skeleton key={i} height={56} radius={12} />)}
        </View>
      ) : tree.isError ? (
        <ErrorCard message={errorText(tree.error, t, d)} onRetry={() => void tree.refetch()} />
      ) : (
        <>
          {papers.length > 1 ? (
            <Segmented value={current?.code ?? ''} onChange={setPaper}
              options={papers.map((p) => ({ value: p.code, label: p.paperNo === 1 ? t('bank.paper1') : p.paperNo === 2 ? t('bank.paper2') : name(p) }))} />
          ) : null}

          {standards.data ? (
            <View style={{ gap: space.sm }}>
              <Txt size="sm" weight="semibold" color="text2">{t('bank.standard')}</Txt>
              <ScrollView horizontal showsHorizontalScrollIndicator={false} contentContainerStyle={{ gap: space.sm, paddingVertical: 2 }}>
                <Chip label={t('bank.all')} selected={standard === null} onPress={() => setStandard(null)} />
                {standards.data.standards.map((s) => (
                  <Chip key={s.code} label={name(s)} selected={standard === s.code} onPress={() => setStandard(s.code)} />
                ))}
              </ScrollView>
            </View>
          ) : null}

          <View style={{ gap: space.sm }}>
            <Txt size="sm" weight="semibold" color="text2">{t('bank.types')}</Txt>
            <TypeGrid onPick={(type) => read({ subject: code!, type, title: `${subject ? name(subject) : ''} · ${t(`bank.type.${type}`)}` })} />
          </View>

          <View style={{ gap: space.sm }}>
            <View style={{ flexDirection: 'row', justifyContent: 'space-between', alignItems: 'baseline' }}>
              <Txt size="lg" weight="bold">{t('bank.chapters')}</Txt>
              <Txt size="xs" color="text3">{t('bank.solvedTotal')}</Txt>
            </View>
            {current && current.chapters.length > 0 ? (
              <Card style={{ paddingVertical: 0 }}>
                {current.chapters.map((c, i) => (
                  <ChapterRow key={c.code} chapter={c} last={i === current.chapters.length - 1}
                    onPress={() => read({ chapter: c.code, title: name(c) })} />
                ))}
              </Card>
            ) : (
              <Card><EmptyState icon="book-outline" title={t('bank.noChapters')} /></Card>
            )}
          </View>
        </>
      )}
    </PageScreen>
  );
}

function TypeGrid({ onPick }: { onPick: (type: string) => void }) {
  const { t } = useI18n();
  const { colors, radius, space } = useTheme();
  const { width } = useWindowDimensions();
  const cols = width >= 900 ? 4 : 2;
  return (
    <View style={{ flexDirection: 'row', flexWrap: 'wrap', marginHorizontal: -6, rowGap: 12 }}>
      {TYPES.map((x) => (
        <View key={x.type} style={{ width: `${100 / cols}%`, paddingHorizontal: 6 }}>
          <Pressable onPress={() => onPick(x.type)} accessibilityRole="button" accessibilityLabel={t(`bank.type.${x.type}`)}
            style={({ pressed }) => ({ flexDirection: 'row', alignItems: 'center', gap: space.sm, backgroundColor: colors.surface, borderRadius: radius.lg,
              borderWidth: 1, borderColor: colors.border, padding: space.md, minHeight: 64, opacity: pressed ? 0.8 : 1 })}>
            <View style={{ width: 36, height: 36, borderRadius: radius.md, alignItems: 'center', justifyContent: 'center', backgroundColor: colors[`${x.tone}50`] }}>
              <Ionicons name={x.icon} size={18} color={colors[x.tone]} />
            </View>
            <View style={{ flex: 1 }}>
              <Txt size="sm" weight="bold" numberOfLines={1}>{t(`bank.type.${x.type}`)}</Txt>
              <Txt size="xs" color="text3" numberOfLines={1}>{t(`bank.typeHint.${x.type}`)}</Txt>
            </View>
          </Pressable>
        </View>
      ))}
    </View>
  );
}

function ChapterRow({ chapter: c, last, onPress }: { chapter: ChapterNode; last: boolean; onPress: () => void }) {
  const { d, name } = useI18n();
  const { colors, space } = useTheme();
  const empty = c.questionCount === 0;
  return (
    <Pressable onPress={onPress} accessibilityRole="button" accessibilityLabel={`${d(c.chapterNo)}. ${name(c)}`}
      style={({ pressed }) => ({ flexDirection: 'row', alignItems: 'center', gap: space.md, minHeight: 64, paddingVertical: space.md,
        borderBottomWidth: last ? 0 : 1, borderBottomColor: colors.border, opacity: pressed ? 0.7 : 1 })}>
      <View style={{ width: 28, height: 28, borderRadius: 14, backgroundColor: empty ? colors.surface2 : colors.primary50, alignItems: 'center', justifyContent: 'center' }}>
        <Txt size="xs" weight="bold" color={empty ? 'text3' : 'primary'}>{d(c.chapterNo)}</Txt>
      </View>
      <View style={{ flex: 1, gap: 6 }}>
        <Txt size="sm" weight="semibold" color={empty ? 'text2' : 'text'} numberOfLines={2}>{name(c)}</Txt>
        <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.sm }}>
          <View style={{ flex: 1 }}><ProgressBar value={c.questionCount ? c.solvedCount / c.questionCount : 0} /></View>
          <Txt size="xs" color="text3">{d(`${c.solvedCount}/${c.questionCount}`)}</Txt>
        </View>
      </View>
      <Ionicons name="chevron-forward" size={18} color={colors.text3} />
    </Pressable>
  );
}
