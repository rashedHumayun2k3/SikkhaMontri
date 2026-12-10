import { create } from 'zustand';

type Tone = 'default' | 'success' | 'danger';

interface ToastState {
  message: string | null;
  tone: Tone;
  seq: number;
  show: (message: string, tone?: Tone) => void;
  hide: () => void;
}

/** One short message at the bottom (bookmark saved, report sent). A new one replaces the old. */
export const useToast = create<ToastState>((set) => ({
  message: null,
  tone: 'default',
  seq: 0,
  show: (message, tone = 'default') => set((s) => ({ message, tone, seq: s.seq + 1 })),
  hide: () => set({ message: null }),
}));

export const toast = (message: string, tone?: Tone) => useToast.getState().show(message, tone);
