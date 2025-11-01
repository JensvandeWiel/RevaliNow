import {defineStore} from 'pinia';
import api from '@/lib/axios';
import type {AxiosResponse} from 'axios';


export interface NoteDTO {
  id: number;
  createdAt: string; // ISO
  content: string;
}

export interface PaginatedResponse<T> {
  totalItems: number;
  totalPages: number;
  currentPage: number;
  pageSize: number;
  items: T[];
}

export const useNotesStore = defineStore('notes', {
  state: () => ({
    notes: [] as NoteDTO[],
    isLoading: false,
    error: null as string | null,
    currentPage: 1,
    totalPages: 1,
    pageSize: 10,
    totalCount: 0,
  }),

  getters: {
    notesChronological: (state) => [...state.notes].sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime()),
  },

  actions: {
    setError(msg: string | null) {
      this.error = msg;
    },

    async fetchNotes(pageNumber = 1, pageSize = 10) {
      this.isLoading = true;
      this.setError(null);
      try {
        const response: AxiosResponse<PaginatedResponse<NoteDTO>> = await api.get('/api/v1/notes', { params: { pageNumber, pageSize } });
        this.notes = response.data.items;
        this.currentPage = response.data.currentPage;
        this.totalPages = response.data.totalPages;
        this.pageSize = response.data.pageSize;
        this.totalCount = response.data.totalItems;
        return this.notes;
      } catch (e: any) {
        this.setError(e?.response?.data?.message ?? e?.message ?? 'Kon notities niet laden');
        throw e;
      } finally {
        this.isLoading = false;
      }
    },

    async nextPage() {
      if (this.currentPage < this.totalPages) {
        await this.fetchNotes(this.currentPage + 1, this.pageSize);
      }
    },

    async previousPage() {
      if (this.currentPage > 1) {
        await this.fetchNotes(this.currentPage - 1, this.pageSize);
      }
    },

    async changePageSize(pageSize: number) {
      await this.fetchNotes(1, pageSize);
    },

    async createNote(payload: { content: string }) {
      this.setError(null);
      try {
        await api.post('/api/v1/notes', payload);
        // After create, refresh list
        await this.fetchNotes(1, this.pageSize);
      } catch (e: any) {
        this.setError(e?.response?.data?.message ?? e?.message ?? 'Kon notitie niet aanmaken');
        throw e;
      }
    },

    async updateNote(id: number, payload: { content: string }) {
      this.setError(null);
      try {
        const response: AxiosResponse<NoteDTO> = await api.put(`/api/v1/notes/${id}`, payload);
        const updated = response.data;
        // update local copy
        const idx = this.notes.findIndex((n) => n.id === updated.id);
        if (idx >= 0) this.notes.splice(idx, 1, updated);
        return updated;
      } catch (e: any) {
        this.setError(e?.response?.data?.message ?? e?.message ?? 'Kon notitie niet bijwerken');
        throw e;
      }
    },

    async deleteNote(id: number) {
      this.setError(null);
      try {
        await api.delete(`/api/v1/notes/${id}`);
        this.notes = this.notes.filter((n) => n.id !== id);
        // Refresh to update pagination
        await this.fetchNotes(this.currentPage, this.pageSize);
      } catch (e: any) {
        this.setError(e?.response?.data?.message ?? e?.message ?? 'Kon notitie niet verwijderen');
        throw e;
      }
    }
  }
});
