import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import type { ApiSchemas as Schemas, MeDto } from '@sikkhamontri/api-client';
import { useAuth } from '@/store/auth';
import { api, call, callNoContent } from './http';

export const keys = {
  levels: ['catalog', 'levels'] as const,
  me: ['me'] as const,
};

/** Levels, groups and batches for onboarding. Catalogue data is stale after 24 hours (UX doc caching rules). */
export function useLevels() {
  return useQuery({
    queryKey: keys.levels,
    queryFn: () => call(api.GET('/v1/catalog/levels')),
    staleTime: 24 * 60 * 60 * 1000,
  });
}

/** Subjects a batch (and group) sees — onboarding's optional subjects and the question bank (mockup 05). */
export function useSubjects(batchId: string | null | undefined, group: string | null | undefined) {
  return useQuery({
    queryKey: ['subjects', batchId, group ?? null],
    enabled: !!batchId,
    queryFn: () => call(api.GET('/v1/catalog/subjects', { params: { query: { batchId: batchId!, group: group ?? undefined } } })),
    staleTime: 24 * 60 * 60 * 1000,
  });
}

/** Papers > chapters > topics of a subject (mockup 06). */
export function useSubjectTree(code: string | undefined) {
  return useQuery({
    queryKey: ['subjectTree', code],
    enabled: !!code,
    queryFn: () => call(api.GET('/v1/catalog/subjects/{code}/tree', { params: { path: { code: code! } } })),
    staleTime: 24 * 60 * 60 * 1000,
  });
}

export function useMe() {
  const signedIn = useAuth((s) => s.status === 'signedIn');
  return useQuery({ queryKey: keys.me, queryFn: () => call(api.GET('/v1/me')), enabled: signedIn, staleTime: 60_000 });
}

function useMeMutation<TBody>(fn: (body: TBody) => Promise<MeDto>) {
  const qc = useQueryClient();
  return useMutation({ mutationFn: fn, onSuccess: (me) => qc.setQueryData(keys.me, me) });
}

export const useUpdateProfile = () =>
  useMeMutation((body: Schemas['UpdateProfileRequest']) => call(api.PUT('/v1/me', { body })));

export const useUpdateAcademic = () =>
  useMeMutation((body: Schemas['UpdateAcademicRequest']) => call(api.PUT('/v1/me/academic', { body })));

export function useSetPhoto() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (fileId: string) => call(api.PUT('/v1/me/photo', { body: { fileId } })),
    onSuccess: () => qc.invalidateQueries({ queryKey: keys.me }),
  });
}

export const sendOtp = (phone: string) => call(api.POST('/v1/auth/otp/send', { body: { phone } }));

export const verifyOtp = (body: Schemas['VerifyOtpRequest']) => call(api.POST('/v1/auth/otp/verify', { body }));

export const googleSignIn = (body: Schemas['GoogleSignInRequest']) => call(api.POST('/v1/auth/google', { body }));

export const logout = () => callNoContent(api.POST('/v1/auth/logout'));
