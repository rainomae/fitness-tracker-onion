<script setup lang="ts">
import { computed, onMounted, ref } from 'vue';
import { useI18n } from 'vue-i18n';
import api from '../services/api';
import ConfirmDialog from '../components/ConfirmDialog.vue';

const { t } = useI18n();

interface AvailableCoach {
  coachId: string;
  firstName: string;
  lastName: string;
  email: string;
  isConnected: boolean;
  isPending: boolean;
  relationId?: string | null;
  startTime?: string | null;
}

interface HistoryEntry {
  id: string;
  coachId: string;
  coachName?: string | null;
  coachEmail?: string | null;
  startTime: string;
  endTime?: string | null;
}

const coaches = ref<AvailableCoach[]>([]);
const history = ref<HistoryEntry[]>([]);
const loading = ref(true);
const error = ref('');

interface ConfirmAction {
  rel: AvailableCoach;
  title: string;
  subtitle: string;
  confirmLabel: string;
}
const confirmDialog = ref<ConfirmAction | null>(null);

const connected = computed(() => coaches.value.filter(c => c.isConnected));
const pending = computed(() => coaches.value.filter(c => c.isPending));
const available = computed(() => coaches.value.filter(c => !c.isConnected && !c.isPending));

async function load() {
  loading.value = true; error.value = '';
  try {
    const [coachRes, histRes] = await Promise.all([
      api.get<AvailableCoach[]>('/api/v1.0/CoachTraineeRelations/available-coaches'),
      api.get<HistoryEntry[]>('/api/v1.0/CoachTraineeRelations/my-coach-history'),
    ]);
    coaches.value = coachRes.data;
    history.value = histRes.data;
  } catch (e: any) {
    error.value = e.response?.data?.error ?? t('coaches.loadFailed');
  } finally {
    loading.value = false;
  }
}

async function connect(c: AvailableCoach) {
  try {
    await api.post('/api/v1.0/CoachTraineeRelations', {
      coachId: c.coachId,
      traineeId: '00000000-0000-0000-0000-000000000000',
      startTime: new Date().toISOString()
    });
    await load();
  } catch (e: any) {
    error.value = e.response?.data?.error ?? t('coaches.requestFailed');
  }
}

function askDisconnect(c: AvailableCoach, isCancel: boolean) {
  if (!c.relationId) return;
  confirmDialog.value = isCancel
    ? { rel: c, title: t('coaches.confirmCancel'), subtitle: t('coaches.confirmCancelSubtitle'), confirmLabel: t('coaches.cancelRequest') }
    : { rel: c, title: t('coaches.confirmDisconnect'), subtitle: t('coaches.confirmDisconnectSubtitle'), confirmLabel: t('coaches.disconnect') };
}

async function confirmDisconnect() {
  const action = confirmDialog.value;
  if (!action?.rel.relationId) return;
  confirmDialog.value = null;
  try {
    await api.delete(`/api/v1.0/CoachTraineeRelations/${action.rel.relationId}`);
    await load();
  } catch (e: any) {
    error.value = e.response?.data?.error ?? t('coaches.disconnectFailed');
  }
}

function initials(first: string, last: string) {
  return `${first?.[0] ?? ''}${last?.[0] ?? ''}`.toUpperCase();
}

function nameInitials(name?: string | null) {
  if (!name) return '?';
  const parts = name.trim().split(/\s+/);
  return `${parts[0]?.[0] ?? ''}${parts[1]?.[0] ?? ''}`.toUpperCase();
}

function fmt(d: string) { return new Date(d).toLocaleDateString(); }

onMounted(load);
</script>

<template>
  <div class="ft-page-header">
    <div>
      <h2>{{ t('coaches.title') }}</h2>
      <p>{{ t('coaches.subtitle') }}</p>
    </div>
  </div>

  <div v-if="error" class="alert alert-danger py-2">{{ error }}</div>
  <div v-if="loading" class="text-muted">{{ t('common.loading') }}</div>

  <template v-else>
    <template v-if="pending.length">
      <h5 class="mb-3">{{ t('coaches.pendingRequests') }}</h5>
      <div class="row g-3 mb-4">
        <div v-for="rel in pending" :key="rel.coachId" class="col-md-4">
          <div class="card" style="border-left:3px solid var(--warning, #f59e0b)">
            <div class="card-body">
              <div class="d-flex justify-content-between align-items-start">
                <div class="d-flex align-items-center gap-2">
                  <div class="ft-user-avatar" style="width:36px;height:36px;font-size:.75rem">{{ initials(rel.firstName, rel.lastName) }}</div>
                  <div>
                    <h6 class="fw-bold mb-0">{{ rel.firstName }} {{ rel.lastName }}</h6>
                    <small class="text-muted">{{ rel.email }}</small>
                  </div>
                </div>
                <span class="badge bg-warning text-dark">{{ t('common.pending') }}</span>
              </div>
              <small class="text-muted d-block mt-3" v-if="rel.startTime">{{ t('coaches.requested', { date: new Date(rel.startTime).toLocaleDateString() }) }}</small>
              <button class="btn btn-sm btn-outline-secondary w-100 mt-2" @click="askDisconnect(rel, true)">{{ t('coaches.cancelRequest') }}</button>
            </div>
          </div>
        </div>
      </div>
    </template>

    <template v-if="connected.length">
      <h5 class="mb-3">{{ t('coaches.connected') }}</h5>
      <div class="row g-3 mb-4">
        <div v-for="rel in connected" :key="rel.coachId" class="col-md-4">
          <div class="card" style="border-left:3px solid var(--accent)">
            <div class="card-body">
              <div class="d-flex justify-content-between align-items-start">
                <div class="d-flex align-items-center gap-2">
                  <div class="ft-user-avatar" style="width:36px;height:36px;font-size:.75rem">{{ initials(rel.firstName, rel.lastName) }}</div>
                  <div>
                    <h6 class="fw-bold mb-0">{{ rel.firstName }} {{ rel.lastName }}</h6>
                    <small class="text-muted">{{ rel.email }}</small>
                  </div>
                </div>
                <span class="badge bg-success">{{ t('common.active') }}</span>
              </div>
              <small class="text-muted d-block mt-3" v-if="rel.startTime">{{ t('coaches.connectedSince', { date: new Date(rel.startTime).toLocaleDateString() }) }}</small>
              <button class="btn btn-sm btn-outline-danger w-100 mt-2" @click="askDisconnect(rel, false)">{{ t('coaches.disconnect') }}</button>
            </div>
          </div>
        </div>
      </div>
    </template>

    <h5 class="mb-3">{{ t('coaches.available') }}</h5>
    <div v-if="!available.length" class="alert alert-info">{{ t('coaches.noAvailable') }}</div>
    <div v-else class="row g-3 mb-4">
      <div v-for="c in available" :key="c.coachId" class="col-md-4">
        <div class="card">
          <div class="card-body">
            <div class="d-flex align-items-center gap-2 mb-3">
              <div class="ft-user-avatar" style="width:36px;height:36px;font-size:.75rem">{{ initials(c.firstName, c.lastName) }}</div>
              <div>
                <h6 class="fw-bold mb-0">{{ c.firstName }} {{ c.lastName }}</h6>
                <small class="text-muted">{{ c.email }}</small>
              </div>
            </div>
            <button class="btn btn-sm btn-dark w-100" @click="connect(c)">{{ t('coaches.sendRequest') }}</button>
          </div>
        </div>
      </div>
    </div>

    <template v-if="history.length">
      <h5 class="mb-3 text-muted">{{ t('coaches.pastCoaches') }}</h5>
      <div class="card mb-4" style="opacity:.8">
        <div class="table-responsive">
          <table class="table table-sm mb-0">
            <thead>
              <tr>
                <th>{{ t('coaches.coachName') }}</th>
                <th>{{ t('coaches.coachEmail') }}</th>
                <th>{{ t('common.from') }}</th>
                <th>{{ t('coaches.ended') }}</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="h in history" :key="h.id">
                <td>
                  <div class="d-flex align-items-center gap-2">
                    <div class="ft-user-avatar" style="width:28px;height:28px;font-size:.65rem;background:var(--gray-200);color:var(--gray-600)">{{ nameInitials(h.coachName) }}</div>
                    <span class="fw-medium">{{ h.coachName }}</span>
                  </div>
                </td>
                <td class="text-muted">{{ h.coachEmail }}</td>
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
    @confirm="confirmDisconnect"
  />
</template>
