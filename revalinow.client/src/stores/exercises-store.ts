import {defineStore} from 'pinia';
import {type AxiosError} from 'axios';
import type {
  ExercisePerDayViewDto,
  PaginatedGetToDoExercisesCurrentDayResponse,
  GetToDoExercisesCurrentDayRequest
} from '@/types/exercise';
import api from "@/lib/axios.ts";

export const useExercisesStore = defineStore('exercises', {
  state: () => ({
    exercises: [] as ExercisePerDayViewDto[],
    currentPage: 1,
    pageSize: 10,
    totalCount: 0,
    totalPages: 0,
    isLoading: false,
    isRefreshing: false,
    error: null as string | null,
    hasBeenFetched: false,
  }),

  getters: {
    isLoaded: (state) => state.hasBeenFetched,
  },

  actions: {
    async fetchTodayExercises(request: GetToDoExercisesCurrentDayRequest) {
      this.isLoading = true;
      this.error = null;

      try {
        const response = await api.get<PaginatedGetToDoExercisesCurrentDayResponse>(
          'api/v1/Exercises/todo/current-day',
          {
            params: {
              pageNumber: request.pageNumber,
              pageSize: request.pageSize,
            },
          }
        );
        this.exercises = response.data.items;
        this.currentPage = response.data.currentPage;
        this.pageSize = response.data.pageSize;
        this.totalCount = response.data.totalItems;
        this.totalPages = response.data.totalPages;
        this.hasBeenFetched = true;
      } catch (e) {
        const error = e as AxiosError;
        this.error = error.message || 'Failed to fetch exercises';
        console.error('Error fetching exercises:', error);
      } finally {
        this.isLoading = false;
      }
    },

    async goToPage(pageNumber: number) {
      if (pageNumber < 1 || pageNumber > this.totalPages) {
        return;
      }
      await this.fetchTodayExercises({
        pageNumber,
        pageSize: this.pageSize,
      });
    },

    async nextPage() {
      if (this.currentPage < this.totalPages) {
        await this.goToPage(this.currentPage + 1);
      }
    },

    async previousPage() {
      if (this.currentPage > 1) {
        await this.goToPage(this.currentPage - 1);
      }
    },

    async changePageSize(pageSize: number) {
      this.pageSize = pageSize;
      await this.fetchTodayExercises({
        pageNumber: 1,
        pageSize,
      });
    },

    async completeExercise(exercisePlanId: number) {
      this.isRefreshing = true;
      try {
        await api.post(`api/v1/Exercises/${exercisePlanId}/complete-one-today`);
        // Refresh the exercises after completing one - keep showing old data until new is loaded
        await this.fetchTodayExercises({
          pageNumber: this.currentPage,
          pageSize: this.pageSize,
        });
      } catch (e) {
        const error = e as AxiosError;
        this.error = error.message || 'Failed to complete exercise';
        console.error('Error completing exercise:', error);
      } finally {
        this.isRefreshing = false;
      }
    },

    clearExercises() {
      this.exercises = [];
      this.currentPage = 1;
      this.totalCount = 0;
      this.totalPages = 0;
      this.error = null;
      this.hasBeenFetched = false;
    },

    setError(error: string | null) {
      this.error = error;
    },
  },
});
