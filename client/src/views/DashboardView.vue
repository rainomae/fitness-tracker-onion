<script setup lang="ts">
import { onMounted, ref } from 'vue';
import { RouterLink } from 'vue-router';
import { useI18n } from 'vue-i18n';
import api from '../services/api';
import { useAuthStore } from '../stores/auth';

const { t } = useI18n();

interface DashboardDto {
  currentWeightKg: number | null;
  weightGoalKg: number | null;
  lastSleepHours: number | null;
  lastRestingHeartRate: number | null;
  todayCalories: number;
  todayProtein: number;
  dailyCalorieTarget: number | null;
  dailyProteinTarget: number | null;
  activeTrainingPlanName: string | null;
  activeTrainingPlanDesc: string | null;
  activeTrainingPlanCoach: string | null;
  activeTrainingPlanUntil: string | null;
  activeMealPlanName: string | null;
  activeMealPlanDesc: string | null;
  activeMealPlanCoach: string | null;
  activeMealPlanUntil: string | null;
}

const auth = useAuthStore();
const data = ref<DashboardDto | null>(null);

onMounted(async () => {
  const res = await api.get<DashboardDto>('/api/v1.0/Dashboard');
  data.value = res.data;
});

function pct(part: number, total: number | null | undefined) {
  if (!total || total <= 0) return 0;
  return Math.min(100, (part / total) * 100);
}

function fmtDate(s: string | null) {
  return s ? new Date(s).toLocaleDateString() : '';
}
</script>

<template>
  <div class="ft-page-header">
    <div>
      <h2>{{ t('dashboard.greeting', { name: auth.email }) }}</h2>
      <p>{{ t('dashboard.overview') }}</p>
    </div>
  </div>

  <div class="ft-quick-actions mb-4">
    <RouterLink to="/workouts" class="ft-quick-btn">
      <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M5 12h14"/><path d="M12 5v14"/></svg>
      {{ t('dashboard.logWorkout') }}
    </RouterLink>
    <RouterLink to="/nutrition" class="ft-quick-btn">
      <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M5 12h14"/><path d="M12 5v14"/></svg>
      {{ t('dashboard.logMeal') }}
    </RouterLink>
    <RouterLink to="/health" class="ft-quick-btn">
      <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M5 12h14"/><path d="M12 5v14"/></svg>
      {{ t('dashboard.logHealth') }}
    </RouterLink>
    <RouterLink to="/goals" class="ft-quick-btn">
      <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M5 12h14"/><path d="M12 5v14"/></svg>
      {{ t('dashboard.createGoal') }}
    </RouterLink>
  </div>

  <div v-if="!data" class="text-muted">{{ t('common.loading') }}</div>
  <template v-else>
    <div class="row g-3 mb-4">
      <div class="col-md-3 col-sm-6">
        <div class="card ft-stat-card h-100">
          <div class="card-body">
            <div class="d-flex justify-content-between align-items-start">
              <span class="ft-stat-label">{{ t('dashboard.currentWeight') }}</span>
              <div class="ft-stat-icon ft-stat-icon-blue">
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m22 12-4-4v3H3v2h15v3z"/></svg>
              </div>
            </div>
            <div class="ft-stat-value">{{ data.currentWeightKg != null ? data.currentWeightKg.toFixed(1) + ' kg' : '---' }}</div>
            <div v-if="data.weightGoalKg != null" class="ft-stat-sub">{{ t('dashboard.goal') }}: {{ data.weightGoalKg }} kg</div>
          </div>
        </div>
      </div>
      <div class="col-md-3 col-sm-6">
        <div class="card ft-stat-card h-100">
          <div class="card-body">
            <div class="d-flex justify-content-between align-items-start">
              <span class="ft-stat-label">{{ t('dashboard.todaysCalories') }}</span>
              <div class="ft-stat-icon ft-stat-icon-amber">
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M8.5 14.5A2.5 2.5 0 0 0 11 12c0-1.38-.5-2-1-3-1.072-2.143-.224-4.054 2-6 .5 2.5 2 4.9 4 6.5 2 1.6 3 3.5 3 5.5a7 7 0 1 1-14 0c0-1.153.433-2.294 1-3a2.5 2.5 0 0 0 2.5 2.5z"/></svg>
              </div>
            </div>
            <div class="ft-stat-value">{{ data.todayCalories.toFixed(0) }} <small style="font-size:.5em;font-weight:500;color:var(--gray-500)">kcal</small></div>
            <template v-if="data.dailyCalorieTarget">
              <div class="ft-stat-sub">{{ t('dashboard.target') }}: {{ data.dailyCalorieTarget }} kcal</div>
              <div class="progress mt-2" style="height: 4px;">
                <div class="progress-bar" :style="{ width: pct(data.todayCalories, data.dailyCalorieTarget) + '%' }"></div>
              </div>
            </template>
          </div>
        </div>
      </div>
      <div class="col-md-3 col-sm-6">
        <div class="card ft-stat-card h-100">
          <div class="card-body">
            <div class="d-flex justify-content-between align-items-start">
              <span class="ft-stat-label">{{ t('dashboard.todaysProtein') }}</span>
              <div class="ft-stat-icon ft-stat-icon-green">
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M14.4 14.4 9.6 9.6"/><path d="M18.657 21.485a2 2 0 1 1-2.829-2.828l-1.767-1.768a2 2 0 1 1-2.829-2.829l-1.767-1.767a2 2 0 1 1-2.829-2.829L2.879 5.708a2 2 0 0 1 2.828-2.829l3.758 3.758a2 2 0 0 1 2.828 2.828l1.768 1.768a2 2 0 0 1 2.828 2.829l1.768 1.767a2 2 0 0 1 0 2.828z"/></svg>
              </div>
            </div>
            <div class="ft-stat-value">{{ data.todayProtein.toFixed(1) }} <small style="font-size:.5em;font-weight:500;color:var(--gray-500)">g</small></div>
            <template v-if="data.dailyProteinTarget">
              <div class="ft-stat-sub">{{ t('dashboard.target') }}: {{ data.dailyProteinTarget }} g</div>
              <div class="progress mt-2" style="height: 4px;">
                <div class="progress-bar bg-success" :style="{ width: pct(data.todayProtein, data.dailyProteinTarget) + '%' }"></div>
              </div>
            </template>
          </div>
        </div>
      </div>
      <div class="col-md-3 col-sm-6">
        <div class="card ft-stat-card h-100">
          <div class="card-body">
            <div class="d-flex justify-content-between align-items-start">
              <span class="ft-stat-label">{{ t('dashboard.sleepQuality') }}</span>
              <div class="ft-stat-icon ft-stat-icon-red">
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M19 14c1.49-1.46 3-3.21 3-5.5A5.5 5.5 0 0 0 16.5 3c-1.76 0-3 .5-4.5 2-1.5-1.5-2.74-2-4.5-2A5.5 5.5 0 0 0 2 8.5c0 2.3 1.5 4.05 3 5.5l7 7Z"/></svg>
              </div>
            </div>
            <div class="ft-stat-value">{{ data.lastSleepHours != null ? data.lastSleepHours.toFixed(1) + 'h' : '---' }}</div>
            <div v-if="data.lastRestingHeartRate != null" class="ft-stat-sub">{{ t('dashboard.restingHr') }}: {{ data.lastRestingHeartRate }} bpm</div>
          </div>
        </div>
      </div>
    </div>

    <div class="row g-3">
      <div class="col-md-6">
        <div class="card">
          <div class="card-header d-flex justify-content-between align-items-center">
            <span>{{ t('dashboard.activeTrainingPlan') }}</span>
            <RouterLink to="/workouts" class="btn btn-sm btn-dark">{{ t('common.view') }}</RouterLink>
          </div>
          <div class="card-body">
            <template v-if="data.activeTrainingPlanName">
              <h6 class="fw-bold mb-1">{{ data.activeTrainingPlanName }}</h6>
              <p v-if="data.activeTrainingPlanDesc" class="text-muted small mb-2">{{ data.activeTrainingPlanDesc }}</p>
              <div v-if="data.activeTrainingPlanCoach" class="d-flex justify-content-between mb-1">
                <small class="text-muted">{{ t('dashboard.coach') }}</small>
                <small class="fw-medium">{{ data.activeTrainingPlanCoach }}</small>
              </div>
              <div v-if="data.activeTrainingPlanUntil" class="d-flex justify-content-between">
                <small class="text-muted">{{ t('dashboard.until') }}</small>
                <small class="fw-medium">{{ fmtDate(data.activeTrainingPlanUntil) }}</small>
              </div>
            </template>
            <div v-else class="text-center py-3">
              <p class="text-muted mb-2">{{ t('common.noData') }}</p>
              <RouterLink to="/workouts" class="btn btn-sm btn-outline-dark">{{ t('dashboard.browseWorkouts') }}</RouterLink>
            </div>
          </div>
        </div>
      </div>
      <div class="col-md-6">
        <div class="card">
          <div class="card-header d-flex justify-content-between align-items-center">
            <span>{{ t('dashboard.activeMealPlan') }}</span>
            <RouterLink to="/nutrition" class="btn btn-sm btn-dark">{{ t('common.view') }}</RouterLink>
          </div>
          <div class="card-body">
            <template v-if="data.activeMealPlanName">
              <h6 class="fw-bold mb-1">{{ data.activeMealPlanName }}</h6>
              <p v-if="data.activeMealPlanDesc" class="text-muted small mb-2">{{ data.activeMealPlanDesc }}</p>
              <div v-if="data.activeMealPlanCoach" class="d-flex justify-content-between mb-1">
                <small class="text-muted">{{ t('dashboard.coach') }}</small>
                <small class="fw-medium">{{ data.activeMealPlanCoach }}</small>
              </div>
              <div v-if="data.dailyCalorieTarget" class="d-flex justify-content-between">
                <small class="text-muted">{{ t('dashboard.dailyTarget') }}</small>
                <small class="fw-medium">{{ data.dailyCalorieTarget }} kcal / {{ data.dailyProteinTarget }} g {{ t('nutrition.protein').toLowerCase() }}</small>
              </div>
            </template>
            <div v-else class="text-center py-3">
              <p class="text-muted mb-2">{{ t('common.noData') }}</p>
              <RouterLink to="/nutrition" class="btn btn-sm btn-outline-dark">{{ t('dashboard.browseNutrition') }}</RouterLink>
            </div>
          </div>
        </div>
      </div>
    </div>
  </template>
</template>
