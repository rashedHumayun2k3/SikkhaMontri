import { currentLang } from '@/i18n';
import { toAsciiDigits, toDigits, type Lang } from '@/i18n/format';

/** "01712345678", "1712345678", "+8801712345678" → "1712345678" (the part after +880), or null if not a Bangladesh mobile. */
export function localPart(input: string): string | null {
  let d = toAsciiDigits(input).replace(/\D/g, '');
  if (d.startsWith('880')) d = d.slice(3);
  else if (d.startsWith('0')) d = d.slice(1);
  return /^1[3-9]\d{8}$/.test(d) ? d : null;
}

/** "+৮৮০ ১৭১২-৩৪৫৬৭৮" (Bangla) or "+880 1712-345678" (English) for display. */
export function displayPhone(local: string, lang: Lang = currentLang()): string {
  return toDigits(`+880 ${local.slice(0, 4)}-${local.slice(4)}`, lang);
}
