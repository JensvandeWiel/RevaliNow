import './index.css'
import {createApp} from 'vue'
import {createPinia} from 'pinia'
import App from './App.vue'
import {createRouter, createWebHistory} from 'vue-router'
import Home from "@/components/pages/Home.vue";
import Login from "@/components/pages/Login.vue";
import {useAuthStore} from "@/stores/auth-store.ts";
import AppLayout from "@/components/layouts/AppLayout.vue";


const routes = [
  {path: '/',
    component: AppLayout,
    children: [
      {path: '', component: Home, meta: {requiresAuth: true}, name: 'Thuis'},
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
router.beforeEach((to, _, next) => {
  if (to.meta['requiresAuth'] && !authStore.isAuthenticated) {
    next('/login');
  } else {
    next();
  }
})

// Set title based on route name
router.afterEach((to) => {
  const defaultTitle = 'RevaliNow';
  document.title = to.name ? `${String(to.name)} - ${defaultTitle}` : defaultTitle;
});

app.use(router)
app.mount('#app')

export { router };
