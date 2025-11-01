import {defineStore} from 'pinia';
import {type AxiosError} from 'axios';
import type {
  ExercisePerDayViewDto,
  PaginatedGetToDoExercisesCurrentDayResponse,
  GetToDoExercisesCurrentDayRequest,
  GetAllAssignedExercisesRequest,
  PaginatedGetAllAssignedExercisesResponse
} from '@/types/exercise';
import api from "@/lib/axios.ts";

export const useExercisesStore = defineStore('exercises', {
  state: () => ({
    exercises: [] as ExercisePerDayViewDto[],
    allAssignedExercises: [] as ExercisePerDayViewDto[],
    currentPage: 1,
    pageSize: 10,
    totalCount: 0,
    totalPages: 0,
    allAssignedCurrentPage: 1,
    allAssignedPageSize: 10,
    allAssignedTotalCount: 0,
    allAssignedTotalPages: 0,
    isLoading: false,
    isLoadingAllAssigned: false,
    isRefreshing: false,
    error: null as string | null,
    hasBeenFetched: false,
    allAssignedHasBeenFetched: false,
    currentStatusFilter: null as string | null,
  }),

  getters: {
    isLoaded: (state) => state.hasBeenFetched,
    allAssignedIsLoaded: (state) => state.allAssignedHasBeenFetched,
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
        // Invalidate both today's exercises and all assigned exercises
        await this.fetchTodayExercises({
          pageNumber: this.currentPage,
          pageSize: this.pageSize,
        });
        // Also refresh the all assigned exercises view with current filter
        if (this.allAssignedHasBeenFetched) {
          await this.fetchAllAssignedExercises({
            pageNumber: this.allAssignedCurrentPage,
            pageSize: this.allAssignedPageSize,
            status: this.currentStatusFilter || undefined,
          });
        }
      } catch (e) {
        const error = e as AxiosError;
        this.error = error.message || 'Failed to complete exercise';
        console.error('Error completing exercise:', error);
      } finally {
        this.isRefreshing = false;
      }
    },

    async uncompleteExercise(exercisePlanId: number) {
      this.isRefreshing = true;
      try {
        await api.post(`api/v1/Exercises/${exercisePlanId}/uncomplete-today`);
        // Refresh both views
        await this.fetchTodayExercises({
          pageNumber: this.currentPage,
          pageSize: this.pageSize,
        });
        // Also refresh the all assigned exercises view with current filter
        if (this.allAssignedHasBeenFetched) {
          await this.fetchAllAssignedExercises({
            pageNumber: this.allAssignedCurrentPage,
            pageSize: this.allAssignedPageSize,
            status: this.currentStatusFilter || undefined,
          });
        }
      } catch (e) {
        const error = e as AxiosError;
        this.error = error.message || 'Failed to uncomplete exercise';
        console.error('Error uncompleting exercise:', error);
      } finally {
        this.isRefreshing = false;
      }
    },

    async fetchAllAssignedExercises(request: GetAllAssignedExercisesRequest) {
      this.isLoadingAllAssigned = true;
      this.error = null;

      try {
        const response = await api.get<PaginatedGetAllAssignedExercisesResponse>(
          'api/v1/Exercises/all-assigned',
          {
            params: {
              pageNumber: request.pageNumber,
              pageSize: request.pageSize,
              status: request.status || undefined,
            },
          }
        );
        this.allAssignedExercises = response.data.items;
        this.allAssignedCurrentPage = response.data.currentPage;
        this.allAssignedPageSize = response.data.pageSize;
        this.allAssignedTotalCount = response.data.totalItems;
        this.allAssignedTotalPages = response.data.totalPages;
        this.allAssignedHasBeenFetched = true;
        this.currentStatusFilter = request.status || null;
      } catch (e) {
        const error = e as AxiosError;
        this.error = error.message || 'Failed to fetch assigned exercises';
        console.error('Error fetching assigned exercises:', error);
      } finally {
        this.isLoadingAllAssigned = false;
      }
    },

    async goToPageAllAssigned(pageNumber: number, status?: string) {
      if (pageNumber < 1 || pageNumber > this.allAssignedTotalPages) {
        return;
      }
      await this.fetchAllAssignedExercises({
        pageNumber,
        pageSize: this.allAssignedPageSize,
        status,
      });
    },

    async nextPageAllAssigned() {
      if (this.allAssignedCurrentPage < this.allAssignedTotalPages) {
        await this.goToPageAllAssigned(this.allAssignedCurrentPage + 1, this.currentStatusFilter || undefined);
      }
    },

    async previousPageAllAssigned() {
      if (this.allAssignedCurrentPage > 1) {
        await this.goToPageAllAssigned(this.allAssignedCurrentPage - 1, this.currentStatusFilter || undefined);
      }
    },

    async changePageSizeAllAssigned(pageSize: number, status?: string) {
      this.allAssignedPageSize = pageSize;
      await this.fetchAllAssignedExercises({
        pageNumber: 1,
        pageSize,
        status,
      });
    },

    async filterByStatus(status: string | null) {
      await this.fetchAllAssignedExercises({
        pageNumber: 1,
        pageSize: this.allAssignedPageSize,
        status: status || undefined,
      });
    },

    invalidateTodayExercises() {
      this.clearExercises();
    },

    clearAllAssignedExercises() {
      this.allAssignedExercises = [];
      this.allAssignedCurrentPage = 1;
      this.allAssignedTotalCount = 0;
      this.allAssignedTotalPages = 0;
      this.error = null;
      this.allAssignedHasBeenFetched = false;
      this.currentStatusFilter = null;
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
