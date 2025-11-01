<script lang="ts" setup>
import type { AppointmentDto } from '@/types/appointment';
import AppointmentRow from './AppointmentRow.vue';
import Pagination from './Pagination.vue';

interface Props {
  appointments: AppointmentDto[];
  isLoading: boolean;
  currentPage: number;
  totalPages: number;
  pageSize: number;
  totalCount: number;
  pageSizes?: number[];
  emptyMessage?: string;
}

interface Emits {
  'next-page': [];
  'previous-page': [];
  'go-to-page': [pageNumber: number];
  'change-page-size': [pageSize: number];
}

withDefaults(defineProps<Props>(), {
  emptyMessage: 'Geen afspraken gevonden',
  pageSizes: () => [5, 10, 25, 50],
});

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
    :emptyMessage="emptyMessage"
    @next-page="$emit('next-page')"
    @previous-page="$emit('previous-page')"
    @go-to-page="$emit('go-to-page', $event)"
    @change-page-size="$emit('change-page-size', $event)"
  >
    <table class="table table-zebra w-full">
      <thead>
        <tr>
          <th>Datum & Tijd</th>
          <th>Type Afspraak</th>
          <th>Duur</th>
          <th>Status</th>
        </tr>
      </thead>
      <tbody>
        <AppointmentRow
          v-for="appointment in appointments"
          :key="appointment.id"
          :appointment="appointment"
        />
      </tbody>
    </table>
  </Pagination>
</template>

