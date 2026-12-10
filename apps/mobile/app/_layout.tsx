import {
  HindSiliguri_400Regular,
  HindSiliguri_500Medium,
  HindSiliguri_600SemiBold,
  HindSiliguri_700Bold,
  useFonts,
} from '@expo-google-fonts/hind-siliguri';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { Stack, useRouter, useSegments } from 'expo-router';
import { StatusBar } from 'expo-status-bar';
import { useEffect, useState } from 'react';
import { ActivityIndicator, View } from 'react-native';
import { SafeAreaProvider } from 'react-native-safe-area-context';
import { ApiError } from '@/api/http';
import { useLanguageSync } from '@/api/language';
import { useMe } from '@/api/queries';
import { ToastHost } from '@/components/ui/Toast';
import '@/i18n'; // initialises the text (Bangla by default) before any screen renders
import { useAuth } from '@/store/auth';
import { useSettings } from '@/store/settings';
import { ThemeProvider, useTheme } from '@/theme/ThemeProvider';

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      retry: (count, error) => !(error instanceof ApiError && error.status >= 400 && error.status < 500) && count < 2,
    },
  },
});

export default function RootLayout() {
  const [fontsLoaded] = useFonts({ HindSiliguri_400Regular, HindSiliguri_500Medium, HindSiliguri_600SemiBold, HindSiliguri_700Bold });
  const [ready, setReady] = useState(false);

  useEffect(() => {
    void Promise.all([useSettings.getState().hydrate(), useAuth.getState().hydrate()]).then(() => setReady(true));
  }, []);

  return (
    <SafeAreaProvider>
      <QueryClientProvider client={queryClient}>
        <ThemeProvider>
          {fontsLoaded && ready ? <Gate /> : <Splash />}
        </ThemeProvider>
      </QueryClientProvider>
    </SafeAreaProvider>
  );
}

function Splash() {
  const { colors } = useTheme();
  return (
    <View style={{ flex: 1, alignItems: 'center', justifyContent: 'center', backgroundColor: colors.bg }}>
      <ActivityIndicator color={colors.primary} />
    </View>
  );
}

/**
 * Signed out → login. Signed in without a batch → onboarding. Signed in (or guest) → tabs.
 * Guests may browse; screens that need an account ask them to sign in.
 */
function Gate() {
  const { colors, name } = useTheme();
  const status = useAuth((s) => s.status);
  const needsOnboarding = useAuth((s) => s.needsOnboarding);
  const segments = useSegments();
  const router = useRouter();
  const me = useMe();
  useLanguageSync();

  // Keep the stored session in step with the server (batch chosen on another device, account removed …).
  useEffect(() => {
    const data = me.data;
    if (!data) return;
    const { user, setUser } = useAuth.getState();
    const batchId = data.academic?.batch?.id ?? null;
    if (!user || user.name !== data.name || user.batchId !== batchId) void setUser({ id: data.id, name: data.name, batchId });
  }, [me.data]);

  useEffect(() => {
    const [group, screen] = segments as string[];
    const inAuth = group === '(auth)';
    if (status === 'loading') return;
    if (status === 'signedOut') {
      if (!inAuth || screen === 'onboarding') router.replace('/login');
    } else if (status === 'signedIn' && needsOnboarding) {
      if (screen !== 'onboarding') router.replace('/onboarding');
    } else if (inAuth) {
      router.replace('/home');
    }
  }, [status, needsOnboarding, segments, router]);

  return (
    <>
      <StatusBar style={name === 'dark' ? 'light' : 'dark'} />
      <Stack screenOptions={{ headerShown: false, contentStyle: { backgroundColor: colors.bg } }} />
      <ToastHost />
    </>
  );
}
