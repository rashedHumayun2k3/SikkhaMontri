import { createApiClient, createFilesClient, type Problem, type TokenPairResponse } from '@sikkhamontri/api-client';
import { config } from '@/config';
import { currentLang } from '@/i18n';
import { useAuth } from '@/store/auth';

/** A failed call: the server's problem `code` (validation_failed, otp_invalid …) or "network" when offline. */
export class ApiError extends Error {
  constructor(
    public readonly status: number,
    public readonly code: string,
    public readonly problem?: Problem,
  ) {
    super(problem?.title ?? code);
  }
}

let refreshing: Promise<string | null> | null = null;

/** Swaps the refresh token for a new pair once, even if many requests hit 401 together. */
function refreshOnce(): Promise<string | null> {
  refreshing ??= (async () => {
    const { refreshToken, setTokens, clear } = useAuth.getState();
    if (!refreshToken) return null;
    try {
      const res = await fetch(`${config.apiUrl}/v1/auth/refresh`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ refreshToken }),
      });
      if (!res.ok) {
        if (res.status === 401) await clear(); // session ended: back to login
        return null;
      }
      const pair = ((await res.json()) as { data: TokenPairResponse }).data;
      await setTokens(pair);
      return pair.accessToken;
    } catch {
      return null;
    } finally {
      refreshing = null;
    }
  })();
  return refreshing;
}

/** Adds the access token, the UI language and app version; on 401 token_expired refreshes once and retries. */
async function authFetch(request: Request): Promise<Response> {
  const send = (token: string | null) => {
    const r = request.clone();
    if (token) r.headers.set('Authorization', `Bearer ${token}`);
    r.headers.set('Accept-Language', currentLang()); // bn (default) or en, as the student chose
    r.headers.set('X-App-Version', config.appVersion);
    return fetch(r);
  };

  const token = useAuth.getState().accessToken;
  const res = await send(token);
  if (res.status !== 401 || !token) return res;

  const body = (await res.clone().json().catch(() => null)) as Problem | null;
  if (body?.code !== 'token_expired') return res;
  const fresh = await refreshOnce();
  return fresh ? send(fresh) : res;
}

/** Main API and File Service clients (types generated from their OpenAPI specs). */
export const api = createApiClient(config.apiUrl, { fetch: authFetch });
export const files = createFilesClient(config.filesUrl, { fetch: authFetch });

/** Unwraps { data, meta } or throws ApiError. */
export async function call<T>(
  promise: Promise<{ data?: { data: T }; error?: unknown; response: Response }>,
): Promise<NonNullable<T>> {
  let result: { data?: { data: T }; error?: unknown; response: Response };
  try {
    result = await promise;
  } catch {
    throw new ApiError(0, 'network');
  }
  if (result.error !== undefined || !result.data || result.data.data == null) {
    const p = (result.error ?? {}) as Problem;
    throw new ApiError(result.response.status, p.code ?? 'unknown', p);
  }
  return result.data.data as NonNullable<T>;
}

/** A cursor page: the items plus meta.nextCursor (null on the last page). */
export interface Page<T> {
  items: T[];
  nextCursor: string | null;
}

/** Unwraps a paged list response { data: [...], meta: { nextCursor } }. */
export async function callPage<T>(
  promise: Promise<{ data?: { data: T[] | null; meta?: { nextCursor?: string | null } | null }; error?: unknown; response: Response }>,
): Promise<Page<T>> {
  let result: Awaited<typeof promise>;
  try {
    result = await promise;
  } catch {
    throw new ApiError(0, 'network');
  }
  if (result.error !== undefined || !result.data || !result.data.data) {
    const p = (result.error ?? {}) as Problem;
    throw new ApiError(result.response.status, p.code ?? 'unknown', p);
  }
  return { items: result.data.data, nextCursor: result.data.meta?.nextCursor ?? null };
}

/** Calls that return 204 No Content. */
export async function callNoContent(promise: Promise<{ error?: unknown; response: Response }>): Promise<void> {
  let result: { error?: unknown; response: Response };
  try {
    result = await promise;
  } catch {
    throw new ApiError(0, 'network');
  }
  if (!result.response.ok) {
    const p = (result.error ?? {}) as Problem;
    throw new ApiError(result.response.status, p.code ?? 'unknown', p);
  }
}

