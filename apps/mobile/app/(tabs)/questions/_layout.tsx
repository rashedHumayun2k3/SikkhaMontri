import { Stack } from 'expo-router';
import { useTheme } from '@/theme/ThemeProvider';

/** The question bank tab keeps its own history: bank → subject → chapter questions, papers, search. */
export default function QuestionsStack() {
  const { colors } = useTheme();
  return <Stack screenOptions={{ headerShown: false, contentStyle: { backgroundColor: colors.bg } }} />;
}
