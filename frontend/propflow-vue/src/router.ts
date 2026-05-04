import { createRouter, createWebHistory } from 'vue-router';
import LoginView from './views/LoginView.vue';
import DashboardView from './views/DashboardView.vue';
import PropertiesView from './views/PropertiesView.vue';
import MaintenanceView from './views/MaintenanceView.vue';
import { isAuthenticated } from './services/apiClient';

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', redirect: '/dashboard' },
    { path: '/login', component: LoginView },
    { path: '/dashboard', component: DashboardView, meta: { requiresAuth: true } },
    { path: '/properties', component: PropertiesView, meta: { requiresAuth: true } },
    { path: '/maintenance', component: MaintenanceView, meta: { requiresAuth: true } }
  ]
});

router.beforeEach((to) => {
  if (to.meta.requiresAuth && !isAuthenticated()) {
    return '/login';
  }
});

export default router;
