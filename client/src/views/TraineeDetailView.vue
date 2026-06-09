<script setup lang="ts">
import { onMounted, ref } from 'vue';
import { RouterLink, useRoute } from 'vue-router';
import { useI18n } from 'vue-i18n';
import api from '../services/api';

const { t } = useI18n();

interface WorkoutEntry { id: string; workoutId: string; workoutName?: string; since: string; notes?: string; }
interface HealthEntry {
  id: string; since: string;
  bodyWeightKg?: number | null; hoursOfSleep?: number | null;
  restingHeartRate?: number | null; feelingOrGoal?: string | null;
}
interface Goal { id: string; goalName: string; goalCurrentAmount: number; goalTargetAmount: number; deadline: string; }
interface WorkoutPlan { id: string; workoutPlanName: string; since: string; until?: string | null; }
interface MealPlan { id: string; mealPlanName: string; since: string; until?: string | null; dailyKcalTarget?: number | null; }
interface Overview {
  traineeId: string;
  firstName: string;
  lastName: string;
  email: string;
  recentWorkouts: WorkoutEntry[];
  recentHealth: HealthEntry[];
  openGoals: Goal[];
  workoutPlans: WorkoutPlan[];
  mealPlans: MealPlan[];
}

const route = useRoute();
const id = route.params.id as string;
const overview = ref<Overview | null>(null);
const loading = ref(true);
const error = ref('');
const feedbackDrafts = ref<Record<string, string>>({});
const feedbackBusy = ref<Record<string, boolean>>({});
const notifications = ref<{ id: number; type: 'success' | 'danger'; msg: string }[]>([]);

async function load() {
  loading.value = true; error.value = '';
  try {
    const res = await api.get<Overview>(`/api/v1.0/Coach/trainees/${id}/overview`);
    overview.value = res.data;
  } catch (e: any) {
    error.value = e.response?.status === 403
      ? t('traineeDetail.notConnected')
      : (e.response?.data?.error ?? t('traineeDetail.failedToLoad'));
  } finally {
    loading.value = false;
  }
}

function notify(type: 'success' | 'danger', msg: string) {
  const id = Date.now();
  notifications.value.push({ id, type, msg });
  setTimeout(() => { notifications.value = notifications.value.filter(n => n.id !== id); }, 3000);
}

function initials(first: string, last: string) {
  return `${first?.[0] ?? ''}${last?.[0] ?? ''}`.toUpperCase();
}

function isActive(p: { since: string; until?: string | null }) {
  const now = Date.now();
  return new Date(p.since).getTime() <= now && (!p.until || new Date(p.until).getTime() >= now);
}

function pct(g: Goal) {
  if (g.goalTargetAmount <= 0) return 0;
  return Math.min(100, Math.floor((g.goalCurrentAmount / g.goalTargetAmount) * 100));
}

async function sendFeedback(w: WorkoutEntry) {
  const content = (feedbackDrafts.value[w.id] ?? '').trim();
  if (!content) return;
  feedbackBusy.value[w.id] = true;
  try {
    await api.post('/api/v1.0/Feedbacks', {
      userId: id,
      coachId: '00000000-0000-0000-0000-000000000000',
      workoutEntryId: w.id,
      feedbackContent: content,
      feedbackTime: new Date().toISOString()
    });
    feedbackDrafts.value[w.id] = '';
    notify('success', t('traineeDetail.feedbackSent'));
  } catch (e: any) {
    notify('danger', e.response?.data?.error ?? t('traineeDetail.feedbackFailed'));
  } finally {
    feedbackBusy.value[w.id] = false;
  }
}

async function deleteWorkoutPlan(p: WorkoutPlan) {
  if (!confirm(t('traineeDetail.confirmDeleteWorkoutPlan'))) return;
  await api.delete(`/api/v1.0/WorkoutPlans/${p.id}`);
  await load();
}

async function deleteMealPlan(p: MealPlan) {
  if (!confirm(t('traineeDetail.confirmDeleteMealPlan'))) return;
  await api.delete(`/api/v1.0/MealPlans/${p.id}`);
  await load();
}

onMounted(load);
</script>

<template>
  <div class="mb-4">
    <RouterLink to="/coach" class="text-decoration-none d-inline-flex align-items-center gap-1" style="font-size:.8125rem">
      <svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m12 19-7-7 7-7"/><path d="M19 12H5"/></svg>
      {{ t('traineeDetail.backToTrainees') }}
    </RouterLink>
  </div>

  <div v-if="error" class="alert alert-danger">{{ error }}</div>
  <div v-if="loading" class="text-muted">{{ t('traineeDetail.loading') }}</div>

  <template v-else-if="overview">
    <div class="ft-page-header">
      <div class="d-flex align-items-center gap-3">
        <div class="ft-user-avatar" style="width:48px;height:48px;font-size:1rem">{{ initials(overview.firstName, overview.lastName) }}</div>
        <div>
          <h2 class="mb-0">{{ overview.firstName }} {{ overview.lastName }}</h2>
          <p class="mb-0">{{ overview.email }}</p>
        </div>
      </div>
      <div class="d-flex gap-2">
        <RouterLink :to="`/coach/trainee/${id}/workout-plan/new`" class="btn btn-dark">
          <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:.375rem;vertical-align:-2px"><path d="M5 12h14"/><path d="M12 5v14"/></svg>
          {{ t('traineeDetail.workoutPlan') }}
        </RouterLink>
        <RouterLink :to="`/coach/trainee/${id}/meal-plan/new`" class="btn btn-outline-dark">
          <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:.375rem;vertical-align:-2px"><path d="M5 12h14"/><path d="M12 5v14"/></svg>
          {{ t('traineeDetail.mealPlan') }}
        </RouterLink>
      </div>
    </div>

    <div class="row g-3 mb-3">
      <div class="col-md-6">
        <div class="card">
          <div class="card-header d-flex justify-content-between align-items-center">
            <span>{{ t('traineeDetail.workoutPlans') }}</span>
            <RouterLink :to="`/coach/trainee/${id}/workout-plan/new`" class="btn btn-dark btn-sm">{{ t('traineeDetail.newBtn') }}</RouterLink>
          </div>
          <div class="list-group list-group-flush">
            <div v-if="!overview.workoutPlans.length" class="list-group-item text-muted text-center py-3">{{ t('traineeDetail.noWorkoutPlans') }}</div>
            <div v-for="wp in overview.workoutPlans" :key="wp.id" class="list-group-item">
              <div class="d-flex justify-content-between align-items-center">
                <div>
                  <RouterLink :to="`/coach/workout-plan/${wp.id}`" class="fw-medium text-decoration-none">{{ wp.workoutPlanName }}</RouterLink>
                  <span v-if="isActive(wp)" class="badge bg-success ms-1">{{ t('traineeDetail.active') }}</span>
                </div>
                <div class="d-flex gap-1">
                  <RouterLink :to="`/coach/workout-plan/${wp.id}/edit`" class="btn btn-sm btn-outline-secondary py-0 px-1" :title="t('traineeDetail.edit')">
                    <svg xmlns="http://www.w3.org/2000/svg" width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M17 3a2.85 2.83 0 1 1 4 4L7.5 20.5 2 22l1.5-5.5Z"/></svg>
                  </RouterLink>
                  <button type="button" class="btn btn-sm btn-outline-danger py-0 px-1" :title="t('traineeDetail.delete')" @click="deleteWorkoutPlan(wp)">
                    <svg xmlns="http://www.w3.org/2000/svg" width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M3 6h18"/><path d="M19 6v14c0 1-1 2-2 2H7c-1 0-2-1-2-2V6"/><path d="M8 6V4c0-1 1-2 2-2h4c1 0 2 1 2 2v2"/></svg>
                  </button>
                </div>
              </div>
              <small class="text-muted">{{ new Date(wp.since).toLocaleDateString() }} - {{ wp.until ? new Date(wp.until).toLocaleDateString() : t('traineeDetail.ongoing') }}</small>
            </div>
          </div>
        </div>
      </div>
      <div class="col-md-6">
        <div class="card">
          <div class="card-header d-flex justify-content-between align-items-center">
            <span>{{ t('traineeDetail.mealPlans') }}</span>
            <RouterLink :to="`/coach/trainee/${id}/meal-plan/new`" class="btn btn-outline-dark btn-sm">{{ t('traineeDetail.newBtn') }}</RouterLink>
          </div>
          <div class="list-group list-group-flush">
            <div v-if="!overview.mealPlans.length" class="list-group-item text-muted text-center py-3">{{ t('traineeDetail.noMealPlans') }}</div>
            <div v-for="mp in overview.mealPlans" :key="mp.id" class="list-group-item">
              <div class="d-flex justify-content-between align-items-center">
                <div>
                  <RouterLink :to="`/coach/meal-plan/${mp.id}`" class="fw-medium text-decoration-none">{{ mp.mealPlanName }}</RouterLink>
                  <span v-if="isActive(mp)" class="badge bg-success ms-1">{{ t('traineeDetail.active') }}</span>
                </div>
                <div class="d-flex gap-1">
                  <RouterLink :to="`/coach/meal-plan/${mp.id}/edit`" class="btn btn-sm btn-outline-secondary py-0 px-1" :title="t('traineeDetail.edit')">
                    <svg xmlns="http://www.w3.org/2000/svg" width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M17 3a2.85 2.83 0 1 1 4 4L7.5 20.5 2 22l1.5-5.5Z"/></svg>
                  </RouterLink>
                  <button type="button" class="btn btn-sm btn-outline-danger py-0 px-1" :title="t('traineeDetail.delete')" @click="deleteMealPlan(mp)">
                    <svg xmlns="http://www.w3.org/2000/svg" width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M3 6h18"/><path d="M19 6v14c0 1-1 2-2 2H7c-1 0-2-1-2-2V6"/><path d="M8 6V4c0-1 1-2 2-2h4c1 0 2 1 2 2v2"/></svg>
                  </button>
                </div>
              </div>
              <small class="text-muted">{{ new Date(mp.since).toLocaleDateString() }} - {{ mp.until ? new Date(mp.until).toLocaleDateString() : t('traineeDetail.ongoing') }}</small>
              <small v-if="mp.dailyKcalTarget" class="text-muted ms-2">{{ mp.dailyKcalTarget }} {{ t('traineeDetail.kcal') }}</small>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div class="row g-3">
      <div class="col-md-6">
        <div class="card mb-3">
          <div class="card-header">{{ t('traineeDetail.recentWorkouts') }}</div>
          <div class="list-group list-group-flush">
            <div v-if="!overview.recentWorkouts.length" class="list-group-item text-muted text-center py-3">{{ t('traineeDetail.noWorkoutLogs') }}</div>
            <div v-for="w in overview.recentWorkouts" :key="w.id" class="list-group-item">
              <div class="d-flex justify-content-between">
                <span class="fw-medium">{{ w.workoutName }}</span>
                <small class="text-muted">{{ new Date(w.since).toLocaleDateString() }}</small>
              </div>
              <small v-if="w.notes" class="text-muted">{{ w.notes }}</small>
              <form @submit.prevent="sendFeedback(w)" class="mt-2 d-flex gap-2">
                <input v-model="feedbackDrafts[w.id]" type="text" class="form-control form-control-sm" :placeholder="t('traineeDetail.feedbackPlaceholder')" required />
                <button type="submit" class="btn btn-sm btn-dark" :disabled="feedbackBusy[w.id]">{{ feedbackBusy[w.id] ? '...' : t('traineeDetail.send') }}</button>
              </form>
            </div>
          </div>
        </div>
      </div>
      <div class="col-md-6">
        <div class="card mb-3">
          <div class="card-header">{{ t('traineeDetail.recentHealth') }}</div>
          <div class="table-responsive">
            <table class="table table-sm mb-0">
              <thead><tr><th>{{ t('traineeDetail.date') }}</th><th>{{ t('traineeDetail.weight') }}</th><th>{{ t('traineeDetail.sleep') }}</th><th>{{ t('traineeDetail.hr') }}</th></tr></thead>
              <tbody>
                <tr v-if="!overview.recentHealth.length"><td colspan="4" class="text-muted text-center py-3">{{ t('traineeDetail.noHealthData') }}</td></tr>
                <tr v-for="h in overview.recentHealth" :key="h.id">
                  <td class="fw-medium">{{ new Date(h.since).toLocaleDateString() }}</td>
                  <td>{{ h.bodyWeightKg != null ? h.bodyWeightKg.toFixed(1) : '---' }}</td>
                  <td>{{ h.hoursOfSleep != null ? h.hoursOfSleep.toFixed(1) : '---' }}</td>
                  <td>{{ h.restingHeartRate ?? '---' }}</td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>

        <div class="card">
          <div class="card-header">{{ t('traineeDetail.goals') }}</div>
          <div class="list-group list-group-flush">
            <div v-if="!overview.openGoals.length" class="list-group-item text-muted text-center py-3">{{ t('traineeDetail.noActiveGoals') }}</div>
            <div v-for="g in overview.openGoals" :key="g.id" class="list-group-item">
              <div class="d-flex justify-content-between mb-1">
                <span class="fw-medium">{{ g.goalName }}</span>
                <small class="text-muted">{{ g.goalCurrentAmount }} / {{ g.goalTargetAmount }}</small>
              </div>
              <div class="progress" style="height:4px">
                <div class="progress-bar" :style="{ width: pct(g) + '%' }"></div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div class="ft-toast-container" v-if="notifications.length">
      <div v-for="n in notifications" :key="n.id" class="alert py-2 px-3 mb-2" :class="n.type === 'success' ? 'alert-success' : 'alert-danger'">
        {{ n.msg }}
      </div>
    </div>
  </template>
</template>

<style scoped>
.ft-toast-container { position: fixed; top: 1rem; right: 1rem; z-index: 1080; min-width: 250px; }
</style>
