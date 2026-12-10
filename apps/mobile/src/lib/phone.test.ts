import { displayPhone, localPart } from './phone';

describe('phone', () => {
  it.each([
    ['01712345678', '1712345678'],
    ['1712345678', '1712345678'],
    ['+880 1712-345678', '1712345678'],
    ['01312345678', '1312345678'],
    ['০১৭১২৩৪৫৬৭৮', '1712345678'],
  ])('accepts %s', (input, expected) => expect(localPart(input)).toBe(expected));

  it.each(['', '0171234567', '01212345678', '017123456789'])('rejects %s', (input) => expect(localPart(input)).toBeNull());

  it('formats for display', () => {
    expect(displayPhone('1712345678', 'bn')).toBe('+৮৮০ ১৭১২-৩৪৫৬৭৮');
    expect(displayPhone('1712345678', 'en')).toBe('+880 1712-345678');
  });
});
