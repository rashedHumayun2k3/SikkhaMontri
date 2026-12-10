import { useI18n } from '@/i18n';
import { useAuth } from '@/store/auth';
import { useLevels, useMe } from './queries';

/** The level guests browse as a sample (HSC science), until they sign in and pick their own batch. */
const GUEST_LEVEL = 'hsc_admission';
const GUEST_GROUP = 'science';

/**
 * Which batch and group the question bank shows: the student's own (from GET /me), or for guests the first HSC batch,
 * science group. `isSample` lets the screen say it is a sample.
 */
export function useBankBatch(): { batchId: string | null; group: string | null; label: string | null; isSample: boolean; loading: boolean } {
  const signedIn = useAuth((s) => s.status === 'signedIn');
  const me = useMe();
  const levels = useLevels();
  const { name } = useI18n();

  if (signedIn) {
    const a = me.data?.academic;
    if (a?.batch) return { batchId: a.batch.id, group: a.group?.code ?? null, label: [name(a.batch), name(a.group)].filter(Boolean).join(' · '), isSample: false, loading: false };
    if (me.isPending) return { batchId: null, group: null, label: null, isSample: false, loading: true };
  }
  const level = levels.data?.levels.find((l) => l.code === GUEST_LEVEL);
  const batch = level?.batches[0];
  const group = levels.data?.groups.find((g) => g.code === GUEST_GROUP) ?? null;
  return {
    batchId: batch?.id ?? null,
    group: group?.code ?? null,
    label: batch ? [name(batch), name(group)].filter(Boolean).join(' · ') : null,
    isSample: true,
    loading: levels.isPending,
  };
}
