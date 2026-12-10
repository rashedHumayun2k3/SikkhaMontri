import type { ReactNode } from 'react';
import { View } from 'react-native';

/**
 * A circular progress ring built from two clipped half-rings (no SVG needed; works on web and phones).
 * `value` is 0–1. Colours come from the caller (theme tokens).
 */
export function ProgressRing({ value, size = 56, stroke = 6, color, track, children }: {
  value: number; size?: number; stroke?: number; color: string; track: string; children?: ReactNode;
}) {
  const p = Math.max(0, Math.min(1, value));
  // A ring with top + right borders coloured is a 180° arc; rotated 45° it covers the right half (0°→180°).
  const right = 45 - 180 + 360 * Math.min(p, 0.5);
  const left = 225 - 180 + 360 * Math.max(0, p - 0.5);
  const ring = { position: 'absolute' as const, width: size, height: size, borderRadius: size / 2, borderWidth: stroke };
  const arc = (deg: number) => ({ ...ring, borderColor: 'transparent', borderTopColor: color, borderRightColor: color, transform: [{ rotate: `${deg}deg` }] });

  return (
    <View style={{ width: size, height: size }} accessibilityRole="progressbar" accessibilityValue={{ min: 0, max: 100, now: Math.round(p * 100) }}>
      <View style={{ ...ring, borderColor: track }} />
      <View style={{ position: 'absolute', left: size / 2, width: size / 2, height: size, overflow: 'hidden' }}>
        <View style={{ ...arc(right), left: -size / 2 }} />
      </View>
      {p > 0.5 ? (
        <View style={{ position: 'absolute', left: 0, width: size / 2, height: size, overflow: 'hidden' }}>
          <View style={arc(left)} />
        </View>
      ) : null}
      <View style={{ ...ring, borderWidth: 0, alignItems: 'center', justifyContent: 'center' }}>{children}</View>
    </View>
  );
}
