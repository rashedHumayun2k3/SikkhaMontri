import { useInfiniteQuery, useMutation, useQuery, useQueryClient, type InfiniteData, type QueryClient } from '@tanstack/react-query';
import type { ExplanationDto, PaperDetailDto, QuestionDto, ReportQuestionRequest } from '@sikkhamontri/api-client';
import { useAuth } from '@/store/auth';
import { api, call, callNoContent, callPage, type Page } from './http';

const DAY = 24 * 60 * 60 * 1000;

export interface QuestionFilter {
  subject?: string;
  chapter?: string;
  topic?: string;
  standard?: string;
  type?: string;
}

/** Signed-in state is part of every question key: guests and students get different answers (sample size, bookmarks). */
const useWho = () => useAuth((s) => (s.status === 'signedIn' ? s.user?.id ?? 'me' : 'guest'));

/**
 * Read-mode questions, cursor paged (GET /questions). Read mode is allowed to include answers: they are revealed only
 * when the student taps an option or "show answer" (mockup 08).
 */
export function useQuestionList(filter: QuestionFilter) {
  const who = useWho();
  return useInfiniteQuery({
    queryKey: ['questions', who, filter],
    enabled: !!(filter.subject || filter.chapter || filter.topic),
    initialPageParam: null as string | null,
    queryFn: ({ pageParam }) =>
      callPage(api.GET('/v1/questions', { params: { query: { ...filter, includeAnswers: true, limit: 20, cursor: pageParam ?? undefined } } })),
    getNextPageParam: (last) => last.nextCursor,
    staleTime: 5 * 60_000,
  });
}

/** Text search (GET /questions/search); runs from 2 characters. */
export function useQuestionSearch(q: string, subject?: string) {
  const who = useWho();
  const term = q.trim();
  return useInfiniteQuery({
    queryKey: ['search', who, term, subject ?? null],
    enabled: term.length >= 2,
    initialPageParam: null as string | null,
    queryFn: ({ pageParam }) =>
      callPage(api.GET('/v1/questions/search', { params: { query: { q: term, subject, limit: 20, cursor: pageParam ?? undefined } } })),
    getNextPageParam: (last) => last.nextCursor,
    staleTime: 60_000,
  });
}

export function usePapers(filter: { subject?: string; institution?: string; kind?: string; filter?: string }) {
  return useInfiniteQuery({
    queryKey: ['papers', filter],
    initialPageParam: null as string | null,
    queryFn: ({ pageParam }) => callPage(api.GET('/v1/papers', { params: { query: { ...filter, limit: 30, cursor: pageParam ?? undefined } } })),
    getNextPageParam: (last) => last.nextCursor,
    staleTime: 10 * 60_000,
  });
}

export function usePaper(id: string | undefined) {
  const who = useWho();
  return useQuery({
    queryKey: ['paper', who, id],
    enabled: !!id,
    queryFn: () => call(api.GET('/v1/papers/{id}', { params: { path: { id: id! }, query: { includeAnswers: true } } })),
    staleTime: 5 * 60_000,
  });
}

/** Admission targets (BUET, ঢাবি, মেডিকেল …) for the institution tab of mockup 05. */
export function useAdmissionInstitutions() {
  return useQuery({
    queryKey: ['institutions', 'admission'],
    queryFn: () => callPage(api.GET('/v1/institutions', { params: { query: { admissionTarget: true, limit: 100 } } })),
    staleTime: DAY,
  });
}

export function useStandards() {
  return useQuery({ queryKey: ['catalog', 'standards'], queryFn: () => call(api.GET('/v1/catalog/standards')), staleTime: DAY });
}

// ---------- cache patching: one question can sit in several lists (chapter list, paper, search) ----------

type QuestionPatch = (q: QuestionDto) => QuestionDto;

export function patchQuestions(qc: QueryClient, match: (q: QuestionDto) => boolean, patch: QuestionPatch) {
  const apply = (q: QuestionDto) => (match(q) ? patch(q) : q);
  for (const key of [['questions'], ['search']]) {
    qc.setQueriesData<InfiniteData<Page<QuestionDto>>>({ queryKey: key }, (data) =>
      data ? { ...data, pages: data.pages.map((p) => ({ ...p, items: p.items.map(apply) })) } : data);
  }
  qc.setQueriesData<PaperDetailDto>({ queryKey: ['paper'] }, (data) =>
    data ? { ...data, questions: data.questions.map((x) => ({ ...x, question: apply(x.question) })) } : data);
}

/** Bookmark on/off with an instant (optimistic) change; rolled back if the call fails. */
export function useToggleBookmark() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async ({ id, on }: { id: string; on: boolean }) => {
      const path = { params: { path: { id } } };
      await callNoContent(on ? api.POST('/v1/questions/{id}/bookmark', path) : api.DELETE('/v1/questions/{id}/bookmark', path));
    },
    onMutate: ({ id, on }) => patchQuestions(qc, (q) => q.id === id, (q) => ({ ...q, isBookmarked: on })),
    onError: (_e, { id, on }) => patchQuestions(qc, (q) => q.id === id, (q) => ({ ...q, isBookmarked: !on })),
  });
}

export function useReportQuestion() {
  return useMutation({
    mutationFn: ({ id, body }: { id: string; body: ReportQuestionRequest }) =>
      call(api.POST('/v1/questions/{id}/reports', { params: { path: { id } }, body })),
  });
}

export const explanationKey = (id: string, part: string | null) => ['explanation', id, part ?? ''] as const;

/**
 * Unlock an explanation (uses one of today's free ones unless already opened today). The result is cached for the
 * session, and every question's "remaining today" count is updated.
 */
export function useUnlockExplanation() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({ id, part }: { id: string; part: string | null }) =>
      call(api.POST('/v1/questions/{id}/explanation', { params: { path: { id } }, body: { part } })),
    onSuccess: (ex: ExplanationDto, { id, part }) => {
      qc.setQueryData(explanationKey(id, part), ex);
      const key = part ?? '';
      patchQuestions(qc, () => true, (q) =>
        q.explanation
          ? {
              ...q,
              explanation: {
                ...q.explanation,
                remainingToday: ex.remainingToday,
                unlocked: q.id === id && !q.explanation.unlocked.includes(key) ? [...q.explanation.unlocked, key] : q.explanation.unlocked,
              },
            }
          : q);
    },
  });
}

/** An explanation already unlocked in this session (from the cache only). */
export function useCachedExplanation(id: string, part: string | null) {
  return useQuery<ExplanationDto>({ queryKey: explanationKey(id, part), enabled: false, queryFn: () => Promise.reject(new Error('cache only')) });
}

/** One question with its explanation state (GET /questions/{id}); loaded only when the result review opens an explanation. */
export function useQuestion(id: string, enabled: boolean) {
  const who = useWho();
  return useQuery({
    queryKey: ['question', who, id],
    enabled,
    queryFn: () => call(api.GET('/v1/questions/{id}', { params: { path: { id }, query: { includeAnswers: true } } })),
    staleTime: 5 * 60_000,
  });
}
