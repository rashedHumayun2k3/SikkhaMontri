import { Ionicons } from '@expo/vector-icons';
import { useEffect, useRef } from 'react';
import { Animated, View, type DimensionValue } from 'react-native';
import { useI18n } from '@/i18n';
import { useTheme } from '@/theme/ThemeProvider';
import { Button } from './Button';
import { Card } from './Card';
import { Txt } from './Txt';

type IconName = keyof typeof Ionicons.glyphMap;

/** Nothing to show yet: an icon, one line and the next action. */
export function EmptyState({ icon, title, text, action }: { icon: IconName; title: string; text?: string; action?: { title: string; onPress: () => void } }) {
  const { colors, space } = useTheme();
  return (
    <View style={{ alignItems: 'center', gap: space.sm, paddingVertical: space.xxl, paddingHorizontal: space.xl }}>
      <View style={{ width: 64, height: 64, borderRadius: 32, backgroundColor: colors.primary50, alignItems: 'center', justifyContent: 'center' }}>
        <Ionicons name={icon} size={30} color={colors.primary} />
      </View>
      <Txt size="lg" weight="semibold" align="center">{title}</Txt>
      {text ? <Txt color="text2" align="center">{text}</Txt> : null}
      {action ? <Button title={action.title} onPress={action.onPress} variant="secondary" style={{ marginTop: space.sm }} /> : null}
    </View>
  );
}

/** Request failed: an inline card with a retry button, never a blank screen. */
export function ErrorCard({ message, onRetry }: { message?: string; onRetry?: () => void }) {
  const { t } = useI18n();
  const { space } = useTheme();
  return (
    <Card style={{ alignItems: 'center', gap: space.sm }}>
      <Txt weight="semibold">{t('errors.loadFailed')}</Txt>
      {message ? <Txt size="sm" color="text2" align="center">{message}</Txt> : null}
      {onRetry ? <Button title={t('common.retry')} onPress={onRetry} variant="outline" size="sm" /> : null}
    </Card>
  );
}

/** Loading placeholder in the final layout's shape. */
export function Skeleton({ width = '100%', height = 16, radius = 8 }: { width?: DimensionValue; height?: number; radius?: number }) {
  const { colors } = useTheme();
  const pulse = useRef(new Animated.Value(0.5)).current;
  useEffect(() => {
    const loop = Animated.loop(Animated.sequence([
      Animated.timing(pulse, { toValue: 1, duration: 700, useNativeDriver: true }),
      Animated.timing(pulse, { toValue: 0.5, duration: 700, useNativeDriver: true }),
    ]));
    loop.start();
    return () => loop.stop();
  }, [pulse]);
  return <Animated.View style={{ width, height, borderRadius: radius, backgroundColor: colors.surface2, opacity: pulse }} />;
}

export function ProgressBar({ value, color, height = 6 }: { value: number; color?: string; height?: number }) {
  const { colors, radius } = useTheme();
  return (
    <View style={{ height, borderRadius: radius.full, backgroundColor: colors.surface2, overflow: 'hidden' }}
      accessibilityRole="progressbar" accessibilityValue={{ min: 0, max: 100, now: Math.round(value * 100) }}>
      <View style={{ width: `${Math.max(0, Math.min(1, value)) * 100}%`, height: '100%', backgroundColor: color ?? colors.primary, borderRadius: radius.full }} />
    </View>
  );
}
