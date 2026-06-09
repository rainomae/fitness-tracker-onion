<script setup lang="ts">
import { computed, onMounted, ref } from 'vue';
import { useI18n } from 'vue-i18n';
import api from '../services/api';

const { t } = useI18n();

interface IngredientInMeal {
  id?: string;
  ingredientId: string;
  ingredientName?: string | null;
  amount: number;
  kcal_100g: number;
  protein_100g: number;
  fat_100g: number;
  carbs_100g: number;
}
interface MealEntry {
  id: string;
  mealId: string;
  mealName?: string | null;
  mealEntryDate: string;
  ingredients?: IngredientInMeal[];
}
interface Ingredient {
  id: string;
  ingredientName: string;
  kcal_100g: number;
  protein_100g: number;
  fat_100g: number;
  carbs_100g: number;
}
interface Meal {
  id: string;
  mealName: string;
  mealDesc?: string | null;
  coachId?: string | null;
  ingredients: IngredientInMeal[];
}
interface MealPlan {
  id: string;
  mealPlanName: string;
  mealPlanDesc?: string | null;
  mealNutritionDesc?: string | null;
  since: string;
  until?: string | null;
  dailyKcalTarget?: number | null;
  dailyProteinTarget?: number | null;
  meals: Meal[];
}

const tab = ref<'plan' | 'history' | 'library'>('plan');
const entries = ref<MealEntry[]>([]);
const meals = ref<Meal[]>([]);
const plans = ref<MealPlan[]>([]);
const ingredients = ref<Ingredient[]>([]);

const search = ref('');
const dateFrom = ref('');
const dateTo = ref('');
const ingredientSearch = ref('');
const expanded = ref<Record<string, boolean>>({});
const error = ref('');
const loading = ref(true);

const modal = ref<{
  open: boolean;
  editingId: string | null;
  mealId: string;
  customName: string;
  date: string;
  ings: { ingredientId: string; amount: number }[];
  mealTab: 'existing' | 'custom';
} | null>(null);
const saving = ref(false);
const formError = ref('');

const pickerOpen = ref(false);
const pickerSearch = ref('');

function macroTotal(items: IngredientInMeal[] | undefined) {
  if (!items) return { kcal: 0, p: 0, f: 0, c: 0 };
  return items.reduce((acc, i) => {
    const f = Number(i.amount) / 100;
    return {
      kcal: acc.kcal + Number(i.kcal_100g) * f,
      p: acc.p + Number(i.protein_100g) * f,
      f: acc.f + Number(i.fat_100g) * f,
      c: acc.c + Number(i.carbs_100g) * f
    };
  }, { kcal: 0, p: 0, f: 0, c: 0 });
}

const isToday = (d: string) => new Date(d).toDateString() === new Date().toDateString();
const todayEntries = computed(() => entries.value.filter(e => isToday(e.mealEntryDate)));
const todayTotals = computed(() => todayEntries.value.reduce((acc, e) => {
  const m = macroTotal(e.ingredients);
  return { kcal: acc.kcal + m.kcal, p: acc.p + m.p, f: acc.f + m.f, c: acc.c + m.c };
}, { kcal: 0, p: 0, f: 0, c: 0 }));

const activePlan = computed(() => plans.value.find(p => {
  const now = Date.now();
  return new Date(p.since).getTime() <= now && (!p.until || new Date(p.until).getTime() >= now);
}) ?? null);

function isActivePlan(p: MealPlan) {
  const now = Date.now();
  return new Date(p.since).getTime() <= now && (!p.until || new Date(p.until).getTime() >= now);
}

const filteredHistory = computed(() => {
  let list = entries.value;
  if (dateFrom.value) {
    const d = new Date(dateFrom.value);
    list = list.filter(e => new Date(e.mealEntryDate) >= d);
  }
  if (dateTo.value) {
    const d = new Date(dateTo.value); d.setDate(d.getDate() + 1);
    list = list.filter(e => new Date(e.mealEntryDate) <= d);
  }
  if (search.value) {
    const q = search.value.toLowerCase();
    list = list.filter(e => (e.mealName ?? '').toLowerCase().includes(q));
  }
  return list;
});

const filteredIngredients = computed(() => {
  if (!ingredientSearch.value) return ingredients.value;
  const q = ingredientSearch.value.toLowerCase();
  return ingredients.value.filter(i => i.ingredientName.toLowerCase().includes(q));
});

async function loadAll() {
  loading.value = true; error.value = '';
  try {
    const [e, m, p, i] = await Promise.all([
      api.get<MealEntry[]>('/api/v1.0/MealEntries'),
      api.get<Meal[]>('/api/v1.0/Meals'),
      api.get<MealPlan[]>('/api/v1.0/MealPlans'),
      api.get<Ingredient[]>('/api/v1.0/Ingredients')
    ]);
    entries.value = e.data;
    meals.value = m.data;
    plans.value = p.data;
    ingredients.value = i.data;
  } catch (err: any) {
    error.value = err.response?.data?.error ?? t('nutrition.loadFailed');
  } finally {
    loading.value = false;
  }
}

function openLog() {
  modal.value = {
    open: true,
    editingId: null,
    mealId: '',
    customName: '',
    date: new Date().toISOString().slice(0, 10),
    ings: [],
    mealTab: 'existing'
  };
  formError.value = '';
}

function openEdit(e: MealEntry) {
  const hasIngredients = (e.ingredients ?? []).length > 0;
  modal.value = {
    open: true,
    editingId: e.id,
    mealId: e.mealId,
    customName: e.mealName ?? '',
    date: new Date(e.mealEntryDate).toISOString().slice(0, 10),
    ings: (e.ingredients ?? []).map(i => ({ ingredientId: i.ingredientId, amount: Number(i.amount) })),
    mealTab: hasIngredients ? 'custom' : 'existing'
  };
  formError.value = '';
}

function setMealTab(t: 'existing' | 'custom') {
  if (!modal.value) return;
  modal.value.mealTab = t;
  if (t === 'custom') modal.value.mealId = '';
}

function removeIng(i: number) { modal.value?.ings.splice(i, 1); }

function openIngredientPicker() {
  pickerSearch.value = '';
  pickerOpen.value = true;
}

const pickerFiltered = computed(() => {
  const q = pickerSearch.value.toLowerCase();
  if (!q) return ingredients.value;
  return ingredients.value.filter(i => i.ingredientName.toLowerCase().includes(q));
});

function pickIngredient(i: Ingredient) {
  modal.value?.ings.push({ ingredientId: i.id, amount: 100 });
  pickerOpen.value = false;
}

const recentMeals = computed(() => {
  const seen = new Set<string>();
  const out: { id: string; name: string; date: string }[] = [];
  for (const e of entries.value) {
    if (!e.mealId || seen.has(e.mealId)) continue;
    seen.add(e.mealId);
    out.push({ id: e.mealId, name: e.mealName ?? 'Meal', date: new Date(e.mealEntryDate).toLocaleDateString() });
    if (out.length >= 5) break;
  }
  return out;
});

function applyRecentMeal(mealId: string) {
  if (!modal.value) return;
  modal.value.mealTab = 'existing';
  modal.value.mealId = mealId;
}

function ingredientName(id: string) {
  return ingredients.value.find(i => i.id === id)?.ingredientName ?? '';
}
function ingredientKcal(id: string) {
  return ingredients.value.find(i => i.id === id)?.kcal_100g ?? 0;
}
function ingredientProtein(id: string) {
  return ingredients.value.find(i => i.id === id)?.protein_100g ?? 0;
}

function clearFilters() { search.value = ''; dateFrom.value = ''; dateTo.value = ''; }

async function save() {
  if (!modal.value) return;
  saving.value = true; formError.value = '';
  try {
    const filtered = modal.value.ings.filter(i => i.ingredientId);
    const hasMeal = !!modal.value.mealId;
    const hasCustom = filtered.length > 0;

    if (!hasMeal && !hasCustom) {
      formError.value = t('nutrition.needSelection');
      saving.value = false;
      return;
    }

    let mealId = modal.value.mealId;
    if (!hasMeal && hasCustom) {
      const name = modal.value.customName.trim() || `Meal ${new Date(modal.value.date).toLocaleDateString()}`;
      const res = await api.post('/api/v1.0/Meals', { mealName: name, mealDesc: null, ingredients: filtered });
      mealId = res.data.id;
    } else if (hasMeal && hasCustom && modal.value.editingId) {
      await api.put(`/api/v1.0/Meals/${mealId}`, {
        mealName: modal.value.customName || meals.value.find(m => m.id === mealId)?.mealName || 'Meal',
        mealDesc: null,
        ingredients: filtered
      });
    }

    const payload = {
      mealId,
      mealEntryDate: new Date(modal.value.date).toISOString(),
      userId: '00000000-0000-0000-0000-000000000000'
    };
    if (modal.value.editingId) {
      await api.put(`/api/v1.0/MealEntries/${modal.value.editingId}`, { ...payload, id: modal.value.editingId });
    } else {
      await api.post('/api/v1.0/MealEntries', payload);
    }

    modal.value = null;
    await loadAll();
  } catch (e: any) {
    formError.value = e.response?.data?.error ?? t('nutrition.saveFailed');
  } finally {
    saving.value = false;
  }
}

async function deleteEntry(e: MealEntry) {
  if (!confirm(t('nutrition.confirmDelete'))) return;
  await api.delete(`/api/v1.0/MealEntries/${e.id}`);
  await loadAll();
}

onMounted(loadAll);
</script>

<template>
  <div class="ft-page-header">
    <div>
      <h2>{{ t('nutrition.title') }}</h2>
      <p>{{ t('nutrition.subtitle') }}</p>
    </div>
    <button class="btn btn-dark" @click="openLog">
      <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:.375rem;vertical-align:-2px"><path d="M5 12h14"/><path d="M12 5v14"/></svg>
      {{ t('nutrition.log') }}
    </button>
  </div>

  <div v-if="error" class="alert alert-danger">{{ error }}</div>
  <div v-if="loading" class="text-muted">{{ t('common.loading') }}</div>

  <template v-else>
    <div class="card mb-4">
      <div class="card-header">{{ t('nutrition.todaySection') }}</div>
      <div class="card-body">
        <div class="row g-3 mb-3">
          <div class="col-md-3 col-6">
            <span class="ft-stat-label">{{ t('nutrition.calories') }}</span>
            <div class="fw-bold fs-5 mt-1">{{ todayTotals.kcal.toFixed(0) }} / {{ activePlan?.dailyKcalTarget ?? '---' }} <small class="text-muted fw-normal">kcal</small></div>
            <div class="progress mt-2" style="height:5px">
              <div class="progress-bar" :style="{ width: activePlan?.dailyKcalTarget ? Math.min(100, todayTotals.kcal / activePlan.dailyKcalTarget * 100) + '%' : '0%' }"></div>
            </div>
          </div>
          <div class="col-md-3 col-6">
            <span class="ft-stat-label">{{ t('nutrition.protein') }}</span>
            <div class="fw-bold fs-5 mt-1">{{ todayTotals.p.toFixed(1) }} / {{ activePlan?.dailyProteinTarget ?? '---' }} <small class="text-muted fw-normal">g</small></div>
            <div class="progress mt-2" style="height:5px">
              <div class="progress-bar bg-success" :style="{ width: activePlan?.dailyProteinTarget ? Math.min(100, todayTotals.p / activePlan.dailyProteinTarget * 100) + '%' : '0%' }"></div>
            </div>
          </div>
          <div class="col-md-3 col-6">
            <span class="ft-stat-label">{{ t('nutrition.fat') }}</span>
            <div class="fw-bold fs-5 mt-1">{{ todayTotals.f.toFixed(1) }} <small class="text-muted fw-normal">g</small></div>
          </div>
          <div class="col-md-3 col-6">
            <span class="ft-stat-label">{{ t('nutrition.carbs') }}</span>
            <div class="fw-bold fs-5 mt-1">{{ todayTotals.c.toFixed(1) }} <small class="text-muted fw-normal">g</small></div>
          </div>
        </div>

        <template v-if="todayEntries.length">
          <h6 class="fw-bold mb-2" style="border-top:1px solid var(--gray-100);padding-top:.75rem">{{ t('nutrition.todayMeals') }}</h6>
          <div v-for="e in todayEntries" :key="e.id" class="card mb-2" style="cursor:pointer" @click="expanded[e.id] = !expanded[e.id]">
            <div class="card-body py-2 px-3">
              <div class="d-flex justify-content-between align-items-center">
                <div class="d-flex align-items-center gap-2">
                  <svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" :style="{ transform: expanded[e.id] ? 'rotate(90deg)' : 'none', transition: 'transform .2s' }"><path d="m9 18 6-6-6-6"/></svg>
                  <span class="fw-medium">{{ e.mealName }}</span>
                </div>
                <div class="d-flex gap-3">
                  <small class="text-muted">{{ macroTotal(e.ingredients).kcal.toFixed(0) }} kcal</small>
                  <small class="text-muted">P: {{ macroTotal(e.ingredients).p.toFixed(1) }}g</small>
                  <small class="text-muted">F: {{ macroTotal(e.ingredients).f.toFixed(1) }}g</small>
                  <small class="text-muted">C: {{ macroTotal(e.ingredients).c.toFixed(1) }}g</small>
                </div>
              </div>
              <div v-if="expanded[e.id]" style="margin-top:.5rem;padding-top:.5rem;border-top:1px solid #f0f0f0">
                <table v-if="e.ingredients?.length" class="table table-sm mb-0" style="font-size:.8125rem">
                  <thead><tr><th>{{ t('nutrition.table.ingredient') }}</th><th>{{ t('nutrition.table.amount') }}</th><th>{{ t('nutrition.table.kcal') }}</th><th>{{ t('nutrition.table.protein') }}</th><th>{{ t('nutrition.table.fat') }}</th><th>{{ t('nutrition.table.carbs') }}</th></tr></thead>
                  <tbody>
                    <tr v-for="(ing, idx) in e.ingredients" :key="ing.id ?? idx">
                      <td class="fw-medium">{{ ing.ingredientName }}</td>
                      <td>{{ ing.amount }} g</td>
                      <td>{{ (ing.kcal_100g * ing.amount / 100).toFixed(0) }}</td>
                      <td>{{ (ing.protein_100g * ing.amount / 100).toFixed(1) }}g</td>
                      <td>{{ (ing.fat_100g * ing.amount / 100).toFixed(1) }}g</td>
                      <td>{{ (ing.carbs_100g * ing.amount / 100).toFixed(1) }}g</td>
                    </tr>
                  </tbody>
                </table>
                <small v-else class="text-muted">{{ t('nutrition.history.noIngredients') }}</small>
              </div>
            </div>
          </div>
        </template>
        <p v-else class="text-muted small mb-0" style="border-top:1px solid var(--gray-100);padding-top:.75rem">{{ t('nutrition.noTodayMeals') }}</p>
      </div>
    </div>

    <ul class="nav nav-tabs mb-3">
      <li class="nav-item"><a class="nav-link" :class="{ active: tab === 'plan' }" href="#" @click.prevent="tab = 'plan'">{{ t('nutrition.tabs.plan') }}</a></li>
      <li class="nav-item"><a class="nav-link" :class="{ active: tab === 'history' }" href="#" @click.prevent="tab = 'history'">{{ t('nutrition.tabs.history') }}</a></li>
      <li class="nav-item"><a class="nav-link" :class="{ active: tab === 'library' }" href="#" @click.prevent="tab = 'library'">{{ t('nutrition.tabs.library') }}</a></li>
    </ul>

    <template v-if="tab === 'plan'">
      <div v-if="!plans.length" class="alert alert-info">{{ t('nutrition.plan.noActive') }}</div>
      <div v-for="plan in plans" :key="plan.id" class="card mb-3">
        <div class="card-header d-flex justify-content-between align-items-center">
          <div class="d-flex align-items-center gap-2">
            <span class="fw-bold">{{ plan.mealPlanName }}</span>
            <span v-if="isActivePlan(plan)" class="badge bg-success">{{ t('common.active') }}</span>
            <span v-else class="badge bg-secondary">{{ t('common.inactive') }}</span>
          </div>
          <small class="text-muted">{{ new Date(plan.since).toLocaleDateString() }} - {{ plan.until ? new Date(plan.until).toLocaleDateString() : t('common.ongoing') }}</small>
        </div>
        <div class="card-body">
          <p v-if="plan.mealPlanDesc" class="text-muted small mb-3">{{ plan.mealPlanDesc }}</p>
          <div class="row mb-3">
            <div class="col-md-4">
              <h6 class="fw-bold mb-2">{{ t('nutrition.plan.dailyTargets') }}</h6>
              <div v-if="plan.dailyKcalTarget" class="d-flex justify-content-between mb-1">
                <small class="text-muted">{{ t('nutrition.calories') }}</small>
                <small class="fw-bold">{{ plan.dailyKcalTarget }} kcal</small>
              </div>
              <div v-if="plan.dailyProteinTarget" class="d-flex justify-content-between">
                <small class="text-muted">{{ t('nutrition.protein') }}</small>
                <small class="fw-bold">{{ plan.dailyProteinTarget }} g</small>
              </div>
            </div>
            <div v-if="plan.mealNutritionDesc" class="col-md-8">
              <h6 class="fw-bold mb-2">{{ t('nutrition.plan.planDetails') }}</h6>
              <p class="text-muted small">{{ plan.mealNutritionDesc }}</p>
            </div>
          </div>

          <template v-if="plan.meals.length">
            <h6 class="fw-bold mb-2" style="border-top:1px solid var(--gray-100);padding-top:.75rem">{{ t('nutrition.plan.mealsInPlan') }}</h6>
            <div v-for="m in plan.meals" :key="m.id" class="card mb-2" style="cursor:pointer" @click="expanded['plan-' + m.id] = !expanded['plan-' + m.id]">
              <div class="card-body py-2 px-3">
                <div class="d-flex justify-content-between align-items-center">
                  <div class="d-flex align-items-center gap-2">
                    <svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" :style="{ transform: expanded['plan-' + m.id] ? 'rotate(90deg)' : 'none', transition: 'transform .2s' }"><path d="m9 18 6-6-6-6"/></svg>
                    <span class="fw-medium">{{ m.mealName }}</span>
                  </div>
                  <div class="d-flex gap-3">
                    <small class="text-muted">{{ macroTotal(m.ingredients).kcal.toFixed(0) }} kcal</small>
                    <small class="text-muted">P: {{ macroTotal(m.ingredients).p.toFixed(1) }}g</small>
                    <small class="text-muted">F: {{ macroTotal(m.ingredients).f.toFixed(1) }}g</small>
                    <small class="text-muted">C: {{ macroTotal(m.ingredients).c.toFixed(1) }}g</small>
                  </div>
                </div>
                <div v-if="expanded['plan-' + m.id]" style="margin-top:.5rem;padding-top:.5rem;border-top:1px solid #f0f0f0">
                  <table v-if="m.ingredients?.length" class="table table-sm mb-0" style="font-size:.8125rem">
                    <thead><tr><th>{{ t('nutrition.table.ingredient') }}</th><th>{{ t('nutrition.table.amount') }}</th><th>{{ t('nutrition.table.kcal') }}</th><th>{{ t('nutrition.table.protein') }}</th><th>{{ t('nutrition.table.fat') }}</th><th>{{ t('nutrition.table.carbs') }}</th></tr></thead>
                    <tbody>
                      <tr v-for="(ing, idx) in m.ingredients" :key="ing.id ?? idx">
                        <td class="fw-medium">{{ ing.ingredientName }}</td>
                        <td>{{ ing.amount }} g</td>
                        <td>{{ (ing.kcal_100g * ing.amount / 100).toFixed(0) }}</td>
                        <td>{{ (ing.protein_100g * ing.amount / 100).toFixed(1) }}g</td>
                        <td>{{ (ing.fat_100g * ing.amount / 100).toFixed(1) }}g</td>
                        <td>{{ (ing.carbs_100g * ing.amount / 100).toFixed(1) }}g</td>
                      </tr>
                    </tbody>
                  </table>
                  <small v-else class="text-muted">{{ t('nutrition.plan.noMealIngredients') }}</small>
                </div>
              </div>
            </div>
          </template>
          <p v-else class="text-muted small mb-0" style="border-top:1px solid var(--gray-100);padding-top:.75rem">{{ t('nutrition.plan.noMeals') }}</p>
        </div>
      </div>
    </template>

    <template v-else-if="tab === 'history'">
      <div class="card mb-3">
        <div class="card-body py-2">
          <div class="row g-2 align-items-end">
            <div class="col-md-4">
              <label class="form-label small mb-1">{{ t('common.search') }}</label>
              <input v-model="search" type="text" class="form-control form-control-sm" :placeholder="t('nutrition.history.searchPlaceholder')" />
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

      <div v-if="!filteredHistory.length" class="alert alert-info">{{ t('nutrition.history.noEntries') }}</div>
      <div v-else class="card">
        <div class="list-group list-group-flush">
          <div v-for="e in filteredHistory" :key="e.id" class="list-group-item" style="cursor:pointer" @click="expanded[e.id] = !expanded[e.id]">
            <div class="d-flex justify-content-between align-items-center">
              <div class="d-flex align-items-center gap-2">
                <svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" :style="{ transform: expanded[e.id] ? 'rotate(90deg)' : 'none', transition: 'transform .2s' }"><path d="m9 18 6-6-6-6"/></svg>
                <span class="fw-medium">{{ e.mealName }}</span>
              </div>
              <div class="d-flex align-items-center gap-2">
                <small>{{ macroTotal(e.ingredients).kcal.toFixed(0) }} kcal</small>
                <small class="text-muted">P: {{ macroTotal(e.ingredients).p.toFixed(1) }}g</small>
                <small class="text-muted">F: {{ macroTotal(e.ingredients).f.toFixed(1) }}g</small>
                <small class="text-muted">C: {{ macroTotal(e.ingredients).c.toFixed(1) }}g</small>
                <small class="text-muted">{{ new Date(e.mealEntryDate).toLocaleDateString() }}</small>
                <button type="button" class="btn btn-sm btn-outline-secondary py-0 px-1" :title="t('common.edit')" @click.stop="openEdit(e)">
                  <svg xmlns="http://www.w3.org/2000/svg" width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M17 3a2.85 2.83 0 1 1 4 4L7.5 20.5 2 22l1.5-5.5Z"/></svg>
                </button>
                <button type="button" class="btn btn-sm btn-outline-danger py-0 px-1" :title="t('common.delete')" @click.stop="deleteEntry(e)">
                  <svg xmlns="http://www.w3.org/2000/svg" width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M3 6h18"/><path d="M19 6v14c0 1-1 2-2 2H7c-1 0-2-1-2-2V6"/><path d="M8 6V4c0-1 1-2 2-2h4c1 0 2 1 2 2v2"/></svg>
                </button>
              </div>
            </div>
            <div v-if="expanded[e.id]" style="margin-top:.5rem;padding-top:.5rem;border-top:1px solid #f0f0f0">
              <table v-if="e.ingredients?.length" class="table table-sm mb-0" style="font-size:.8125rem">
                <thead><tr><th>{{ t('nutrition.table.ingredient') }}</th><th>{{ t('nutrition.table.amount') }}</th><th>{{ t('nutrition.table.kcal') }}</th><th>{{ t('nutrition.table.protein') }}</th><th>{{ t('nutrition.table.fat') }}</th><th>{{ t('nutrition.table.carbs') }}</th></tr></thead>
                <tbody>
                  <tr v-for="(ing, idx) in e.ingredients" :key="ing.id ?? idx">
                    <td class="fw-medium">{{ ing.ingredientName }}</td>
                    <td>{{ ing.amount }} g</td>
                    <td>{{ (ing.kcal_100g * ing.amount / 100).toFixed(0) }}</td>
                    <td>{{ (ing.protein_100g * ing.amount / 100).toFixed(1) }}g</td>
                    <td>{{ (ing.fat_100g * ing.amount / 100).toFixed(1) }}g</td>
                    <td>{{ (ing.carbs_100g * ing.amount / 100).toFixed(1) }}g</td>
                  </tr>
                </tbody>
              </table>
              <small v-else class="text-muted">{{ t('nutrition.history.noIngredients') }}</small>
            </div>
          </div>
        </div>
      </div>
    </template>

    <template v-else-if="tab === 'library'">
      <div class="card mb-3">
        <div class="card-body py-2">
          <input v-model="ingredientSearch" type="text" class="form-control form-control-sm" :placeholder="t('nutrition.library.searchPlaceholder')" />
        </div>
      </div>
      <div class="card">
        <div class="table-responsive">
          <table class="table table-hover mb-0">
            <thead><tr><th>{{ t('nutrition.table.name') }}</th><th>{{ t('nutrition.table.kcal100') }}</th><th>{{ t('nutrition.table.protein') }}</th><th>{{ t('nutrition.table.fat') }}</th><th>{{ t('nutrition.table.carbs') }}</th></tr></thead>
            <tbody>
              <tr v-for="ing in filteredIngredients" :key="ing.id">
                <td class="fw-medium">{{ ing.ingredientName }}</td>
                <td>{{ ing.kcal_100g }}</td>
                <td>{{ ing.protein_100g }} g</td>
                <td>{{ ing.fat_100g }} g</td>
                <td>{{ ing.carbs_100g }} g</td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </template>

    <div v-if="modal?.open" class="modal-backdrop-custom" @click.self="modal = null">
      <div class="modal-dialog modal-lg">
        <div class="modal-content">
          <div class="modal-header">
            <h5 class="modal-title">{{ modal.editingId ? t('nutrition.edit') : t('nutrition.log') }}</h5>
            <button type="button" class="btn-close" @click="modal = null"></button>
          </div>
          <div class="modal-body">
            <div v-if="formError" class="alert alert-danger py-2">{{ formError }}</div>

            <div class="mb-3">
              <label class="form-label">{{ t('common.date') }}</label>
              <input v-model="modal.date" type="date" class="form-control" />
            </div>

            <div v-if="!modal.editingId && recentMeals.length" class="mb-3">
              <label class="form-label">{{ t('nutrition.modal.recent') }}</label>
              <div class="d-flex flex-wrap gap-2">
                <button v-for="rm in recentMeals" :key="rm.id" type="button" class="ft-quick-btn" @click="applyRecentMeal(rm.id)">
                  <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 8v4l3 3"/><circle cx="12" cy="12" r="10"/></svg>
                  {{ rm.name }} <small class="text-muted">({{ rm.date }})</small>
                </button>
              </div>
            </div>

            <ul class="nav nav-tabs mb-3">
              <li class="nav-item">
                <a class="nav-link" :class="{ active: modal.mealTab === 'existing' }" href="#" @click.prevent="setMealTab('existing')">{{ t('nutrition.modal.tabExisting') }}</a>
              </li>
              <li class="nav-item">
                <a class="nav-link" :class="{ active: modal.mealTab === 'custom' }" href="#" @click.prevent="setMealTab('custom')">{{ t('nutrition.modal.tabCustom') }}</a>
              </li>
            </ul>

            <div v-if="modal.mealTab === 'existing'">
              <div class="mb-3">
                <label class="form-label">{{ t('nutrition.modal.selectMeal') }}</label>
                <select v-model="modal.mealId" class="form-select">
                  <option value="">{{ t('nutrition.modal.selectOption') }}</option>
                  <option v-for="m in meals" :key="m.id" :value="m.id">
                    {{ m.mealName }}<span v-if="m.coachId"> {{ t('nutrition.modal.fromCoach') }}</span>
                  </option>
                </select>
              </div>
              <div v-if="!meals.length" class="alert alert-info py-2 small">
                {{ t('nutrition.modal.noSavedMeals') }}
              </div>
            </div>

            <div v-else>
              <div class="mb-3">
                <label class="form-label">{{ t('nutrition.modal.mealName') }}</label>
                <input v-model="modal.customName" class="form-control" :placeholder="t('nutrition.modal.mealNamePlaceholder')" />
              </div>

              <div class="d-flex justify-content-between align-items-center mb-2">
                <label class="form-label mb-0 fw-bold">{{ t('nutrition.modal.ingredients') }}</label>
                <button type="button" class="btn btn-outline-dark btn-sm" @click="openIngredientPicker">
                  <svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:.25rem;vertical-align:-1px"><path d="M5 12h14"/><path d="M12 5v14"/></svg>
                  {{ t('nutrition.modal.addIngredient') }}
                </button>
              </div>

              <div v-if="!modal.ings.length" class="alert alert-info py-2 small">{{ t('nutrition.modal.noIngredients') }}</div>
              <div v-for="(ing, i) in modal.ings" :key="i" class="card mb-2">
                <div class="card-body py-2 px-3">
                  <div class="d-flex justify-content-between align-items-center">
                    <div class="d-flex align-items-center gap-2">
                      <span class="fw-medium small">{{ ingredientName(ing.ingredientId) }}</span>
                      <small class="text-muted">{{ t('nutrition.modal.perInfo', { kcal: ingredientKcal(ing.ingredientId), protein: ingredientProtein(ing.ingredientId) }) }}</small>
                    </div>
                    <div class="d-flex align-items-center gap-2">
                      <input v-model.number="ing.amount" type="number" class="form-control form-control-sm" min="1" step="any" style="width:80px" />
                      <span class="small text-muted">g</span>
                      <button type="button" class="btn btn-sm btn-outline-danger py-0 px-1" @click="removeIng(i)">
                        <svg xmlns="http://www.w3.org/2000/svg" width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M18 6 6 18"/><path d="m6 6 12 12"/></svg>
                      </button>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
          <div class="modal-footer">
            <button class="btn btn-outline-secondary" @click="modal = null">{{ t('common.cancel') }}</button>
            <button class="btn btn-dark" :disabled="saving" @click="save">{{ saving ? t('common.saving') : t('nutrition.save') }}</button>
          </div>
        </div>
      </div>
    </div>

    <div v-if="pickerOpen" class="modal-backdrop-custom" style="z-index:1060" @click.self="pickerOpen = false">
      <div class="modal-dialog" style="max-width:500px">
        <div class="modal-content">
          <div class="modal-header">
            <h5 class="modal-title">{{ t('nutrition.modal.ingredientPicker') }}</h5>
            <button type="button" class="btn-close" @click="pickerOpen = false"></button>
          </div>
          <div class="modal-body" style="padding:1rem">
            <input v-model="pickerSearch" type="text" class="form-control form-control-sm mb-2" :placeholder="t('nutrition.library.searchPlaceholder')" />
            <div v-if="!pickerFiltered.length" class="text-muted small p-2">{{ t('nutrition.modal.noIngredientsFound') }}</div>
            <div v-else style="max-height:50vh;overflow-y:auto">
              <div v-for="ing in pickerFiltered" :key="ing.id" class="d-flex justify-content-between align-items-center px-2 py-2" style="border-bottom:1px solid #f0f0f0">
                <div>
                  <span class="fw-medium">{{ ing.ingredientName }}</span>
                  <small class="text-muted ms-1">{{ t('nutrition.modal.ingredientShort', { kcal: ing.kcal_100g, protein: ing.protein_100g }) }}</small>
                </div>
                <button type="button" class="btn btn-sm btn-outline-dark" @click="pickIngredient(ing)">{{ t('common.add') }}</button>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </template>
</template>

<style scoped>
.modal-backdrop-custom {
  position: fixed; inset: 0; background: rgba(0,0,0,.5); z-index: 1050;
  display: flex; align-items: center; justify-content: center; padding: 1rem;
}
.modal-backdrop-custom .modal-dialog { margin: 0; max-width: 800px; width: 100%; max-height: 90vh; display: flex; }
.modal-backdrop-custom .modal-content { max-height: 90vh; display: flex; flex-direction: column; width: 100%; }
.modal-backdrop-custom .modal-body { overflow-y: auto; }
</style>
