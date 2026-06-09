import { describe, it, expect, beforeEach } from 'vitest';
import { setActivePinia, createPinia } from 'pinia';
import { useAuthStore } from './auth';

const ROLE_CLAIM = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';

function makeJwt(payload: Record<string, unknown>): string {
  const header = btoa(JSON.stringify({ alg: 'HS256', typ: 'JWT' }));
  const body = btoa(JSON.stringify(payload))
    .replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/g, '');
  return `${header}.${body}.sig`;
}

describe('auth store role derivation', () => {
  beforeEach(() => {
    localStorage.clear();
    setActivePinia(createPinia());
  });

  it('starts unauthenticated when no jwt is stored', () => {
    const store = useAuthStore();
    expect(store.isAuthenticated).toBe(false);
    expect(store.isCoach).toBe(false);
    expect(store.isAdmin).toBe(false);
  });

  it('hydrates roles from an existing jwt with trainee claim', () => {
    localStorage.setItem('jwt', makeJwt({ [ROLE_CLAIM]: 'trainee' }));
    const store = useAuthStore();
    expect(store.isAuthenticated).toBe(true);
    expect(store.isCoach).toBe(false);
    expect(store.isAdmin).toBe(false);
    expect(store.roles).toContain('trainee');
  });

  it('recognises coach role', () => {
    localStorage.setItem('jwt', makeJwt({ [ROLE_CLAIM]: 'coach' }));
    const store = useAuthStore();
    expect(store.isCoach).toBe(true);
    expect(store.isAdmin).toBe(false);
  });

  it('admin is also a coach for permission purposes', () => {
    localStorage.setItem('jwt', makeJwt({ [ROLE_CLAIM]: 'admin' }));
    const store = useAuthStore();
    expect(store.isCoach).toBe(true);
    expect(store.isAdmin).toBe(true);
  });

  it('accepts multiple roles as an array', () => {
    localStorage.setItem('jwt', makeJwt({ [ROLE_CLAIM]: ['admin', 'coach'] }));
    const store = useAuthStore();
    expect(store.isAdmin).toBe(true);
    expect(store.isCoach).toBe(true);
  });
});
