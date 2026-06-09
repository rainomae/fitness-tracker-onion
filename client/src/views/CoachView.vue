<script setup lang="ts">
import { computed, onMounted, ref } from 'vue';
import { useRouter } from 'vue-router';
import { useI18n } from 'vue-i18n';
import api from '../services/api';
import ConfirmDialog from '../components/ConfirmDialog.vue';

const { t } = useI18n();

interface Relation {
  id: string;
  coachId: string;
  traineeId: string;
  traineeName?: string | null;
  traineeEmail?: string | null;
  startTime: string;
  endTime?: string | null;
  isAccepted: boolean;
}

interface HistoryEntry {
  id: string;
  traineeId: string;
  traineeName?: string | null;
  traineeEmail?: string | null;
  startTime: string;
  endTime?: string | null;
}

interface ConfirmAction {
  rel: Relation;
  title: string;
  subtitle: string;
  confirmLabel: string;
}

const router = useRouter();
const relations = ref<Relation[]>([]);
const history = ref<HistoryEntry[]>([]);
const loading = ref(true);
const error = ref('');
const confirmDialog = ref<ConfirmAction | null>(null);

const exerciseModal = ref<{
  open: boolean;
  exerciseName: string;
  exerciseType: string;
  exerciseDesc: string;
} | null>(null);
const exerciseSaving = ref(false);
const exerciseError = ref('');
const exerciseSuccess = ref('');

const accepted = computed(() => relations.value.filter(r => r.isAccepted));
const pending = computed(() => relations.value.filter(r => !r.isAccepted));

async function load() {
  loading.value = true; error.value = '';
  try {
    const [relRes, histRes] = await Promise.all([
      api.get<Relation[]>('/api/v1.0/CoachTraineeRelations/my-trainees'),
      api.get<HistoryEntry[]>('/api/v1.0/CoachTraineeRelations/my-trainee-history'),
    ]);
    relations.value = relRes.data;
    history.value = histRes.data;
  } catch (e: any) {
    error.value = e.response?.data?.error ?? t('coach.loadFailed');
  } finally {
    loading.value = false;
  }
}

async function accept(r: Relation) {
  try {
    await api.post(`/api/v1.0/CoachTraineeRelations/${r.id}/accept`);
    await load();
  } catch (e: any) {
    error.value = e.response?.data?.error ?? t('coach.acceptFailed');
  }
}

function askDecline(r: Relation) {
  confirmDialog.value = {
    rel: r,
    title: t('coach.confirmDecline'),
    subtitle: t('coach.confirmDeclineSubtitle'),
    confirmLabel: t('coach.decline'),
  };
}

function askDisconnect(r: Relation) {
  confirmDialog.value = {
    rel: r,
    title: t('coach.confirmDisconnect'),
    subtitle: t('coach.confirmDisconnectSubtitle'),
    confirmLabel: t('coach.disconnect'),
  };
}

async function confirmAction() {
  const action = confirmDialog.value;
  if (!action) return;
  confirmDialog.value = null;
  const isDecline = !action.rel.isAccepted;
  try {
    await api.delete(`/api/v1.0/CoachTraineeRelations/${action.rel.id}`);
    await load();
  } catch (e: any) {
    error.value = e.response?.data?.error ?? (isDecline ? t('coach.declineFailed') : t('coach.disconnectFailed'));
  }
}

function initials(name?: string | null) {
  if (!name) return '';
  const parts = name.trim().split(/\s+/);
  return `${parts[0]?.[0] ?? ''}${parts[1]?.[0] ?? ''}`.toUpperCase();
}

function fmt(d: string) { return new Date(d).toLocaleDateString(); }

function openTrainee(r: Relation) {
  router.push(`/coach/trainee/${r.traineeId}`);
}

function openCreateExercise() {
  exerciseModal.value = { open: true, exerciseName: '', exerciseType: '', exerciseDesc: '' };
  exerciseError.value = '';
  exerciseSuccess.value = '';
}

async function saveExercise() {
  if (!exerciseModal.value) return;
  if (!exerciseModal.value.exerciseName.trim()) {
    exerciseError.value = t('coach.exerciseForm.nameRequired');
    return;
  }
  exerciseSaving.value = true;
  exerciseError.value = '';
  try {
    await api.post('/api/v1.0/Exercises', {
      exerciseName: exerciseModal.value.exerciseName.trim(),
      exerciseType: exerciseModal.value.exerciseType.trim() || null,
      exerciseDesc: exerciseModal.value.exerciseDesc.trim() || null,
    });
    exerciseSuccess.value = t('coach.exerciseForm.saved');
    exerciseModal.value = null;
    setTimeout(() => { exerciseSuccess.value = ''; }, 3000);
  } catch (e: any) {
    exerciseError.value = e.response?.data?.error ?? t('coach.exerciseForm.saveFailed');
  } finally {
    exerciseSaving.value = false;
  }
}

onMounted(load);
</script>

<template>
  <div class="ft-page-header">
    <div>
      <h2>{{ t('coach.title') }}</h2>
      <p>{{ t('coach.subtitle') }}</p>
    </div>
    <button class="btn btn-dark" @click="openCreateExercise">
      <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:.375rem;vertical-align:-2px"><path d="M5 12h14"/><path d="M12 5v14"/></svg>
      {{ t('coach.addExercise') }}
    </button>
  </div>

  <div v-if="exerciseSuccess" class="alert alert-success py-2">{{ exerciseSuccess }}</div>
  <div v-if="error" class="alert alert-danger py-2">{{ error }}</div>
  <div v-if="loading" class="text-muted">{{ t('common.loading') }}</div>

  <template v-else>
    <template v-if="pending.length">
      <h5 class="mb-3">
        {{ t('coach.pendingRequests') }}
        <span class="badge bg-warning text-dark ms-1">{{ pending.length }}</span>
      </h5>
      <div class="row g-3 mb-4">
        <div v-for="rel in pending" :key="rel.id" class="col-md-4">
          <div class="card" style="border-left:3px solid var(--warning, #f59e0b)">
            <div class="card-body">
              <div class="d-flex align-items-center gap-2 mb-3">
                <div class="ft-user-avatar" style="width:36px;height:36px;font-size:.75rem">{{ initials(rel.traineeName) }}</div>
                <div>
                  <h6 class="fw-bold mb-0">{{ rel.traineeName }}</h6>
                  <small class="text-muted">{{ rel.traineeEmail }}</small>
                </div>
              </div>
              <small class="text-muted d-block mb-3">{{ t('coach.requested', { date: fmt(rel.startTime) }) }}</small>
              <div class="d-flex gap-2">
                <button type="button" class="btn btn-sm btn-dark flex-grow-1" @click="accept(rel)">{{ t('coach.accept') }}</button>
                <button type="button" class="btn btn-sm btn-outline-danger flex-grow-1" @click="askDecline(rel)">{{ t('coach.decline') }}</button>
              </div>
            </div>
          </div>
        </div>
      </div>
    </template>

    <h5 class="mb-3">{{ t('coach.myTrainees') }}</h5>
    <div v-if="!accepted.length" class="card">
      <div class="card-body">
        <div class="text-center py-4">
          <svg xmlns="http://www.w3.org/2000/svg" width="48" height="48" viewBox="0 0 24 24" fill="none" stroke="var(--gray-300)" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M22 21v-2a4 4 0 0 0-3-3.87"/><path d="M16 3.13a4 4 0 0 1 0 7.75"/></svg>
          <h6 class="mt-3">{{ t('coach.noTrainees') }}</h6>
          <p class="text-muted">{{ t('coach.noTraineesHint') }}</p>
        </div>
      </div>
    </div>
    <div v-else class="row g-3 mb-4">
      <div v-for="rel in accepted" :key="rel.id" class="col-md-4">
        <div class="card" style="border-left:3px solid var(--accent)">
          <div class="card-body">
            <div class="d-flex justify-content-between align-items-start mb-3">
              <div class="d-flex align-items-center gap-2">
                <div class="ft-user-avatar" style="width:36px;height:36px;font-size:.75rem">{{ initials(rel.traineeName) }}</div>
                <div>
                  <h6 class="fw-bold mb-0">{{ rel.traineeName }}</h6>
                  <small class="text-muted">{{ rel.traineeEmail }}</small>
                </div>
              </div>
              <span class="badge bg-success">{{ t('common.active') }}</span>
            </div>
            <small class="text-muted d-block mb-3">{{ t('coach.since', { date: fmt(rel.startTime) }) }}</small>
            <div class="d-flex gap-2">
              <button type="button" class="btn btn-sm btn-dark flex-grow-1" @click="openTrainee(rel)">{{ t('coach.viewDetails') }}</button>
              <button type="button" class="btn btn-sm btn-outline-danger flex-grow-1" @click="askDisconnect(rel)">{{ t('coach.disconnect') }}</button>
            </div>
          </div>
        </div>
      </div>
    </div>

    <template v-if="history.length">
      <h5 class="mb-3 text-muted">{{ t('coach.pastTrainees') }}</h5>
      <div class="card mb-4" style="opacity:.8">
        <div class="table-responsive">
          <table class="table table-sm mb-0">
            <thead>
              <tr>
                <th>{{ t('coach.traineeName') }}</th>
                <th>{{ t('coach.traineeEmail') }}</th>
                <th>{{ t('common.from') }}</th>
                <th>{{ t('coach.ended') }}</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="h in history" :key="h.id">
                <td>
                  <div class="d-flex align-items-center gap-2">
                    <div class="ft-user-avatar" style="width:28px;height:28px;font-size:.65rem;background:var(--gray-200);color:var(--gray-600)">{{ initials(h.traineeName) }}</div>
                    <span class="fw-medium">{{ h.traineeName }}</span>
                  </div>
                </td>
                <td class="text-muted">{{ h.traineeEmail }}</td>
                <td class="text-muted">{{ fmt(h.startTime) }}</td>
                <td class="text-muted">{{ h.endTime ? fmt(h.endTime) : '—' }}</td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </template>
  </template>

  <ConfirmDialog
    :open="confirmDialog !== null"
    :title="confirmDialog?.title ?? ''"
    :subtitle="confirmDialog?.subtitle ?? ''"
    :confirm-label="confirmDialog?.confirmLabel ?? ''"
    @cancel="confirmDialog = null"
    @confirm="confirmAction"
  />

  <div v-if="exerciseModal?.open" class="modal-backdrop-custom" @click.self="exerciseModal = null">
    <div class="modal-dialog">
      <div class="modal-content">
        <div class="modal-header">
          <h5 class="modal-title">{{ t('coach.addExercise') }}</h5>
          <button type="button" class="btn-close" @click="exerciseModal = null"></button>
        </div>
        <div class="modal-body">
          <div v-if="exerciseError" class="alert alert-danger py-2">{{ exerciseError }}</div>
          <div class="mb-3">
            <label class="form-label">{{ t('coach.exerciseForm.name') }}</label>
            <input v-model="exerciseModal.exerciseName" class="form-control" :placeholder="t('coach.exerciseForm.namePlaceholder')" required />
          </div>
          <div class="mb-3">
            <label class="form-label">{{ t('coach.exerciseForm.type') }}</label>
            <input v-model="exerciseModal.exerciseType" class="form-control" :placeholder="t('coach.exerciseForm.typePlaceholder')" />
          </div>
          <div class="mb-3">
            <label class="form-label">{{ t('coach.exerciseForm.description') }}</label>
            <input v-model="exerciseModal.exerciseDesc" class="form-control" />
          </div>
        </div>
        <div class="modal-footer">
          <button type="button" class="btn btn-outline-secondary" @click="exerciseModal = null">{{ t('common.cancel') }}</button>
          <button type="button" class="btn btn-dark" :disabled="exerciseSaving" @click="saveExercise">{{ exerciseSaving ? t('common.saving') : t('common.save') }}</button>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.modal-backdrop-custom {
  position: fixed; inset: 0; background: rgba(0,0,0,.5); z-index: 1050;
  display: flex; align-items: center; justify-content: center; padding: 1rem;
}
.modal-backdrop-custom .modal-dialog { margin: 0; max-width: 500px; width: 100%; }
</style>
