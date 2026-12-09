import { toAsciiDigits, toBnDigits } from '@/i18n/format';

/** "01712345678", "1712345678", "+8801712345678" → "1712345678" (the part after +880), or null if not a Bangladesh mobile. */
export function localPart(input: string): string | null {
  let d = toAsciiDigits(input).replace(/\D/g, '');
  if (d.startsWith('880')) d = d.slice(3);
  else if (d.startsWith('0')) d = d.slice(1);
  return /^1[3-9]\d{8}$/.test(d) ? d : null;
}

/** "+৮৮০ ১৭১২-৩৪৫৬৭৮" for display. */
export function displayPhone(local: string): string {
  return toBnDigits(`+880 ${local.slice(0, 4)}-${local.slice(4)}`);
}
