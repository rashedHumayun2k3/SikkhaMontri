import { Tabs } from 'expo-router';
import { useWindowDimensions } from 'react-native';
import { AppTabBar } from '@/components/shell/AppTabBar';
import { useTheme } from '@/theme/ThemeProvider';

/** AppShell: five tabs (Home, Question bank, Exam, History, Progress) at the bottom under 900 px; a side rail at 900 px and up. */
export default function TabsLayout() {
  const { width } = useWindowDimensions();
  const { layout, colors } = useTheme();
  const wide = width >= layout.wideBreakpoint;
  return (
    <Tabs
      tabBar={(props) => <AppTabBar {...props} wide={wide} />}
      screenOptions={{ headerShown: false, tabBarPosition: wide ? 'left' : 'bottom', sceneStyle: { backgroundColor: colors.bg } }}
    >
      <Tabs.Screen name="home" />
      <Tabs.Screen name="questions" />
      <Tabs.Screen name="exam" />
      <Tabs.Screen name="history" />
      <Tabs.Screen name="progress" />
    </Tabs>
  );
}
