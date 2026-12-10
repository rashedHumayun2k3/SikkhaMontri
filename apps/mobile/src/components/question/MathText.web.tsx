import katex from 'katex';
import { memo, useMemo } from 'react';
import { Image, View } from 'react-native';
import { parseMarkdownMath } from '@/lib/math';
import { useTheme } from '@/theme/ThemeProvider';
import { Txt } from '../ui/Txt';
import type { MathTextProps } from './MathText';

// KaTeX's stylesheet and fonts are served from public/katex (copied from the katex package, same version) so the font
// URLs resolve on every route; importing the CSS into the bundle would make them relative to the page instead.
let styled = false;
function ensureStylesheet() {
  if (styled || typeof document === 'undefined') return;
  styled = true;
  const link = document.createElement('link');
  link.rel = 'stylesheet';
  link.href = '/katex/katex.min.css';
  document.head.appendChild(link);
}

// KaTeX output is cached: the same formula appears many times in a list (options, stimulus sets).
const cache = new Map<string, string>();
function render(tex: string, display: boolean): string {
  const key = `${display ? 'D' : 'I'}${tex}`;
  let html = cache.get(key);
  if (html === undefined) {
    html = katex.renderToString(tex, { displayMode: display, throwOnError: false, strict: 'ignore', output: 'html' });
    if (cache.size > 2000) cache.clear();
    cache.set(key, html);
  }
  return html;
}

/** Markdown + LaTeX on web, with KaTeX. Same props as the phone version. */
export const MathText = memo(function MathText({ source, size = 'md', color = 'text', weight = 'regular' }: MathTextProps) {
  const { space, radius, colors } = useTheme();
  const blocks = useMemo(() => parseMarkdownMath(source), [source]);
  ensureStylesheet();
  return (
    <View style={{ gap: space.sm }}>
      {blocks.map((b, i) =>
        b.kind === 'image' ? (
          <Image key={i} source={{ uri: b.url }} accessibilityLabel={b.alt} resizeMode="contain"
            style={{ width: '100%', aspectRatio: 16 / 9, borderRadius: radius.md, backgroundColor: colors.surface2 }} />
        ) : (
          <Txt key={i} size={size} color={color} weight={weight}>
            {b.segments.map((s, j) =>
              s.kind === 'math' ? (
                <span key={j} style={{ display: s.display ? 'block' : 'inline', overflowX: 'auto', overflowY: 'hidden', maxWidth: '100%' }}
                  // KaTeX escapes the formula; the HTML it returns contains no script.
                  dangerouslySetInnerHTML={{ __html: render(s.value, s.display) }} />
              ) : (
                <Txt key={j} size={size} color={color} weight={s.bold ? 'bold' : weight}>{s.value}</Txt>
              ),
            )}
          </Txt>
        ),
      )}
    </View>
  );
});
