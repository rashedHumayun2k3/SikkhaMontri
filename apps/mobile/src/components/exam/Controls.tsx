import { Ionicons } from '@expo/vector-icons';
import { Fragment, type ReactNode } from 'react';
import { Pressable, Switch, View } from 'react-native';
import { useI18n } from '@/i18n';
import { useTheme } from '@/theme/ThemeProvider';
import { Txt } from '../ui/Txt';

/** A labelled block inside a builder card. */
export function Field({ label, hint, children, right }: { label: string; hint?: string; children?: ReactNode; right?: ReactNode }) {
  const { space } = useTheme();
  return (
    <View style={{ gap: space.sm }}>
      <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.sm }}>
        <View style={{ flex: 1 }}>
          <Txt weight="semibold">{label}</Txt>
          {hint ? <Txt size="xs" color="text3">{hint}</Txt> : null}
        </View>
        {right}
      </View>
      {children}
    </View>
  );
}

/** − value + with big touch targets (মোট প্রশ্ন, সময়). */
export function NumberStepper({ value, min, max, step, onChange, label }: {
  value: number; min: number; max: number; step: number; onChange: (v: number) => void; label: string;
}) {
  const { colors, radius, space } = useTheme();
  const { t, d } = useI18n();
  const btn = (icon: 'remove' | 'add', next: number, disabled: boolean, a11y: string) => (
    <Pressable onPress={() => onChange(next)} disabled={disabled} accessibilityRole="button" accessibilityLabel={`${label}: ${a11y}`}
      hitSlop={4} style={({ pressed }) => ({
        width: 44, height: 44, borderRadius: radius.md, alignItems: 'center', justifyContent: 'center',
        backgroundColor: colors.surface2, opacity: disabled ? 0.4 : pressed ? 0.7 : 1,
      })}>
      <Ionicons name={icon} size={20} color={colors.text} />
    </Pressable>
  );
  return (
    <View style={{ flexDirection: 'row', alignItems: 'center', gap: space.sm, borderWidth: 1, borderColor: colors.border, borderRadius: radius.md, padding: 4, flex: 1 }}>
      {btn('remove', Math.max(min, value - step), value <= min, t('exam.decrease'))}
      <Txt size="lg" weight="bold" align="center" style={{ flex: 1 }} accessibilityLabel={`${label} ${d(value)}`}>{d(value)}</Txt>
      {btn('add', Math.min(max, value + step), value >= max, t('exam.increase'))}
    </View>
  );
}

/** A row with a title, a short hint and a switch. */
export function ToggleRow({ title, hint, value, onChange }: { title: string; hint?: string; value: boolean; onChange: (v: boolean) => void }) {
  const { colors, space } = useTheme();
  return (
    <Pressable onPress={() => onChange(!value)} accessibilityRole="switch" accessibilityState={{ checked: value }}
      style={{ flexDirection: 'row', alignItems: 'center', gap: space.md, minHeight: 48 }}>
      <View style={{ flex: 1 }}>
        <Txt weight="semibold">{title}</Txt>
        {hint ? <Txt size="xs" color="text3">{hint}</Txt> : null}
      </View>
      <Switch value={value} onValueChange={onChange} trackColor={{ true: colors.primary, false: colors.border }} thumbColor={colors.onPrimary} />
    </Pressable>
  );
}

/** ১. টপিক — ২. মান — ৩. নিশ্চিত; finished steps can be tapped to go back. */
export function StepHeader({ step, labels, onStep }: { step: number; labels: string[]; onStep: (s: number) => void }) {
  const { colors, space } = useTheme();
  const { d } = useI18n();
  return (
    <View style={{ flexDirection: 'row', alignItems: 'center' }}>
      {labels.map((label, i) => {
        const n = i + 1;
        const done = n < step;
        const on = n === step;
        return (
          <Fragment key={label}>
            {i > 0 ? <View style={{ flex: 1, minWidth: 12, height: 2, borderRadius: 1, backgroundColor: n <= step ? colors.primary : colors.border, marginHorizontal: space.sm }} /> : null}
            <Pressable onPress={() => done && onStep(n)} disabled={!done} accessibilityRole="button" accessibilityState={{ selected: on, disabled: !done }}
              style={{ flexDirection: 'row', alignItems: 'center', gap: 6, flexShrink: 0 }}>
              <View style={{ width: 26, height: 26, borderRadius: 13, alignItems: 'center', justifyContent: 'center',
                backgroundColor: on || done ? colors.primary : colors.surface2 }}>
                {done ? <Ionicons name="checkmark" size={15} color={colors.onPrimary} />
                  : <Txt size="xs" weight="bold" color={on ? 'onPrimary' : 'text3'}>{d(n)}</Txt>}
              </View>
              <Txt size="sm" weight={on ? 'bold' : 'medium'} color={on ? 'text' : 'text3'}>{label}</Txt>
            </Pressable>
          </Fragment>
        );
      })}
    </View>
  );
}

/** Checkbox square used in chapter rows. */
export function Check({ on, partial }: { on: boolean; partial?: boolean }) {
  const { colors } = useTheme();
  return (
    <View style={{ width: 22, height: 22, borderRadius: 6, borderWidth: 2, alignItems: 'center', justifyContent: 'center',
      borderColor: on || partial ? colors.primary : colors.border, backgroundColor: on ? colors.primary : 'transparent' }}>
      {on ? <Ionicons name="checkmark" size={14} color={colors.onPrimary} /> : partial ? <View style={{ width: 10, height: 2, backgroundColor: colors.primary }} /> : null}
    </View>
  );
}

/** Pinned bottom bar: summary on the left, actions on the right (mock builder, exam navigation). */
export function BottomBar({ children }: { children: ReactNode }) {
  const { colors, space, layout } = useTheme();
  return (
    <View style={{ borderTopWidth: 1, borderTopColor: colors.border, backgroundColor: colors.surface, paddingHorizontal: space.lg, paddingVertical: space.md, alignItems: 'center' }}>
      <View style={{ width: '100%', maxWidth: layout.contentMax, flexDirection: 'row', alignItems: 'center', gap: space.md }}>{children}</View>
    </View>
  );
}
