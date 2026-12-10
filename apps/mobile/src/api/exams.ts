import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import type { AttemptDto, AttemptResultDto, CreateMockRequest, ExamCreatedDto } from '@sikkhamontri/api-client';
import { useAuth } from '@/store/auth';
import { api, call } from './http';

const useWho = () => useAuth((s) => (s.status === 'signedIn' ? s.user?.id ?? 'me' : 'guest'));

/** A random key per user action, so a retried tap never builds two exams or submits twice. */
export const newIdempotencyKey = () =>
  `${Date.now().toString(36)}-${Math.random().toString(36).slice(2, 10)}${Math.random().toString(36).slice(2, 10)}`;

export const attemptKey = (id: string) => ['attempt', id] as const;
export const resultKey = (id: string) => ['result', id] as const;

/** Starts (201) or resumes (200) a sitting and seeds the attempt cache, so the exam screen opens without a second call. */
async function startAttempt(qc: ReturnType<typeof useQueryClient>, examId: string): Promise<AttemptDto> {
  const attempt = await call(api.POST('/v1/exams/{examId}/attempts', { params: { path: { examId } } }));
  qc.setQueryData(attemptKey(attempt.id), attempt);
  return attempt;
}

/** Build a mock (POST /exams/mock, Idempotency-Key) and start it. The key is fixed per builder session by the caller. */
export function useCreateMock() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async ({ body, key }: { body: CreateMockRequest; key: string }) => {
      const exam = await call(api.POST('/v1/exams/mock', { body, params: { header: { 'Idempotency-Key': key } } }));
      return { exam, attempt: await startAttempt(qc, exam.examId) };
    },
  });
}

/** A 10-question drill for a topic or a chapter, started straight away. */
export function useStartPractice() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async (body: { topic?: string; chapter?: string }) => {
      const exam: ExamCreatedDto = await call(api.POST('/v1/exams/practice', { body: { topic: body.topic ?? null, chapter: body.chapter ?? null } }));
      return startAttempt(qc, exam.examId);
    },
  });
}

/** A past paper as a timed exam (one shared exam per paper), started or resumed. */
export function useStartPaper() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async (paperId: string) => {
      const exam = await call(api.POST('/v1/exams/from-paper/{paperId}', { params: { path: { paperId } } }));
      return startAttempt(qc, exam.examId);
    },
  });
}

/** Retake: the same exam again (a new sitting). */
export function useRetake() {
  const qc = useQueryClient();
  return useMutation({ mutationFn: (examId: string) => startAttempt(qc, examId) });
}

/** The sitting (GET /attempts/{id}). Never refetched in the background: the local copy wins until submit. */
export function useAttempt(id: string | undefined) {
  return useQuery({
    queryKey: attemptKey(id ?? ''),
    enabled: !!id,
    queryFn: () => call(api.GET('/v1/attempts/{attemptId}', { params: { path: { attemptId: id! } } })),
    staleTime: Infinity,
    refetchOnWindowFocus: false,
    refetchOnReconnect: false,
  });
}

export function saveAnswers(attemptId: string, answers: { questionId: string; option: string | null }[]) {
  return call(api.PUT('/v1/attempts/{attemptId}/answers', { params: { path: { attemptId } }, body: { answers } }));
}

/** Submit with the last answers; the result is cached and Home is refreshed (points, streak, recent exams). */
export function useSubmitAttempt() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({ attemptId, key, answers }: { attemptId: string; key: string; answers: { questionId: string; option: string | null }[] }) =>
      call(api.POST('/v1/attempts/{attemptId}/submit', {
        params: { path: { attemptId }, header: { 'Idempotency-Key': key } },
        body: { answers },
      })),
    onSuccess: (result: AttemptResultDto) => {
      qc.setQueryData(resultKey(result.attemptId), result);
      qc.removeQueries({ queryKey: attemptKey(result.attemptId) });
      void qc.invalidateQueries({ queryKey: ['home'] });
      void qc.invalidateQueries({ queryKey: ['practice'] });
    },
  });
}

export function useAttemptResult(id: string | undefined) {
  return useQuery({
    queryKey: resultKey(id ?? ''),
    enabled: !!id,
    queryFn: () => call(api.GET('/v1/attempts/{attemptId}/result', { params: { path: { attemptId: id! } } })),
    staleTime: Infinity,
  });
}

/** Topic progress for the quick-practice list (GET /practice/progress?subject=). */
export function usePracticeProgress(subject: string | undefined) {
  const who = useWho();
  return useQuery({
    queryKey: ['practice', who, subject],
    enabled: !!subject && who !== 'guest',
    queryFn: () => call(api.GET('/v1/practice/progress', { params: { query: { subject } } })),
    staleTime: 60_000,
  });
}
