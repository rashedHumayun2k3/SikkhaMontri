// Question text is Markdown with LaTeX: $…$ inline maths, $$…$$ block maths, **bold**, ![alt](url) images,
// blank lines between paragraphs. This turns it into simple blocks that MathText renders (KaTeX on web, plain text on phones).

export type Segment =
  | { kind: 'text'; value: string; bold?: boolean }
  | { kind: 'math'; value: string; display: boolean };

export type Block = { kind: 'para'; segments: Segment[] } | { kind: 'image'; url: string; alt: string };

const IMAGE = /^!\[([^\]]*)\]\(([^)\s]+)\)$/;

export function parseMarkdownMath(source: string | null | undefined): Block[] {
  if (!source) return [];
  const blocks: Block[] = [];
  for (const raw of source.replace(/\r\n/g, '\n').split(/\n{2,}/)) {
    const para = raw.trim();
    if (!para) continue;
    const img = IMAGE.exec(para);
    if (img) {
      blocks.push({ kind: 'image', alt: img[1], url: img[2] });
      continue;
    }
    blocks.push({ kind: 'para', segments: splitSegments(para) });
  }
  return blocks;
}

/** Splits one paragraph into text, bold and maths pieces. An unclosed $ is kept as text. */
export function splitSegments(text: string): Segment[] {
  const out: Segment[] = [];
  let i = 0;
  let buf = '';
  const flush = () => {
    if (buf) out.push(...splitBold(buf));
    buf = '';
  };
  while (i < text.length) {
    const ch = text[i];
    if (ch === '\\' && text[i + 1] === '$') {
      buf += '$';
      i += 2;
      continue;
    }
    if (ch === '$') {
      const display = text[i + 1] === '$';
      const open = display ? 2 : 1;
      const close = text.indexOf(display ? '$$' : '$', i + open);
      if (close !== -1) {
        flush();
        out.push({ kind: 'math', value: text.slice(i + open, close).trim(), display });
        i = close + open;
        continue;
      }
    }
    buf += ch;
    i++;
  }
  flush();
  return out;
}

function splitBold(text: string): Segment[] {
  const parts = text.split(/\*\*(.+?)\*\*/g);
  return parts.map((value, idx) => ({ kind: 'text' as const, value, bold: idx % 2 === 1 })).filter((s) => s.value.length > 0);
}

// ---------- plain-text maths for phones (until the native KaTeX view in T3.2's device check) ----------

const SYMBOLS: Record<string, string> = {
  cdot: '·', times: '×', div: '÷', pm: '±', mp: '∓', le: '≤', leq: '≤', ge: '≥', geq: '≥', ne: '≠', neq: '≠', approx: '≈',
  infty: '∞', to: '→', rightarrow: '→', leftarrow: '←', Rightarrow: '⇒', propto: '∝', degree: '°', circ: '°', angle: '∠',
  alpha: 'α', beta: 'β', gamma: 'γ', delta: 'δ', Delta: 'Δ', epsilon: 'ε', theta: 'θ', lambda: 'λ', mu: 'μ', pi: 'π',
  rho: 'ρ', sigma: 'σ', Sigma: 'Σ', tau: 'τ', phi: 'φ', omega: 'ω', Omega: 'Ω', sum: 'Σ', int: '∫', partial: '∂', nabla: '∇',
  sin: 'sin', cos: 'cos', tan: 'tan', log: 'log', ln: 'ln', quad: ' ', qquad: '  ',
};
const SUP: Record<string, string> = {
  '0': '⁰', '1': '¹', '2': '²', '3': '³', '4': '⁴', '5': '⁵', '6': '⁶', '7': '⁷', '8': '⁸', '9': '⁹', '-': '⁻', '+': '⁺', n: 'ⁿ',
};
const SUB: Record<string, string> = {
  '0': '₀', '1': '₁', '2': '₂', '3': '₃', '4': '₄', '5': '₅', '6': '₆', '7': '₇', '8': '₈', '9': '₉', x: 'ₓ', '-': '₋', '+': '₊',
};

const script = (s: string, map: Record<string, string>, mark: string) =>
  [...s].every((c) => map[c]) ? [...s].map((c) => map[c]).join('') : `${mark}(${s})`;

/** Readable Unicode for simple LaTeX: \vec{A} → A⃗, x^{2} → x², \frac{a}{b} → (a)/(b). */
export function latexToPlain(tex: string): string {
  let s = tex.replace(/\^\{?\\circ\}?/g, '°');
  for (let pass = 0; pass < 3; pass++) {
    s = s
      .replace(/\\(?:text|mathrm|mathbf|operatorname)\{([^{}]*)\}/g, '$1')
      .replace(/\\vec\{([^{}]*)\}/g, '$1⃗')
      .replace(/\\hat\{([^{}]*)\}/g, '$1̂')
      .replace(/\\bar\{([^{}]*)\}/g, '$1̄')
      .replace(/\\frac\{([^{}]*)\}\{([^{}]*)\}/g, (_m, a: string, b: string) => `${a.length > 1 ? `(${a})` : a}/${b.length > 1 ? `(${b})` : b}`)
      .replace(/\\sqrt\{([^{}]*)\}/g, '√($1)');
  }
  return s
    .replace(/\^\{([^{}]*)\}/g, (_m, a: string) => script(a, SUP, '^'))
    .replace(/_\{([^{}]*)\}/g, (_m, a: string) => script(a, SUB, '_'))
    .replace(/\^([0-9a-z+-])/g, (_m, a: string) => script(a, SUP, '^'))
    .replace(/_([0-9a-z])/g, (_m, a: string) => script(a, SUB, '_'))
    .replace(/\\([A-Za-z]+)/g, (m, name: string) => SYMBOLS[name] ?? m)
    .replace(/\\[,;: !]/g, ' ')
    .replace(/[{}]/g, '')
    .replace(/\s+/g, ' ')
    .trim();
}
