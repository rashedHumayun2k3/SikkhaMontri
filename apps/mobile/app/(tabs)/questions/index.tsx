import { Ionicons } from '@expo/vector-icons';
import { useRouter } from 'expo-router';
import { useMemo, useRef, useState } from 'react';
import { Pressable, ScrollView, View, useWindowDimensions } from 'react-native';
import type { InstitutionDto, SubjectDto } from '@sikkhamontri/api-client';
import { useBankBatch } from '@/api/bank';
import { errorText } from '@/api/errors';
import { useSubjects } from '@/api/queries';
import { useAdmissionInstitutions } from '@/api/questions';
import { Screen } from '@/components/shell/Screen';
import { Card } from '@/components/ui/Card';
import { Chip } from '@/components/ui/Chip';
import { SearchBar } from '@/components/ui/SearchBar';
import { Segmented } from '@/components/ui/Segmented';
import { EmptyState, ErrorCard, Skeleton } from '@/components/ui/States';
import { SubjectTile } from '@/components/ui/SubjectTile';
import { Txt } from '@/components/ui/Txt';
import { useI18n } from '@/i18n';
import { useTheme } from '@/theme/ThemeProvider';

/** Columns for tile grids: 2 on phones, 3 on large phones/tablets, 4 on desktop. */
function useColumns() {
  const { width } = useWindowDimensions();
  return width >= 1100 ? 4 : width >= 600 ? 3 : 2;
}

/**
 * Question bank tab, laid out like the reference: the search box fixed on top, then one scrolling page with the subject
 * grid (and past-paper shortcuts) followed by the institution grid; a pill at the bottom jumps between the two sections.
 */
export default function QuestionBank() {
  const { t } = useI18n();
  const { colors, layout, space } = useTheme();
  const router = useRouter();
  const scroll = useRef<ScrollView>(null);
  const [instY, setInstY] = useState(0);
  const [section, setSection] = useState<'subject' | 'inst'>('subject');
  const jump = (to: 'subject' | 'inst') => {
    setSection(to);
    scroll.current?.scrollTo({ y: to === 'subject' ? 0 : instY, animated: true });
  };
  const header = (
    <View style={{ paddingHorizontal: space.lg, paddingVertical: space.sm, backgroundColor: colors.surface, borderBottomWidth: 1, borderBottomColor: colors.border, alignItems: 'center' }}>
      <View style={{ width: '100%', maxWidth: layout.contentMax }}>
        <SearchBar placeholder={t('bank.searchPlaceholder')} onPress={() => router.push('/questions/search')} />
      </View>
    </View>
  );
  const footer = (
    <View style={{ alignItems: 'center', paddingVertical: space.sm, backgroundColor: colors.bg }}>
      <Segmented maxWidth={360} value={section} onChange={jump}
        options={[{ value: 'subject', label: t('bank.bySubject') }, { value: 'inst', label: t('bank.byInstitution') }]} />
    </View>
  );
  return (
    <Screen title={t('tabs.questions')} header={header} footer={footer} scrollRef={scroll}>
      <SubjectSection />
      <View onLayout={(e) => setInstY(e.nativeEvent.layout.y)} style={{ gap: 12 }}>
        <InstitutionSection />
      </View>
    </Screen>
  );
}

function SectionHead({ title, note }: { title: string; note?: string | null }) {
  return (
    <View style={{ flexDirection: 'row', alignItems: 'baseline', justifyContent: 'space-between', gap: 8 }}>
      <Txt size="lg" weight="bold">{title}</Txt>
      {note ? <Txt size="xs" color="text3" numberOfLines={1} style={{ flexShrink: 1 }}>{note}</Txt> : null}
    </View>
  );
}

/** Wraps children in an n-column grid with even gaps. */
function Grid<T>({ items, render, keyOf }: { items: T[]; render: (item: T) => React.ReactNode; keyOf: (item: T) => string }) {
  const cols = useColumns();
  const gap = 12;
  return (
    <View style={{ flexDirection: 'row', flexWrap: 'wrap', marginHorizontal: -gap / 2, rowGap: gap }}>
      {items.map((it) => (
        <View key={keyOf(it)} style={{ width: `${100 / cols}%`, paddingHorizontal: gap / 2 }}>{render(it)}</View>
      ))}
    </View>
  );
}

function SubjectSection() {
  const { t, d } = useI18n();
  const router = useRouter();
  const batch = useBankBatch();
  const subjects = useSubjects(batch.batchId, batch.group);
  const note = batch.label ? (batch.isSample ? t('bank.guestBatch', { batch: batch.label }) : batch.label) : null;

  return (
    <>
      <View style={{ gap: 12 }}>
        <SectionHead title={t('bank.subjects')} note={note} />
        {subjects.isPending || batch.loading ? (
          <Grid items={[1, 2, 3, 4, 5, 6]} keyOf={String} render={() => <Card tight style={{ gap: 10 }}><Skeleton width={44} height={44} radius={12} /><Skeleton width="70%" /><Skeleton width="50%" height={12} /></Card>} />
        ) : subjects.isError ? (
          <ErrorCard message={errorText(subjects.error, t, d)} onRetry={() => void subjects.refetch()} />
        ) : subjects.data.subjects.length === 0 ? (
          <Card><EmptyState icon="library-outline" title={t('bank.noSubjects')} /></Card>
        ) : (
          <Grid items={subjects.data.subjects} keyOf={(s) => s.code}
            render={(s) => <SubjectCard subject={s} onPress={() => router.push({ pathname: '/questions/subject/[code]', params: { code: s.code } })} />} />
        )}
      </View>

      <View style={{ gap: 12 }}>
        <SectionHead title={t('bank.quick')} />
        <ShortcutCard icon="document-text-outline" tone="info" title={t('bank.pastPapers')} text={t('bank.pastPapersText')}
          onPress={() => router.push('/questions/papers')} />
        <ShortcutCard icon="school-outline" tone="accent" title={t('bank.admissionPapers')} text={t('bank.admissionPapersText')}
          onPress={() => router.push({ pathname: '/questions/papers', params: { tab: 'admission' } })} />
      </View>
    </>
  );
}

function SubjectCard({ subject: s, onPress }: { subject: SubjectDto; onPress: () => void }) {
  const { t, d, name, glyph } = useI18n();
  const { colors, radius, space } = useTheme();
  return (
    <Pressable onPress={onPress} accessibilityRole="button" accessibilityLabel={name(s)}
      style={({ pressed }) => ({ backgroundColor: colors.surface, borderRadius: radius.lg, borderWidth: 1, borderColor: colors.border,
        padding: space.md, gap: 10, minHeight: 132, opacity: pressed ? 0.8 : 1 })}>
      <SubjectTile glyph={glyph(s)} colour={s.colour} />
      <View style={{ gap: 2 }}>
        <Txt size="sm" weight="bold" numberOfLines={2}>{name(s)}</Txt>
        <Txt size="xs" color="text3" numberOfLines={1}>{t('bank.subjectMeta', { papers: d(s.paperCount), chapters: d(s.chapterCount) })}</Txt>
      </View>
      <Txt size="xs" weight="semibold" color={s.questionCount > 0 ? 'primary' : 'text3'}>
        {s.questionCount > 0 ? t('bank.questionCount', { n: d(s.questionCount) }) : t('bank.noQuestionsYet')}
      </Txt>
    </Pressable>
  );
}

function ShortcutCard({ icon, tone, title, text, onPress }: {
  icon: keyof typeof Ionicons.glyphMap; tone: 'info' | 'accent'; title: string; text: string; onPress: () => void;
}) {
  const { colors, radius, space } = useTheme();
  return (
    <Pressable onPress={onPress} accessibilityRole="button" accessibilityLabel={title}
      style={({ pressed }) => ({ flexDirection: 'row', alignItems: 'center', gap: space.md, backgroundColor: colors.surface, borderRadius: radius.lg,
        borderWidth: 1, borderColor: colors.border, padding: space.md, minHeight: 64, opacity: pressed ? 0.8 : 1 })}>
      <View style={{ width: 44, height: 44, borderRadius: radius.md, alignItems: 'center', justifyContent: 'center', backgroundColor: colors[`${tone}50`] }}>
        <Ionicons name={icon} size={22} color={colors[tone]} />
      </View>
      <View style={{ flex: 1 }}>
        <Txt weight="bold">{title}</Txt>
        <Txt size="xs" color="text3" numberOfLines={1}>{text}</Txt>
      </View>
      <Ionicons name="chevron-forward" size={18} color={colors.text3} />
    </Pressable>
  );
}

function InstitutionSection() {
  const { t, d, name } = useI18n();
  const router = useRouter();
  const { colors, radius, space } = useTheme();
  const list = useAdmissionInstitutions();
  const [cat, setCat] = useState<string | null>(null);
  const items = useMemo(() => list.data?.items ?? [], [list.data]);
  const cats = useMemo(() => [...new Set(items.map((i) => i.admissionCategory).filter((c): c is string => !!c))], [items]);
  const shown = cat ? items.filter((i) => i.admissionCategory === cat) : items;

  const open = (i: InstitutionDto) =>
    router.push({ pathname: '/questions/papers', params: { institution: i.id, title: i.shortName ?? name(i) } });

  return (
    <View style={{ gap: 12 }}>
      <SectionHead title={t('bank.institutions')} note={items.length ? t('bank.institutionCount', { n: d(items.length) }) : null} />
      <ScrollView horizontal showsHorizontalScrollIndicator={false} contentContainerStyle={{ gap: space.sm, paddingVertical: 2 }}>
        <Chip label={t('bank.all')} selected={cat === null} onPress={() => setCat(null)} />
        {cats.map((c) => <Chip key={c} label={t(`bank.category.${c}`, { defaultValue: c })} selected={cat === c} onPress={() => setCat(c)} />)}
      </ScrollView>
      {list.isPending ? (
        <Grid items={[1, 2, 3, 4]} keyOf={String} render={() => <Card tight><Skeleton width="80%" /></Card>} />
      ) : list.isError ? (
        <ErrorCard message={errorText(list.error, t, d)} onRetry={() => void list.refetch()} />
      ) : (
        <Grid items={shown} keyOf={(i) => i.id} render={(i) => (
          <Pressable onPress={() => open(i)} accessibilityRole="button" accessibilityLabel={name(i)}
            style={({ pressed }) => ({ flexDirection: 'row', alignItems: 'center', gap: space.sm, backgroundColor: colors.surface, borderRadius: radius.lg,
              borderWidth: 1, borderColor: colors.border, padding: space.md, minHeight: 72, opacity: pressed ? 0.8 : 1 })}>
            <SubjectTile glyph={(i.shortName ?? name(i)).slice(0, 4)} colour="slate" size={40} />
            <View style={{ flex: 1 }}>
              <Txt size="sm" weight="bold" numberOfLines={1}>{i.shortName ?? name(i)}</Txt>
              <Txt size="xs" color="text3" numberOfLines={1}>{i.admissionCategory ? t(`bank.category.${i.admissionCategory}`, { defaultValue: '' }) : ''}</Txt>
            </View>
          </Pressable>
        )} />
      )}
    </View>
  );
}
