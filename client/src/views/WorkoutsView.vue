<script setup lang="ts">
import { computed, onMounted, ref } from 'vue';
import { useI18n } from 'vue-i18n';
import api from '../services/api';

const { t } = useI18n();

interface Exercise {
  id: string;
  exerciseName: string;
  exerciseType?: string;
  exerciseDesc?: string;
}
interface ExerciseInWorkout {
  id: string;
  exerciseId: string;
  exerciseName?: string;
  exerciseType?: string;
  sets: number;
  reps: number;
  weight: number;
  valueUnit?: string;
}
interface WorkoutWithExercises {
  id: string;
  workoutName: string;
  workoutDesc?: string;
  workoutType?: string;
  exercises: ExerciseInWorkout[];
}
interface WorkoutPlan {
  id: string;
  workoutPlanName: string;
  workoutPlanDesc?: string;
  since: string;
  until?: string | null;
  workouts: WorkoutWithExercises[];
}
interface Workout {
  id: string;
  workoutName: string;
  workoutDesc?: string;
  workoutType?: string;
}
interface SetEntryDto {
  id?: string;
  exerciseId: string;
  exerciseName?: string;
  sets: number;
  reps: number;
  weight: number;
  valueUnit?: string;
}
interface Feedback {
  id: string;
  feedbackContent: string;
  feedbackTime: string;
  coachName?: string;
}
interface WorkoutEntry {
  id: string;
  workoutId: string;
  workoutName?: string;
  since: string;
  notes?: string;
  sets?: SetEntryDto[];
  feedbacks?: Feedback[];
}

const tab = ref<'plan' | 'history' | 'library'>('plan');
const plans = ref<WorkoutPlan[]>([]);
const entries = ref<WorkoutEntry[]>([]);
const exercises = ref<Exercise[]>([]);
const workouts = ref<Workout[]>([]);

const search = ref('');
const dateFrom = ref('');
const dateTo = ref('');
const librarySearch = ref('');
const libraryType = ref('');
const expanded = ref<Record<string, boolean>>({});

const modal = ref<{
  open: boolean;
  editingId: string | null;
  workoutId: string;
  workoutName: string;
  since: string;
  notes: string;
  sets: SetEntryDto[];
} | null>(null);
const saving = ref(false);
const error = ref('');

const pickerOpen = ref(false);
const pickerSearch = ref('');
const pickerType = ref('');

async function loadPlans() {
  const res = await api.get<WorkoutPlan[]>('/api/v1.0/WorkoutPlans');
  plans.value = res.data;
}
async function loadEntries() {
  const params: Record<string, string> = {};
  if (search.value) params.search = search.value;
  if (dateFrom.value) params.dateFrom = dateFrom.value;
  if (dateTo.value) params.dateTo = dateTo.value;
  const res = await api.get<WorkoutEntry[]>('/api/v1.0/WorkoutEntries', { params });
  entries.value = res.data;
}
async function loadExercises() {
  const res = await api.get<Exercise[]>('/api/v1.0/Exercises');
  exercises.value = res.data;
}
async function loadWorkouts() {
  const res = await api.get<Workout[]>('/api/v1.0/Workouts');
  workouts.value = res.data;
}

function isActivePlan(p: WorkoutPlan) {
  const now = new Date();
  const since = new Date(p.since);
  const until = p.until ? new Date(p.until) : null;
  return since <= now && (!until || until >= now);
}

function clearFilters() {
  search.value = '';
  dateFrom.value = '';
  dateTo.value = '';
  loadEntries();
}

async function deleteEntry(id: string) {
  if (!confirm(t('workouts.history.confirmDelete'))) return;
  await api.delete(`/api/v1.0/WorkoutEntries/${id}`);
  await loadEntries();
}

function todayIso() {
  return new Date().toISOString().slice(0, 10);
}

function openLogModal() {
  modal.value = {
    open: true,
    editingId: null,
    workoutId: '',
    workoutName: '',
    since: todayIso(),
    notes: '',
    sets: []
  };
  error.value = '';
}

function openEditModal(e: WorkoutEntry) {
  modal.value = {
    open: true,
    editingId: e.id,
    workoutId: e.workoutId,
    workoutName: e.workoutName ?? '',
    since: e.since.slice(0, 10),
    notes: e.notes ?? '',
    sets: (e.sets ?? []).map(s => ({ ...s }))
  };
  error.value = '';
}

const exerciseTypes = computed(() =>
  [...new Set(exercises.value.map(e => e.exerciseType ?? 'Other'))].sort()
);

const filteredLibrary = computed(() => {
  const groups: Record<string, Exercise[]> = {};
  for (const ex of exercises.value) {
    const t = ex.exerciseType ?? 'Other';
    if (libraryType.value && t !== libraryType.value) continue;
    const q = librarySearch.value.toLowerCase();
    if (q && !ex.exerciseName.toLowerCase().includes(q)) continue;
    (groups[t] ??= []).push(ex);
  }
  return Object.entries(groups).sort((a, b) => a[0].localeCompare(b[0]));
});

async function prefillFromWorkout() {
  if (!modal.value) return;
  const wId = modal.value.workoutId;
  if (!wId) return;
  const planWorkout = plans.value.flatMap(p => p.workouts).find(w => w.id === wId);
  const standalone = workouts.value.find(w => w.id === wId);
  const source = planWorkout ?? (standalone ? { workoutName: standalone.workoutName, exercises: [] as ExerciseInWorkout[] } : null);
  if (source) {
    modal.value.workoutName = source.workoutName;
    modal.value.sets = (source.exercises ?? []).map(ex => ({
      exerciseId: ex.exerciseId,
      exerciseName: ex.exerciseName,
      sets: ex.sets,
      reps: ex.reps,
      weight: ex.weight
    }));
  }
}

function addSet(exerciseId: string) {
  if (!modal.value) return;
  const ex = exercises.value.find(e => e.id === exerciseId);
  if (!ex) return;
  modal.value.sets.push({
    exerciseId,
    exerciseName: ex.exerciseName,
    sets: 3,
    reps: 10,
    weight: 0
  });
}

function removeSet(i: number) {
  modal.value?.sets.splice(i, 1);
}

function openPicker() {
  pickerSearch.value = '';
  pickerType.value = '';
  pickerOpen.value = true;
}

const pickerFiltered = computed(() => {
  const q = pickerSearch.value.toLowerCase();
  return exercises.value.filter(ex => {
    if (q && !ex.exerciseName.toLowerCase().includes(q)) return false;
    if (pickerType.value && (ex.exerciseType ?? '') !== pickerType.value) return false;
    return true;
  });
});

function pickExercise(ex: Exercise) {
  addSet(ex.id);
  pickerOpen.value = false;
}

const recentWorkouts = computed(() => {
  const seen = new Set<string>();
  const out: { id: string; name: string; date: string }[] = [];
  for (const e of entries.value) {
    if (!e.workoutId || seen.has(e.workoutId)) continue;
    seen.add(e.workoutId);
    out.push({ id: e.workoutId, name: e.workoutName ?? 'Workout', date: new Date(e.since).toLocaleDateString() });
    if (out.length >= 5) break;
  }
  return out;
});

async function applyRecent(workoutId: string) {
  if (!modal.value) return;
  modal.value.workoutId = workoutId;
  await prefillFromWorkout();
}

async function save() {
  if (!modal.value) return;
  saving.value = true;
  error.value = '';
  try {
    let workoutId = modal.value.workoutId;

    if (!modal.value.editingId && !workoutId) {
      const name = modal.value.workoutName.trim() || 'Workout';
      const created = await api.post<Workout>('/api/v1.0/Workouts', { workoutName: name });
      workoutId = created.data.id;
      await loadWorkouts();
    }

    const payload = {
      workoutId,
      since: new Date(modal.value.since).toISOString(),
      notes: modal.value.notes || null,
      sets: modal.value.sets
    };
    if (modal.value.editingId) {
      await api.put(`/api/v1.0/WorkoutEntries/${modal.value.editingId}`, {
        ...payload,
        id: modal.value.editingId
      });
    } else {
      await api.post('/api/v1.0/WorkoutEntries', payload);
    }
    modal.value = null;
    await loadEntries();
  } catch (e: any) {
    error.value = e.response?.data?.error ?? t('common.saveFailed');
  } finally {
    saving.value = false;
  }
}

const allWorkoutOptions = computed(() => {
  const seen = new Set<string>();
  const out: { id: string; name: string }[] = [];
  for (const p of plans.value) {
    for (const w of p.workouts) {
      if (!seen.has(w.id)) {
        seen.add(w.id);
        out.push({ id: w.id, name: w.workoutName });
      }
    }
  }
  for (const w of workouts.value) {
    if (!seen.has(w.id)) {
      seen.add(w.id);
      out.push({ id: w.id, name: w.workoutName });
    }
  }
  return out;
});

onMounted(async () => {
  await Promise.all([loadPlans(), loadEntries(), loadExercises(), loadWorkouts()]);
});
</script>

<template>
  <div class="ft-page-header">
    <div>
      <h2>{{ t('workouts.title') }}</h2>
      <p>{{ t('workouts.subtitle') }}</p>
    </div>
    <button class="btn btn-dark" @click="openLogModal">
      <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:.375rem;vertical-align:-2px"><path d="M5 12h14"/><path d="M12 5v14"/></svg>
      {{ t('workouts.log') }}
    </button>
  </div>

  <ul class="nav nav-tabs mb-3">
    <li class="nav-item">
      <a class="nav-link" :class="{ active: tab === 'plan' }" href="#" @click.prevent="tab = 'plan'">{{ t('workouts.tabs.plan') }}</a>
    </li>
    <li class="nav-item">
      <a class="nav-link" :class="{ active: tab === 'history' }" href="#" @click.prevent="tab = 'history'">{{ t('workouts.tabs.history') }}</a>
    </li>
    <li class="nav-item">
      <a class="nav-link" :class="{ active: tab === 'library' }" href="#" @click.prevent="tab = 'library'">{{ t('workouts.tabs.library') }}</a>
    </li>
  </ul>

  <template v-if="tab === 'plan'">
    <div v-if="!plans.length" class="alert alert-info">{{ t('workouts.plan.noActive') }}</div>
    <div v-for="p in plans" :key="p.id" class="card mb-3">
      <div class="card-header d-flex justify-content-between align-items-center">
        <div class="d-flex align-items-center gap-2">
          <span class="fw-bold">{{ p.workoutPlanName }}</span>
          <span v-if="isActivePlan(p)" class="badge bg-success">{{ t('common.active') }}</span>
          <span v-else class="badge bg-secondary">{{ t('common.inactive') }}</span>
        </div>
        <small class="text-muted">
          {{ new Date(p.since).toLocaleDateString() }} - {{ p.until ? new Date(p.until).toLocaleDateString() : t('common.ongoing') }}
        </small>
      </div>
      <div class="card-body">
        <p v-if="p.workoutPlanDesc" class="text-muted small mb-3">{{ p.workoutPlanDesc }}</p>
        <p v-if="!p.workouts.length" class="text-muted small mb-0">{{ t('workouts.plan.noWorkouts') }}</p>
        <div v-for="w in p.workouts" :key="w.id" class="mb-3">
          <h6 class="fw-bold mb-2">{{ w.workoutName }}</h6>
          <div v-for="ex in w.exercises" :key="ex.id" class="d-flex justify-content-between align-items-center py-2" style="border-bottom:1px solid var(--gray-100)">
            <div>
              <span class="fw-medium">{{ ex.exerciseName }}</span>
              <small class="text-muted ms-1">({{ ex.exerciseType }})</small>
            </div>
            <span class="badge" style="background:var(--gray-100);color:var(--gray-600)">{{ ex.sets }} x {{ ex.reps }} @ {{ ex.weight }} kg</span>
          </div>
        </div>
      </div>
    </div>
  </template>

  <template v-else-if="tab === 'history'">
    <div class="card mb-3">
      <div class="card-body py-2">
        <form @submit.prevent="loadEntries">
          <div class="row g-2 align-items-end">
            <div class="col-md-4">
              <label class="form-label small mb-1">{{ t('common.search') }}</label>
              <input v-model="search" type="text" class="form-control form-control-sm" :placeholder="t('workouts.history.searchPlaceholder')" />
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
              <button type="submit" class="btn btn-dark btn-sm flex-grow-1">{{ t('common.filter') }}</button>
              <button type="button" class="btn btn-outline-secondary btn-sm" @click="clearFilters">{{ t('common.clear') }}</button>
            </div>
          </div>
        </form>
      </div>
    </div>

    <div v-if="!entries.length" class="alert alert-info">{{ t('workouts.history.noEntries') }}</div>
    <div v-else class="card">
      <div class="list-group list-group-flush">
        <div v-for="e in entries" :key="e.id" class="list-group-item" style="cursor:pointer" @click="expanded[e.id] = !expanded[e.id]">
          <div class="d-flex justify-content-between align-items-center">
            <div class="d-flex align-items-center gap-2">
              <svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" :style="{ transform: expanded[e.id] ? 'rotate(90deg)' : 'none', transition: 'transform .2s' }"><path d="m9 18 6-6-6-6"/></svg>
              <h6 class="mb-0 fw-bold">{{ e.workoutName }}</h6>
              <small v-if="e.sets?.length" class="text-muted">{{ t('workouts.history.exerciseCount', { n: e.sets.length }) }}</small>
            </div>
            <div class="d-flex align-items-center gap-2">
              <small class="text-muted">{{ new Date(e.since).toLocaleString() }}</small>
              <button type="button" class="btn btn-sm btn-outline-secondary py-0 px-1" :title="t('common.edit')" @click.stop="openEditModal(e)">
                <svg xmlns="http://www.w3.org/2000/svg" width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M17 3a2.85 2.83 0 1 1 4 4L7.5 20.5 2 22l1.5-5.5Z"/></svg>
              </button>
              <button type="button" class="btn btn-sm btn-outline-danger py-0 px-1" :title="t('common.delete')" @click.stop="deleteEntry(e.id)">
                <svg xmlns="http://www.w3.org/2000/svg" width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M3 6h18"/><path d="M19 6v14c0 1-1 2-2 2H7c-1 0-2-1-2-2V6"/><path d="M8 6V4c0-1 1-2 2-2h4c1 0 2 1 2 2v2"/></svg>
              </button>
            </div>
          </div>
          <small v-if="e.notes" class="text-muted d-block mt-1">{{ e.notes }}</small>
          <div v-for="fb in e.feedbacks ?? []" :key="fb.id" class="ft-feedback-badge">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15a2 2 0 0 1-2 2H7l-4 4V5a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2z"/></svg>
            <span><strong>{{ fb.coachName ?? t('workouts.coach') }}:</strong> {{ fb.feedbackContent }}</span>
          </div>
          <div v-if="expanded[e.id]" style="margin-top:.5rem;padding-top:.5rem;border-top:1px solid #f0f0f0">
            <table v-if="e.sets?.length" class="table table-sm mb-0" style="font-size:.8125rem">
              <thead><tr><th>{{ t('workouts.table.exercise') }}</th><th>{{ t('workouts.table.sets') }}</th><th>{{ t('workouts.table.reps') }}</th><th>{{ t('workouts.table.weight') }}</th></tr></thead>
              <tbody>
                <tr v-for="s in e.sets" :key="s.id ?? s.exerciseId">
                  <td class="fw-medium">{{ s.exerciseName }}</td>
                  <td>{{ s.sets }}</td>
                  <td>{{ s.reps }}</td>
                  <td>{{ s.weight }} {{ s.valueUnit || 'kg' }}</td>
                </tr>
              </tbody>
            </table>
            <small v-else class="text-muted">{{ t('workouts.history.noExercises') }}</small>
          </div>
        </div>
      </div>
    </div>
  </template>

  <template v-else-if="tab === 'library'">
    <div class="card mb-3">
      <div class="card-body py-2">
        <div class="row g-2 align-items-end">
          <div class="col-md-6">
            <input v-model="librarySearch" type="text" class="form-control form-control-sm" :placeholder="t('workouts.library.searchPlaceholder')" />
          </div>
          <div class="col-md-4">
            <select v-model="libraryType" class="form-select form-select-sm">
              <option value="">{{ t('workouts.library.allTypes') }}</option>
              <option v-for="ty in exerciseTypes" :key="ty" :value="ty">{{ ty }}</option>
            </select>
          </div>
        </div>
      </div>
    </div>

    <div class="row g-3">
      <div v-for="[type, list] in filteredLibrary" :key="type" class="col-md-4">
        <div class="card">
          <div class="card-header fw-bold">{{ type }}</div>
          <ul class="list-group list-group-flush">
            <li v-for="ex in list" :key="ex.id" class="list-group-item">
              <div class="fw-medium">{{ ex.exerciseName }}</div>
              <div v-if="ex.exerciseDesc" class="exercise-desc">{{ ex.exerciseDesc }}</div>
              <div class="exercise-muscles">
                <span class="ft-muscle-tag">{{ ex.exerciseType ?? t('workouts.library.general') }}</span>
              </div>
            </li>
          </ul>
        </div>
      </div>
    </div>
  </template>

  <div v-if="modal?.open" class="modal-backdrop-custom" @click.self="modal = null">
    <div class="modal-dialog modal-lg">
      <div class="modal-content">
        <div class="modal-header">
          <h5 class="modal-title">{{ modal.editingId ? t('workouts.edit') : t('workouts.log') }}</h5>
          <button type="button" class="btn-close" @click="modal = null"></button>
        </div>
        <div class="modal-body">
          <div v-if="error" class="alert alert-danger py-2">{{ error }}</div>

          <div v-if="!modal.editingId && recentWorkouts.length" class="mb-3">
            <label class="form-label">{{ t('workouts.modal.recent') }}</label>
            <div class="d-flex flex-wrap gap-2">
              <button v-for="rw in recentWorkouts" :key="rw.id" type="button" class="ft-quick-btn" @click="applyRecent(rw.id)">
                <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 8v4l3 3"/><circle cx="12" cy="12" r="10"/></svg>
                {{ rw.name }} <small class="text-muted">({{ rw.date }})</small>
              </button>
            </div>
          </div>

          <div class="mb-3">
            <label class="form-label">{{ t('workouts.modal.prefillLabel') }}</label>
            <select v-model="modal.workoutId" class="form-select" @change="prefillFromWorkout">
              <option value="">{{ t('workouts.modal.prefillOption') }}</option>
              <option v-for="w in allWorkoutOptions" :key="w.id" :value="w.id">{{ w.name }}</option>
            </select>
            <div class="form-text">{{ t('workouts.modal.prefillHint') }}</div>
          </div>

          <div class="mb-3">
            <label class="form-label">{{ t('workouts.modal.workoutName') }}</label>
            <input v-model="modal.workoutName" type="text" class="form-control" :placeholder="t('workouts.modal.workoutNamePlaceholder')" />
            <div class="form-text">{{ t('workouts.modal.workoutNameHint') }}</div>
          </div>

          <div class="mb-3">
            <label class="form-label">{{ t('common.date') }}</label>
            <input v-model="modal.since" type="date" class="form-control" />
          </div>

          <div class="d-flex justify-content-between align-items-center mb-2">
            <label class="form-label mb-0 fw-bold">{{ t('workouts.modal.exercises') }}</label>
            <button type="button" class="btn btn-outline-dark btn-sm" @click="openPicker">
              <svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:.25rem;vertical-align:-1px"><path d="M5 12h14"/><path d="M12 5v14"/></svg>
              {{ t('workouts.modal.addExercise') }}
            </button>
          </div>

          <div v-if="!modal.sets.length" class="alert alert-info py-2 small">{{ t('workouts.modal.noExercises') }}</div>
          <div v-for="(s, i) in modal.sets" :key="i" class="card mb-2">
            <div class="card-body py-3">
              <div class="d-flex justify-content-between align-items-center mb-2">
                <strong>{{ s.exerciseName }}</strong>
                <button type="button" class="btn btn-sm btn-outline-danger" @click="removeSet(i)">
                  <svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M18 6 6 18"/><path d="m6 6 12 12"/></svg>
                </button>
              </div>
              <div class="row g-2">
                <div class="col-4"><label class="form-label small">{{ t('workouts.modal.sets') }}</label><input v-model.number="s.sets" type="number" min="1" class="form-control form-control-sm" /></div>
                <div class="col-4"><label class="form-label small">{{ t('workouts.modal.reps') }}</label><input v-model.number="s.reps" type="number" min="1" class="form-control form-control-sm" /></div>
                <div class="col-4"><label class="form-label small">{{ t('workouts.modal.weightKg') }}</label><input v-model.number="s.weight" type="number" min="0" step="0.5" class="form-control form-control-sm" /></div>
              </div>
            </div>
          </div>

          <div class="mb-3 mt-3">
            <label class="form-label">{{ t('common.notes') }}</label>
            <textarea v-model="modal.notes" class="form-control" rows="2" :placeholder="t('workouts.modal.notesPlaceholder')"></textarea>
          </div>
        </div>
        <div class="modal-footer">
          <button type="button" class="btn btn-outline-secondary" @click="modal = null">{{ t('common.cancel') }}</button>
          <button type="button" class="btn btn-dark" :disabled="saving" @click="save">{{ saving ? t('common.saving') : t('workouts.save') }}</button>
        </div>
      </div>
    </div>
  </div>

  <div v-if="pickerOpen" class="modal-backdrop-custom" style="z-index:1060" @click.self="pickerOpen = false">
    <div class="modal-dialog" style="max-width:500px">
      <div class="modal-content">
        <div class="modal-header">
          <h5 class="modal-title">{{ t('workouts.modal.addExercise') }}</h5>
          <button type="button" class="btn-close" @click="pickerOpen = false"></button>
        </div>
        <div class="modal-body" style="padding:1rem">
          <input v-model="pickerSearch" type="text" class="form-control form-control-sm mb-2" :placeholder="t('workouts.library.searchPlaceholder')" />
          <select v-model="pickerType" class="form-select form-select-sm mb-2">
            <option value="">{{ t('workouts.library.allTypes') }}</option>
            <option v-for="ty in exerciseTypes" :key="ty" :value="ty">{{ ty }}</option>
          </select>
          <div v-if="!pickerFiltered.length" class="text-muted small p-2">{{ t('workouts.history.noEntries') }}</div>
          <div v-else style="max-height:50vh;overflow-y:auto">
            <div v-for="ex in pickerFiltered" :key="ex.id" class="d-flex justify-content-between align-items-center px-2 py-2" style="border-bottom:1px solid #f0f0f0">
              <div>
                <span class="fw-medium">{{ ex.exerciseName }}</span>
                <small class="text-muted ms-1">({{ ex.exerciseType }})</small>
              </div>
              <button type="button" class="btn btn-sm btn-outline-dark" @click="pickExercise(ex)">{{ t('common.add') }}</button>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.modal-backdrop-custom {
  position: fixed;
  inset: 0;
  background: rgba(0, 0, 0, 0.5);
  z-index: 1050;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 1rem;
}
.modal-backdrop-custom .modal-dialog { margin: 0; max-width: 800px; width: 100%; max-height: 90vh; display: flex; }
.modal-backdrop-custom .modal-content { max-height: 90vh; display: flex; flex-direction: column; width: 100%; }
.modal-backdrop-custom .modal-body { overflow-y: auto; }
.exercise-desc { font-size: .8125rem; color: var(--gray-500); margin-top: .25rem; }
.exercise-muscles { margin-top: .375rem; }
</style>
