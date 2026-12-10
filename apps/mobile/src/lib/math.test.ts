import { latexToPlain, parseMarkdownMath, splitSegments } from './math';

describe('parseMarkdownMath', () => {
  it('splits paragraphs, inline and block maths, bold and images', () => {
    const blocks = parseMarkdownMath('মান $x^2$ হলে **সঠিক**\n\n$$a + b$$\n\n![চিত্র](https://cdn.test/a.png)');
    expect(blocks).toHaveLength(3);
    expect(blocks[0]).toEqual({
      kind: 'para',
      segments: [
        { kind: 'text', value: 'মান ', bold: false },
        { kind: 'math', value: 'x^2', display: false },
        { kind: 'text', value: ' হলে ', bold: false },
        { kind: 'text', value: 'সঠিক', bold: true },
      ],
    });
    expect(blocks[1]).toEqual({ kind: 'para', segments: [{ kind: 'math', value: 'a + b', display: true }] });
    expect(blocks[2]).toEqual({ kind: 'image', alt: 'চিত্র', url: 'https://cdn.test/a.png' });
  });

  it('keeps an unclosed or escaped dollar as text', () => {
    expect(splitSegments('দাম \\$5 আর $x')).toEqual([{ kind: 'text', value: 'দাম $5 আর $x', bold: false }]);
  });
});

describe('latexToPlain', () => {
  it('turns common LaTeX into readable text', () => {
    expect(latexToPlain('\\vec{A} \\cdot \\vec{B}')).toBe('A\u20D7 · B\u20D7');
    expect(latexToPlain('2\\,\\text{m s}^{-1}')).toBe('2 m s⁻¹');
    expect(latexToPlain('\\frac{u^2}{2g}')).toBe('(u²)/(2g)');
    expect(latexToPlain('\\theta \\approx 109.5^\\circ')).toBe('θ ≈ 109.5°');
  });
});
