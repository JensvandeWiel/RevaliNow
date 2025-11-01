import './index.css'
import {createApp} from 'vue'
import {createPinia} from 'pinia'
import App from './App.vue'
import {createRouter, createWebHistory} from 'vue-router'
import Home from "@/components/pages/Home.vue";
import Login from "@/components/pages/Login.vue";
import AllExercises from "@/components/pages/AllExercises.vue";
import PainMonitoring from "@/components/pages/PainMonitoring.vue";
import NotesPage from "@/components/pages/NotesPage.vue";
import AppointmentsPage from "@/components/pages/AppointmentsPage.vue";
import {useAuthStore} from "@/stores/auth-store.ts";
import {useUserStore} from "@/stores/user-store.ts";
import AppLayout from "@/components/layouts/AppLayout.vue";


const routes = [
  {path: '/',
    component: AppLayout,
    children: [
      {path: '', component: Home, meta: {requiresAuth: true}, name: 'Thuis'},
      {path: 'oefeningen', component: AllExercises, meta: {requiresAuth: true}, name: 'Mijn Oefeningen'},
      {path: 'pijnmonitoring', component: PainMonitoring, meta: {requiresAuth: true}, name: 'Pijnmonitoring'},
      {path: 'activiteiten', component: NotesPage, meta: {requiresAuth: true}, name: 'Activiteiten'},
      {path: 'afspraken', component: AppointmentsPage, meta: {requiresAuth: true}, name: 'Mijn Afspraken'},
    ]
  },

  {path: '/login', component: Login, meta: {requiresAuth: false}, name: 'Inloggen'},
  {path: '/:pathMatch(.*)*', redirect: '/'},
]


const app = createApp(App)
const pinia = createPinia()
app.use(pinia)

const authStore = useAuthStore();

const router = createRouter({
  history: createWebHistory(),
  routes,
})
// Replace single auth check with ordered checks:
// 1) requiresAuth (redirect to /login if not authenticated)
// 2) requiresOneOfRoles (fetches user if needed and checks roles)
router.beforeEach(async (to, _, next) => {
  // 1) Auth check
  if (to.meta['requiresAuth'] && !authStore.isAuthenticated) {
    return next('/login');
  }

  // 2) Roles check (runs after auth check)
  const requiredRoles = to.meta['requiresOneOfRoles'] as string[] | undefined;
  if (requiredRoles && requiredRoles.length > 0) {
    // Ensure user is authenticated before attempting to fetch user info
    if (!authStore.isAuthenticated) {
      return next('/login');
    }

    const userStore = useUserStore();

    try {
      await userStore.getUser();
    } catch (e) {
      // If fetching user failed (e.g. token expired), redirect to login
      return next('/login');
    }

    const userRoles = userStore.currentUser?.roles || [];
    const hasRequiredRole = requiredRoles.some(r => userRoles.includes(r));

    if (!hasRequiredRole) {
      return next('/');
    }
  }

  return next();
})

// Set title based on route name
router.afterEach((to) => {
  const defaultTitle = 'RevaliNow';
  document.title = to.name ? `${String(to.name)} - ${defaultTitle}` : defaultTitle;
});

app.use(router)
app.mount('#app')

export { router };
