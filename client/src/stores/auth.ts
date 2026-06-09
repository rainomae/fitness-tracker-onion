import { defineStore } from 'pinia';
import { computed, ref } from 'vue';
import api, { setTokens, clearTokens, parseJwt } from '../services/api';

const ROLE_CLAIM = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';

function rolesFromJwt(token: string | null): string[] {
  if (!token) return [];
  const c = parseJwt(token);
  if (!c) return [];
  const raw = c[ROLE_CLAIM] ?? c.role ?? c.roles;
  if (!raw) return [];
  return Array.isArray(raw) ? raw : [raw];
}

export const useAuthStore = defineStore('auth', () => {
  const jwt = ref<string | null>(localStorage.getItem('jwt'));
  const refreshToken = ref<string | null>(localStorage.getItem('refreshToken'));
  const email = ref<string | null>(localStorage.getItem('email'));
  const roles = ref<string[]>(rolesFromJwt(jwt.value));

  const isAuthenticated = computed(() => !!jwt.value);
  const isCoach = computed(() => roles.value.includes('coach') || roles.value.includes('admin'));
  const isAdmin = computed(() => roles.value.includes('admin'));

  function applyJwt(newJwt: string, newRefresh: string, fallbackEmail?: string) {
    jwt.value = newJwt;
    refreshToken.value = newRefresh;
    const claims = parseJwt(newJwt);
    email.value = claims?.email ?? fallbackEmail ?? null;
    roles.value = rolesFromJwt(newJwt);
    setTokens(newJwt, newRefresh);
    if (email.value) localStorage.setItem('email', email.value);
  }

  async function login(e: string, password: string) {
    const res = await api.post('/api/v1.0/identity/Account/Login', { email: e, password });
    applyJwt(res.data.jwt, res.data.refreshToken, e);
  }

  async function register(e: string, password: string, firstname: string, lastname: string) {
    const res = await api.post('/api/v1.0/identity/Account/Register', {
      email: e, password, firstname, lastname, role: 'trainee'
    });
    applyJwt(res.data.jwt, res.data.refreshToken, e);
  }

  async function logout() {
    try {
      if (refreshToken.value) {
        await api.post('/api/v1.0/identity/Account/Logout', { refreshToken: refreshToken.value });
      }
    } catch { /* ignore */ }
    jwt.value = null;
    refreshToken.value = null;
    email.value = null;
    roles.value = [];
    clearTokens();
    localStorage.removeItem('email');
  }

  return { jwt, refreshToken, email, roles, isAuthenticated, isCoach, isAdmin, login, register, logout };
});
