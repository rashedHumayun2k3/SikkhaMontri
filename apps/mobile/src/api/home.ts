import { useQuery } from '@tanstack/react-query';
import { useAuth } from '@/store/auth';
import { api, call } from './http';

export const homeKey = (who: string) => ['home', who] as const;

/** Everything Home shows in one call (GET /home). Refreshed when the app comes back and after an exam is submitted. */
export function useHome() {
  const who = useAuth((s) => (s.status === 'signedIn' ? s.user?.id ?? 'me' : null));
  return useQuery({
    queryKey: homeKey(who ?? 'guest'),
    enabled: !!who,
    queryFn: () => call(api.GET('/v1/home')),
    staleTime: 60_000,
  });
}
