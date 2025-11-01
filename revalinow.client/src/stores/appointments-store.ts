import {defineStore} from 'pinia';
import {type AxiosError} from 'axios';
import type {AppointmentDto} from '@/types/appointment';
import api from "@/lib/axios.ts";

export const useAppointmentsStore = defineStore('appointments', {
  state: () => ({
    nextAppointment: null as AppointmentDto | null,
    isLoading: false,
    error: null as string | null,
    hasBeenFetched: false,
  }),

  getters: {
    isLoaded: (state) => state.hasBeenFetched,
    hasNextAppointment: (state) => state.nextAppointment !== null,
  },

  actions: {
    async fetchNextAppointment() {
      this.isLoading = true;
      this.error = null;

      try {
        const response = await api.get<AppointmentDto>(
          'api/v1/Appointments/next'
        );
        this.nextAppointment = response.data;
        this.hasBeenFetched = true;
      } catch (e) {
        const error = e as AxiosError;
        // 404 means no next appointment, not really an error
        if (error.response?.status !== 404) {
          this.error = error.message || 'Failed to fetch next appointment';
          console.error('Error fetching next appointment:', error);
        }
        this.nextAppointment = null;
        this.hasBeenFetched = true;
      } finally {
        this.isLoading = false;
      }
    },

    clearAppointments() {
      this.nextAppointment = null;
      this.error = null;
      this.hasBeenFetched = false;
    },

    setError(error: string | null) {
      this.error = error;
    },
  },
});
