import { Image, View } from 'react-native';
import { LinearGradient } from 'expo-linear-gradient';
import { useTheme } from '@/theme/ThemeProvider';
import { Txt } from './Txt';

/** Photo, or the first letter of the name on the brand gradient. */
export function Avatar({ name, uri, size = 40 }: { name?: string | null; uri?: string | null; size?: number }) {
  const { colors } = useTheme();
  if (uri) return <Image source={{ uri }} style={{ width: size, height: size, borderRadius: size / 2, backgroundColor: colors.surface2 }} />;
  const letter = (name ?? '').trim().charAt(0).toUpperCase() || '?';
  return (
    <LinearGradient colors={[colors.primary, colors.purple]} start={{ x: 0, y: 0 }} end={{ x: 1, y: 1 }}
      style={{ width: size, height: size, borderRadius: size / 2, alignItems: 'center', justifyContent: 'center' }}>
      <View>
        <Txt weight="bold" color="onPrimary" style={{ fontSize: size * 0.42, lineHeight: size * 0.6 }}>{letter}</Txt>
      </View>
    </LinearGradient>
  );
}
