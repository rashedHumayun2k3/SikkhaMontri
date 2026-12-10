import { memo, useMemo } from 'react';
import { Image, View } from 'react-native';
import { latexToPlain, parseMarkdownMath } from '@/lib/math';
import { useTheme } from '@/theme/ThemeProvider';
import { Txt, type TxtProps } from '../ui/Txt';

export interface MathTextProps {
  source: string | null | undefined;
  size?: TxtProps['size'];
  color?: TxtProps['color'];
  weight?: TxtProps['weight'];
}

/**
 * Markdown + LaTeX (phones). Maths shows as readable Unicode (A⃗ · B⃗, x², θ); the web build (MathText.web.tsx) uses KaTeX.
 * A native KaTeX view replaces the plain text after the T3.2 device check.
 */
export const MathText = memo(function MathText({ source, size = 'md', color = 'text', weight = 'regular' }: MathTextProps) {
  const { space, radius, colors } = useTheme();
  const blocks = useMemo(() => parseMarkdownMath(source), [source]);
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
                <Txt key={j} size={size} color={color} weight={weight}>{(s.display ? '\n' : '') + latexToPlain(s.value) + (s.display ? '\n' : '')}</Txt>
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
