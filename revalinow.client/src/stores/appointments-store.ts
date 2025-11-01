import {defineStore} from 'pinia';
import {type AxiosError, type AxiosResponse} from 'axios';
import type {AppointmentDto} from '@/types/appointment';
import api from "@/lib/axios.ts";

export interface PaginatedResponse<T> {
  totalItems: number;
  totalPages: number;
  currentPage: number;
  pageSize: number;
  items: T[];
}

export const useAppointmentsStore = defineStore('appointments', {
  state: () => ({
    nextAppointment: null as AppointmentDto | null,
    futureAppointments: [] as AppointmentDto[],
    pastAppointments: [] as AppointmentDto[],
    isLoading: false,
    error: null as string | null,
    hasBeenFetched: false,
    currentFuturePage: 1,
    totalFuturePages: 1,
    pageSize: 10,
    totalFutureCount: 0,
    currentPastPage: 1,
    totalPastPages: 1,
    totalPastCount: 0,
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

    async fetchFutureAppointments(pageNumber = 1, pageSize = 10) {
      this.isLoading = true;
      this.error = null;

      try {
        const response: AxiosResponse<PaginatedResponse<AppointmentDto>> = await api.get(
          'api/v1/Appointments/future',
          { params: { pageNumber, pageSize } }
        );
        this.futureAppointments = response.data.items;
        this.currentFuturePage = response.data.currentPage;
        this.totalFuturePages = response.data.totalPages;
        this.pageSize = response.data.pageSize;
        this.totalFutureCount = response.data.totalItems;
      } catch (e) {
        const error = e as AxiosError;
        this.error = error.message || 'Failed to fetch future appointments';
        console.error('Error fetching future appointments:', error);
      } finally {
        this.isLoading = false;
      }
    },

    async fetchPastAppointments(pageNumber = 1, pageSize = 10) {
      this.isLoading = true;
      this.error = null;

      try {
        const response: AxiosResponse<PaginatedResponse<AppointmentDto>> = await api.get(
          'api/v1/Appointments/past',
          { params: { pageNumber, pageSize } }
        );
        this.pastAppointments = response.data.items;
        this.currentPastPage = response.data.currentPage;
        this.totalPastPages = response.data.totalPages;
        this.pageSize = response.data.pageSize;
        this.totalPastCount = response.data.totalItems;
      } catch (e) {
        const error = e as AxiosError;
        this.error = error.message || 'Failed to fetch past appointments';
        console.error('Error fetching past appointments:', error);
      } finally {
        this.isLoading = false;
      }
    },

    async nextFuturePage() {
      if (this.currentFuturePage < this.totalFuturePages) {
        await this.fetchFutureAppointments(this.currentFuturePage + 1, this.pageSize);
      }
    },

    async previousFuturePage() {
      if (this.currentFuturePage > 1) {
        await this.fetchFutureAppointments(this.currentFuturePage - 1, this.pageSize);
      }
    },

    async changeFuturePageSize(pageSize: number) {
      await this.fetchFutureAppointments(1, pageSize);
    },

    async nextPastPage() {
      if (this.currentPastPage < this.totalPastPages) {
        await this.fetchPastAppointments(this.currentPastPage + 1, this.pageSize);
      }
    },

    async previousPastPage() {
      if (this.currentPastPage > 1) {
        await this.fetchPastAppointments(this.currentPastPage - 1, this.pageSize);
      }
    },

    async changePastPageSize(pageSize: number) {
      await this.fetchPastAppointments(1, pageSize);
    },

    clearAppointments() {
      this.nextAppointment = null;
      this.futureAppointments = [];
      this.pastAppointments = [];
      this.error = null;
      this.hasBeenFetched = false;
    },

    setError(error: string | null) {
      this.error = error;
    },
  },
});
