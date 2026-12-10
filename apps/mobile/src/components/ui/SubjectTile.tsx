import { View } from 'react-native';
import { useTheme } from '@/theme/ThemeProvider';
import type { TileName } from '@/theme/tokens';
import { Txt } from './Txt';

/** The coloured square with a subject's glyph (প, র, ∑). Colour name comes from the catalogue. */
export function SubjectTile({ glyph, colour, size = 44 }: { glyph: string; colour?: string | null; size?: number }) {
  const { tiles, radius } = useTheme();
  const c = tiles[(colour ?? 'slate') as TileName] ?? tiles.slate;
  const long = glyph.length > 2;
  return (
    <View style={{ width: size, height: size, borderRadius: radius.md, backgroundColor: c.bg, alignItems: 'center', justifyContent: 'center' }}>
      <Txt weight="bold" style={{ color: c.fg, fontSize: size * (long ? 0.26 : 0.42), lineHeight: size * (long ? 0.4 : 0.62) }} numberOfLines={1}>{glyph}</Txt>
    </View>
  );
}
