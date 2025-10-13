import axios from 'axios';
import { useAuthStore } from '@/stores/auth-store';
import { router } from '@/main';
import {NotificationType, useNotifyStore} from "@/stores/notify-store.ts";

const api = axios.create();

// Request interceptor: add token to /api requests
api.interceptors.request.use((config) => {
  const authStore = useAuthStore();
  if (config.url && config.url.startsWith('/api')) {
    if (authStore.token) {
      config.headers = config.headers || {};
      config.headers['Authorization'] = `Bearer ${authStore.token}`;
      console.log(`[Axios] Attached token to request for ${config.url}`);
    } else {
      console.log(`[Axios] No token available for ${config.url}`);
    }
  }
  return config;
});

// Response interceptor: refresh token if expired
api.interceptors.response.use(
  (response) => response,
  async (error) => {
    const authStore = useAuthStore();
    const notifyStore = useNotifyStore();
    const originalRequest = error.config;
    if (error.response && error.response.status === 401 && !originalRequest._retry) {
      console.log(`[Axios] 401 detected for ${originalRequest.url}, attempting token refresh...`);
      originalRequest._retry = true;
      try {
        await authStore.refresh();
        console.log('[Axios] Token refresh successful, retrying original request.');
        originalRequest.headers['Authorization'] = `Bearer ${authStore.token}`;
        return api(originalRequest);
      } catch (refreshError) {
        console.log('[Axios] Token refresh failed, clearing tokens and redirecting to login.');
        authStore.clearTokens();
        router.push('/login');
        notifyStore.notify("Sessie is verlopen, log opnieuw in", NotificationType.Error);
        return Promise.reject(new Error('Session expired. Please log in again.'));
      }
    }
    if (error.response && error.response.status === 401) {
      console.log(`[Axios] 401 detected for ${originalRequest.url}, but refresh already attempted.`);
      authStore.clearTokens();
    }
    return Promise.reject(error);
  }
);

export default api;
