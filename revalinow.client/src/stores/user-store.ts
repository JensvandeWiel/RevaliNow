import { defineStore } from "pinia";
import axios, { AxiosError } from "axios";
import type { User } from "@/types/user";
import { useAuthStore } from "@/stores/auth-store";

interface State {
  user: User | null;
  loading: boolean;
  error: string | null;
  fetchPromise: Promise<User | null> | null;
}

export const useUserStore = defineStore('user', {
  state: (): State => ({
    user: null,
    loading: false,
    error: null,
    fetchPromise: null,
  }),

  getters: {
    isLoaded: (state) => state.user !== null,
    fullName: (state) => state.user ? `${state.user.firstName} ${state.user.lastName}` : '',
    currentUser: (state) => state.user,
    hasError: (state) => state.error !== null,
  },

  actions: {
    setUser(user: User | null) {
      this.user = user;
      this.error = null;
    },

    clearUser() {
      this.user = null;
      this.error = null;
      this.fetchPromise = null;
    },

    async getUser(): Promise<User | null> {
      // If already loaded, return it
      if (this.user !== null) {
        return this.user;
      }

      // If already fetching, reuse the same promise
      if (this.fetchPromise) {
        return this.fetchPromise;
      }

      // Start a new fetch
      this.fetchPromise = this.fetchUser();
      return this.fetchPromise;
    },

    async fetchUser(): Promise<User | null> {
      this.loading = true;
      this.error = null;

      const authStore = useAuthStore();

      if (!authStore.isAuthenticated) {
        this.loading = false;
        this.error = 'Not authenticated';
        this.fetchPromise = null;
        throw new Error('Not authenticated');
      }

      try {
        const response = await axios<User>({
          method: 'get',
          url: 'auth/manage/info',
          headers: {
            'Authorization': `Bearer ${authStore.token}`,
          },
          responseType: 'json',
        });

        this.user = response.data;
        this.error = null;
        return response.data;
      } catch (e) {
        const error = e as AxiosError;

        if (error.response?.status === 401) {
          authStore.clearTokens();
          this.error = 'Unauthorized';
        } else if (error.response?.status === 400) {
          this.error = 'Bad request';
        } else if (error.response?.status === 404) {
          this.error = 'User not found';
          this.user = null;
        } else {
          this.error = error.message || 'Failed to fetch user';
        }

        throw e;
      } finally {
        this.loading = false;
        this.fetchPromise = null;
      }
    },

    refetchUser(): Promise<User | null> {
      this.fetchPromise = null;
      this.user = null;
      return this.getUser();
    }
  }
});
