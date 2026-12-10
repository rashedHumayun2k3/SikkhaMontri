// One formatter for numbers, dates and durations. Bangla (default) uses Bangla digits (১২৩) and dates like ৮ ডিসেম্বর ২০২৬;
// English uses 0–9 and dates like 8 December 2026. Both group numbers the South Asian way (10,00,000).
export type Lang = 'bn' | 'en';

const BN_DIGITS = ['০', '১', '২', '৩', '৪', '৫', '৬', '৭', '৮', '৯'];
const MONTHS: Record<Lang, string[]> = {
  bn: ['জানুয়ারি', 'ফেব্রুয়ারি', 'মার্চ', 'এপ্রিল', 'মে', 'জুন', 'জুলাই', 'আগস্ট', 'সেপ্টেম্বর', 'অক্টোবর', 'নভেম্বর', 'ডিসেম্বর'],
  en: ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'],
};
const DHAKA_OFFSET_MS = 6 * 60 * 60 * 1000;

/** Replaces 0–9 with Bangla digits; leaves everything else as is. */
export function toBnDigits(input: string | number): string {
  return String(input).replace(/[0-9]/g, (d) => BN_DIGITS[Number(d)]);
}

/** Replaces Bangla digits with 0–9 (for input typed on a Bangla keyboard, and for English text). */
export function toAsciiDigits(input: string): string {
  return input.replace(/[০-৯]/g, (d) => String(BN_DIGITS.indexOf(d)));
}

/** Digits in the given language: Bangla digits for "bn", 0–9 for "en". */
export function toDigits(input: string | number, lang: Lang = 'bn'): string {
  return lang === 'bn' ? toBnDigits(input) : toAsciiDigits(String(input));
}

/** "১০,০০,০০০" / "10,00,000" (South Asian grouping). */
export function formatNumber(value: number, lang: Lang = 'bn'): string {
  return toDigits(value.toLocaleString('en-IN'), lang);
}

/** Month name, 1 = January. */
export function monthName(month: number, lang: Lang = 'bn'): string {
  return MONTHS[lang][month - 1] ?? '';
}

/** "৮ ডিসেম্বর ২০২৬" / "8 December 2026", in Bangladesh time. */
export function formatDate(value: Date | string, lang: Lang = 'bn'): string {
  const d = new Date(new Date(value).getTime() + DHAKA_OFFSET_MS);
  return toDigits(`${d.getUTCDate()} ${monthName(d.getUTCMonth() + 1, lang)} ${d.getUTCFullYear()}`, lang);
}

/** Seconds as mm:ss ("০০:৪২" / "00:42"). */
export function formatCountdown(totalSeconds: number, lang: Lang = 'bn'): string {
  const s = Math.max(0, Math.floor(totalSeconds));
  return toDigits(`${String(Math.floor(s / 60)).padStart(2, '0')}:${String(s % 60).padStart(2, '0')}`, lang);
}
