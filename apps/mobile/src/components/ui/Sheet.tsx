import type { ReactNode } from 'react';
import { Modal, Pressable, View } from 'react-native';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { useI18n } from '@/i18n';
import { useTheme } from '@/theme/ThemeProvider';
import { Button } from './Button';
import { Txt } from './Txt';

/** Simple bottom sheet (the gorhom sheet replaces it with the component library in T3.1). */
export function Sheet({ open, title, children, onClose, footer }: { open: boolean; title: string; children: ReactNode; onClose: () => void; footer?: ReactNode }) {
  const { colors, radius, space } = useTheme();
  const { t } = useI18n();
  const insets = useSafeAreaInsets();
  return (
    <Modal visible={open} transparent animationType="slide" onRequestClose={onClose}>
      <Pressable style={{ flex: 1, backgroundColor: 'rgba(15,23,42,0.45)' }} onPress={onClose} accessibilityLabel={t('common.close')} />
      <View style={{ backgroundColor: colors.surface, borderTopLeftRadius: radius.xl, borderTopRightRadius: radius.xl, padding: space.xl, paddingBottom: space.xl + insets.bottom, gap: space.md, width: '100%', maxWidth: 560, alignSelf: 'center' }}>
        <View style={{ alignSelf: 'center', width: 40, height: 4, borderRadius: 2, backgroundColor: colors.border }} />
        <Txt size="lg" weight="bold">{title}</Txt>
        {children}
        {footer ?? <Button title={t('common.close')} variant="outline" onPress={onClose} block />}
      </View>
    </Modal>
  );
}
