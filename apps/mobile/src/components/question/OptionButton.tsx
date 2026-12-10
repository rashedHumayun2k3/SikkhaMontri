import { Ionicons } from '@expo/vector-icons';
import { Pressable, View } from 'react-native';
import { currentLang, useI18n, type Lang } from '@/i18n';
import { useTheme } from '@/theme/ThemeProvider';
import type { ColorName } from '@/theme/tokens';
import { Txt } from '../ui/Txt';
import { MathText } from './MathText';

export type OptionState = 'idle' | 'selected' | 'correct' | 'wrong' | 'muted';

/** ka → ক. */
const LETTERS: Record<Lang, Record<string, string>> = {
  bn: { ka: 'ক', kha: 'খ', ga: 'গ', gha: 'ঘ' },
  en: { ka: 'A', kha: 'B', ga: 'C', gha: 'D' },
};

/** Option and creative-part letters: ক খ গ ঘ in Bangla, A B C D in English. Callers re-render on a language change through useI18n. */
export const optionLetter = (label: string, lang: Lang = currentLang()) => LETTERS[lang][label] ?? label;

const LOOK: Record<OptionState, { border: ColorName; bg: ColorName; badgeBg: ColorName; badgeFg: ColorName }> = {
  idle: { border: 'border', bg: 'surface', badgeBg: 'surface2', badgeFg: 'text2' },
  muted: { border: 'border', bg: 'surface', badgeBg: 'surface2', badgeFg: 'text3' },
  selected: { border: 'primary', bg: 'primary50', badgeBg: 'primary', badgeFg: 'onPrimary' },
  correct: { border: 'success', bg: 'success50', badgeBg: 'success', badgeFg: 'onPrimary' },
  wrong: { border: 'danger', bg: 'danger50', badgeBg: 'danger', badgeFg: 'onPrimary' },
};

/** One MCQ option: big touch target (min 52 px), Bangla letter badge, maths in the body, a tick or cross once revealed. */
export function OptionButton({ label, body, state, onPress, disabled }: {
  label: string; body: string; state: OptionState; onPress?: () => void; disabled?: boolean;
}) {
  const { colors, radius, space } = useTheme();
  const { t } = useI18n();
  const l = LOOK[state];
  const stateText = state === 'correct' ? t('qb.a11yCorrect') : state === 'wrong' ? t('qb.a11yWrong') : '';
  return (
    <Pressable onPress={onPress} disabled={disabled} accessibilityRole="button"
      accessibilityLabel={`${t('qb.option')} ${optionLetter(label)}. ${stateText}`} accessibilityState={{ selected: state === 'selected', disabled: !!disabled }}
      style={({ pressed }) => ({
        flexDirection: 'row', alignItems: 'center', gap: space.md, minHeight: 52, paddingVertical: space.sm, paddingHorizontal: space.md,
        borderRadius: radius.md, borderWidth: 1.5, borderColor: colors[l.border], backgroundColor: colors[l.bg], opacity: pressed ? 0.85 : 1, flex: 1,
      })}>
      <View style={{ width: 30, height: 30, borderRadius: 15, alignItems: 'center', justifyContent: 'center', backgroundColor: colors[l.badgeBg] }}>
        <Txt size="sm" weight="bold" color={l.badgeFg}>{optionLetter(label)}</Txt>
      </View>
      <View style={{ flex: 1 }}>
        <MathText source={body} color={state === 'muted' ? 'text2' : 'text'} />
      </View>
      {state === 'correct' ? <Ionicons name="checkmark-circle" size={22} color={colors.success} /> : null}
      {state === 'wrong' ? <Ionicons name="close-circle" size={22} color={colors.danger} /> : null}
    </Pressable>
  );
}
