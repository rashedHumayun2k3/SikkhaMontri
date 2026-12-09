import { Text, type TextProps, type TextStyle } from 'react-native';
import { useTheme } from '@/theme/ThemeProvider';
import type { ColorName } from '@/theme/tokens';

type Size = 'xs' | 'sm' | 'md' | 'lg' | 'xl' | 'xxl';
type Weight = 'regular' | 'medium' | 'semibold' | 'bold';

export interface TxtProps extends TextProps {
  size?: Size;
  weight?: Weight;
  color?: ColorName;
  align?: TextStyle['textAlign'];
}

/** Text in Hind Siliguri at a token size. Scales with the phone's font size. */
export function Txt({ size = 'md', weight = 'regular', color = 'text', align, style, ...rest }: TxtProps) {
  const { font, colors } = useTheme();
  const px = font.size[size];
  return (
    <Text
      {...rest}
      style={[{ fontFamily: font.family[weight], fontSize: px, lineHeight: Math.round(px * font.lineHeight), color: colors[color], textAlign: align }, style]}
    />
  );
}
