import { Pressable, ScrollView, View } from 'react-native';
import { useTheme } from '@/theme/ThemeProvider';
import { Txt } from './Txt';

/** Top-of-screen tabs with an underline under the selected one (Exam: মক | প্র্যাকটিস; History: three lists). Used as a Screen header. */
export function UnderlineTabs<T extends string>({ options, value, onChange }: {
  options: { value: T; label: string }[]; value: T; onChange: (v: T) => void;
}) {
  const { colors, layout, space } = useTheme();
  return (
    <View style={{ backgroundColor: colors.surface, borderBottomWidth: 1, borderBottomColor: colors.border }}>
      <ScrollView horizontal showsHorizontalScrollIndicator={false} contentContainerStyle={{ flexGrow: 1, justifyContent: 'center' }}>
        <View accessibilityRole="tablist" style={{ flexDirection: 'row', flexGrow: 1, maxWidth: layout.contentMax, paddingHorizontal: space.sm }}>
          {options.map((o) => {
            const on = o.value === value;
            return (
              <Pressable key={o.value} onPress={() => onChange(o.value)} accessibilityRole="tab" accessibilityState={{ selected: on }}
                style={{ flexGrow: 1, minHeight: layout.topBar, alignItems: 'center', justifyContent: 'center', paddingHorizontal: space.md,
                  borderBottomWidth: 3, borderBottomColor: on ? colors.primary : 'transparent' }}>
                <Txt weight={on ? 'bold' : 'medium'} color={on ? 'text' : 'text3'} numberOfLines={1}>{o.label}</Txt>
              </Pressable>
            );
          })}
        </View>
      </ScrollView>
    </View>
  );
}
