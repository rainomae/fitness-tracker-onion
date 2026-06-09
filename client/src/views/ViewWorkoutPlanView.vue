<script setup lang="ts">
import { onMounted, ref } from 'vue';
import { RouterLink, useRoute, useRouter } from 'vue-router';
import { useI18n } from 'vue-i18n';
import api from '../services/api';

const { t } = useI18n();

interface ExerciseInWorkout { id: string; exerciseId: string; exerciseName?: string; exerciseType?: string | null; sets: number; reps: number; weight: number; valueUnit?: string | null; }
interface WorkoutInPlan { id: string; workoutName: string; workoutDesc?: string | null; exercises: ExerciseInWorkout[]; }
interface Plan {
  id: string; userId: string; workoutPlanName: string; workoutPlanDesc?: string | null;
  since: string; until?: string | null; workouts: WorkoutInPlan[];
}
interface Trainee { firstName: string; lastName: string; }

const route = useRoute();
const router = useRouter();
const id = route.params.id as string;

const plan = ref<Plan | null>(null);
const trainee = ref<Trainee | null>(null);
const error = ref('');

async function load() {
  try {
    const res = await api.get<Plan>(`/api/v1.0/WorkoutPlans/${id}`);
    plan.value = res.data;
    try {
      const t = await api.get(`/api/v1.0/Coach/trainees/${res.data.userId}/overview`);
      trainee.value = { firstName: t.data.firstName, lastName: t.data.lastName };
    } catch { /* trainee name optional */ }
  } catch (e: any) {
    error.value = e.response?.data?.error ?? t('viewPlan.failedToLoad');
  }
}

async function remove() {
  if (!plan.value) return;
  if (!confirm(t('viewWorkoutPlan.confirmDelete'))) return;
  await api.delete(`/api/v1.0/WorkoutPlans/${id}`);
  router.push(`/coach/trainee/${plan.value.userId}`);
}

function fmt(d: string) { return new Date(d).toLocaleDateString(); }

onMounted(load);
</script>

<template>
  <div v-if="error" class="alert alert-danger">{{ error }}</div>

  <template v-if="plan">
    <div class="mb-4">
      <RouterLink :to="`/coach/trainee/${plan.userId}`" class="text-decoration-none d-inline-flex align-items-center gap-1" style="font-size:.8125rem">
        <svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m12 19-7-7 7-7"/><path d="M19 12H5"/></svg>
        {{ trainee ? t('viewPlan.backToFor', { name: `${trainee.firstName} ${trainee.lastName}` }) : t('viewPlan.backToTrainee') }}
      </RouterLink>
    </div>

    <div class="ft-page-header">
      <div>
        <h2>{{ plan.workoutPlanName }}</h2>
        <p>
          {{ fmt(plan.since) }} - {{ plan.until ? fmt(plan.until) : t('viewPlan.ongoing') }}
          <span v-if="trainee">&middot; {{ t('viewPlan.forTrainee', { name: `${trainee.firstName} ${trainee.lastName}` }) }}</span>
        </p>
      </div>
      <div class="d-flex gap-2">
        <RouterLink :to="`/coach/workout-plan/${id}/edit`" class="btn btn-outline-dark btn-sm">{{ t('viewPlan.edit') }}</RouterLink>
        <button type="button" class="btn btn-outline-danger btn-sm" @click="remove">{{ t('viewPlan.delete') }}</button>
      </div>
    </div>

    <p v-if="plan.workoutPlanDesc" class="text-muted mb-3">{{ plan.workoutPlanDesc }}</p>

    <div v-for="w in plan.workouts" :key="w.id" class="card mb-3">
      <div class="card-header fw-bold">{{ w.workoutName }}</div>
      <div class="card-body p-0">
        <table class="table table-sm mb-0">
          <thead><tr><th>{{ t('viewWorkoutPlan.exercise') }}</th><th>{{ t('viewWorkoutPlan.type') }}</th><th>{{ t('viewWorkoutPlan.sets') }}</th><th>{{ t('viewWorkoutPlan.reps') }}</th><th>{{ t('viewWorkoutPlan.weight') }}</th></tr></thead>
          <tbody>
            <tr v-for="ex in w.exercises" :key="ex.id">
              <td class="fw-medium">{{ ex.exerciseName }}</td>
              <td class="text-muted">{{ ex.exerciseType }}</td>
              <td>{{ ex.sets }}</td>
              <td>{{ ex.reps }}</td>
              <td>{{ ex.weight }} kg</td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>

    <div v-if="!plan.workouts.length" class="alert alert-info">{{ t('viewWorkoutPlan.noWorkouts') }}</div>
  </template>
</template>
