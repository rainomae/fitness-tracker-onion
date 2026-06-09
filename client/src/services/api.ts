import axios, { AxiosError, AxiosRequestConfig } from 'axios';

const baseURL = import.meta.env.VITE_API_URL || 'http://localhost:8083';

const api = axios.create({ baseURL });

export function parseJwt(token: string): any {
  try {
    const base64 = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
    return JSON.parse(atob(base64));
  } catch { return null; }
}

export function setTokens(jwt: string, refreshToken: string) {
  localStorage.setItem('jwt', jwt);
  localStorage.setItem('refreshToken', refreshToken);
}

export function clearTokens() {
  localStorage.removeItem('jwt');
  localStorage.removeItem('refreshToken');
}

api.interceptors.request.use((config) => {
  const jwt = localStorage.getItem('jwt');
  if (jwt) {
    config.headers = config.headers ?? {};
    (config.headers as any).Authorization = `Bearer ${jwt}`;
  }
  return config;
});

let refreshing: Promise<string> | null = null;

async function refreshJwt(): Promise<string> {
  const jwt = localStorage.getItem('jwt');
  const refreshToken = localStorage.getItem('refreshToken');
  if (!jwt || !refreshToken) throw new Error('No refresh token');
  const res = await axios.post(`${baseURL}/api/v1.0/identity/Account/RefreshTokenData`, {
    jwt, refreshToken
  });
  setTokens(res.data.jwt, res.data.refreshToken);
  return res.data.jwt;
}

api.interceptors.response.use(
  (r) => r,
  async (error: AxiosError) => {
    const original = error.config as AxiosRequestConfig & { _retry?: boolean };
    if (error.response?.status === 401 && !original._retry && localStorage.getItem('refreshToken')) {
      original._retry = true;
      try {
        refreshing = refreshing ?? refreshJwt();
        const newJwt = await refreshing;
        refreshing = null;
        original.headers = original.headers ?? {};
        (original.headers as any).Authorization = `Bearer ${newJwt}`;
        return api(original);
      } catch (e) {
        refreshing = null;
        clearTokens();
        localStorage.removeItem('email');
        if (window.location.pathname !== '/login') window.location.href = '/login';
        return Promise.reject(e);
      }
    }
    return Promise.reject(error);
  }
);

export default api;
