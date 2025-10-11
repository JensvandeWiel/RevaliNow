import './index.css'
import {createApp} from 'vue'
import { createPinia } from 'pinia'
import App from './App.vue'
import { createMemoryHistory, createRouter } from 'vue-router'
import Home from "@/components/pages/Home.vue";


const routes = [
  { path: '/', component: Home },
]

export const router = createRouter({
  history: createMemoryHistory(),
  routes,
})

const app = createApp(App)
const pinia = createPinia()

app.use(router)
app.use(pinia)
app.mount('#app')
