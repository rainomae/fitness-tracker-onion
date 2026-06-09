import { createRouter, createWebHistory } from 'vue-router';
import { useAuthStore } from '../stores/auth';

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/login', component: () => import('../views/LoginView.vue') },
    { path: '/register', component: () => import('../views/RegisterView.vue') },
    { path: '/', component: () => import('../views/DashboardView.vue'), meta: { requiresAuth: true } },
    { path: '/workouts', component: () => import('../views/WorkoutsView.vue'), meta: { requiresAuth: true } },
    { path: '/health', component: () => import('../views/HealthView.vue'), meta: { requiresAuth: true } },
    { path: '/goals', component: () => import('../views/GoalsView.vue'), meta: { requiresAuth: true } },
    { path: '/nutrition', component: () => import('../views/NutritionView.vue'), meta: { requiresAuth: true } },
    { path: '/coaches', component: () => import('../views/CoachesView.vue'), meta: { requiresAuth: true } },
    { path: '/coach', component: () => import('../views/CoachView.vue'), meta: { requiresAuth: true, requiresCoach: true } },
    { path: '/coach/trainee/:id', component: () => import('../views/TraineeDetailView.vue'), meta: { requiresAuth: true, requiresCoach: true } },
    { path: '/coach/trainee/:id/workout-plan/new', component: () => import('../views/EditWorkoutPlanView.vue'), meta: { requiresAuth: true, requiresCoach: true } },
    { path: '/coach/workout-plan/:id/edit', component: () => import('../views/EditWorkoutPlanView.vue'), meta: { requiresAuth: true, requiresCoach: true } },
    { path: '/coach/workout-plan/:id', component: () => import('../views/ViewWorkoutPlanView.vue'), meta: { requiresAuth: true, requiresCoach: true } },
    { path: '/coach/trainee/:id/meal-plan/new', component: () => import('../views/EditMealPlanView.vue'), meta: { requiresAuth: true, requiresCoach: true } },
    { path: '/coach/meal-plan/:id/edit', component: () => import('../views/EditMealPlanView.vue'), meta: { requiresAuth: true, requiresCoach: true } },
    { path: '/coach/meal-plan/:id', component: () => import('../views/ViewMealPlanView.vue'), meta: { requiresAuth: true, requiresCoach: true } }
  ]
});

router.beforeEach((to) => {
  const auth = useAuthStore();
  if (to.meta.requiresAuth && !auth.isAuthenticated) return '/login';
  if (to.meta.requiresCoach && !auth.isCoach) return '/';
  if ((to.path === '/login' || to.path === '/register') && auth.isAuthenticated) return '/';
});

export default router;
