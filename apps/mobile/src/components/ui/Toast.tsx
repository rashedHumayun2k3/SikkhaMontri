import { Ionicons } from '@expo/vector-icons';
import { useEffect } from 'react';
import { View } from 'react-native';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { useToast } from '@/store/toast';
import { useTheme } from '@/theme/ThemeProvider';
import { Txt } from './Txt';

/** Shows the current toast above the tab bar for 2.5 seconds. Mounted once in the root layout. */
export function ToastHost() {
  const { message, tone, seq, hide } = useToast();
  const { colors, radius, space, layout } = useTheme();
  const insets = useSafeAreaInsets();
  useEffect(() => {
    if (!message) return;
    const id = setTimeout(hide, 2500);
    return () => clearTimeout(id);
  }, [message, seq, hide]);
  if (!message) return null;
  const icon = tone === 'success' ? 'checkmark-circle' : tone === 'danger' ? 'alert-circle' : 'information-circle';
  const iconColor = tone === 'success' ? colors.success : tone === 'danger' ? colors.danger : colors.info;
  return (
    <View pointerEvents="none" style={{ position: 'absolute', left: 0, right: 0, bottom: insets.bottom + layout.tabBar + space.md, alignItems: 'center', paddingHorizontal: space.lg }}>
      <View accessibilityLiveRegion="polite" accessibilityRole="alert"
        style={{ flexDirection: 'row', alignItems: 'center', gap: space.sm, maxWidth: 480, backgroundColor: colors.text, borderRadius: radius.full, paddingVertical: 10, paddingHorizontal: 16 }}>
        <Ionicons name={icon} size={18} color={iconColor} />
        <Txt size="sm" weight="medium" style={{ color: colors.bg }}>{message}</Txt>
      </View>
    </View>
  );
}
