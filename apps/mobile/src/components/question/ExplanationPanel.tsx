import { Ionicons } from '@expo/vector-icons';
import { useState } from 'react';
import { View } from 'react-native';
import type { ExplanationStateDto } from '@sikkhamontri/api-client';
import { ApiError } from '@/api/http';
import { errorText } from '@/api/errors';
import { useCachedExplanation, useUnlockExplanation } from '@/api/questions';
import { useI18n } from '@/i18n';
import { useAuth } from '@/store/auth';
import { useTheme } from '@/theme/ThemeProvider';
import { Button } from '../ui/Button';
import { Txt } from '../ui/Txt';
import { MathText } from './MathText';
import { LimitSheet, SignInSheet } from './Sheets';

/**
 * The green explanation box (mockup 08). The button says what it costs: a new explanation uses one of today's free
 * ones; one already opened today reopens free. Guests are asked to sign in; at the limit the limit sheet opens.
 */
export function ExplanationPanel({ questionId, part, state }: { questionId: string; part: string | null; state: ExplanationStateDto | null | undefined }) {
  const { t, d } = useI18n();
  const { colors, radius, space } = useTheme();
  const signedIn = useAuth((s) => s.status === 'signedIn');
  const cached = useCachedExplanation(questionId, part);
  const unlock = useUnlockExplanation();
  const [signIn, setSignIn] = useState(false);
  const [limit, setLimit] = useState<string | null>(null);

  const key = part ?? '';
  const ex = cached.data ?? unlock.data;
  if (signedIn && state && !state.parts.includes(key)) {
    return <Txt size="sm" color="text3">{t('qb.noExplanation')}</Txt>;
  }

  const open = () => {
    if (!signedIn) return setSignIn(true);
    unlock.mutate({ id: questionId, part }, {
      onError: (e) => { if (e instanceof ApiError && e.code === 'limit_reached') setLimit(e.problem?.resetAt ?? ''); },
    });
  };

  if (ex) {
    return (
      <View style={{ backgroundColor: colors.success50, borderRadius: radius.md, padding: space.md, gap: space.sm }}>
        <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.sm }}>
          <Ionicons name="bulb-outline" size={18} color={colors.success} />
          <Txt weight="bold" style={{ flex: 1 }}>{t('qb.explanation')}</Txt>
          <Txt size="xs" color="text3">{t('qb.remaining', { n: d(ex.remainingToday) })}</Txt>
        </View>
        <MathText source={ex.body} size="sm" />
      </View>
    );
  }

  const already = !!state?.unlocked.includes(key);
  const label = !signedIn ? t('qb.showExplanation')
    : already ? t('qb.reopenExplanation')
    : t('qb.showExplanationCost', { n: d(state?.remainingToday ?? 0) });
  const otherError = unlock.isError && !(unlock.error instanceof ApiError && unlock.error.code === 'limit_reached');

  return (
    <View style={{ gap: space.xs }}>
      <Button title={label} variant="secondary" block onPress={open} loading={unlock.isPending}
        icon={<Ionicons name="bulb-outline" size={18} color={colors.primary} />} />
      {otherError ? <Txt size="sm" color="danger">{errorText(unlock.error, t, d)}</Txt> : null}
      <SignInSheet open={signIn} onClose={() => setSignIn(false)} reason={t('qb.signInExplanation')} />
      <LimitSheet open={limit !== null} onClose={() => setLimit(null)} resetAt={limit} />
    </View>
  );
}
