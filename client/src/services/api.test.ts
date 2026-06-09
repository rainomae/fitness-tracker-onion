import { describe, it, expect, beforeEach } from 'vitest';
import { parseJwt, setTokens, clearTokens } from './api';

function makeJwt(payload: Record<string, unknown>): string {
  const header = btoa(JSON.stringify({ alg: 'HS256', typ: 'JWT' }));
  const body = btoa(JSON.stringify(payload))
    .replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/g, '');
  return `${header}.${body}.sig`;
}

describe('parseJwt', () => {
  it('decodes the payload of a valid token', () => {
    const token = makeJwt({ email: 'user@example.com', sub: 'abc' });
    const parsed = parseJwt(token);
    expect(parsed).toBeTruthy();
    expect(parsed.email).toBe('user@example.com');
    expect(parsed.sub).toBe('abc');
  });

  it('returns null for a malformed token', () => {
    expect(parseJwt('not-a-jwt')).toBeNull();
  });
});

describe('token storage', () => {
  beforeEach(() => localStorage.clear());

  it('setTokens persists jwt and refreshToken to localStorage', () => {
    setTokens('jwt-x', 'refresh-x');
    expect(localStorage.getItem('jwt')).toBe('jwt-x');
    expect(localStorage.getItem('refreshToken')).toBe('refresh-x');
  });

  it('clearTokens removes both', () => {
    setTokens('jwt-x', 'refresh-x');
    clearTokens();
    expect(localStorage.getItem('jwt')).toBeNull();
    expect(localStorage.getItem('refreshToken')).toBeNull();
  });
});
