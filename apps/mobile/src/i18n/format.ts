// One formatter for numbers, dates and durations. The app is Bangla only: Bangla digits (১২৩), dates like ৮ ডিসেম্বর ২০২৬.
const BN_DIGITS = ['০', '১', '২', '৩', '৪', '৫', '৬', '৭', '৮', '৯'];
const BN_MONTHS = ['জানুয়ারি', 'ফেব্রুয়ারি', 'মার্চ', 'এপ্রিল', 'মে', 'জুন', 'জুলাই', 'আগস্ট', 'সেপ্টেম্বর', 'অক্টোবর', 'নভেম্বর', 'ডিসেম্বর'];
const DHAKA_OFFSET_MS = 6 * 60 * 60 * 1000;

/** Replaces 0–9 with Bangla digits; leaves everything else as is. */
export function toBnDigits(input: string | number): string {
  return String(input).replace(/[0-9]/g, (d) => BN_DIGITS[Number(d)]);
}

/** Replaces Bangla digits with 0–9 (for input typed on a Bangla keyboard). */
export function toAsciiDigits(input: string): string {
  return input.replace(/[০-৯]/g, (d) => String(BN_DIGITS.indexOf(d)));
}

/** "১০,০০,০০০" (South Asian grouping). */
export function formatNumber(value: number): string {
  return toBnDigits(value.toLocaleString('en-IN'));
}

/** "৮ ডিসেম্বর ২০২৬", in Bangladesh time. */
export function formatDate(value: Date | string): string {
  const d = new Date(new Date(value).getTime() + DHAKA_OFFSET_MS);
  return `${toBnDigits(d.getUTCDate())} ${BN_MONTHS[d.getUTCMonth()]} ${toBnDigits(d.getUTCFullYear())}`;
}

/** Seconds as mm:ss ("০০:৪২"). */
export function formatCountdown(totalSeconds: number): string {
  const s = Math.max(0, Math.floor(totalSeconds));
  return toBnDigits(`${String(Math.floor(s / 60)).padStart(2, '0')}:${String(s % 60).padStart(2, '0')}`);
}
