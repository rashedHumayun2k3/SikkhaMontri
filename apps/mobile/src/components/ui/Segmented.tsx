import { Pressable, View } from 'react-native';
import { useTheme } from '@/theme/ThemeProvider';
import { Txt } from './Txt';

/** 2–4 options in a pill (বিষয়ভিত্তিক / প্রতিষ্ঠানভিত্তিক, ১ম পত্র / ২য় পত্র). */
export function Segmented<T extends string>({ options, value, onChange, maxWidth }: {
  options: { value: T; label: string }[]; value: T; onChange: (v: T) => void; maxWidth?: number;
}) {
  const { colors, radius } = useTheme();
  return (
    <View accessibilityRole="tablist" style={{ flexDirection: 'row', backgroundColor: colors.surface2, borderRadius: radius.md, padding: 4, gap: 4, maxWidth, width: '100%' }}>
      {options.map((o) => {
        const on = o.value === value;
        return (
          <Pressable key={o.value} onPress={() => onChange(o.value)} accessibilityRole="tab" accessibilityState={{ selected: on }}
            style={{ flex: 1, minHeight: 40, borderRadius: radius.sm, alignItems: 'center', justifyContent: 'center', paddingHorizontal: 8,
              backgroundColor: on ? colors.surface : 'transparent', shadowColor: colors.text, shadowOpacity: on ? 0.06 : 0, shadowRadius: 4, shadowOffset: { width: 0, height: 1 } }}>
            <Txt size="sm" weight={on ? 'bold' : 'medium'} color={on ? 'primary' : 'text2'} numberOfLines={1}>{o.label}</Txt>
          </Pressable>
        );
      })}
    </View>
  );
}
