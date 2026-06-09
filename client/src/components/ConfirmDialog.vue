<script setup lang="ts">
import { useI18n } from 'vue-i18n';

defineProps<{
  open: boolean;
  title: string;
  subtitle: string;
  confirmLabel: string;
  cancelLabel?: string;
}>();

const emit = defineEmits<{
  (e: 'confirm'): void;
  (e: 'cancel'): void;
}>();

const { t } = useI18n();
</script>

<template>
  <div v-if="open" class="ft-modal-overlay" @click.self="emit('cancel')">
    <div class="ft-modal">
      <div class="ft-modal-icon warning">
        <svg xmlns="http://www.w3.org/2000/svg" width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M10.29 3.86 1.82 18a2 2 0 0 0 1.71 3h16.94a2 2 0 0 0 1.71-3L13.71 3.86a2 2 0 0 0-3.42 0z"/><line x1="12" y1="9" x2="12" y2="13"/><line x1="12" y1="17" x2="12.01" y2="17"/></svg>
      </div>
      <h4>{{ title }}</h4>
      <p>{{ subtitle }}</p>
      <div class="ft-modal-actions">
        <button class="btn btn-outline-secondary" @click="emit('cancel')">{{ cancelLabel ?? t('common.keep') }}</button>
        <button class="btn btn-outline-danger" @click="emit('confirm')">{{ confirmLabel }}</button>
      </div>
    </div>
  </div>
</template>
