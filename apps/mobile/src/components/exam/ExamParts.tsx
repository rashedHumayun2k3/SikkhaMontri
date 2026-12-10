import { Ionicons } from '@expo/vector-icons';
import { Pressable, View } from 'react-native';
import type { AnswerFeedbackDto, ExamQuestionDto } from '@sikkhamontri/api-client';
import { useI18n } from '@/i18n';
import { useTheme } from '@/theme/ThemeProvider';
import { MathText } from '../question/MathText';
import { OptionButton, optionLetter, type OptionState } from '../question/OptionButton';
import { Txt } from '../ui/Txt';

export type PaletteStatus = 'answered' | 'skipped' | 'left';

/** Timer pill: turns red under 5 minutes (UX doc, exam engine rule 5). */
export function TimerPill({ seconds }: { seconds: number | null }) {
  const { colors, radius, space } = useTheme();
  const { t, countdown } = useI18n();
  if (seconds == null) return null;
  const low = seconds < 5 * 60;
  return (
    <View accessibilityRole="timer" accessibilityLabel={countdown(seconds)} style={{
      flexDirection: 'row', alignItems: 'center', gap: 4, paddingHorizontal: space.md, height: 34, borderRadius: radius.full,
      backgroundColor: low ? colors.danger50 : colors.surface2,
    }}>
      <Ionicons name="time-outline" size={16} color={low ? colors.danger : colors.text2} accessibilityLabel={t('exam.minutes')} />
      <Txt size="sm" weight="bold" color={low ? 'danger' : 'text'} style={{ fontVariant: ['tabular-nums'] }}>{countdown(seconds)}</Txt>
    </View>
  );
}

/** One question in the sitting: stimulus, body, statements, then options (MCQ) or parts (CQ/written, self-checked). */
export function ExamQuestion({ question: q, no, selected, feedback, onChoose, locked }: {
  question: ExamQuestionDto; no: number; selected?: string; feedback?: AnswerFeedbackDto; onChoose: (option: string) => void; locked?: boolean;
}) {
  const { t, d } = useI18n();
  const { colors, radius, space } = useTheme();
  const stateOf = (label: string): OptionState => {
    if (feedback) {
      if (feedback.correctOptions.includes(label)) return 'correct';
      if (label === feedback.selected) return 'wrong';
      return 'muted';
    }
    return selected === label ? 'selected' : 'idle';
  };
  return (
    <View style={{ gap: space.md }}>
      {q.stimulus ? (
        <View style={{ backgroundColor: colors.surface2, borderRadius: radius.md, padding: space.md, gap: space.xs }}>
          <Txt size="xs" weight="bold" color="text3">{t('qb.stimulus')}</Txt>
          <MathText source={q.stimulus.body} size="sm" />
        </View>
      ) : null}
      <View style={{ flexDirection: 'row', gap: space.sm }}>
        <Txt weight="bold" color="primary">{d(no)}.</Txt>
        <View style={{ flex: 1 }}><MathText source={q.body} weight="medium" /></View>
      </View>
      {q.statements.length ? (
        <View style={{ gap: 4, paddingLeft: space.lg }}>
          {q.statements.map((s) => (
            <View key={s.numeral} style={{ flexDirection: 'row', gap: space.sm }}>
              <Txt size="sm" weight="semibold">{s.numeral}.</Txt>
              <View style={{ flex: 1 }}><MathText source={s.body} size="sm" /></View>
            </View>
          ))}
        </View>
      ) : null}
      {q.options.length ? (
        <View style={{ gap: space.sm }}>
          {q.options.map((o) => (
            <View key={o.label} style={{ flexDirection: 'row' }}>
              <OptionButton label={o.label} body={o.body} state={stateOf(o.label)} disabled={locked || !!feedback} onPress={() => onChoose(o.label)} />
            </View>
          ))}
        </View>
      ) : (
        <View style={{ gap: space.sm }}>
          {q.cqParts.map((p) => (
            <View key={p.part} style={{ flexDirection: 'row', gap: space.sm, borderWidth: 1, borderColor: colors.border, borderRadius: radius.md, padding: space.md }}>
              <Txt weight="bold">{optionLetter(p.part)}.</Txt>
              <View style={{ flex: 1 }}><MathText source={p.body} size="sm" /></View>
              <Txt size="xs" color="text3">{t('exam.res_marks', { n: d(p.marks) })}</Txt>
            </View>
          ))}
          <Txt size="xs" color="text3">{t('exam.cqNote')}</Txt>
        </View>
      )}
      {feedback ? (
        <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.sm, padding: space.md, borderRadius: radius.md,
          backgroundColor: feedback.isCorrect ? colors.success50 : colors.danger50 }}>
          <Ionicons name={feedback.isCorrect ? 'checkmark-circle' : 'close-circle'} size={20} color={feedback.isCorrect ? colors.success : colors.danger} />
          <Txt weight="semibold" color={feedback.isCorrect ? 'success' : 'danger'} style={{ flex: 1 }}>
            {feedback.isCorrect ? t('exam.correctToast') : t('exam.wrongToast', { o: feedback.correctOptions.map((o) => optionLetter(o)).join(', ') })}
          </Txt>
        </View>
      ) : null}
    </View>
  );
}

/** Question palette: numbered squares coloured by status, with the legend (bottom sheet on phones, right column on wide screens). */
export function Palette({ statuses, current, onJump }: { statuses: PaletteStatus[]; current: number; onJump: (i: number) => void }) {
  const { t, d } = useI18n();
  const { colors, radius, space } = useTheme();
  const look = (s: PaletteStatus) => s === 'answered' ? { bg: colors.primary, fg: 'onPrimary' as const, border: colors.primary }
    : s === 'skipped' ? { bg: colors.accent50, fg: 'accent' as const, border: colors.accent }
    : { bg: colors.surface, fg: 'text2' as const, border: colors.border };
  const answered = statuses.filter((s) => s === 'answered').length;
  const skipped = statuses.filter((s) => s === 'skipped').length;
  return (
    <View style={{ gap: space.md }}>
      <Txt size="sm" color="text2">{t('exam.paletteCounts', { answered: d(answered), skipped: d(skipped) })}</Txt>
      <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: space.sm }}>
        {statuses.map((s, i) => {
          const l = look(s);
          const on = i === current;
          return (
            <Pressable key={i} onPress={() => onJump(i)} accessibilityRole="button" accessibilityLabel={`${t('exam.header', { n: d(i + 1), total: d(statuses.length) })}`}
              accessibilityState={{ selected: on }}
              style={{ width: 44, height: 44, borderRadius: radius.sm, alignItems: 'center', justifyContent: 'center', backgroundColor: l.bg,
                borderWidth: on ? 2.5 : 1, borderColor: on ? colors.text : l.border }}>
              <Txt size="sm" weight="bold" color={l.fg}>{d(i + 1)}</Txt>
            </Pressable>
          );
        })}
      </View>
      <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: space.md }}>
        {([['answered', t('exam.legendAnswered')], ['skipped', t('exam.legendSkipped')], ['left', t('exam.legendLeft')]] as const).map(([s, label]) => {
          const l = look(s);
          return (
            <View key={s} style={{ flexDirection: 'row', alignItems: 'center', gap: 6 }}>
              <View style={{ width: 14, height: 14, borderRadius: 4, backgroundColor: l.bg, borderWidth: 1, borderColor: l.border }} />
              <Txt size="xs" color="text2">{label}</Txt>
            </View>
          );
        })}
      </View>
    </View>
  );
}

/** A count tile in the submit sheet. */
export function CountTile({ value, label, color }: { value: number; label: string; color: 'primary' | 'accent' | 'text3' }) {
  const { colors, radius, space } = useTheme();
  const { d } = useI18n();
  return (
    <View style={{ flex: 1, alignItems: 'center', paddingVertical: space.md, borderRadius: radius.md, backgroundColor: colors.surface2 }}>
      <Txt size="xl" weight="bold" color={color}>{d(value)}</Txt>
      <Txt size="xs" color="text2">{label}</Txt>
    </View>
  );
}
