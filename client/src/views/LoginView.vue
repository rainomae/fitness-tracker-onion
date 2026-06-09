<script setup lang="ts">
import { ref } from 'vue';
import { useRouter } from 'vue-router';
import { useI18n } from 'vue-i18n';
import { useAuthStore } from '../stores/auth';

const email = ref('');
const password = ref('');
const error = ref('');
const loading = ref(false);
const auth = useAuthStore();
const router = useRouter();
const { t } = useI18n();

async function submit() {
  error.value = '';
  loading.value = true;
  try {
    await auth.login(email.value, password.value);
    router.push('/');
  } catch (e: any) {
    error.value = e.response?.data?.error ?? e.response?.data ?? t('auth.loginFailed');
  } finally {
    loading.value = false;
  }
}
</script>

<template>
  <h2 class="mb-4">{{ t('auth.login') }}</h2>
  <form @submit.prevent="submit">
    <div v-if="error" class="alert alert-danger py-2">{{ error }}</div>
    <div class="mb-3">
      <label class="form-label">{{ t('auth.email') }}</label>
      <input v-model="email" type="email" class="form-control" required autofocus />
    </div>
    <div class="mb-3">
      <label class="form-label">{{ t('auth.password') }}</label>
      <input v-model="password" type="password" class="form-control" required />
    </div>
    <button class="btn btn-primary w-100" type="submit" :disabled="loading">
      {{ loading ? t('auth.signingIn') : t('auth.signIn') }}
    </button>
    <p class="text-center text-muted mt-3 mb-0" style="font-size:.875rem">
      {{ t('auth.noAccount') }} <RouterLink to="/register">{{ t('auth.register') }}</RouterLink>
    </p>
  </form>
</template>
