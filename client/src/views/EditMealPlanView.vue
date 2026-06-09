<script setup lang="ts">
import { computed, onMounted, ref } from 'vue';
import { RouterLink, useRoute, useRouter } from 'vue-router';
import { useI18n } from 'vue-i18n';
import api from '../services/api';

const { t } = useI18n();

interface Trainee { firstName: string; lastName: string; }
const trainee = ref<Trainee | null>(null);

interface Ingredient {
  id: string;
  ingredientName: string;
  kcal_100g: number;
  protein_100g: number;
  fat_100g: number;
  carbs_100g: number;
}
interface IngredientForm { ingredientId: string; amount: number; }
interface MealForm { mealName: string; mealDesc: string; ingredients: IngredientForm[]; }

const route = useRoute();
const router = useRouter();

const planId = computed(() => (route.path.startsWith('/coach/meal-plan/') ? (route.params.id as string) : null));
const traineeIdFromRoute = computed(() => (route.path.startsWith('/coach/trainee/') ? (route.params.id as string) : null));

const traineeId = ref('');
const planName = ref('');
const planDesc = ref('');
const notes = ref('');
const since = ref(new Date().toISOString().slice(0, 10));
const until = ref('');
const kcal = ref<number | null>(null);
const protein = ref<number | null>(null);
const meals = ref<MealForm[]>([{ mealName: '', mealDesc: '', ingredients: [] }]);

const ingredients = ref<Ingredient[]>([]);
const error = ref('');
const saving = ref(false);

const pickerOpen = ref(false);
const pickerSearch = ref('');
const pickerTargetMeal = ref<MealForm | null>(null);

const pickerFiltered = computed(() => {
  const q = pickerSearch.value.toLowerCase();
  if (!q) return ingredients.value;
  return ingredients.value.filter(i => i.ingredientName.toLowerCase().includes(q));
});

function openPicker(m: MealForm) {
  pickerTargetMeal.value = m;
  pickerSearch.value = '';
  pickerOpen.value = true;
}
function pickIngredient(i: Ingredient) {
  if (!pickerTargetMeal.value) return;
  pickerTargetMeal.value.ingredients.push({ ingredientId: i.id, amount: 100 });
  pickerOpen.value = false;
}
function ingredientNameOf(id: string) {
  return ingredients.value.find(i => i.id === id)?.ingredientName ?? '';
}
function ingredientInfo(id: string) {
  const i = ingredients.value.find(x => x.id === id);
  if (!i) return '';
  return t('editMealPlan.perInfo', { kcal: i.kcal_100g, protein: i.protein_100g });
}

async function loadIngredients() {
  const res = await api.get<Ingredient[]>('/api/v1.0/Ingredients');
  ingredients.value = res.data;
}

async function loadExisting() {
  if (!planId.value) return;
  const res = await api.get<any>(`/api/v1.0/MealPlans/${planId.value}`);
  const p = res.data;
  traineeId.value = p.userId;
  planName.value = p.mealPlanName;
  planDesc.value = p.mealPlanDesc ?? '';
  notes.value = p.mealNutritionDesc ?? '';
  since.value = p.since.slice(0, 10);
  until.value = p.until ? p.until.slice(0, 10) : '';
  kcal.value = p.dailyKcalTarget ?? null;
  protein.value = p.dailyProteinTarget ?? null;
  meals.value = (p.meals ?? []).map((m: any) => ({
    mealName: m.mealName,
    mealDesc: m.mealDesc ?? '',
    ingredients: (m.ingredients ?? []).map((i: any) => ({
      ingredientId: i.ingredientId,
      amount: Number(i.amount)
    }))
  }));
  if (!meals.value.length) meals.value = [{ mealName: '', mealDesc: '', ingredients: [] }];
}

function addMeal() { meals.value.push({ mealName: '', mealDesc: '', ingredients: [] }); }
function removeMeal(i: number) { meals.value.splice(i, 1); }
function removeIngredient(m: MealForm, i: number) { m.ingredients.splice(i, 1); }

function mealKcal(m: MealForm): number {
  return m.ingredients.reduce((sum, ing) => {
    const i = ingredients.value.find(x => x.id === ing.ingredientId);
    if (!i) return sum;
    return sum + (Number(i.kcal_100g) * ing.amount) / 100;
  }, 0);
}

async function save() {
  error.value = '';
  saving.value = true;
  try {
    const payload = {
      traineeId: traineeId.value,
      planName: planName.value,
      planDescription: planDesc.value || null,
      nutritionNotes: notes.value || null,
      since: new Date(since.value).toISOString(),
      until: until.value ? new Date(until.value).toISOString() : null,
      dailyKcalTarget: kcal.value,
      dailyProteinTarget: protein.value,
      meals: meals.value
        .filter(m => m.mealName.trim())
        .map(m => ({
          mealName: m.mealName,
          mealDesc: m.mealDesc || null,
          ingredients: m.ingredients.filter(i => i.ingredientId)
        }))
    };
    if (planId.value) {
      await api.put(`/api/v1.0/MealPlans/${planId.value}`, payload);
    } else {
      await api.post('/api/v1.0/MealPlans', payload);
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
  await loadIngredients();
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
      <h2>{{ planId ? t('editMealPlan.edit') : t('editMealPlan.create') }}</h2>
      <p v-if="trainee">{{ t('editPlan.forTrainee', { name: `${trainee.firstName} ${trainee.lastName}` }) }}</p>
      <p v-else>{{ t('editMealPlan.subtitle') }}</p>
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
        <div class="mb-3">
          <label class="form-label">{{ t('editMealPlan.nutritionNotes') }}</label>
          <textarea v-model="notes" class="form-control" rows="2"></textarea>
        </div>
        <div class="row g-2">
          <div class="col-md-3 mb-3">
            <label class="form-label">{{ t('editPlan.since') }}</label>
            <input v-model="since" type="date" class="form-control" required />
          </div>
          <div class="col-md-3 mb-3">
            <label class="form-label">{{ t('editPlan.until') }}</label>
            <input v-model="until" type="date" class="form-control" />
          </div>
          <div class="col-md-3 mb-3">
            <label class="form-label">{{ t('editMealPlan.dailyKcalTarget') }}</label>
            <input v-model.number="kcal" type="number" class="form-control" />
          </div>
          <div class="col-md-3 mb-3">
            <label class="form-label">{{ t('editMealPlan.dailyProteinTarget') }}</label>
            <input v-model.number="protein" type="number" class="form-control" />
          </div>
        </div>
      </div>
    </div>

    <div class="d-flex justify-content-between align-items-center mb-3">
      <h5 class="mb-0">{{ t('editMealPlan.meals') }}</h5>
      <button type="button" class="btn btn-outline-dark btn-sm" @click="addMeal">
        <svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:.25rem;vertical-align:-1px"><path d="M5 12h14"/><path d="M12 5v14"/></svg>
        {{ t('editMealPlan.addMeal') }}
      </button>
    </div>

    <div v-for="(m, i) in meals" :key="i" class="card mb-3">
      <div class="card-header d-flex justify-content-between align-items-center">
        <input v-model="m.mealName" type="text" class="form-control form-control-sm fw-bold" style="max-width:300px" :placeholder="t('editMealPlan.mealNamePlaceholder')" required />
        <div class="d-flex gap-2">
          <button type="button" class="btn btn-outline-dark btn-sm" @click="openPicker(m)">{{ t('editMealPlan.addIngredient') }}</button>
          <button type="button" class="btn btn-outline-danger btn-sm" @click="removeMeal(i)">{{ t('editMealPlan.remove') }}</button>
        </div>
      </div>
      <div class="card-body">
        <input v-model="m.mealDesc" type="text" class="form-control form-control-sm mb-3" :placeholder="t('editPlan.descriptionPlaceholder')" />

        <div v-if="!m.ingredients.length" class="text-muted small text-center py-2">{{ t('editMealPlan.noIngredientsInMeal') }}</div>
        <div v-for="(ing, j) in m.ingredients" :key="j" class="card mb-1">
          <div class="card-body py-2 px-3">
            <div class="d-flex justify-content-between align-items-center">
              <div class="d-flex align-items-center gap-2">
                <span class="fw-medium small">{{ ingredientNameOf(ing.ingredientId) }}</span>
                <small class="text-muted">({{ ingredientInfo(ing.ingredientId) }})</small>
              </div>
              <div class="d-flex align-items-center gap-2">
                <input v-model.number="ing.amount" type="number" class="form-control form-control-sm" min="1" step="any" style="width:80px" />
                <span class="small text-muted">g</span>
                <button type="button" class="btn btn-sm btn-outline-danger py-0 px-1" @click="removeIngredient(m, j)">
                  <svg xmlns="http://www.w3.org/2000/svg" width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M18 6 6 18"/><path d="m6 6 12 12"/></svg>
                </button>
              </div>
            </div>
          </div>
        </div>
        <div class="text-muted mt-2" style="font-size:.8125rem">≈ {{ mealKcal(m).toFixed(0) }} kcal</div>
      </div>
    </div>

    <div v-if="!meals.length" class="alert alert-info py-2 small">{{ t('editMealPlan.noMeals') }}</div>

    <div class="d-flex gap-2 mt-3">
      <button type="submit" class="btn btn-dark" :disabled="saving">{{ saving ? t('editPlan.saving') : (planId ? t('editMealPlan.save') : t('editMealPlan.createBtn')) }}</button>
    </div>
  </form>

  <div v-if="pickerOpen" class="modal-backdrop-custom" @click.self="pickerOpen = false">
    <div class="modal-dialog" style="max-width:500px">
      <div class="modal-content">
        <div class="modal-header">
          <h5 class="modal-title">{{ t('editMealPlan.pickerTitle') }}</h5>
          <button type="button" class="btn-close" @click="pickerOpen = false"></button>
        </div>
        <div class="modal-body" style="padding:1rem">
          <input v-model="pickerSearch" type="text" class="form-control form-control-sm mb-2" :placeholder="t('editMealPlan.pickerSearch')" />
          <div v-if="!pickerFiltered.length" class="text-muted small p-2">{{ t('editMealPlan.pickerNoneFound') }}</div>
          <div v-else style="max-height:50vh;overflow-y:auto">
            <div v-for="ing in pickerFiltered" :key="ing.id" class="d-flex justify-content-between align-items-center px-2 py-2" style="border-bottom:1px solid #f0f0f0">
              <div>
                <span class="fw-medium">{{ ing.ingredientName }}</span>
                <small class="text-muted ms-1">{{ t('editMealPlan.perShort', { kcal: ing.kcal_100g, protein: ing.protein_100g }) }}</small>
              </div>
              <button type="button" class="btn btn-sm btn-outline-dark" @click="pickIngredient(ing)">{{ t('editMealPlan.add') }}</button>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
