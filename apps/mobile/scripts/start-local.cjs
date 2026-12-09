/* global __dirname */
// Starts the web app on http://localhost:8081 against the LOCAL services (API 5000, File Service 5100).
// Explicit values override anything inherited from the shell or Expo's .env files.
const { spawn } = require('node:child_process');
const path = require('node:path');

const child = spawn(process.execPath, [require.resolve('expo/bin/cli'), 'start', '--web', '--port', '8081', '--clear', '--offline'], {
  cwd: path.resolve(__dirname, '..'),
  stdio: 'inherit',
  env: {
    ...process.env,
    NODE_ENV: 'development',
    BROWSER: 'none',
    EXPO_PUBLIC_API_URL: 'http://localhost:5000',
    EXPO_PUBLIC_FILES_URL: 'http://localhost:5100',
    EXPO_PUBLIC_FAKE_GOOGLE: '1',
  },
});
child.on('error', (error) => {
  console.error(error.message);
  process.exitCode = 1;
});
child.on('exit', (code) => {
  process.exitCode = code ?? 1;
});
