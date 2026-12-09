import { create } from 'zustand';
import type { AuthResponse, TokenPairResponse } from '@sikkhamontri/api-client';
import { storage } from '@/lib/storage';

export type AuthStatus = 'loading' | 'signedOut' | 'guest' | 'signedIn';

export interface SessionUser {
  id: string;
  name: string | null;
  batchId: string | null;
}

interface AuthState {
  status: AuthStatus;
  accessToken: string | null;
  refreshToken: string | null;
  user: SessionUser | null;
  /** New account, or a batch has not been chosen yet. */
  needsOnboarding: boolean;
  hydrate: () => Promise<void>;
  signIn: (auth: AuthResponse) => Promise<void>;
  setTokens: (pair: TokenPairResponse) => Promise<void>;
  setUser: (user: SessionUser) => Promise<void>;
  continueAsGuest: () => void;
  /** Leaves guest mode for the login screen. */
  leaveGuest: () => void;
  clear: () => Promise<void>;
}

const K = { access: 'sm.access', refresh: 'sm.refresh', user: 'sm.user' };

export const useAuth = create<AuthState>((set, get) => ({
  status: 'loading',
  accessToken: null,
  refreshToken: null,
  user: null,
  needsOnboarding: false,

  hydrate: async () => {
    const [access, refresh, userRaw] = await Promise.all([storage.get(K.access), storage.get(K.refresh), storage.get(K.user)]);
    if (!refresh || !userRaw) {
      set({ status: 'signedOut' });
      return;
    }
    const user = JSON.parse(userRaw) as SessionUser;
    set({ status: 'signedIn', accessToken: access, refreshToken: refresh, user, needsOnboarding: !user.batchId });
  },

  signIn: async (auth) => {
    const user: SessionUser = { id: auth.user.id, name: auth.user.name, batchId: auth.user.batch?.id ?? null };
    await Promise.all([storage.set(K.access, auth.accessToken), storage.set(K.refresh, auth.refreshToken), storage.set(K.user, JSON.stringify(user))]);
    set({
      status: 'signedIn',
      accessToken: auth.accessToken,
      refreshToken: auth.refreshToken,
      user,
      needsOnboarding: auth.isNew || !user.batchId,
    });
  },

  setTokens: async (pair) => {
    await Promise.all([storage.set(K.access, pair.accessToken), storage.set(K.refresh, pair.refreshToken)]);
    set({ accessToken: pair.accessToken, refreshToken: pair.refreshToken });
  },

  setUser: async (user) => {
    await storage.set(K.user, JSON.stringify(user));
    set({ user, needsOnboarding: get().needsOnboarding && !user.batchId });
  },

  continueAsGuest: () => set({ status: 'guest' }),
  leaveGuest: () => set({ status: 'signedOut' }),

  clear: async () => {
    await Promise.all([storage.remove(K.access), storage.remove(K.refresh), storage.remove(K.user)]);
    set({ status: 'signedOut', accessToken: null, refreshToken: null, user: null, needsOnboarding: false });
  },
}));
