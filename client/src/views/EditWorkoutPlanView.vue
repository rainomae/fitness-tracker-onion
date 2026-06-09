<script setup lang="ts">
import { computed, onMounted, ref } from 'vue';
import { RouterLink, useRoute, useRouter } from 'vue-router';
import { useI18n } from 'vue-i18n';
import api from '../services/api';

const { t } = useI18n();

interface Exercise { id: string; exerciseName: string; exerciseType?: string | null; }
interface Trainee { firstName: string; lastName: string; }
const trainee = ref<Trainee | null>(null);
interface ExerciseInWorkoutForm { exerciseId: string; sets: number; reps: number; weight: number; }
interface WorkoutForm { workoutName: string; workoutDesc: string; exercises: ExerciseInWorkoutForm[]; }

const route = useRoute();
const router = useRouter();

const planId = computed(() => (route.path.startsWith('/coach/workout-plan/') ? (route.params.id as string) : null));
const traineeIdFromRoute = computed(() => (route.path.startsWith('/coach/trainee/') ? (route.params.id as string) : null));

const traineeId = ref<string>('');
const planName = ref('');
const planDesc = ref('');
const since = ref(new Date().toISOString().slice(0, 10));
const until = ref('');
const workouts = ref<WorkoutForm[]>([{ workoutName: '', workoutDesc: '', exercises: [] }]);

const exercises = ref<Exercise[]>([]);
const error = ref('');
const saving = ref(false);

const pickerOpen = ref(false);
const pickerSearch = ref('');
const pickerType = ref('');
const pickerTargetWorkout = ref<WorkoutForm | null>(null);

const exerciseTypes = computed(() =>
  [...new Set(exercises.value.map(e => e.exerciseType ?? 'Other'))].sort()
);
const pickerFiltered = computed(() => {
  const q = pickerSearch.value.toLowerCase();
  return exercises.value.filter(ex => {
    if (q && !ex.exerciseName.toLowerCase().includes(q)) return false;
    if (pickerType.value && (ex.exerciseType ?? '') !== pickerType.value) return false;
    return true;
  });
});

function openPicker(w: WorkoutForm) {
  pickerTargetWorkout.value = w;
  pickerSearch.value = '';
  pickerType.value = '';
  pickerOpen.value = true;
}
function pickExercise(ex: Exercise) {
  if (!pickerTargetWorkout.value) return;
  pickerTargetWorkout.value.exercises.push({ exerciseId: ex.id, sets: 3, reps: 10, weight: 0 });
  pickerOpen.value = false;
}
function exerciseNameOf(id: string) {
  return exercises.value.find(e => e.id === id)?.exerciseName ?? '';
}

async function loadExercises() {
  const res = await api.get<Exercise[]>('/api/v1.0/Exercises');
  exercises.value = res.data;
}

async function loadExisting() {
  if (!planId.value) return;
  const res = await api.get<any>(`/api/v1.0/WorkoutPlans/${planId.value}`);
  const p = res.data;
  traineeId.value = p.userId;
  planName.value = p.workoutPlanName;
  planDesc.value = p.workoutPlanDesc ?? '';
  since.value = p.since.slice(0, 10);
  until.value = p.until ? p.until.slice(0, 10) : '';
  workouts.value = (p.workouts ?? []).map((w: any) => ({
    workoutName: w.workoutName,
    workoutDesc: w.workoutDesc ?? '',
    exercises: (w.exercises ?? []).map((e: any) => ({
      exerciseId: e.exerciseId,
      sets: e.sets,
      reps: e.reps,
      weight: Number(e.weight)
    }))
  }));
  if (!workouts.value.length) workouts.value = [{ workoutName: '', workoutDesc: '', exercises: [] }];
}

function addWorkout() {
  workouts.value.push({ workoutName: '', workoutDesc: '', exercises: [] });
}

function removeWorkout(i: number) {
  workouts.value.splice(i, 1);
  if (!workouts.value.length) workouts.value.push({ workoutName: '', workoutDesc: '', exercises: [] });
}

function removeExercise(w: WorkoutForm, i: number) {
  w.exercises.splice(i, 1);
}

async function save() {
  error.value = '';
  saving.value = true;
  try {
    const payload = {
      traineeId: traineeId.value,
      planName: planName.value,
      planDescription: planDesc.value || null,
      since: new Date(since.value).toISOString(),
      until: until.value ? new Date(until.value).toISOString() : null,
      workouts: workouts.value
        .filter(w => w.workoutName.trim())
        .map(w => ({
          workoutName: w.workoutName,
          workoutDesc: w.workoutDesc || null,
          exercises: w.exercises.filter(e => e.exerciseId)
        }))
    };
    if (planId.value) {
      await api.put(`/api/v1.0/WorkoutPlans/${planId.value}`, payload);
    } else {
      await api.post('/api/v1.0/WorkoutPlans', payload);
    }
    router.push(`/coach/trainee/${traineeId.value}`);
  } catch (e: any) {
    error.value = e.response?.data?.error ?? t('editPlan.failedToSave');
  } finally {
    saving.value = false;
  }
}

async function loadTrainee() {
  if (!traineeId.value) return;
  try {
    const t = await api.get(`/api/v1.0/Coach/trainees/${traineeId.value}/overview`);
    trainee.value = { firstName: t.data.firstName, lastName: t.data.lastName };
  } catch { /* optional */ }
}

onMounted(async () => {
  await loadExercises();
  if (planId.value) {
    await loadExisting();
  } else if (traineeIdFromRoute.value) {
    traineeId.value = traineeIdFromRoute.value;
  }
  await loadTrainee();
});
</script>

<template>
  <div v-if="traineeId" class="mb-4">
    <RouterLink :to="`/coach/trainee/${traineeId}`" class="text-decoration-none d-inline-flex align-items-center gap-1" style="font-size:.8125rem">
      <svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m12 19-7-7 7-7"/><path d="M19 12H5"/></svg>
      {{ trainee ? t('editPlan.backToFor', { name: `${trainee.firstName} ${trainee.lastName}` }) : t('editPlan.backToTrainee') }}
    </RouterLink>
  </div>

  <div class="ft-page-header">
    <div>
      <h2>{{ planId ? t('editWorkoutPlan.edit') : t('editWorkoutPlan.create') }}</h2>
      <p v-if="trainee">{{ t('editPlan.forTrainee', { name: `${trainee.firstName} ${trainee.lastName}` }) }}</p>
      <p v-else>{{ t('editWorkoutPlan.subtitle') }}</p>
    </div>
  </div>

  <form @submit.prevent="save">
    <div v-if="error" class="alert alert-danger py-2">{{ error }}</div>

    <div class="card mb-3">
      <div class="card-header">{{ t('editPlan.planDetails') }}</div>
      <div class="card-body">
        <div class="mb-3">
          <label class="form-label">{{ t('editPlan.name') }}</label>
          <input v-model="planName" class="form-control" required />
        </div>
        <div class="mb-3">
          <label class="form-label">{{ t('editPlan.description') }}</label>
          <input v-model="planDesc" class="form-control" />
        </div>
        <div class="row g-2">
          <div class="col-md-6 mb-3">
            <label class="form-label">{{ t('editPlan.since') }}</label>
            <input v-model="since" type="date" class="form-control" required />
          </div>
          <div class="col-md-6 mb-3">
            <label class="form-label">{{ t('editPlan.until') }}</label>
            <input v-model="until" type="date" class="form-control" />
          </div>
        </div>
      </div>
    </div>

    <div class="d-flex justify-content-between align-items-center mb-3">
      <h5 class="mb-0">{{ t('editWorkoutPlan.workouts') }}</h5>
      <button type="button" class="btn btn-outline-dark btn-sm" @click="addWorkout">
        <svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:.25rem;vertical-align:-1px"><path d="M5 12h14"/><path d="M12 5v14"/></svg>
        {{ t('editWorkoutPlan.addWorkout') }}
      </button>
    </div>

    <div v-for="(w, i) in workouts" :key="i" class="card mb-3">
      <div class="card-header d-flex justify-content-between align-items-center">
        <input v-model="w.workoutName" type="text" class="form-control form-control-sm fw-bold" style="max-width:300px" :placeholder="t('editWorkoutPlan.workoutNamePlaceholder')" required />
        <div class="d-flex gap-2">
          <button type="button" class="btn btn-outline-dark btn-sm" @click="openPicker(w)">{{ t('editWorkoutPlan.addExercise') }}</button>
          <button type="button" class="btn btn-outline-danger btn-sm" @click="removeWorkout(i)">{{ t('editWorkoutPlan.remove') }}</button>
        </div>
      </div>
      <div class="card-body">
        <input v-model="w.workoutDesc" type="text" class="form-control form-control-sm mb-3" :placeholder="t('editPlan.descriptionPlaceholder')" />

        <div v-if="!w.exercises.length" class="text-muted small text-center py-2">{{ t('editWorkoutPlan.noExercisesInWorkout') }}</div>
        <div v-for="(ex, j) in w.exercises" :key="j" class="card mb-2">
          <div class="card-body py-2">
            <div class="d-flex justify-content-between align-items-center mb-2">
              <span class="fw-medium small">{{ exerciseNameOf(ex.exerciseId) }}</span>
              <button type="button" class="btn btn-sm btn-outline-danger py-0 px-1" @click="removeExercise(w, j)">
                <svg xmlns="http://www.w3.org/2000/svg" width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M18 6 6 18"/><path d="m6 6 12 12"/></svg>
              </button>
            </div>
            <div class="row g-2">
              <div class="col-4"><input v-model.number="ex.sets" type="number" class="form-control form-control-sm" min="1" :placeholder="t('editWorkoutPlan.sets')" /></div>
              <div class="col-4"><input v-model.number="ex.reps" type="number" class="form-control form-control-sm" min="1" :placeholder="t('editWorkoutPlan.reps')" /></div>
              <div class="col-4"><input v-model.number="ex.weight" type="number" step="0.5" min="0" class="form-control form-control-sm" :placeholder="t('editWorkoutPlan.weightKg')" /></div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div v-if="!workouts.length" class="alert alert-info py-2 small">{{ t('editWorkoutPlan.noWorkouts') }}</div>

    <div class="d-flex gap-2 mt-3">
      <button type="submit" class="btn btn-dark" :disabled="saving">{{ saving ? t('editPlan.saving') : (planId ? t('editWorkoutPlan.save') : t('editWorkoutPlan.createBtn')) }}</button>
    </div>
  </form>

  <div v-if="pickerOpen" class="modal-backdrop-custom" @click.self="pickerOpen = false">
    <div class="modal-dialog" style="max-width:500px">
      <div class="modal-content">
        <div class="modal-header">
          <h5 class="modal-title">{{ t('editWorkoutPlan.pickerTitle') }}</h5>
          <button type="button" class="btn-close" @click="pickerOpen = false"></button>
        </div>
        <div class="modal-body" style="padding:1rem">
          <input v-model="pickerSearch" type="text" class="form-control form-control-sm mb-2" :placeholder="t('editWorkoutPlan.pickerSearch')" />
          <select v-model="pickerType" class="form-select form-select-sm mb-2">
            <option value="">{{ t('editWorkoutPlan.pickerAllTypes') }}</option>
            <option v-for="ty in exerciseTypes" :key="ty" :value="ty">{{ ty }}</option>
          </select>
          <div v-if="!pickerFiltered.length" class="text-muted small p-2">{{ t('editWorkoutPlan.pickerNoneFound') }}</div>
          <div v-else style="max-height:50vh;overflow-y:auto">
            <div v-for="ex in pickerFiltered" :key="ex.id" class="d-flex justify-content-between align-items-center px-2 py-2" style="border-bottom:1px solid #f0f0f0">
              <div>
                <span class="fw-medium">{{ ex.exerciseName }}</span>
                <small class="text-muted ms-1">({{ ex.exerciseType }})</small>
              </div>
              <button type="button" class="btn btn-sm btn-outline-dark" @click="pickExercise(ex)">{{ t('editWorkoutPlan.add') }}</button>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
