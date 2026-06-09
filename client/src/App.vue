<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref } from 'vue';
import { RouterLink, RouterView, useRouter, useRoute } from 'vue-router';
import { useI18n } from 'vue-i18n';
import { useAuthStore } from './stores/auth';
import { setLocale, type Locale } from './i18n';

const auth = useAuthStore();
const router = useRouter();
const route = useRoute();
const sidebarOpen = ref(false);
const { t, locale } = useI18n();
const langOpen = ref(false);
const langRef = ref<HTMLElement | null>(null);

const supportedLocales: { code: Locale; native: string }[] = [
  { code: 'en', native: 'English' },
  { code: 'et', native: 'Eesti' },
];

function pickLocale(l: Locale) {
  setLocale(l);
  langOpen.value = false;
}

function onClickOutside(e: MouseEvent) {
  if (!langRef.value) return;
  if (!langRef.value.contains(e.target as Node)) langOpen.value = false;
}

onMounted(() => document.addEventListener('click', onClickOutside));
onBeforeUnmount(() => document.removeEventListener('click', onClickOutside));

const pageTitle = computed(() => {
  const p = route.path;
  if (p === '/') return t('topbar.pageTitle.dashboard');
  if (p.startsWith('/workouts')) return t('topbar.pageTitle.workouts');
  if (p.startsWith('/health')) return t('topbar.pageTitle.health');
  if (p.startsWith('/goals')) return t('topbar.pageTitle.goals');
  if (p.startsWith('/nutrition')) return t('topbar.pageTitle.nutrition');
  if (p.startsWith('/coaches')) return t('topbar.pageTitle.coaches');
  if (p.startsWith('/coach')) return t('topbar.pageTitle.coaching');
  return '';
});

const initials = computed(() => {
  const e = auth.email ?? '';
  return e ? e.slice(0, 2).toUpperCase() : '';
});

async function logout() {
  await auth.logout();
  router.push('/login');
}
</script>

<template>
  <!-- Authenticated layout: sidebar + topbar + main -->
  <div v-if="auth.isAuthenticated" class="ft-app">
    <aside class="ft-sidebar" :class="{ open: sidebarOpen }">
      <div class="ft-sidebar-brand">
        <div class="ft-sidebar-brand-icon">
          <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round">
            <path d="M6.5 6.5h11M6.5 17.5h11M4 6.5a2.5 2.5 0 1 1 0-5 2.5 2.5 0 0 1 0 5zM20 6.5a2.5 2.5 0 1 1 0-5 2.5 2.5 0 0 1 0 5zM4 22a2.5 2.5 0 1 1 0-5 2.5 2.5 0 0 1 0 5zM20 22a2.5 2.5 0 1 1 0-5 2.5 2.5 0 0 1 0 5z"/>
          </svg>
        </div>
        <span class="ft-sidebar-brand-name">FitTracker</span>
      </div>

      <div class="ft-sidebar-section">
        <div class="ft-sidebar-label">{{ t('nav.main') }}</div>
        <RouterLink class="ft-sidebar-link" to="/" @click="sidebarOpen = false">
          <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="3" width="7" height="7" rx="1"/><rect x="14" y="3" width="7" height="7" rx="1"/><rect x="3" y="14" width="7" height="7" rx="1"/><rect x="14" y="14" width="7" height="7" rx="1"/></svg>
          {{ t('nav.dashboard') }}
        </RouterLink>
        <RouterLink class="ft-sidebar-link" to="/workouts" @click="sidebarOpen = false">
          <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M14.4 14.4 9.6 9.6"/><path d="M18.657 21.485a2 2 0 1 1-2.829-2.828l-1.767-1.768a2 2 0 1 1-2.829-2.829l-1.767-1.767a2 2 0 1 1-2.829-2.829L2.879 5.708a2 2 0 0 1 2.828-2.829l3.758 3.758a2 2 0 0 1 2.828 2.828l1.768 1.768a2 2 0 0 1 2.828 2.829l1.768 1.767a2 2 0 0 1 0 2.828z"/></svg>
          {{ t('nav.workouts') }}
        </RouterLink>
        <RouterLink class="ft-sidebar-link" to="/health" @click="sidebarOpen = false">
          <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M19 14c1.49-1.46 3-3.21 3-5.5A5.5 5.5 0 0 0 16.5 3c-1.76 0-3 .5-4.5 2-1.5-1.5-2.74-2-4.5-2A5.5 5.5 0 0 0 2 8.5c0 2.3 1.5 4.05 3 5.5l7 7Z"/></svg>
          {{ t('nav.health') }}
        </RouterLink>
        <RouterLink class="ft-sidebar-link" to="/goals" @click="sidebarOpen = false">
          <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><circle cx="12" cy="12" r="6"/><circle cx="12" cy="12" r="2"/></svg>
          {{ t('nav.goals') }}
        </RouterLink>
        <RouterLink class="ft-sidebar-link" to="/nutrition" @click="sidebarOpen = false">
          <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M2 21.5V19c0-1.1.9-2 2-2h6"/><path d="M12 13V3"/><path d="M16 13V3"/><path d="M20 13V3"/><path d="M8 13V3"/><path d="M4 13h16"/><path d="M4 17h16"/></svg>
          {{ t('nav.nutrition') }}
        </RouterLink>
      </div>

      <div class="ft-sidebar-section">
        <div class="ft-sidebar-label">{{ t('nav.coaching') }}</div>
        <RouterLink class="ft-sidebar-link" to="/coaches" @click="sidebarOpen = false">
          <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M22 21v-2a4 4 0 0 0-3-3.87"/><path d="M16 3.13a4 4 0 0 1 0 7.75"/></svg>
          {{ t('nav.myCoaches') }}
        </RouterLink>
        <RouterLink v-if="auth.isCoach" class="ft-sidebar-link" to="/coach" @click="sidebarOpen = false">
          <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M18 21a8 8 0 0 0-16 0"/><circle cx="10" cy="8" r="5"/><path d="m16 17 2 2 4-4"/></svg>
          {{ t('nav.trainees') }}
        </RouterLink>
      </div>
    </aside>

    <div class="ft-sidebar-overlay" :class="{ show: sidebarOpen }" @click="sidebarOpen = false"></div>

    <div class="ft-main-wrapper">
      <header class="ft-topbar">
        <div class="ft-topbar-left">
          <button class="ft-menu-toggle" type="button" @click="sidebarOpen = !sidebarOpen" aria-label="Toggle menu">
            <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><line x1="4" x2="20" y1="12" y2="12"/><line x1="4" x2="20" y1="6" y2="6"/><line x1="4" x2="20" y1="18" y2="18"/></svg>
          </button>
          <span class="ft-topbar-title">{{ pageTitle }}</span>
        </div>
        <div class="ft-topbar-right">
          <div class="ft-lang-dropdown" ref="langRef">
            <button type="button" class="ft-lang-btn" :aria-label="t('lang.label')" :aria-expanded="langOpen" @click="langOpen = !langOpen">
              <svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><path d="M12 2a14.5 14.5 0 0 0 0 20 14.5 14.5 0 0 0 0-20"/><path d="M2 12h20"/></svg>
              {{ locale.toUpperCase() }}
              <svg xmlns="http://www.w3.org/2000/svg" width="10" height="10" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="m6 9 6 6 6-6"/></svg>
            </button>
            <ul v-if="langOpen" class="ft-lang-menu">
              <li v-for="l in supportedLocales" :key="l.code">
                <button type="button" class="ft-lang-item" :class="{ active: locale === l.code }" @click="pickLocale(l.code)">{{ l.native }}</button>
              </li>
            </ul>
          </div>
          <div class="ft-user-menu">
            <div class="ft-user-avatar">{{ initials }}</div>
            <span class="ft-user-email d-none d-md-inline">{{ auth.email }}</span>
            <button class="btn btn-sm btn-outline-secondary ms-2" @click="logout">{{ t('topbar.logout') }}</button>
          </div>
        </div>
      </header>

      <main class="ft-main" role="main">
        <RouterView />
      </main>

      <footer class="ft-footer">&copy; 2026 Fitness &amp; Nutrition Tracker</footer>
    </div>
  </div>

  <!-- Unauthenticated layout -->
  <div v-else class="ft-auth-layout">
    <header class="ft-auth-topbar">
      <RouterLink class="ft-auth-topbar-brand" to="/login">
        <div class="ft-sidebar-brand-icon">
          <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round">
            <path d="M6.5 6.5h11M6.5 17.5h11M4 6.5a2.5 2.5 0 1 1 0-5 2.5 2.5 0 0 1 0 5zM20 6.5a2.5 2.5 0 1 1 0-5 2.5 2.5 0 0 1 0 5zM4 22a2.5 2.5 0 1 1 0-5 2.5 2.5 0 0 1 0 5zM20 22a2.5 2.5 0 1 1 0-5 2.5 2.5 0 0 1 0 5z"/>
          </svg>
        </div>
        FitTracker
      </RouterLink>
      <ul class="ft-auth-topbar-links">
        <li>
          <div class="ft-lang-dropdown" ref="langRef">
            <button type="button" class="ft-lang-btn" :aria-label="t('lang.label')" :aria-expanded="langOpen" @click="langOpen = !langOpen">
              <svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><path d="M12 2a14.5 14.5 0 0 0 0 20 14.5 14.5 0 0 0 0-20"/><path d="M2 12h20"/></svg>
              {{ locale.toUpperCase() }}
              <svg xmlns="http://www.w3.org/2000/svg" width="10" height="10" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="m6 9 6 6 6-6"/></svg>
            </button>
            <ul v-if="langOpen" class="ft-lang-menu">
              <li v-for="l in supportedLocales" :key="l.code">
                <button type="button" class="ft-lang-item" :class="{ active: locale === l.code }" @click="pickLocale(l.code)">{{ l.native }}</button>
              </li>
            </ul>
          </div>
        </li>
        <li><RouterLink to="/login">{{ t('auth.login') }}</RouterLink></li>
        <li><RouterLink class="ft-auth-btn-primary" to="/register">{{ t('auth.register') }}</RouterLink></li>
      </ul>
    </header>

    <main class="ft-auth-main" role="main">
      <div class="ft-auth-card">
        <RouterView />
      </div>
    </main>
  </div>
</template>

<style scoped>
.ft-user-menu { display: flex; align-items: center; gap: .5rem; }
.ft-user-avatar {
  width: 32px; height: 32px; border-radius: 50%;
  background: linear-gradient(135deg, var(--primary), #60a5fa);
  color: #fff; font-weight: 600; font-size: .75rem;
  display: flex; align-items: center; justify-content: center;
}
.ft-user-email { font-size: .8125rem; color: var(--gray-600); font-weight: 500; }
.ft-lang-dropdown { position: relative; }
.ft-lang-menu {
  position: absolute; top: calc(100% + .25rem); right: 0; z-index: 1050;
  margin: 0; padding: .25rem 0; list-style: none; min-width: 140px;
  background: #fff; border: 1px solid var(--gray-200); border-radius: var(--radius);
  box-shadow: 0 6px 20px rgba(0,0,0,.08);
}
.ft-lang-item {
  display: block; width: 100%; text-align: left; padding: .375rem .75rem;
  background: none; border: 0; font-size: .8125rem; color: var(--gray-700); cursor: pointer;
}
.ft-lang-item:hover { background: var(--gray-50); color: var(--gray-900); }
.ft-lang-item.active { background: var(--gray-100); font-weight: 600; color: var(--gray-900); }
</style>
