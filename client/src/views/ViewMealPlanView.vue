<script setup lang="ts">
import { onMounted, ref } from 'vue';
import { RouterLink, useRoute, useRouter } from 'vue-router';
import { useI18n } from 'vue-i18n';
import api from '../services/api';

const { t } = useI18n();

interface IngredientInMeal {
  id: string; ingredientId: string; ingredientName?: string;
  amount: number; kcal_100g: number; protein_100g: number; fat_100g: number; carbs_100g: number;
}
interface Meal { id: string; mealName: string; mealDesc?: string | null; ingredients: IngredientInMeal[]; }
interface Plan {
  id: string; userId: string; mealPlanName: string; mealPlanDesc?: string | null;
  mealNutritionDesc?: string | null;
  since: string; until?: string | null;
  dailyKcalTarget?: number | null; dailyProteinTarget?: number | null;
  meals: Meal[];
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
    const res = await api.get<Plan>(`/api/v1.0/MealPlans/${id}`);
    plan.value = res.data;
    try {
      const t = await api.get(`/api/v1.0/Coach/trainees/${res.data.userId}/overview`);
      trainee.value = { firstName: t.data.firstName, lastName: t.data.lastName };
    } catch { /* optional */ }
  } catch (e: any) {
    error.value = e.response?.data?.error ?? t('viewPlan.failedToLoad');
  }
}

async function remove() {
  if (!plan.value) return;
  if (!confirm(t('viewMealPlan.confirmDelete'))) return;
  await api.delete(`/api/v1.0/MealPlans/${id}`);
  router.push(`/coach/trainee/${plan.value.userId}`);
}

function fmt(d: string) { return new Date(d).toLocaleDateString(); }
function scale(per100g: number, amount: number) { return (Number(per100g) * Number(amount)) / 100; }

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
        <h2>{{ plan.mealPlanName }}</h2>
        <p>
          {{ fmt(plan.since) }} - {{ plan.until ? fmt(plan.until) : t('viewPlan.ongoing') }}
          <span v-if="trainee">&middot; {{ t('viewPlan.forTrainee', { name: `${trainee.firstName} ${trainee.lastName}` }) }}</span>
        </p>
      </div>
      <div class="d-flex gap-2">
        <RouterLink :to="`/coach/meal-plan/${id}/edit`" class="btn btn-outline-dark btn-sm">{{ t('viewPlan.edit') }}</RouterLink>
        <button type="button" class="btn btn-outline-danger btn-sm" @click="remove">{{ t('viewPlan.delete') }}</button>
      </div>
    </div>

    <p v-if="plan.mealPlanDesc" class="text-muted mb-3">{{ plan.mealPlanDesc }}</p>

    <div class="row g-3 mb-3">
      <div v-if="plan.dailyKcalTarget" class="col-auto"><span class="badge bg-dark">{{ t('viewMealPlan.kcalPerDay', { n: plan.dailyKcalTarget }) }}</span></div>
      <div v-if="plan.dailyProteinTarget" class="col-auto"><span class="badge bg-dark">{{ t('viewMealPlan.proteinPerDay', { n: plan.dailyProteinTarget }) }}</span></div>
    </div>

    <div v-if="plan.mealNutritionDesc" class="card mb-3">
      <div class="card-body">
        <h6 class="fw-bold mb-1">{{ t('viewMealPlan.nutritionNotes') }}</h6>
        <p class="text-muted small mb-0">{{ plan.mealNutritionDesc }}</p>
      </div>
    </div>

    <div v-for="m in plan.meals" :key="m.id" class="card mb-3">
      <div class="card-header fw-bold">{{ m.mealName }}</div>
      <div v-if="m.ingredients.length" class="card-body p-0">
        <table class="table table-sm mb-0">
          <thead><tr><th>{{ t('viewMealPlan.ingredient') }}</th><th>{{ t('viewMealPlan.amount') }}</th><th>{{ t('viewMealPlan.kcal') }}</th><th>{{ t('viewMealPlan.protein') }}</th><th>{{ t('viewMealPlan.fat') }}</th><th>{{ t('viewMealPlan.carbs') }}</th></tr></thead>
          <tbody>
            <tr v-for="i in m.ingredients" :key="i.id">
              <td class="fw-medium">{{ i.ingredientName }}</td>
              <td>{{ i.amount }} g</td>
              <td>{{ scale(i.kcal_100g, i.amount).toFixed(0) }}</td>
              <td>{{ scale(i.protein_100g, i.amount).toFixed(1) }}g</td>
              <td>{{ scale(i.fat_100g, i.amount).toFixed(1) }}g</td>
              <td>{{ scale(i.carbs_100g, i.amount).toFixed(1) }}g</td>
            </tr>
          </tbody>
        </table>
      </div>
      <div v-else class="card-body"><small class="text-muted">{{ t('viewMealPlan.noIngredients') }}</small></div>
    </div>

    <div v-if="!plan.meals.length" class="alert alert-info">{{ t('viewMealPlan.noMeals') }}</div>
  </template>
</template>
