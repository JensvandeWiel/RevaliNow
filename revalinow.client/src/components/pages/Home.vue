<script lang="ts" setup>
import {useUserStore} from "@/stores/user-store.ts";
import {usePainIndicationStore} from "@/stores/pain-indication-store.ts";
import {useExercisesStore} from "@/stores/exercises-store.ts";
import {useAppointmentsStore} from "@/stores/appointments-store.ts";
import {onMounted} from "vue";
import PainIndicationsTable from "@/components/ui/PainIndicationsTable.vue";
import ExercisesTable from "@/components/ui/ExercisesTable.vue";
import NextAppointmentCard from "@/components/ui/NextAppointmentCard.vue";

const userStore = useUserStore();
const painIndicationsStore = usePainIndicationStore();
const exercisesStore = useExercisesStore();
const appointmentsStore = useAppointmentsStore();

onMounted(async () => {
  if (!appointmentsStore.isLoaded) {
    await appointmentsStore.fetchNextAppointment();
  }

  if (!painIndicationsStore.isLoaded) {
    await painIndicationsStore.fetchPainIndications({
      pageNumber: 1,
      pageSize: 5,
    });
  }

  if (!exercisesStore.isLoaded) {
    await exercisesStore.fetchTodayExercises({
      pageNumber: 1,
      pageSize: 5,
    });
  }
});
</script>

<template>
<div class="flex flex-col gap-4 h-full">
  <div class="card bg-base-100 h-32 flex-shrink-0">
    <div class="card-body">
      <h2 class="card-title">Welkom bij RevaliNow, {{userStore.fullName}}!</h2>
      <p>Gebruik het menu aan de linkerkant om te navigeren.</p>
    </div>
  </div>

  <div class="card bg-base-100 flex-shrink-0">
    <div class="card-body">
      <NextAppointmentCard
        :appointment="appointmentsStore.nextAppointment"
        :isLoading="appointmentsStore.isLoading"
      />
    </div>
  </div>

  <div class="card bg-base-100 flex flex-col overflow-hidden min-h-96">
    <div class="card-body flex flex-col h-full overflow-auto">
      <h2 class="card-title">Geplande oefeningen voor vandaag</h2>

      <div class="overflow-auto flex-1">
        <ExercisesTable
          :exercises="exercisesStore.exercises"
          :isLoading="exercisesStore.isLoading"
          :currentPage="exercisesStore.currentPage"
          :totalPages="exercisesStore.totalPages"
          :pageSize="exercisesStore.pageSize"
          :totalCount="exercisesStore.totalCount"
          @next-page="exercisesStore.nextPage"
          @previous-page="exercisesStore.previousPage"
          @change-page-size="exercisesStore.changePageSize"
          @complete-exercise="exercisesStore.completeExercise"
          @uncomplete-exercise="exercisesStore.uncompleteExercise"
        />
      </div>
    </div>
  </div>

  <div class="card bg-base-100 flex flex-col overflow-hidden min-h-96">
    <div class="card-body flex flex-col h-full overflow-auto">
      <h2 class="card-title">Pijnregistraties</h2>

      <div class="overflow-auto flex-1">
        <PainIndicationsTable
          :indications="painIndicationsStore.painIndications"
          :isLoading="painIndicationsStore.isLoading"
          :currentPage="painIndicationsStore.currentPage"
          :totalPages="painIndicationsStore.totalPages"
          :pageSize="painIndicationsStore.pageSize"
          :totalCount="painIndicationsStore.totalCount"
          @next-page="painIndicationsStore.nextPage"
          @previous-page="painIndicationsStore.previousPage"
          @change-page-size="painIndicationsStore.changePageSize"
        />
      </div>
    </div>
  </div>
</div>
</template>

<style scoped>

</style>
