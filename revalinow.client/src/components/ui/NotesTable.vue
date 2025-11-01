<script lang="ts" setup>
import type { NoteDTO } from '@/stores/notes-store';
import NoteRow from './NoteRow.vue';
import Pagination from './Pagination.vue';

interface Props {
  notes: NoteDTO[];
  isLoading: boolean;
  currentPage: number;
  totalPages: number;
  pageSize: number;
  totalCount: number;
  pageSizes?: number[];
}

interface Emits {
  'next-page': [];
  'previous-page': [];
  'go-to-page': [pageNumber: number];
  'change-page-size': [pageSize: number];
}

defineProps<Props>();
defineEmits<Emits>();
</script>

<template>
  <Pagination
    :isLoading="isLoading"
    :currentPage="currentPage"
    :totalPages="totalPages"
    :pageSize="pageSize"
    :totalCount="totalCount"
    :pageSizes="pageSizes"
    emptyMessage="Geen activiteiten gevonden"
    @next-page="$emit('next-page')"
    @previous-page="$emit('previous-page')"
    @go-to-page="$emit('go-to-page', $event)"
    @change-page-size="$emit('change-page-size', $event)"
  >
    <table class="table table-zebra w-full">
      <thead>
        <tr>
          <th>Datum & Tijd</th>
          <th>Beschrijving</th>
          <th class="text-right">Acties</th>
        </tr>
      </thead>
      <tbody>
        <NoteRow
          v-for="note in notes"
          :key="note.id"
          :note="note"
        />
      </tbody>
    </table>
  </Pagination>
</template>

