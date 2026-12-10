import { useInfiniteQuery, useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import type { BookmarksDto, MistakesDto, MyAttemptsDto } from '@sikkhamontri/api-client';
import { useAuth } from '@/store/auth';
import { attemptKey } from './exams';
import { ApiError, api, call } from './http';

const useWho = () => useAuth((s) => (s.status === 'signedIn' ? s.user?.id ?? 'me' : null));

/** Unwraps `{ data: {...}, meta: { nextCursor } }` where data is an object (History lists carry subject chips beside the items). */
async function callWithCursor<T>(
  promise: Promise<{ data?: { data: T; meta?: { nextCursor?: string | null } | null }; error?: unknown; response: Response }>,
): Promise<{ data: NonNullable<T>; nextCursor: string | null }> {
  let result: Awaited<typeof promise>;
  try {
    result = await promise;
  } catch {
    throw new ApiError(0, 'network');
  }
  if (result.error !== undefined || !result.data || result.data.data == null) {
    const p = (result.error ?? {}) as { code?: string };
    throw new ApiError(result.response.status, p.code ?? 'unknown', result.error as never);
  }
  return { data: result.data.data as NonNullable<T>, nextCursor: result.data.meta?.nextCursor ?? null };
}

/** Progress screen (GET /me/progress). 403 not_unlocked before the first exam. */
export function useProgress(weekOffset: number, month: string | undefined) {
  const who = useWho();
  return useQuery({
    queryKey: ['progress', who, weekOffset, month ?? 'now'],
    enabled: !!who,
    queryFn: () => call(api.GET('/v1/me/progress', { params: { query: { weekOffset, month } } })),
    staleTime: 60_000,
    placeholderData: (prev) => prev, // keep the screen while the week/month arrows load
  });
}

type Paged<T> = { data: T; nextCursor: string | null };

export function useBookmarkList(subject: string | undefined) {
  const who = useWho();
  return useInfiniteQuery({
    queryKey: ['history', 'bookmarks', who, subject ?? 'all'],
    enabled: !!who,
    initialPageParam: null as string | null,
    queryFn: ({ pageParam }): Promise<Paged<BookmarksDto>> =>
      callWithCursor(api.GET('/v1/me/bookmarks', { params: { query: { subject, cursor: pageParam ?? undefined, limit: 20 } } })),
    getNextPageParam: (last) => last.nextCursor,
  });
}

export function useMistakeList(subject: string | undefined) {
  const who = useWho();
  return useInfiniteQuery({
    queryKey: ['history', 'mistakes', who, subject ?? 'all'],
    enabled: !!who,
    initialPageParam: null as string | null,
    queryFn: ({ pageParam }): Promise<Paged<MistakesDto>> =>
      callWithCursor(api.GET('/v1/me/mistakes', { params: { query: { subject, cursor: pageParam ?? undefined, limit: 20 } } })),
    getNextPageParam: (last) => last.nextCursor,
  });
}

/** Submitted sittings; `kind` filters to mock, quick_practice or source_paper (all when undefined). */
export function useAttemptList(subject: string | undefined, kind?: string) {
  const who = useWho();
  return useInfiniteQuery({
    queryKey: ['history', 'attempts', who, subject ?? 'all', kind ?? 'all'],
    enabled: !!who,
    initialPageParam: null as string | null,
    queryFn: ({ pageParam }): Promise<Paged<MyAttemptsDto>> =>
      callWithCursor(api.GET('/v1/me/attempts', { params: { query: { subject, kind, cursor: pageParam ?? undefined, limit: 20 } } })),
    getNextPageParam: (last) => last.nextCursor,
  });
}

/** "ভুলগুলো দিয়ে রিভিশন": a drill from the student's mistakes, started at once. */
export function useStartRevision() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async (subject: string | undefined) => {
      const exam = await call(api.POST('/v1/exams/revision', { body: { subject: subject ?? null } }));
      const attempt = await call(api.POST('/v1/exams/{examId}/attempts', { params: { path: { examId: exam.examId } } }));
      qc.setQueryData(attemptKey(attempt.id), attempt);
      return attempt;
    },
  });
}
