import {defineStore} from 'pinia';
import {type AxiosError} from 'axios';
import type {
  GetPainIndicationsRequest,
  PaginatedPainIndicationResponse,
  PainIndication
} from '@/types/painIndication';
import api from "@/lib/axios.ts";

export const usePainIndicationStore = defineStore('painIndication', {
  state: () => ({
    painIndications: [] as PainIndication[],
    currentPage: 1,
    pageSize: 10,
    totalCount: 0,
    totalPages: 0,
    isLoading: false,
    error: null as string | null,
    hasBeenFetched: false,
  }),

  getters: {
    isLoaded: (state) => state.hasBeenFetched,
  },

  actions: {
    async fetchPainIndications(request: GetPainIndicationsRequest) {
      this.isLoading = true;
      this.error = null;

      try {
        const response = await api.get<PaginatedPainIndicationResponse>(
          'api/v1/PainIndications',
          {
            params: {
              pageNumber: request.pageNumber,
              pageSize: request.pageSize,
            },
          }
        );
        this.painIndications = response.data.items;
        this.currentPage = response.data.currentPage;
        this.pageSize = response.data.pageSize;
        this.totalCount = response.data.totalItems;
        this.totalPages = response.data.totalPages;
        this.hasBeenFetched = true;
      } catch (e) {
        const error = e as AxiosError;
        this.error = error.message || 'Failed to fetch pain indications';
        console.error('Error fetching pain indications:', error);
      } finally {
        this.isLoading = false;
      }
    },

    async goToPage(pageNumber: number) {
      if (pageNumber < 1 || pageNumber > this.totalPages) {
        return;
      }
      await this.fetchPainIndications({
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
      await this.fetchPainIndications({
        pageNumber: 1,
        pageSize,
      });
    },

    async createPainIndication(painLevel: number, explanation?: string) {
      this.isLoading = true;
      this.error = null;

      try {
        const response = await api.post<PainIndication>(
          'api/v1/PainIndications',
          {
            painLevel,
            explanation: explanation || null,
          }
        );

        // Refresh the list to show the new pain indication
        await this.fetchPainIndications({
          pageNumber: 1,
          pageSize: this.pageSize,
        });

        return response.data;
      } catch (e) {
        const error = e as AxiosError;
        this.error = error.message || 'Failed to create pain indication';
        console.error('Error creating pain indication:', error);
        throw error;
      } finally {
        this.isLoading = false;
      }
    },

    clearPainIndications() {
      this.painIndications = [];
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
