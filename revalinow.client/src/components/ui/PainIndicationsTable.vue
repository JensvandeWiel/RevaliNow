<script lang="ts" setup>
import type { PainIndication } from '@/types/painIndication';
import PainIndicationRow from './PainIndicationRow.vue';
import Pagination from './Pagination.vue';

interface Props {
  indications: PainIndication[];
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
    emptyMessage="Geen pijnregistraties gevonden"
    @next-page="$emit('next-page')"
    @previous-page="$emit('previous-page')"
    @go-to-page="$emit('go-to-page', $event)"
    @change-page-size="$emit('change-page-size', $event)"
  >
    <table class="table table-zebra w-full">
      <thead>
        <tr>
          <th>Datum</th>
          <th>Pijnniveau</th>
          <th>Opmerking</th>
        </tr>
      </thead>
      <tbody>
        <PainIndicationRow
          v-for="indication in indications"
          :key="indication.id"
          :indication="indication"
        />
      </tbody>
    </table>
  </Pagination>
</template>
