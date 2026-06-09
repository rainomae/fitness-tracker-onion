<script setup lang="ts">
import { computed, nextTick, onMounted, ref, watch } from 'vue';
import { useI18n } from 'vue-i18n';
import api from '../services/api';

const { t } = useI18n();

declare const Chart: any;

interface HealthEntry {
  id: string;
  since: string;
  bodyWeightKg?: number | null;
  hoursOfSleep?: number | null;
  restingHeartRate?: number | null;
  feelingOrGoal?: string | null;
}

const items = ref<HealthEntry[]>([]);
const search = ref('');
const dateFrom = ref('');
const dateTo = ref('');

const modal = ref<{
  open: boolean;
  since: string;
  bodyWeightKg: number | null;
  hoursOfSleep: number | null;
  restingHeartRate: number | null;
  feelingOrGoal: string;
} | null>(null);
const saving = ref(false);
const error = ref('');

async function load() {
  const res = await api.get<HealthEntry[]>('/api/v1.0/HealthEntries');
  items.value = res.data;
}

const filtered = computed(() => {
  let list = items.value;
  if (dateFrom.value) {
    const d = new Date(dateFrom.value);
    list = list.filter(e => new Date(e.since) >= d);
  }
  if (dateTo.value) {
    const d = new Date(dateTo.value);
    d.setDate(d.getDate() + 1);
    list = list.filter(e => new Date(e.since) <= d);
  }
  if (search.value) {
    const q = search.value.toLowerCase();
    list = list.filter(e => (e.feelingOrGoal ?? '').toLowerCase().includes(q));
  }
  return list;
});

const current = computed(() => {
  const sorted = [...items.value].sort((a, b) => new Date(b.since).getTime() - new Date(a.since).getTime());
  const withWeight = sorted.find(e => e.bodyWeightKg != null);
  const withSleep = sorted.find(e => e.hoursOfSleep != null);
  const withHr = sorted.find(e => e.restingHeartRate != null);
  const weightChange = (() => {
    if (!withWeight) return null;
    const prior = sorted.find(e => e !== withWeight && e.bodyWeightKg != null);
    if (!prior) return null;
    return (withWeight.bodyWeightKg as number) - (prior.bodyWeightKg as number);
  })();
  const sleeps = items.value.map(e => e.hoursOfSleep).filter((n): n is number => n != null);
  const avgSleep = sleeps.length ? sleeps.reduce((a, b) => a + b, 0) / sleeps.length : null;
  return {
    currentWeightKg: withWeight?.bodyWeightKg ?? null,
    lastSleepHours: withSleep?.hoursOfSleep ?? null,
    lastRestingHeartRate: withHr?.restingHeartRate ?? null,
    weightChange,
    avgSleep
  };
});

function todayIso() { return new Date().toISOString().slice(0, 10); }

function openLog() {
  modal.value = {
    open: true,
    since: todayIso(),
    bodyWeightKg: null,
    hoursOfSleep: null,
    restingHeartRate: null,
    feelingOrGoal: ''
  };
  error.value = '';
}

function clearFilters() { search.value = ''; dateFrom.value = ''; dateTo.value = ''; }

async function save() {
  if (!modal.value) return;
  saving.value = true;
  error.value = '';
  try {
    await api.post('/api/v1.0/HealthEntries', {
      since: new Date(modal.value.since).toISOString(),
      bodyWeightKg: modal.value.bodyWeightKg,
      hoursOfSleep: modal.value.hoursOfSleep,
      restingHeartRate: modal.value.restingHeartRate,
      feelingOrGoal: modal.value.feelingOrGoal || null
    });
    modal.value = null;
    await load();
  } catch (e: any) {
    error.value = e.response?.data?.error ?? t('common.saveFailed');
  } finally {
    saving.value = false;
  }
}

async function remove(id: string) {
  if (!confirm(t('health.confirmDelete'))) return;
  await api.delete(`/api/v1.0/HealthEntries/${id}`);
  await load();
}

const weightChartEl = ref<HTMLCanvasElement | null>(null);
const sleepChartEl = ref<HTMLCanvasElement | null>(null);
let weightChart: any = null;
let sleepChart: any = null;

const chartEntries = computed(() =>
  [...items.value]
    .sort((a, b) => new Date(a.since).getTime() - new Date(b.since).getTime())
    .map(e => ({
      date: new Date(e.since).toLocaleDateString('en-GB', { day: '2-digit', month: '2-digit' }),
      weight: e.bodyWeightKg,
      sleep: e.hoursOfSleep
    }))
);

const hasCharts = computed(() => items.value.length >= 2);

function renderCharts() {
  if (typeof Chart === 'undefined') return;
  const entries = chartEntries.value;
  if (entries.length < 2) return;
  const labels = entries.map(e => e.date);
  const baseOpts: any = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: { legend: { display: false } },
    scales: {
      x: { grid: { display: false }, ticks: { font: { size: 11 } } },
      y: { grid: { color: '#f1f5f9' }, ticks: { font: { size: 11 } } }
    },
    elements: { line: { tension: 0.3, borderWidth: 2 }, point: { radius: 3, hoverRadius: 5 } }
  };

  if (weightChart) { weightChart.destroy(); weightChart = null; }
  if (sleepChart) { sleepChart.destroy(); sleepChart = null; }

  if (weightChartEl.value) {
    weightChart = new Chart(weightChartEl.value, {
      type: 'line',
      data: {
        labels,
        datasets: [{
          data: entries.map(e => e.weight),
          borderColor: '#2563eb',
          backgroundColor: 'rgba(37, 99, 235, 0.1)',
          fill: true
        }]
      },
      options: {
        ...baseOpts,
        scales: { ...baseOpts.scales, y: { ...baseOpts.scales.y, title: { display: true, text: 'kg', font: { size: 11 } } } }
      }
    });
  }
  if (sleepChartEl.value) {
    sleepChart = new Chart(sleepChartEl.value, {
      type: 'line',
      data: {
        labels,
        datasets: [{
          data: entries.map(e => e.sleep),
          borderColor: '#f59e0b',
          backgroundColor: 'rgba(245, 158, 11, 0.1)',
          fill: true
        }]
      },
      options: {
        ...baseOpts,
        scales: { ...baseOpts.scales, y: { ...baseOpts.scales.y, title: { display: true, text: 'hours', font: { size: 11 } } } }
      }
    });
  }
}

watch(items, async () => {
  await nextTick();
  renderCharts();
});

onMounted(async () => {
  await load();
  await nextTick();
  renderCharts();
});
</script>

<template>
  <div class="ft-page-header">
    <div>
      <h2>{{ t('health.title') }}</h2>
      <p>{{ t('health.subtitle') }}</p>
    </div>
    <button class="btn btn-dark" @click="openLog">
      <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:.375rem;vertical-align:-2px"><path d="M5 12h14"/><path d="M12 5v14"/></svg>
      {{ t('health.log') }}
    </button>
  </div>

  <div class="row g-3 mb-4">
    <div class="col-md-4">
      <div class="card ft-stat-card h-100">
        <div class="card-body">
          <div class="d-flex justify-content-between align-items-start">
            <span class="ft-stat-label">{{ t('health.currentWeight') }}</span>
            <div class="ft-stat-icon ft-stat-icon-blue">
              <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m22 12-4-4v3H3v2h15v3z"/></svg>
            </div>
          </div>
          <div class="ft-stat-value">{{ current.currentWeightKg != null ? current.currentWeightKg.toFixed(1) + ' kg' : '---' }}</div>
          <div v-if="current.weightChange != null" class="ft-stat-sub" :style="current.weightChange > 0 ? 'color:var(--danger)' : 'color:var(--accent)'">
            {{ t('health.weightChange', { val: (current.weightChange > 0 ? '+' : '') + current.weightChange.toFixed(1) }) }}
          </div>
        </div>
      </div>
    </div>
    <div class="col-md-4">
      <div class="card ft-stat-card h-100">
        <div class="card-body">
          <div class="d-flex justify-content-between align-items-start">
            <span class="ft-stat-label">{{ t('health.lastNightSleep') }}</span>
            <div class="ft-stat-icon ft-stat-icon-amber">
              <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 3a6 6 0 0 0 9 9 9 9 0 1 1-9-9Z"/></svg>
            </div>
          </div>
          <div class="ft-stat-value">{{ current.lastSleepHours != null ? current.lastSleepHours.toFixed(1) + ' hours' : '---' }}</div>
          <div v-if="current.avgSleep != null" class="ft-stat-sub">{{ t('health.avgSleep', { val: current.avgSleep.toFixed(1) }) }}</div>
        </div>
      </div>
    </div>
    <div class="col-md-4">
      <div class="card ft-stat-card h-100">
        <div class="card-body">
          <div class="d-flex justify-content-between align-items-start">
            <span class="ft-stat-label">{{ t('health.restingHr') }}</span>
            <div class="ft-stat-icon ft-stat-icon-red">
              <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M19 14c1.49-1.46 3-3.21 3-5.5A5.5 5.5 0 0 0 16.5 3c-1.76 0-3 .5-4.5 2-1.5-1.5-2.74-2-4.5-2A5.5 5.5 0 0 0 2 8.5c0 2.3 1.5 4.05 3 5.5l7 7Z"/></svg>
            </div>
          </div>
          <div class="ft-stat-value">{{ current.lastRestingHeartRate != null ? current.lastRestingHeartRate + ' bpm' : '---' }}</div>
          <div class="ft-stat-sub">{{ t('health.normalHr') }}</div>
        </div>
      </div>
    </div>
  </div>

  <div v-if="hasCharts" class="row g-3 mb-4">
    <div class="col-md-6">
      <div class="card">
        <div class="card-header">{{ t('health.weightTrend') }}</div>
        <div class="card-body">
          <div style="position:relative;height:240px">
            <canvas ref="weightChartEl"></canvas>
          </div>
        </div>
      </div>
    </div>
    <div class="col-md-6">
      <div class="card">
        <div class="card-header">{{ t('health.sleepTrend') }}</div>
        <div class="card-body">
          <div style="position:relative;height:240px">
            <canvas ref="sleepChartEl"></canvas>
          </div>
        </div>
      </div>
    </div>
  </div>

  <div class="card mb-3">
    <div class="card-body py-2">
      <div class="row g-2 align-items-end">
        <div class="col-md-4">
          <label class="form-label small mb-1">{{ t('health.searchNotes') }}</label>
          <input v-model="search" type="text" class="form-control form-control-sm" :placeholder="t('health.searchPlaceholder')" />
        </div>
        <div class="col-md-3">
          <label class="form-label small mb-1">{{ t('common.from') }}</label>
          <input v-model="dateFrom" type="date" class="form-control form-control-sm" />
        </div>
        <div class="col-md-3">
          <label class="form-label small mb-1">{{ t('common.to') }}</label>
          <input v-model="dateTo" type="date" class="form-control form-control-sm" />
        </div>
        <div class="col-md-2 d-flex gap-1">
          <button type="button" class="btn btn-outline-secondary btn-sm flex-grow-1" @click="clearFilters">{{ t('common.clear') }}</button>
        </div>
      </div>
    </div>
  </div>

  <div class="card">
    <div class="card-header">{{ t('health.history') }}</div>
    <div v-if="!filtered.length" class="card-body">
      <div class="text-center py-3">
        <p class="text-muted mb-0">{{ t('health.empty') }}</p>
      </div>
    </div>
    <div v-else class="table-responsive">
      <table class="table table-hover mb-0">
        <thead><tr><th>{{ t('health.table.date') }}</th><th>{{ t('health.table.weight') }}</th><th>{{ t('health.table.sleep') }}</th><th>{{ t('health.table.hr') }}</th><th>{{ t('health.table.mood') }}</th><th></th></tr></thead>
        <tbody>
          <tr v-for="h in filtered" :key="h.id">
            <td class="fw-medium">{{ new Date(h.since).toLocaleDateString() }}</td>
            <td>{{ h.bodyWeightKg != null ? h.bodyWeightKg.toFixed(1) : '---' }}</td>
            <td>{{ h.hoursOfSleep != null ? h.hoursOfSleep.toFixed(1) : '---' }}</td>
            <td>{{ h.restingHeartRate ?? '---' }}</td>
            <td>{{ h.feelingOrGoal ?? '---' }}</td>
            <td style="text-align:right"><button class="btn btn-sm btn-outline-danger py-0 px-1" @click="remove(h.id)">{{ t('common.delete') }}</button></td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>

  <div v-if="modal?.open" class="modal-backdrop-custom" @click.self="modal = null">
    <div class="modal-dialog">
      <div class="modal-content">
        <div class="modal-header">
          <h5 class="modal-title">{{ t('health.logModalTitle') }}</h5>
          <button type="button" class="btn-close" @click="modal = null"></button>
        </div>
        <div class="modal-body">
          <div v-if="error" class="alert alert-danger py-2">{{ error }}</div>
          <div class="mb-3">
            <label class="form-label">{{ t('common.date') }}</label>
            <input v-model="modal.since" type="date" class="form-control" />
          </div>
          <div class="mb-3">
            <label class="form-label">{{ t('health.form.bodyWeight') }}</label>
            <input v-model.number="modal.bodyWeightKg" type="number" step="0.1" class="form-control" :placeholder="t('health.form.weightPlaceholder')" />
          </div>
          <div class="mb-3">
            <label class="form-label">{{ t('health.form.hoursOfSleep') }}</label>
            <input v-model.number="modal.hoursOfSleep" type="number" step="0.5" class="form-control" :placeholder="t('health.form.sleepPlaceholder')" />
          </div>
          <div class="mb-3">
            <label class="form-label">{{ t('health.form.restingHr') }}</label>
            <input v-model.number="modal.restingHeartRate" type="number" class="form-control" :placeholder="t('health.form.hrPlaceholder')" />
          </div>
          <div class="mb-3">
            <label class="form-label">{{ t('health.form.moodNotes') }}</label>
            <input v-model="modal.feelingOrGoal" class="form-control" :placeholder="t('health.form.moodPlaceholder')" />
          </div>
        </div>
        <div class="modal-footer">
          <button type="button" class="btn btn-outline-secondary" @click="modal = null">{{ t('common.cancel') }}</button>
          <button type="button" class="btn btn-dark" :disabled="saving" @click="save">{{ saving ? t('common.saving') : t('common.save') }}</button>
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
