// Server addresses come from EXPO_PUBLIC_* variables (.env, or scripts/start-local.cjs).
// On a real phone, localhost is the phone itself: use the PC's LAN IP instead.
export const config = {
  apiUrl: process.env.EXPO_PUBLIC_API_URL ?? 'http://localhost:5000',
  filesUrl: process.env.EXPO_PUBLIC_FILES_URL ?? 'http://localhost:5100',
  /** Local only: the Google button uses the server's fake verifier. */
  fakeGoogle: process.env.EXPO_PUBLIC_FAKE_GOOGLE === '1',
  appVersion: '0.1.0',
};
