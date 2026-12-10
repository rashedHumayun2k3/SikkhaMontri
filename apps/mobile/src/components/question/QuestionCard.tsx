import { Ionicons } from '@expo/vector-icons';
import { memo, useState } from 'react';
import { Pressable, View, useWindowDimensions } from 'react-native';
import type { QuestionDto } from '@sikkhamontri/api-client';
import { useToggleBookmark } from '@/api/questions';
import { useI18n } from '@/i18n';
import { useAuth } from '@/store/auth';
import { toast } from '@/store/toast';
import { useTheme } from '@/theme/ThemeProvider';
import { Badge } from '../ui/Badge';
import { Card } from '../ui/Card';
import { IconButton } from '../ui/IconButton';
import { Txt } from '../ui/Txt';
import { ExplanationPanel } from './ExplanationPanel';
import { MathText } from './MathText';
import { OptionButton, optionLetter, type OptionState } from './OptionButton';
import { ReportSheet, SignInSheet } from './Sheets';

/**
 * A question in read mode (mockup 08). MCQ: tap an option to check it, or "show answer"; the explanation sits under it.
 * Written and CQ questions show their (model) answers on demand, CQ per part. Bookmark and report need an account.
 */
export const QuestionCard = memo(function QuestionCard({ question: q, no, showStimulus = true }: { question: QuestionDto; no: number; showStimulus?: boolean }) {
  const { t, d } = useI18n();
  const { colors, radius, space } = useTheme();
  const { width } = useWindowDimensions();
  const signedIn = useAuth((s) => s.status === 'signedIn');
  const bookmark = useToggleBookmark();
  const [picked, setPicked] = useState<string | null>(null);
  const [revealed, setRevealed] = useState(false);
  const [report, setReport] = useState(false);
  const [signIn, setSignIn] = useState<string | null>(null);

  const hasOptions = q.options.length > 0;
  const twoCols = width >= 700 && q.options.every((o) => o.body.length < 60);

  const toggleBookmark = () => {
    if (!signedIn) return setSignIn(t('qb.signInBookmark'));
    const on = !q.isBookmarked;
    bookmark.mutate({ id: q.id, on }, {
      onSuccess: () => toast(on ? t('qb.bookmarked') : t('qb.unbookmarked'), on ? 'success' : 'default'),
      onError: () => toast(t('errors.generic'), 'danger'),
    });
  };
  const openReport = () => (signedIn ? setReport(true) : setSignIn(t('qb.signInReport')));

  const optionState = (label: string, isCorrect: boolean | null): OptionState => {
    const shown = revealed || picked !== null;
    if (!shown) return 'idle';
    if (isCorrect) return 'correct';
    if (label === picked) return 'wrong';
    return 'muted';
  };

  return (
    <Card style={{ gap: space.md }}>
      <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.sm }}>
        <Txt weight="bold">{t('qb.questionNo', { n: d(no) })}</Txt>
        <View style={{ flex: 1, flexDirection: 'row', gap: 6, flexWrap: 'wrap' }}>
          {q.sources.slice(0, 2).map((s) => <Badge key={s.paperId} label={s.label} />)}
        </View>
        <IconButton icon="flag-outline" label={t('qb.report')} onPress={openReport} size={36} />
        <IconButton icon={q.isBookmarked ? 'bookmark' : 'bookmark-outline'} label={q.isBookmarked ? t('qb.removeBookmark') : t('qb.bookmark')}
          active={!!q.isBookmarked} onPress={toggleBookmark} size={36} />
      </View>

      {q.stimulus && showStimulus ? (
        <View style={{ backgroundColor: colors.surface2, borderRadius: radius.md, padding: space.md, gap: 4 }}>
          <Txt size="xs" weight="semibold" color="text3">{t('qb.stimulus')}</Txt>
          <MathText source={q.stimulus.body} size="sm" />
        </View>
      ) : null}

      <MathText source={q.body} />

      {q.statements.length > 0 ? (
        <View style={{ gap: 4, paddingLeft: space.sm }}>
          {q.statements.map((s) => (
            <View key={s.numeral} style={{ flexDirection: 'row', gap: space.sm }}>
              <Txt weight="semibold" color="text2" style={{ minWidth: 24 }}>{s.numeral}.</Txt>
              <View style={{ flex: 1 }}><MathText source={s.body} /></View>
            </View>
          ))}
        </View>
      ) : null}

      {hasOptions ? (
        <View style={{ gap: space.sm, flexDirection: twoCols ? 'row' : 'column', flexWrap: twoCols ? 'wrap' : 'nowrap' }}>
          {q.options.map((o) => (
            <View key={o.label} style={twoCols ? { width: '49%' } : undefined}>
              <OptionButton label={o.label} body={o.body} state={optionState(o.label, o.isCorrect)}
                onPress={() => setPicked((p) => p ?? o.label)} disabled={picked !== null || revealed} />
            </View>
          ))}
        </View>
      ) : null}

      {hasOptions && picked !== null && !revealed ? (
        <Txt size="sm" weight="semibold" color={q.options.find((o) => o.label === picked)?.isCorrect ? 'success' : 'danger'}>
          {q.options.find((o) => o.label === picked)?.isCorrect
            ? t('qb.right')
            : t('qb.wrongAnswer', { label: optionLetter(q.options.find((o) => o.isCorrect)?.label ?? '') })}
        </Txt>
      ) : null}

      {q.cqParts.length > 0 ? (
        <View style={{ gap: space.md }}>
          {q.cqParts.map((p) => <CqPart key={p.part} questionId={q.id} part={p} state={q.explanation} />)}
        </View>
      ) : null}

      {q.cqParts.length === 0 ? (
        revealed || picked !== null ? (
          <View style={{ gap: space.sm }}>
            {!hasOptions && q.answer ? <AnswerBox body={q.answer} /> : null}
            <ExplanationPanel questionId={q.id} part={null} state={q.explanation} />
          </View>
        ) : (
          <Pressable onPress={() => setRevealed(true)} accessibilityRole="button" hitSlop={4}
            style={({ pressed }) => ({ minHeight: 44, borderRadius: radius.md, backgroundColor: colors.primary50, flexDirection: 'row', alignItems: 'center', justifyContent: 'center', gap: space.sm, opacity: pressed ? 0.8 : 1 })}>
            <Ionicons name="eye-outline" size={18} color={colors.primary} />
            <Txt weight="semibold" color="primary">{hasOptions ? t('qb.showAnswerAndExplanation') : t('qb.showAnswer')}</Txt>
          </Pressable>
        )
      ) : null}

      {signedIn ? <ReportSheet questionId={q.id} open={report} onClose={() => setReport(false)} /> : null}
      <SignInSheet open={signIn !== null} onClose={() => setSignIn(null)} reason={signIn ?? ''} />
    </Card>
  );
});

function AnswerBox({ body }: { body: string }) {
  const { colors, radius, space } = useTheme();
  const { t } = useI18n();
  return (
    <View style={{ borderLeftWidth: 3, borderLeftColor: colors.success, backgroundColor: colors.surface2, borderRadius: radius.sm, padding: space.md, gap: 4 }}>
      <Txt size="xs" weight="bold" color="success">{t('qb.answer')}</Txt>
      <MathText source={body} size="sm" />
    </View>
  );
}

function CqPart({ questionId, part: p, state }: { questionId: string; part: QuestionDto['cqParts'][number]; state: QuestionDto['explanation'] }) {
  const { t, d } = useI18n();
  const { space } = useTheme();
  const [open, setOpen] = useState(false);
  return (
    <View style={{ gap: space.sm }}>
      <View style={{ flexDirection: 'row', gap: space.sm }}>
        <Txt weight="bold" color="primary">{optionLetter(p.part)}.</Txt>
        <View style={{ flex: 1 }}><MathText source={p.body} /></View>
        <Txt size="xs" color="text3">{t('qb.marks', { n: d(p.marks) })}</Txt>
      </View>
      <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.sm, paddingLeft: space.xl }}>
        <Txt size="xs" color="text3" style={{ flex: 1 }}>{t(`qb.kind.${p.kind}`)}</Txt>
        <Pressable onPress={() => setOpen((v) => !v)} accessibilityRole="button" hitSlop={8} style={{ minHeight: 36, justifyContent: 'center' }}>
          <Txt size="sm" weight="semibold" color="primary">{open ? t('qb.hideAnswer') : t('qb.showAnswer')}</Txt>
        </Pressable>
      </View>
      {open ? (
        <View style={{ gap: space.sm, paddingLeft: space.xl }}>
          {p.answer ? <AnswerBox body={p.answer} /> : null}
          <ExplanationPanel questionId={questionId} part={p.part} state={state} />
        </View>
      ) : null}
    </View>
  );
}
