import { createInstance } from 'i18next';
import { useMemo } from 'react';
import { initReactI18next, useTranslation } from 'react-i18next';
import bn from './bn.json';
import en from './en.json';
import { formatCountdown, formatDate, formatNumber, monthName, toDigits, type Lang } from './format';

export type { Lang } from './format';

// Bangla (default) and English. Every UI string lives in bn.json and en.json with the same keys (locales.test.ts checks).
// The chosen language is kept in the settings store, which calls i18n.changeLanguage.
const i18n = createInstance();
void i18n.use(initReactI18next).init({
  resources: { bn: { translation: bn }, en: { translation: en } },
  lng: 'bn',
  fallbackLng: 'bn',
  supportedLngs: ['bn', 'en'],
  interpolation: { escapeValue: false },
  showSupportNotice: false,
  returnNull: false,
});

export default i18n;

/** The language in use right now, for code outside React (request headers). */
export const currentLang = (): Lang => (i18n.language === 'en' ? 'en' : 'bn');

type Named = { nameBn?: string | null; nameEn?: string | null } | null | undefined;

/**
 * Text plus formatters for the current language: n (number), d (digits in any text), date, countdown, month.
 * name(x) picks nameEn in English (falling back to nameBn); pick(bn, en) does the same for two loose strings. Both also
 * write the digits in the current language ("এইচএসসি 2027" → "এইচএসসি ২০২৭"). glyph(subject) swaps a Bangla subject
 * letter (প) for the English initial (P) in English; symbols such as ∑ stay.
 */
export function useI18n() {
  const { t, i18n: instance } = useTranslation();
  const lang: Lang = instance.language === 'en' ? 'en' : 'bn';
  return useMemo(() => ({
    t,
    lang,
    n: (value: number) => formatNumber(value, lang),
    d: (value: string | number) => toDigits(value, lang),
    date: (value: Date | string) => formatDate(value, lang),
    countdown: (seconds: number) => formatCountdown(seconds, lang),
    month: (m: number) => monthName(m, lang),
    name: (x: Named) => toDigits(lang === 'en' && x?.nameEn ? x.nameEn : x?.nameBn ?? x?.nameEn ?? '', lang),
    glyph: (x: { glyph: string; nameEn?: string | null }) =>
      lang === 'en' && /[\u0980-\u09FF]/.test(x.glyph) && x.nameEn ? x.nameEn.charAt(0).toUpperCase() : x.glyph,
    pick: (bnText: string | null | undefined, enText: string | null | undefined) => toDigits(lang === 'en' && enText ? enText : bnText ?? enText ?? '', lang),
  }), [t, lang]);
}
