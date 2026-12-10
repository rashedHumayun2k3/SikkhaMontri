import { useQueryClient } from '@tanstack/react-query';
import { useEffect, useRef } from 'react';
import { useI18n } from '@/i18n';
import { useAuth } from '@/store/auth';
import { useSettings } from '@/store/settings';
import { api, call } from './http';

/**
 * Keeps the UI language in step with the account and the server text:
 * - signed in on a device where the student never picked a language → adopt the one saved on the account;
 * - the student picked one here → save it to the account (/me/settings) so other devices and notifications follow;
 * - the language changed → refetch queries, because headings, exam titles and error titles come back in the request language.
 */
export function useLanguageSync() {
  const { lang } = useI18n();
  const status = useAuth((s) => s.status);
  const chosen = useSettings((s) => s.languageChosen);
  const qc = useQueryClient();
  const first = useRef(true);

  useEffect(() => {
    if (first.current) { first.current = false; return; }
    void qc.invalidateQueries();
  }, [lang, qc]);

  useEffect(() => {
    if (status !== 'signedIn') return;
    let cancelled = false;
    void (async () => {
      try {
        const server = await call(api.GET('/v1/me/settings'));
        if (cancelled || !server) return;
        const local = useSettings.getState();
        if (!local.languageChosen) {
          if (server.language === 'en' || server.language === 'bn') local.setLanguage(server.language, false);
        } else if (server.language !== local.language) {
          await call(api.PUT('/v1/me/settings', { body: { ...server, language: local.language } }));
        }
      } catch {
        // Offline or the server is down: the device choice still applies and is sent next time.
      }
    })();
    return () => { cancelled = true; };
  }, [status, lang, chosen]);
}
