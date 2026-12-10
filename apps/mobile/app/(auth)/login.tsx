import { Ionicons } from '@expo/vector-icons';
import { useRouter } from 'expo-router';
import { useState } from 'react';
import { Platform, View } from 'react-native';
import { errorText } from '@/api/errors';
import { ApiError } from '@/api/http';
import { googleSignIn, sendOtp } from '@/api/queries';
import { AuthLayout } from '@/components/shell/AuthLayout';
import { Logo } from '@/components/shell/Logo';
import { Button } from '@/components/ui/Button';
import { Sheet } from '@/components/ui/Sheet';
import { TextField } from '@/components/ui/TextField';
import { Txt } from '@/components/ui/Txt';
import { config } from '@/config';
import { useI18n } from '@/i18n';
import { localPart } from '@/lib/phone';
import { storage } from '@/lib/storage';
import { useAuth } from '@/store/auth';
import { useTheme } from '@/theme/ThemeProvider';

/** Mockup 01. Phone OTP is the main sign-in; Google too; Facebook is P2; guests may look around. */
export default function LoginScreen() {
  const { t, d } = useI18n();
  const { colors, space } = useTheme();
  const router = useRouter();
  const signIn = useAuth((s) => s.signIn);
  const continueAsGuest = useAuth((s) => s.continueAsGuest);

  const [phone, setPhone] = useState('');
  const [fieldError, setFieldError] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [sending, setSending] = useState(false);
  const [googleBusy, setGoogleBusy] = useState(false);
  const [sheet, setSheet] = useState<'terms' | 'privacy' | null>(null);

  const submit = async () => {
    setError(null);
    const local = localPart(phone);
    if (!local) {
      setFieldError(t('login.phoneInvalid'));
      return;
    }
    setFieldError(null);
    setSending(true);
    try {
      const res = await sendOtp(`+880${local}`);
      router.push({ pathname: '/otp', params: { phone: local, resendAfter: String(res.resendAfter) } });
    } catch (e) {
      if (e instanceof ApiError && e.code === 'validation_failed') setFieldError(t('login.phoneInvalid'));
      else setError(errorText(e, t, d));
    } finally {
      setSending(false);
    }
  };

  const google = async () => {
    setError(null);
    if (!config.fakeGoogle) {
      // Real Google sign-in needs the OAuth client ids and a development build (see docs/BUILD_PLAN.md T1.7 notes).
      setError(t('login.googleUnavailable'));
      return;
    }
    setGoogleBusy(true);
    try {
      // Local runs: the server's fake verifier accepts "fake-google:{sub}:{email}:{name}". One fake account per device.
      let sub = await storage.get('sm.devGoogleSub');
      if (!sub) {
        sub = `dev${Date.now().toString(36)}`;
        await storage.set('sm.devGoogleSub', sub);
      }
      const auth = await googleSignIn({
        idToken: `fake-google:${sub}:${sub}@example.test:`,
        device: { platform: Platform.OS === 'ios' || Platform.OS === 'android' ? Platform.OS : 'web', name: null },
      });
      await signIn(auth);
    } catch (e) {
      setError(errorText(e, t, d));
    } finally {
      setGoogleBusy(false);
    }
  };

  return (
    <AuthLayout>
      <View style={{ gap: space.lg }}>
        <View style={{ paddingBottom: space.sm }}>
          <Logo />
        </View>
        <View style={{ gap: 4 }}>
          <Txt size="xxl" weight="bold" accessibilityRole="header">{t('login.title')}</Txt>
          <Txt color="text2">{t('login.subtitle')}</Txt>
        </View>

        <TextField
          label={t('login.phoneLabel')}
          prefix={d('+880')}
          value={phone}
          onChangeText={(v) => { setPhone(v.replace(/[^\d]/g, '')); setFieldError(null); }}
          placeholder={t('login.phonePlaceholder')}
          keyboardType="phone-pad"
          textContentType="telephoneNumber"
          autoComplete="tel"
          maxLength={11}
          error={fieldError}
          onSubmitEditing={submit}
          returnKeyType="send"
          accessibilityLabel={t('login.phoneLabel')}
        />
        {error ? <Txt color="danger" size="sm" accessibilityLiveRegion="polite">{error}</Txt> : null}
        <Button title={t('login.sendOtp')} size="lg" block loading={sending} onPress={submit} testID="send-otp" />

        <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.md }}>
          <View style={{ flex: 1, height: 1, backgroundColor: colors.border }} />
          <Txt size="sm" color="text3">{t('common.or')}</Txt>
          <View style={{ flex: 1, height: 1, backgroundColor: colors.border }} />
        </View>

        <Button title={t('login.google')} variant="outline" size="lg" block loading={googleBusy} onPress={google}
          icon={<Ionicons name="logo-google" size={18} color={colors.danger} />} />
        <View>
          <Button title={t('login.facebook')} variant="outline" size="lg" block disabled
            icon={<Ionicons name="logo-facebook" size={18} color={colors.info} />} />
          <Txt size="xs" color="text3" align="center" style={{ marginTop: 4 }}>{t('common.comingSoon')}</Txt>
        </View>
        <Button title={t('login.guest')} variant="ghost" block onPress={continueAsGuest} />

        <Txt size="xs" color="text3" align="center">
          {t('login.termsPrefix')}
          <Txt size="xs" color="primary" weight="semibold" onPress={() => setSheet('terms')} accessibilityRole="link">{t('login.terms')}</Txt>
          {t('login.and')}
          <Txt size="xs" color="primary" weight="semibold" onPress={() => setSheet('privacy')} accessibilityRole="link">{t('login.privacy')}</Txt>
          {t('login.termsSuffix')}
        </Txt>
      </View>

      <Sheet open={sheet !== null} title={sheet === 'privacy' ? t('login.privacy') : t('login.terms')} onClose={() => setSheet(null)}>
        <Txt color="text2">{sheet === 'privacy' ? t('login.privacyBody') : t('login.termsBody')}</Txt>
      </Sheet>
    </AuthLayout>
  );
}
