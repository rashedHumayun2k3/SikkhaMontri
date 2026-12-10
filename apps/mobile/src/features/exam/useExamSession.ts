import { useCallback, useEffect, useMemo, useRef, useState } from 'react';
import type { AnswerFeedbackDto, AttemptDto } from '@sikkhamontri/api-client';
import { ApiError } from '@/api/http';
import { saveAnswers } from '@/api/exams';
import { storage } from '@/lib/storage';

/** Answers waiting for the server, kept on the device so a killed app or lost network loses nothing. */
const pendingKey = (attemptId: string) => `sm.exam.${attemptId}`;
const FLUSH_MS = 5_000;

export type SyncState = 'saved' | 'saving' | 'offline';

/** questionId → chosen option (ka … gha). */
export type Answers = Record<string, string>;

/**
 * The exam engine on the device (UX technical doc, "Exam engine"):
 * - each answer is stored locally first, then sent in batches every 5 s or when the question changes;
 * - the timer counts to the server deadline using the server-time offset, so the phone clock does not matter;
 * - quick practice sends each answer at once and gets the correct option back (instant feedback);
 * - 409 attempt_closed (deadline passed elsewhere) hands over to the result screen.
 */
export function useExamSession(attempt: AttemptDto | undefined, onClosed: () => void) {
  const id = attempt?.id;
  const practice = attempt?.exam.kind === 'quick_practice';
  const [answers, setAnswers] = useState<Answers>({});
  const [feedback, setFeedback] = useState<Record<string, AnswerFeedbackDto>>({});
  const [sync, setSync] = useState<SyncState>('saved');
  const [ready, setReady] = useState(false);
  const pending = useRef<Record<string, string | null>>({});
  const offset = useRef(0); // serverNow − device now, in ms
  const inFlight = useRef(false);
  const closedRef = useRef(onClosed);
  closedRef.current = onClosed;

  // Load: server answers, then any answers that never reached the server.
  useEffect(() => {
    if (!attempt) return;
    let alive = true;
    offset.current = new Date(attempt.serverNow).getTime() - Date.now();
    const fromServer: Answers = {};
    for (const a of attempt.answers) fromServer[a.questionId] = a.option;
    // Practice: answered questions arrive with their correct options (resume keeps the feedback).
    const fb: Record<string, AnswerFeedbackDto> = {};
    if (attempt.exam.kind === 'quick_practice') {
      for (const it of attempt.items) {
        const sel = fromServer[it.question.id];
        const correct = it.question.options.filter((o) => o.isCorrect === true).map((o) => o.label);
        if (sel && correct.length) fb[it.question.id] = { questionId: it.question.id, selected: sel, isCorrect: correct.includes(sel), correctOptions: correct };
      }
    }
    void storage.get(pendingKey(attempt.id)).then((raw) => {
      if (!alive) return;
      const local = raw ? (JSON.parse(raw) as Record<string, string | null>) : {};
      pending.current = attempt.exam.kind === 'quick_practice' ? {} : local;
      const merged = { ...fromServer };
      for (const [q, o] of Object.entries(pending.current)) {
        if (o) merged[q] = o;
        else delete merged[q];
      }
      setAnswers(merged);
      setFeedback(fb);
      setReady(true);
    });
    return () => { alive = false; };
  }, [attempt]);

  const persist = useCallback(() => {
    if (!id) return;
    const p = pending.current;
    void (Object.keys(p).length ? storage.set(pendingKey(id), JSON.stringify(p)) : storage.remove(pendingKey(id)));
  }, [id]);

  const flush = useCallback(async () => {
    if (!id || inFlight.current) return;
    const batch = { ...pending.current };
    const list = Object.entries(batch).map(([questionId, option]) => ({ questionId, option }));
    if (!list.length) return;
    inFlight.current = true;
    setSync('saving');
    try {
      const res = await saveAnswers(id, list);
      offset.current = new Date(res.serverNow).getTime() - Date.now();
      // Drop what was sent unless it changed again meanwhile.
      for (const [q, o] of Object.entries(batch)) if (pending.current[q] === o) delete pending.current[q];
      persist();
      if (res.feedback) {
        const next: Record<string, AnswerFeedbackDto> = {};
        for (const f of res.feedback) next[f.questionId] = f;
        setFeedback(next);
        setAnswers((cur) => {
          const fixed = { ...cur };
          for (const f of res.feedback ?? []) fixed[f.questionId] = f.selected; // practice answers are final on the server
          return fixed;
        });
      }
      const more = Object.keys(pending.current).length > 0;
      setSync(more ? 'saving' : 'saved');
      if (more && practice) setTimeout(() => void flush(), 0); // a tap that landed while this batch was in flight
    } catch (e) {
      if (e instanceof ApiError && e.code === 'attempt_closed') {
        pending.current = {};
        persist();
        closedRef.current();
      } else {
        setSync('offline');
      }
    } finally {
      inFlight.current = false;
    }
  }, [id, persist, practice]);

  // Batch every 5 seconds (and retry anything still waiting after a network error).
  useEffect(() => {
    if (!id) return;
    const timer = setInterval(() => void flush(), FLUSH_MS);
    return () => clearInterval(timer);
  }, [id, flush]);

  const choose = useCallback((questionId: string, option: string | null) => {
    if (practice && (feedback[questionId] || answers[questionId])) return; // checked answers stay
    setAnswers((cur) => {
      const next = { ...cur };
      if (option) next[questionId] = option;
      else delete next[questionId];
      return next;
    });
    pending.current[questionId] = option;
    persist();
    if (practice) void flush();
    else setSync('saving');
  }, [practice, feedback, answers, persist, flush]);

  /** Device time corrected to server time. */
  const serverNow = useCallback(() => Date.now() + offset.current, []);

  /** All local answers, for the submit body (the server takes them before marking). */
  const allAnswers = useMemo(() => Object.entries(answers).map(([questionId, option]) => ({ questionId, option })), [answers]);

  const clearLocal = useCallback(() => {
    pending.current = {};
    persist();
  }, [persist]);

  return { ready, answers, feedback, sync, choose, flush, serverNow, allAnswers, clearLocal, practice };
}

/** Seconds left until the deadline (server time), ticking once a second; null for untimed sittings. */
export function useCountdown(deadlineAt: string | null | undefined, serverNow: () => number) {
  const deadline = deadlineAt ? new Date(deadlineAt).getTime() : null;
  const calc = useCallback(() => (deadline == null ? null : Math.max(0, Math.round((deadline - serverNow()) / 1000))), [deadline, serverNow]);
  const [left, setLeft] = useState<number | null>(calc);
  useEffect(() => {
    setLeft(calc());
    if (deadline == null) return;
    const t = setInterval(() => setLeft(calc()), 1000);
    return () => clearInterval(t);
  }, [deadline, calc]);
  return left;
}
