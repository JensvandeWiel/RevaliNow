<script lang="ts" setup>
import type { ExercisePerDayViewDto } from '@/types/exercise';
import ExerciseRow from './ExerciseRow.vue';
import Pagination from './Pagination.vue';

interface Props {
  exercises: ExercisePerDayViewDto[];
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
  'complete-exercise': [exercisePlanId: number];
  'uncomplete-exercise': [exercisePlanId: number];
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
    emptyMessage="Geen oefeningen voor vandaag"
    @next-page="$emit('next-page')"
    @previous-page="$emit('previous-page')"
    @go-to-page="$emit('go-to-page', $event)"
    @change-page-size="$emit('change-page-size', $event)"
  >
    <table class="table table-zebra w-full">
      <thead>
        <tr>
          <th>Oefening</th>
          <th>Beschrijving</th>
          <th>Sets/Reps</th>
          <th>Voortgang</th>
          <th>Actie</th>
        </tr>
      </thead>
      <tbody>
        <ExerciseRow
          v-for="exercise in exercises"
          :key="exercise.exercisePlanId"
          :exercise="exercise"
          @complete="$emit('complete-exercise', $event)"
          @uncomplete="$emit('uncomplete-exercise', $event)"
        />
      </tbody>
    </table>
  </Pagination>
</template>

<style scoped>
</style>
