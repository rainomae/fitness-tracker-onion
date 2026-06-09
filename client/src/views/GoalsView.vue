<script setup lang="ts">
import { computed, onMounted, ref } from 'vue';
import { useI18n } from 'vue-i18n';
import api from '../services/api';

const { t } = useI18n();

interface Goal {
  id: string;
  goalName: string;
  goalDesc?: string | null;
  goalType?: string | null;
  startLine: string;
  deadline: string;
  goalCurrentAmount: number;
  goalTargetAmount: number;
  isCompleted: boolean;
}

const items = ref<Goal[]>([]);
const search = ref('');
const editAmounts = ref<Record<string, number>>({});

const modal = ref<{
  open: boolean;
  goalName: string;
  goalDesc: string;
  goalType: string;
  goalCurrentAmount: number;
  goalTargetAmount: number;
  startLine: string;
  deadline: string;
} | null>(null);
const detailsGoal = ref<Goal | null>(null);
const saving = ref(false);
const error = ref('');

async function load() {
  const res = await api.get<Goal[]>('/api/v1.0/Goals');
  items.value = res.data;
  for (const g of items.value) editAmounts.value[g.id] = g.goalCurrentAmount;
}

const active = computed(() => items.value.filter(g => !g.isCompleted && matchSearch(g)));
const completed = computed(() => items.value.filter(g => g.isCompleted && matchSearch(g)));

function matchSearch(g: Goal) {
  if (!search.value) return true;
  return g.goalName.toLowerCase().includes(search.value.toLowerCase());
}

const activeCount = computed(() => items.value.filter(g => !g.isCompleted).length);
const completedCount = computed(() => items.value.filter(g => g.isCompleted).length);
const averageProgress = computed(() => {
  if (!items.value.length) return 0;
  const total = items.value.reduce((sum, g) => {
    if (g.isCompleted) return sum + 100;
    if (g.goalTargetAmount <= 0) return sum;
    return sum + Math.min(100, (g.goalCurrentAmount / g.goalTargetAmount) * 100);
  }, 0);
  return Math.round(total / items.value.length);
});

function pct(g: Goal) {
  if (g.goalTargetAmount <= 0) return 0;
  return Math.min(100, Math.floor((g.goalCurrentAmount / g.goalTargetAmount) * 100));
}

function daysLeft(g: Goal) {
  const ms = new Date(g.deadline).getTime() - Date.now();
  return Math.max(0, Math.floor(ms / (1000 * 60 * 60 * 24)));
}

function openCreate() {
  const today = new Date().toISOString().slice(0, 10);
  const plusMonth = new Date(); plusMonth.setMonth(plusMonth.getMonth() + 1);
  modal.value = {
    open: true,
    goalName: '',
    goalDesc: '',
    goalType: '',
    goalCurrentAmount: 0,
    goalTargetAmount: 0,
    startLine: today,
    deadline: plusMonth.toISOString().slice(0, 10)
  };
  error.value = '';
}

async function createGoal() {
  if (!modal.value) return;
  if (modal.value.goalTargetAmount < modal.value.goalCurrentAmount) {
    error.value = t('goals.form.targetLtCurrent');
    return;
  }
  saving.value = true; error.value = '';
  try {
    await api.post('/api/v1.0/Goals', {
      goalName: modal.value.goalName,
      goalDesc: modal.value.goalDesc || null,
      goalType: modal.value.goalType || null,
      startLine: new Date(modal.value.startLine).toISOString(),
      deadline: new Date(modal.value.deadline).toISOString(),
      goalCurrentAmount: modal.value.goalCurrentAmount,
      goalTargetAmount: modal.value.goalTargetAmount,
      isCompleted: false
    });
    modal.value = null;
    await load();
  } catch (e: any) {
    error.value = e.response?.data?.error ?? t('common.saving');
  } finally {
    saving.value = false;
  }
}

async function updateProgress(g: Goal) {
  const amount = editAmounts.value[g.id] ?? g.goalCurrentAmount;
  await api.put(`/api/v1.0/Goals/${g.id}`, {
    ...g,
    goalCurrentAmount: amount,
    isCompleted: amount >= g.goalTargetAmount
  });
  await load();
}

async function remove(id: string) {
  if (!confirm(t('goals.confirmDelete'))) return;
  await api.delete(`/api/v1.0/Goals/${id}`);
  if (detailsGoal.value?.id === id) detailsGoal.value = null;
  await load();
}

function openDetails(g: Goal) { detailsGoal.value = g; }

onMounted(load);
</script>

<template>
  <div class="ft-page-header">
    <div>
      <h2>{{ t('goals.title') }}</h2>
      <p>{{ t('goals.subtitle') }}</p>
    </div>
    <button class="btn btn-dark" @click="openCreate">
      <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:.375rem;vertical-align:-2px"><path d="M5 12h14"/><path d="M12 5v14"/></svg>
      {{ t('goals.create') }}
    </button>
  </div>

  <div class="row g-3 mb-4">
    <div class="col-md-4">
      <div class="card ft-stat-card h-100"><div class="card-body text-center">
        <div class="ft-stat-value">{{ activeCount }}</div>
        <span class="ft-stat-label">{{ t('goals.active') }}</span>
      </div></div>
    </div>
    <div class="col-md-4">
      <div class="card ft-stat-card h-100"><div class="card-body text-center">
        <div class="ft-stat-value" style="color:var(--accent)">{{ completedCount }}</div>
        <span class="ft-stat-label">{{ t('goals.completed') }}</span>
      </div></div>
    </div>
    <div class="col-md-4">
      <div class="card ft-stat-card h-100"><div class="card-body text-center">
        <div class="ft-stat-value">{{ averageProgress }}%</div>
        <span class="ft-stat-label">{{ t('goals.averageProgress') }}</span>
      </div></div>
    </div>
  </div>

  <div class="card mb-3">
    <div class="card-body py-2">
      <input v-model="search" type="text" class="form-control form-control-sm" :placeholder="t('goals.searchPlaceholder')" />
    </div>
  </div>

  <h5 class="mb-3">{{ t('goals.active') }}</h5>
  <div v-if="!active.length" class="alert alert-info">{{ t('goals.noActive') }}</div>
  <div v-for="g in active" :key="g.id" class="card mb-3">
    <div class="card-body">
      <div class="d-flex justify-content-between align-items-start mb-2">
        <div>
          <h6 class="fw-bold mb-0">{{ g.goalName }}</h6>
          <small v-if="g.goalDesc" class="text-muted">{{ g.goalDesc }}</small>
        </div>
        <span class="badge" style="background:var(--primary-light);color:var(--primary)">{{ t('goals.daysLeft', { count: daysLeft(g) }) }}</span>
      </div>

      <div class="d-flex justify-content-between mt-3 mb-1">
        <small class="text-muted">{{ t('goals.progress') }}</small>
        <small class="fw-bold">{{ g.goalCurrentAmount }} / {{ g.goalTargetAmount }}</small>
      </div>
      <div class="progress" style="height:8px">
        <div class="progress-bar" :style="{ width: pct(g) + '%' }"></div>
      </div>
      <div class="d-flex justify-content-between mt-1">
        <small class="text-muted">{{ t('goals.percentComplete', { pct: pct(g) }) }}</small>
        <small class="text-muted">{{ new Date(g.deadline).toLocaleDateString() }}</small>
      </div>

      <div class="d-flex gap-2 mt-3 pt-2 align-items-center" style="border-top:1px solid var(--gray-100)">
        <div class="d-flex gap-2 flex-grow-1 align-items-center">
          <input v-model.number="editAmounts[g.id]" type="range" min="0" :max="g.goalTargetAmount" step="0.1" class="form-range flex-grow-1" />
          <span class="small fw-medium" style="min-width:3rem;text-align:right">{{ editAmounts[g.id] }}</span>
          <button type="button" class="btn btn-sm btn-primary" @click="updateProgress(g)">{{ t('goals.update') }}</button>
        </div>
        <button type="button" class="btn btn-sm btn-outline-danger" @click="remove(g.id)">{{ t('common.delete') }}</button>
      </div>
    </div>
  </div>

  <template v-if="completed.length">
    <h5 class="mt-4 mb-3">{{ t('goals.completed') }}</h5>
    <div v-for="g in completed" :key="g.id" class="card mb-2" style="border-left:3px solid var(--accent)">
      <div class="card-body py-3">
        <div class="d-flex justify-content-between align-items-center gap-2">
          <div class="d-flex align-items-center gap-2">
            <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="var(--accent)" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="M22 11.08V12a10 10 0 1 1-5.93-9.14"/><path d="m9 11 3 3L22 4"/></svg>
            <span class="fw-medium">{{ g.goalName }}</span>
          </div>
          <div class="d-flex align-items-center gap-2">
            <small class="text-muted">{{ g.goalCurrentAmount }} / {{ g.goalTargetAmount }}</small>
            <button type="button" class="btn btn-sm btn-outline-secondary" @click="openDetails(g)">{{ t('goals.viewDetails') }}</button>
            <button type="button" class="btn btn-sm btn-outline-danger" @click="remove(g.id)">{{ t('common.delete') }}</button>
          </div>
        </div>
      </div>
    </div>
  </template>

  <div v-if="detailsGoal" class="modal-backdrop-custom" @click.self="detailsGoal = null">
    <div class="modal-dialog">
      <div class="modal-content">
        <div class="modal-header">
          <h5 class="modal-title">{{ detailsGoal.goalName }}</h5>
          <button type="button" class="btn-close" @click="detailsGoal = null"></button>
        </div>
        <div class="modal-body">
          <p v-if="detailsGoal.goalDesc" class="text-muted">{{ detailsGoal.goalDesc }}</p>
          <div class="row g-3">
            <div class="col-6">
              <small class="text-muted d-block">{{ t('goals.form.goalType') }}</small>
              <span class="fw-medium">{{ detailsGoal.goalType || '—' }}</span>
            </div>
            <div class="col-6">
              <small class="text-muted d-block">{{ t('goals.progress') }}</small>
              <span class="fw-medium">{{ detailsGoal.goalCurrentAmount }} / {{ detailsGoal.goalTargetAmount }} ({{ pct(detailsGoal) }}%)</span>
            </div>
            <div class="col-6">
              <small class="text-muted d-block">{{ t('goals.form.startDate') }}</small>
              <span class="fw-medium">{{ new Date(detailsGoal.startLine).toLocaleDateString() }}</span>
            </div>
            <div class="col-6">
              <small class="text-muted d-block">{{ t('goals.form.deadline') }}</small>
              <span class="fw-medium">{{ new Date(detailsGoal.deadline).toLocaleDateString() }}</span>
            </div>
          </div>
        </div>
        <div class="modal-footer">
          <button type="button" class="btn btn-outline-danger" @click="remove(detailsGoal.id)">{{ t('common.delete') }}</button>
          <button type="button" class="btn btn-outline-secondary" @click="detailsGoal = null">{{ t('common.cancel') }}</button>
        </div>
      </div>
    </div>
  </div>

  <div v-if="modal?.open" class="modal-backdrop-custom" @click.self="modal = null">
    <div class="modal-dialog">
      <div class="modal-content">
        <div class="modal-header">
          <h5 class="modal-title">{{ t('goals.create') }}</h5>
          <button type="button" class="btn-close" @click="modal = null"></button>
        </div>
        <div class="modal-body">
          <div v-if="error" class="alert alert-danger py-2">{{ error }}</div>
          <div class="mb-3">
            <label class="form-label">{{ t('goals.form.name') }}</label>
            <input v-model="modal.goalName" class="form-control" :placeholder="t('goals.form.namePlaceholder')" required />
          </div>
          <div class="mb-3">
            <label class="form-label">{{ t('common.description') }}</label>
            <input v-model="modal.goalDesc" class="form-control" :placeholder="t('goals.form.descPlaceholder')" />
          </div>
          <div class="mb-3">
            <label class="form-label">{{ t('goals.form.goalType') }}</label>
            <select v-model="modal.goalType" class="form-select">
              <option value="">{{ t('goals.form.selectType') }}</option>
              <option value="weight">{{ t('goals.form.typeWeight') }}</option>
              <option value="performance">{{ t('goals.form.typePerformance') }}</option>
              <option value="nutrition">{{ t('goals.form.typeNutrition') }}</option>
              <option value="other">{{ t('goals.form.typeOther') }}</option>
            </select>
          </div>
          <div class="row">
            <div class="col-md-6 mb-3">
              <label class="form-label">{{ t('goals.form.currentValue') }}</label>
              <input v-model.number="modal.goalCurrentAmount" type="number" step="0.1" class="form-control" />
            </div>
            <div class="col-md-6 mb-3">
              <label class="form-label">{{ t('goals.form.targetValue') }}</label>
              <input v-model.number="modal.goalTargetAmount" type="number" step="0.1" class="form-control" required />
            </div>
          </div>
          <div class="row">
            <div class="col-md-6 mb-3">
              <label class="form-label">{{ t('goals.form.startDate') }}</label>
              <input v-model="modal.startLine" type="date" class="form-control" />
            </div>
            <div class="col-md-6 mb-3">
              <label class="form-label">{{ t('goals.form.deadline') }}</label>
              <input v-model="modal.deadline" type="date" class="form-control" required />
            </div>
          </div>
        </div>
        <div class="modal-footer">
          <button type="button" class="btn btn-outline-secondary" @click="modal = null">{{ t('common.cancel') }}</button>
          <button type="button" class="btn btn-dark" :disabled="saving" @click="createGoal">{{ saving ? t('common.saving') : t('goals.create') }}</button>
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
.modal-backdrop-custom .modal-dialog { margin: 0; max-width: 600px; width: 100%; }
</style>
