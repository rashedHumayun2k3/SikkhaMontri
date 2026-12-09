import { Ionicons } from '@expo/vector-icons';
import { useLocalSearchParams, useRouter } from 'expo-router';
import { useEffect, useRef, useState } from 'react';
import { Platform, Pressable, TextInput, View } from 'react-native';
import { errorText } from '@/api/errors';
import { ApiError } from '@/api/http';
import { sendOtp, verifyOtp } from '@/api/queries';
import { AuthLayout } from '@/components/shell/AuthLayout';
import { Button } from '@/components/ui/Button';
import { Txt } from '@/components/ui/Txt';
import { useI18n } from '@/i18n';
import { displayPhone } from '@/lib/phone';
import { useAuth } from '@/store/auth';
import { useTheme } from '@/theme/ThemeProvider';

const LENGTH = 6;

/** Mockup 02: six boxes over one hidden input (paste and SMS autofill work), resend timer, attempts left. */
export default function OtpScreen() {
  const { t, d, countdown } = useI18n();
  const { colors, radius, space, font } = useTheme();
  const router = useRouter();
  const signIn = useAuth((s) => s.signIn);
  const params = useLocalSearchParams<{ phone: string; resendAfter?: string }>();
  const local = params.phone ?? '';
  const input = useRef<TextInput>(null);

  const [code, setCode] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [info, setInfo] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);
  const [wait, setWait] = useState(Number(params.resendAfter ?? 60));

  useEffect(() => {
    if (!local) router.replace('/login');
  }, [local, router]);

  useEffect(() => {
    if (wait <= 0) return;
    const id = setInterval(() => setWait((w) => w - 1), 1000);
    return () => clearInterval(id);
  }, [wait]);

  const verify = async (value: string) => {
    if (value.length !== LENGTH || busy) return;
    setBusy(true);
    setError(null);
    setInfo(null);
    try {
      const auth = await verifyOtp({
        phone: `+880${local}`,
        code: value,
        device: { platform: Platform.OS === 'ios' || Platform.OS === 'android' ? Platform.OS : 'web', name: null },
      });
      await signIn(auth); // the gate moves on to onboarding or Home
    } catch (e) {
      if (e instanceof ApiError && e.code === 'otp_invalid') {
        const left = e.problem?.attemptsLeft ?? 0;
        setError(left > 0 ? t('otp.invalid', { left: d(left) }) : t('otp.void'));
      } else if (e instanceof ApiError && e.code === 'otp_expired') {
        setError(t('otp.expired'));
      } else {
        setError(errorText(e, t, d));
      }
      setCode('');
      input.current?.focus();
    } finally {
      setBusy(false);
    }
  };

  const resend = async () => {
    setError(null);
    try {
      const res = await sendOtp(`+880${local}`);
      setWait(res.resendAfter);
      setCode('');
      setInfo(t('otp.resent'));
    } catch (e) {
      setError(errorText(e, t, d));
    }
  };

  return (
    <AuthLayout>
      <View style={{ gap: space.lg }}>
        <Pressable onPress={() => router.back()} accessibilityRole="button" accessibilityLabel={t('a11y.back')} hitSlop={6}
          style={{ width: 40, height: 40, borderRadius: 20, alignItems: 'center', justifyContent: 'center', backgroundColor: colors.surface2 }}>
          <Ionicons name="arrow-back" size={20} color={colors.text} />
        </Pressable>

        <View style={{ gap: 4 }}>
          <Txt size="xxl" weight="bold" accessibilityRole="header">{t('otp.title')}</Txt>
          <Txt color="text2">{t('otp.sent', { phone: displayPhone(local) })}</Txt>
        </View>

        <Pressable onPress={() => input.current?.focus()} accessibilityLabel={t('otp.codeLabel')} style={{ flexDirection: 'row', gap: 10, justifyContent: 'center' }}>
          {Array.from({ length: LENGTH }, (_, i) => {
            const filled = i < code.length;
            const active = i === code.length;
            return (
              <View key={i} style={{ width: 48, height: 56, borderRadius: radius.md, borderWidth: 1.5, alignItems: 'center', justifyContent: 'center', backgroundColor: colors.surface,
                borderColor: error ? colors.danger : active ? colors.primary : colors.border }}>
                <Txt style={{ fontSize: 22, lineHeight: 30, fontFamily: font.family.bold }}>{filled ? d(code[i]) : ''}</Txt>
              </View>
            );
          })}
        </Pressable>
        <TextInput
          ref={input}
          value={code}
          onChangeText={(v) => {
            const clean = v.replace(/\D/g, '').slice(0, LENGTH);
            setCode(clean);
            setError(null);
            if (clean.length === LENGTH) void verify(clean);
          }}
          keyboardType="number-pad"
          textContentType="oneTimeCode"
          autoComplete={Platform.OS === 'android' ? 'sms-otp' : 'one-time-code'}
          maxLength={LENGTH}
          autoFocus
          caretHidden
          style={{ position: 'absolute', opacity: 0, width: 1, height: 1 }}
          accessibilityLabel={t('otp.codeLabel')}
        />

        <View style={{ flexDirection: 'row', justifyContent: 'center', flexWrap: 'wrap' }}>
          <Txt size="sm" color="text2">{t('otp.noCode')}</Txt>
          {wait > 0 ? (
            <Txt size="sm" color="text2">
              <Txt size="sm" weight="semibold" color="text">{t('otp.resendIn', { time: countdown(wait) })}</Txt> {t('otp.resend')}
            </Txt>
          ) : (
            <Txt size="sm" weight="semibold" color="primary" onPress={resend} accessibilityRole="button">{t('otp.resend')}</Txt>
          )}
        </View>

        {error ? (
          <View style={{ flexDirection: 'row', gap: 8, alignItems: 'center', padding: space.md, borderRadius: radius.md, backgroundColor: colors.danger50 }}
            accessibilityLiveRegion="polite">
            <Ionicons name="alert-circle" size={18} color={colors.danger} />
            <Txt size="sm" color="danger" style={{ flex: 1 }}>{error}</Txt>
          </View>
        ) : null}
        {info ? <Txt size="sm" color="success" align="center">{info}</Txt> : null}

        <Button title={t('otp.verify')} size="lg" block loading={busy} disabled={code.length !== LENGTH} onPress={() => verify(code)} testID="verify-otp" />

        <View style={{ flexDirection: 'row', justifyContent: 'center' }}>
          <Txt size="sm" color="text2">{t('otp.wrongNumber')}</Txt>
          <Txt size="sm" weight="semibold" color="primary" onPress={() => router.back()} accessibilityRole="button">{t('otp.changeNumber')}</Txt>
        </View>
      </View>
    </AuthLayout>
  );
}
