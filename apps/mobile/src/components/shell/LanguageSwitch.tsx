import { Pressable, View } from 'react-native';
import { Segmented } from '@/components/ui/Segmented';
import { Txt } from '@/components/ui/Txt';
import i18n, { useI18n, type Lang } from '@/i18n';
import { useSettings } from '@/store/settings';
import { toast } from '@/store/toast';
import { useTheme } from '@/theme/ThemeProvider';

function change(lang: Lang) {
  useSettings.getState().setLanguage(lang);
  toast(i18n.getFixedT(lang)('language.changed'), 'success');
}

/** Top-bar button beside the theme toggle: shows the other language ("EN" in Bangla, "বাং" in English) and switches to it. */
export function LanguageToggle() {
  const { t, lang } = useI18n();
  const { colors } = useTheme();
  const other: Lang = lang === 'bn' ? 'en' : 'bn';
  return (
    <Pressable onPress={() => change(other)} accessibilityRole="button" accessibilityLabel={`${t('language.a11y')}: ${t(`language.${other}`)}`}
      hitSlop={6} style={{ minWidth: 40, height: 40, borderRadius: 20, paddingHorizontal: 10, alignItems: 'center', justifyContent: 'center', backgroundColor: colors.surface2 }}>
      <Txt size="sm" weight="bold" color="text2">{other === 'en' ? 'EN' : 'বাং'}</Txt>
    </Pressable>
  );
}

/** "বাংলা | English" pill, for the sign-in screens and the profile sheet. Each name is written in its own script. */
export function LanguagePicker({ compact }: { compact?: boolean }) {
  const { t, lang } = useI18n();
  const { space } = useTheme();
  const picker = (
    <Segmented<Lang> value={lang} onChange={(v) => v !== lang && change(v)} maxWidth={compact ? 200 : undefined}
      options={[{ value: 'bn', label: t('language.bn') }, { value: 'en', label: t('language.en') }]} />
  );
  if (compact) return picker;
  return (
    <View style={{ gap: space.sm }}>
      <Txt size="sm" weight="semibold" color="text2">{t('language.title')}</Txt>
      {picker}
    </View>
  );
}
