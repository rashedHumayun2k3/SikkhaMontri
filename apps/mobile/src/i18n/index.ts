import { createInstance } from 'i18next';
import { initReactI18next, useTranslation } from 'react-i18next';
import bn from './bn.json';
import { formatCountdown, formatDate, formatNumber, toBnDigits } from './format';

// The app is Bangla only: every UI string lives in bn.json, and there is no language switch.
const i18n = createInstance();
void i18n.use(initReactI18next).init({
  resources: { bn: { translation: bn } },
  lng: 'bn',
  fallbackLng: 'bn',
  interpolation: { escapeValue: false },
  showSupportNotice: false,
  returnNull: false,
});

export default i18n;

/** Text plus Bangla number, digit, date and countdown formatters. */
export function useI18n() {
  const { t } = useTranslation();
  return { t, n: formatNumber, d: toBnDigits, date: formatDate, countdown: formatCountdown };
}
