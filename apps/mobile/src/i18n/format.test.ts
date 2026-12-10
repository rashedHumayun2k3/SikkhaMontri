import { formatCountdown, formatDate, formatNumber, monthName, toAsciiDigits, toBnDigits, toDigits } from './format';

describe('format', () => {
  it('converts digits both ways', () => {
    expect(toBnDigits(1234567890)).toBe('১২৩৪৫৬৭৮৯০');
    expect(toBnDigits('এইচএসসি 2027')).toBe('এইচএসসি ২০২৭');
    expect(toAsciiDigits('০১৭১২৩৪৫৬৭৮')).toBe('01712345678');
  });

  it('groups numbers the South Asian way', () => {
    expect(formatNumber(1000000)).toBe('১০,০০,০০০');
  });

  it('prints dates in Bangladesh time', () => {
    expect(formatDate('2026-12-08T10:00:00Z')).toBe('৮ ডিসেম্বর ২০২৬');
    // 20:00 UTC is already the next day in Dhaka
    expect(formatDate('2026-12-08T20:00:00Z')).toBe('৯ ডিসেম্বর ২০২৬');
  });

  it('formats a countdown', () => {
    expect(formatCountdown(42)).toBe('০০:৪২');
    expect(formatCountdown(125)).toBe('০২:০৫');
    expect(formatCountdown(-3)).toBe('০০:০০');
  });

  it('formats in English with 0-9 and English month names', () => {
    expect(toDigits('এইচএসসি ২০২৭', 'en')).toBe('এইচএসসি 2027');
    expect(formatNumber(1000000, 'en')).toBe('10,00,000');
    expect(formatDate('2026-12-08T10:00:00Z', 'en')).toBe('8 December 2026');
    expect(formatCountdown(125, 'en')).toBe('02:05');
    expect(monthName(1, 'en')).toBe('January');
    expect(monthName(1)).toBe('জানুয়ারি');
  });
});
