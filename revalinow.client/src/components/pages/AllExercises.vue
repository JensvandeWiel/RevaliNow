<script setup lang="ts">
import { onMounted, ref, computed } from 'vue';
import { useExercisesStore } from '@/stores/exercises-store';
import { AlertCircle } from 'lucide-vue-next';
import ExerciseCard from '@/components/ui/ExerciseCard.vue';
import ExerciseFilter from '@/components/ui/ExerciseFilter.vue';
import ExercisePagination from '@/components/ui/ExercisePagination.vue';
import LoadingState from '@/components/ui/LoadingState.vue';
import EmptyState from '@/components/ui/EmptyState.vue';

const exercisesStore = useExercisesStore();
const selectedStatus = ref<string | null>(null);

const statusOptions = [
  { value: null, label: 'Alle oefeningen' },
  { value: 'pending', label: 'Nog te doen' },
  { value: 'completed', label: 'Afgerond' },
];

const emptyStateMessage = computed(() => {
  if (selectedStatus.value === 'pending') {
    return 'Je hebt momenteel geen oefeningen met status "Nog te doen".';
  } else if (selectedStatus.value === 'completed') {
    return 'Je hebt momenteel geen oefeningen met status "Afgerond".';
  }
  return 'Je hebt momenteel geen oefeningen toegewezen.';
});

onMounted(async () => {
  if (!exercisesStore.allAssignedIsLoaded) {
    await exercisesStore.fetchAllAssignedExercises({
      pageNumber: 1,
      pageSize: 10,
      status: selectedStatus.value || undefined,
    });
  }
});

const handleStatusChange = async (status: string | null) => {
  selectedStatus.value = status;
  await exercisesStore.filterByStatus(status);
};

const handlePreviousPage = async () => {
  await exercisesStore.previousPageAllAssigned();
};

const handleNextPage = async () => {
  await exercisesStore.nextPageAllAssigned();
};

const goToPage = async (pageNumber: number) => {
  await exercisesStore.goToPageAllAssigned(pageNumber, selectedStatus.value || undefined);
};
</script>

<template>
  <div class="flex flex-col gap-4 h-full w-full">
    <!-- Header -->
    <div class="card bg-base-100">
      <div class="card-body">
        <h1 class="card-title text-2xl">Mijn Oefeningen</h1>
        <p class="text-base-content/70">Bekijk alle jou toegewezen fysio-oefeningen</p>
        <ExerciseFilter
          :selected-status="selectedStatus"
          :status-options="statusOptions"
          @status-change="handleStatusChange"
        />
      </div>
    </div>

    <!-- Loading State -->
    <LoadingState v-if="exercisesStore.isLoadingAllAssigned" message="Oefeningen laden..." />

    <!-- Error State -->
    <div v-else-if="exercisesStore.error" class="alert alert-error">
      <AlertCircle class="w-5 h-5" />
      <span>{{ exercisesStore.error }}</span>
    </div>

    <!-- Empty State -->
    <EmptyState
      v-else-if="!exercisesStore.allAssignedExercises || exercisesStore.allAssignedExercises.length === 0"
      :message="emptyStateMessage"
    />

    <!-- Exercises List -->
    <div v-else-if="exercisesStore.allAssignedExercises && exercisesStore.allAssignedExercises.length > 0" class="flex flex-col gap-4 flex-1 overflow-y-auto">
      <ExerciseCard
        v-for="exercise in exercisesStore.allAssignedExercises"
        :key="exercise.exercisePlanId"
        :exercise="exercise"
        :show-video="true"
        :show-complete-buttons="true"
      />
    </div>

    <!-- Pagination -->
    <ExercisePagination
      :current-page="exercisesStore.allAssignedCurrentPage"
      :total-pages="exercisesStore.allAssignedTotalPages"
      :total-count="exercisesStore.allAssignedTotalCount"
      :is-loading="exercisesStore.isLoadingAllAssigned"
      @previous="handlePreviousPage"
      @next="handleNextPage"
      @go-to-page="goToPage"
    />
  </div>
</template>

<style scoped>
</style>
