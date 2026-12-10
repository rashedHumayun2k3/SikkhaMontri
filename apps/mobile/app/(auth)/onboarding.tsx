import { Ionicons } from '@expo/vector-icons';
import type { LevelDto } from '@sikkhamontri/api-client';
import * as ImagePicker from 'expo-image-picker';
import { LinearGradient } from 'expo-linear-gradient';
import { useEffect, useState } from 'react';
import { ActivityIndicator, Pressable, Switch, View, useWindowDimensions } from 'react-native';
import { errorText } from '@/api/errors';
import { useLevels, useMe, useSetPhoto, useSubjects, useUpdateAcademic, useUpdateProfile } from '@/api/queries';
import { uploadFile } from '@/api/upload';
import { AuthLayout } from '@/components/shell/AuthLayout';
import { Avatar } from '@/components/ui/Avatar';
import { Button } from '@/components/ui/Button';
import { Chip } from '@/components/ui/Chip';
import { Card } from '@/components/ui/Card';
import { ErrorCard, ProgressBar, Skeleton } from '@/components/ui/States';
import { TextField } from '@/components/ui/TextField';
import { Txt } from '@/components/ui/Txt';
import { useI18n, type Lang } from '@/i18n';
import { useAuth } from '@/store/auth';
import { useSettings } from '@/store/settings';
import { useTheme } from '@/theme/ThemeProvider';

type Step = 1 | 2 | 3;

/** Mockup 03: name and photo → level, group and batch → optional extras. Saving the batch finishes onboarding (ACC-03). */
export default function OnboardingScreen() {
  const { t, d } = useI18n();
  const { space } = useTheme();
  const me = useMe();
  const [step, setStep] = useState<Step>(1);

  const [name, setName] = useState('');
  const [gender, setGender] = useState<'male' | 'female' | null>(null);
  const [levelCode, setLevelCode] = useState<string | null>(null);
  const [groupCode, setGroupCode] = useState<string | null>(null);
  const [batchId, setBatchId] = useState<string | null>(null);
  const [institution, setInstitution] = useState('');

  // Prefill from the account (e.g. a Google name, or a previous half-finished onboarding).
  useEffect(() => {
    const m = me.data;
    if (!m) return;
    setName((v) => v || m.name || '');
    setGender((v) => v ?? (m.gender === 'male' || m.gender === 'female' ? m.gender : null));
  }, [me.data]);

  return (
    <AuthLayout>
      <View style={{ gap: space.lg }}>
        <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.md }}>
          <View style={{ flex: 1 }}><ProgressBar value={step / 3} /></View>
          <Txt size="sm" weight="semibold" color="text2">{d(t('onboarding.step', { current: step, total: 3 }))}</Txt>
        </View>
        {step === 1 && (
          <StepName name={name} setName={setName} gender={gender} setGender={setGender} avatarUrl={me.data?.avatarUrl ?? null} onDone={() => setStep(2)} />
        )}
        {step === 2 && (
          <StepBatch levelCode={levelCode} setLevelCode={(c) => { setLevelCode(c); setBatchId(null); }} groupCode={groupCode} setGroupCode={setGroupCode}
            batchId={batchId} setBatchId={setBatchId} onDone={() => setStep(3)} />
        )}
        {step === 3 && levelCode && batchId && (
          <StepExtras institution={institution} setInstitution={setInstitution} choice={{ levelCode, groupCode, batchId }} />
        )}
      </View>
    </AuthLayout>
  );
}

function Header({ title, subtitle }: { title: string; subtitle: string }) {
  return (
    <View style={{ gap: 4 }}>
      <Txt size="xxl" weight="bold" accessibilityRole="header">{title}</Txt>
      <Txt color="text2">{subtitle}</Txt>
    </View>
  );
}

function StepName(props: {
  name: string; setName: (v: string) => void; gender: 'male' | 'female' | null; setGender: (g: 'male' | 'female') => void;
  avatarUrl: string | null; onDone: () => void;
}) {
  const { t, d } = useI18n();
  const { colors, radius, space } = useTheme();
  const updateProfile = useUpdateProfile();
  const setPhoto = useSetPhoto();
  const [nameError, setNameError] = useState<string | null>(null);
  const [photoState, setPhotoState] = useState<'idle' | 'busy' | 'error'>('idle');
  const [photoError, setPhotoError] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);

  const pickPhoto = async () => {
    const res = await ImagePicker.launchImageLibraryAsync({ mediaTypes: ['images'], allowsEditing: true, aspect: [1, 1], quality: 0.8 });
    if (res.canceled || !res.assets[0]) return;
    const asset = res.assets[0];
    setPhotoState('busy');
    setPhotoError(null);
    try {
      const file = await uploadFile(asset.uri, 'avatar', asset.mimeType ?? 'image/jpeg', asset.fileName ?? 'avatar.jpg');
      await setPhoto.mutateAsync(file.id);
      setPhotoState('idle');
    } catch (e) {
      setPhotoState('error');
      setPhotoError(errorText(e, t, d) || t('onboarding.photoFailed'));
    }
  };

  const next = async () => {
    const trimmed = props.name.trim();
    if (trimmed.length < 2) {
      setNameError(t('onboarding.nameInvalid'));
      return;
    }
    setError(null);
    try {
      await updateProfile.mutateAsync({ name: trimmed, gender: props.gender, dateOfBirth: null, address: null });
      props.onDone();
    } catch (e) {
      setError(errorText(e, t, d));
    }
  };

  return (
    <>
      <Header title={t('onboarding.s1Title')} subtitle={t('onboarding.s1Subtitle')} />
      <View style={{ alignItems: 'center', gap: space.sm }}>
        <Pressable onPress={pickPhoto} disabled={photoState === 'busy'} accessibilityRole="button" accessibilityLabel={t('a11y.photo')}>
          <Avatar name={props.name} uri={props.avatarUrl} size={88} />
          {photoState === 'busy' ? (
            <View style={{ position: 'absolute', inset: 0, borderRadius: 44, backgroundColor: 'rgba(15,23,42,0.4)', alignItems: 'center', justifyContent: 'center' }}>
              <ActivityIndicator color={colors.onPrimary} />
            </View>
          ) : null}
        </Pressable>
        <Pressable onPress={pickPhoto} disabled={photoState === 'busy'} style={{ flexDirection: 'row', alignItems: 'center', gap: 6, minHeight: 44 }}>
          <Ionicons name="camera-outline" size={18} color={colors.primary} />
          <Txt weight="semibold" color="primary">
            {photoState === 'busy' ? t('onboarding.uploading') : props.avatarUrl ? t('onboarding.changePhoto') : t('onboarding.addPhoto')}
          </Txt>
        </Pressable>
        {photoError ? <Txt size="sm" color="danger">{photoError}</Txt> : null}
      </View>

      <TextField label={t('onboarding.fullName')} value={props.name} onChangeText={(v) => { props.setName(v); setNameError(null); }}
        placeholder={t('onboarding.namePlaceholder')} autoComplete="name" textContentType="name" error={nameError} maxLength={100} />

      <View style={{ gap: 6 }}>
        <Txt size="sm" weight="semibold" color="text2">{t('onboarding.youAre')}</Txt>
        <View style={{ flexDirection: 'row', backgroundColor: colors.surface2, borderRadius: radius.md, padding: 4 }} accessibilityRole="radiogroup">
          {(['male', 'female'] as const).map((g) => (
            <Pressable key={g} onPress={() => props.setGender(g)} accessibilityRole="radio" accessibilityState={{ checked: props.gender === g }}
              style={{ flex: 1, height: 40, borderRadius: radius.sm, alignItems: 'center', justifyContent: 'center', backgroundColor: props.gender === g ? colors.surface : 'transparent' }}>
              <Txt weight="semibold" color={props.gender === g ? 'primary' : 'text2'}>{t(`onboarding.${g}`)}</Txt>
            </Pressable>
          ))}
        </View>
      </View>

      {error ? <Txt size="sm" color="danger">{error}</Txt> : null}
      <Button title={t('common.next')} size="lg" block loading={updateProfile.isPending} onPress={next} disabled={photoState === 'busy'} />
    </>
  );
}

// Gradient pairs from the mockup's level tiles.
const TILE_GRADIENTS: [string, string][] = [
  ['#0284C7', '#6366F1'], ['#059669', '#84CC16'], ['#D97706', '#EF4444'], ['#4F46E5', '#7C3AED'], ['#0D9488', '#0EA5E9'], ['#E11D48', '#F97316'], ['#334155', '#64748B'],
];
const TILE_GLYPH: Record<Lang, Record<string, string>> = {
  bn: { class_5_8: '৫', ssc: 'এস', dakhil: 'দা', hsc_admission: 'এই', alim: 'আ' },
  en: { class_5_8: '5', ssc: 'S', dakhil: 'D', hsc_admission: 'H', alim: 'A' },
};

function StepBatch(props: {
  levelCode: string | null; setLevelCode: (c: string) => void; groupCode: string | null; setGroupCode: (c: string | null) => void;
  batchId: string | null; setBatchId: (id: string) => void; onDone: () => void;
}) {
  const { t, d, lang, name } = useI18n();
  const { colors, radius, space } = useTheme();
  const { width } = useWindowDimensions();
  const levels = useLevels();
  const columns = width >= 600 ? 3 : 2;

  const level: LevelDto | undefined = levels.data?.levels.find((l) => l.code === props.levelCode);

  return (
    <>
      <Header title={t('onboarding.s2Title')} subtitle={t('onboarding.s2Subtitle')} />
      {levels.isPending ? (
        <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: space.md }}>
          {Array.from({ length: 5 }, (_, i) => <Skeleton key={i} width={`${100 / columns - 4}%`} height={92} radius={radius.lg} />)}
        </View>
      ) : levels.isError ? (
        <ErrorCard message={errorText(levels.error, t, d)} onRetry={() => void levels.refetch()} />
      ) : (
        <>
          <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: space.md }}>
            {levels.data.levels.map((l, i) => {
              const selected = l.code === props.levelCode;
              return (
                <Pressable key={l.code} onPress={() => props.setLevelCode(l.code)} accessibilityRole="radio" accessibilityState={{ checked: selected }}
                  style={{ width: `${100 / columns - 3}%`, flexGrow: 1, minHeight: 92, padding: space.md, gap: space.sm, borderRadius: radius.lg, borderWidth: 1.5,
                    borderColor: selected ? colors.primary : colors.border, backgroundColor: selected ? colors.primary50 : colors.surface }}>
                  <View style={{ flexDirection: 'row', justifyContent: 'space-between' }}>
                    <LinearGradient aria-hidden accessible={false} importantForAccessibility="no-hide-descendants"
                      colors={TILE_GRADIENTS[i % TILE_GRADIENTS.length]} start={{ x: 0, y: 0 }} end={{ x: 1, y: 1 }}
                      style={{ width: 36, height: 36, borderRadius: 10, alignItems: 'center', justifyContent: 'center' }}>
                      <Txt weight="bold" color="onPrimary" size="sm">{TILE_GLYPH[lang][l.code] ?? name(l).charAt(0)}</Txt>
                    </LinearGradient>
                    {selected ? <Ionicons name="checkmark-circle" size={20} color={colors.primary} /> : null}
                  </View>
                  <Txt weight="semibold">{name(l)}</Txt>
                </Pressable>
              );
            })}
          </View>

          <View style={{ gap: space.sm }}>
            <Txt size="sm" weight="semibold" color="text2">{t('onboarding.group')}</Txt>
            <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: space.sm }}>
              {levels.data.groups.map((g) => (
                <Chip key={g.code} label={name(g)} selected={g.code === props.groupCode}
                  onPress={() => props.setGroupCode(g.code === props.groupCode ? null : g.code)} />
              ))}
            </View>
          </View>

          <View style={{ gap: space.sm }}>
            <Txt size="sm" weight="semibold" color="text2">{t('onboarding.batch')}</Txt>
            {!level ? (
              <Txt size="sm" color="text3">{t('onboarding.chooseLevel')}</Txt>
            ) : level.batches.length === 0 ? (
              <Txt size="sm" color="text3">{t('onboarding.noBatches')}</Txt>
            ) : (
              <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: space.sm }}>
                {level.batches.map((b) => <Chip key={b.id} label={name(b)} selected={b.id === props.batchId} onPress={() => props.setBatchId(b.id)} />)}
              </View>
            )}
          </View>
        </>
      )}
      <Button title={t('common.next')} size="lg" block disabled={!props.levelCode || !props.batchId} onPress={props.onDone} />
    </>
  );
}

function StepExtras({ institution, setInstitution, choice }: {
  institution: string; setInstitution: (v: string) => void; choice: { levelCode: string; groupCode: string | null; batchId: string };
}) {
  const { t, d, name } = useI18n();
  const { colors, space } = useTheme();
  const updateAcademic = useUpdateAcademic();
  const subjects = useSubjects(choice.batchId, choice.groupCode);
  const optionalSubjects = subjects.data?.subjects.filter((s) => s.isOptional) ?? [];
  const [optional, setOptional] = useState<string | null>(null);
  const reminders = useSettings((s) => s.remindersOptIn);
  const setReminders = useSettings((s) => s.setRemindersOptIn);
  const setUser = useAuth((s) => s.setUser);
  const user = useAuth((s) => s.user);
  const [error, setError] = useState<string | null>(null);
  const [saving, setSaving] = useState<'start' | 'later' | null>(null);

  const finish = async (withExtras: boolean) => {
    setError(null);
    setSaving(withExtras ? 'start' : 'later');
    try {
      const me = await updateAcademic.mutateAsync({
        levelCode: choice.levelCode,
        groupCode: choice.groupCode,
        batchId: choice.batchId,
        institutionName: withExtras && institution.trim() ? institution.trim() : null,
        sscRoll: null, sscRegNo: null, sscBoard: null, sscPassingYear: null,
        optionalSubjectCodes: withExtras && optional ? [optional] : [],
        institutionId: null,
      });
      await setUser({ id: me.id, name: me.name, batchId: me.academic?.batch?.id ?? null }); // the gate opens Home
    } catch (e) {
      setError(errorText(e, t, d));
      setSaving(null);
    }
  };

  return (
    <>
      <Header title={t('onboarding.s3Title')} subtitle={t('onboarding.s3Subtitle')} />
      <TextField label={t('onboarding.institution')} value={institution} onChangeText={setInstitution} placeholder={t('onboarding.institutionPlaceholder')}
        maxLength={200} icon={<Ionicons name="school-outline" size={18} color={colors.text3} />} />
      {optionalSubjects.length > 0 ? (
        <View style={{ gap: space.sm }}>
          <Txt size="sm" weight="semibold" color="text2">{t('onboarding.optionalSubject')}</Txt>
          <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: space.sm }} accessibilityRole="radiogroup">
            {optionalSubjects.map((s) => (
              <Chip key={s.code} label={name(s)} selected={optional === s.code}
                onPress={() => setOptional(optional === s.code ? null : s.code)} />
            ))}
          </View>
        </View>
      ) : null}
      <Card tight style={{ flexDirection: 'row', alignItems: 'center', gap: space.md }}>
        <Ionicons name="notifications-outline" size={22} color={colors.primary} />
        <Txt size="sm" style={{ flex: 1 }}>{t('onboarding.reminders')}</Txt>
        <Switch value={reminders} onValueChange={setReminders} trackColor={{ true: colors.primary, false: colors.border }} accessibilityLabel={t('onboarding.reminders')} />
      </Card>
      {error ? <Txt size="sm" color="danger">{error}</Txt> : null}
      <Button title={t('onboarding.start')} size="lg" block loading={saving === 'start'} disabled={saving === 'later'} onPress={() => finish(true)} />
      <Button title={t('onboarding.later')} variant="ghost" block loading={saving === 'later'} disabled={saving === 'start' || !user} onPress={() => finish(false)} />
    </>
  );
}
