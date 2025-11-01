<script lang="ts" setup>
import { computed } from 'vue';
import type { ExercisePerDayViewDto } from '@/types/exercise';
import { useExercisesStore } from '@/stores/exercises-store';
import { RotateCcw, Clock } from 'lucide-vue-next';

interface Props {
  exercise: ExercisePerDayViewDto;
}

interface Emits {
  'complete': [exercisePlanId: number];
  'uncomplete': [exercisePlanId: number];
}

const props = defineProps<Props>();
const emit = defineEmits<Emits>();

const exercisesStore = useExercisesStore();

// Check if exercise is active (start date has passed)
const isExerciseActive = computed(() => {
  const startDate = new Date(props.exercise.startDate);
  const today = new Date();
  today.setHours(0, 0, 0, 0);
  startDate.setHours(0, 0, 0, 0);
  return startDate <= today;
});

const handleComplete = () => {
  emit('complete', props.exercise.exercisePlanId);
};

const handleUncomplete = () => {
  emit('uncomplete', props.exercise.exercisePlanId);
};
</script>

<template>
  <tr :class="{ 'opacity-75': exercisesStore.isRefreshing }">
    <td class="font-semibold">{{ exercise.name }} <a class="link link-accent" :href="exercise.videoUrl" target="_blank">(video)</a></td>
    <td>{{ exercise.description }}</td>
    <td>
      <div class="flex gap-1">
        <span class="badge badge-sm">{{ exercise.sets }} sets</span>
        <span class="badge badge-sm">{{ exercise.repetitions }} reps</span>
      </div>
    </td>
    <td>
      <progress
        class="progress progress-success w-24"
        :value="exercise.frequencyCompletedCount"
        :max="exercise.frequencyPerDay"
      ></progress>
      <span class="text-xs ml-2">{{ exercise.frequencyCompletedCount }}/{{ exercise.frequencyPerDay }}</span>
    </td>
    <td>
      <div class="flex gap-2 items-center">
        <!-- Complete Button -->
        <button
          class="btn btn-sm flex items-center justify-center"
          :disabled="!isExerciseActive || exercise.frequencyCompletedCount >= exercise.frequencyPerDay || exercisesStore.isRefreshing"
          :class="[
            !isExerciseActive ? 'btn-disabled btn-ghost' : (exercise.frequencyCompletedCount >= exercise.frequencyPerDay ? 'btn-success btn-disabled' : 'btn-primary')
          ]"
          @click="handleComplete"
          :title="!isExerciseActive ? 'Oefening nog niet actief' : ''"
        >
          <span v-if="exercisesStore.isRefreshing" class="loading loading-spinner loading-xs"></span>
          <span v-else-if="!isExerciseActive" class="flex items-center gap-1">
            <Clock class="w-4 h-4" />
            <span class="hidden sm:inline">Niet actief</span>
          </span>
          <span v-else-if="exercise.frequencyCompletedCount >= exercise.frequencyPerDay">✓ Klaar</span>
          <span v-else>Voltooi 1</span>
        </button>

        <!-- Undo Button -->
        <button
          v-if="exercise.frequencyCompletedCount > 0"
          class="btn btn-sm btn-ghost gap-2"
          :disabled="exercisesStore.isRefreshing"
          @click="handleUncomplete"
          title="Ongedaan maken"
        >
          <RotateCcw class="w-4 h-4" />
        </button>
      </div>
    </td>
  </tr>
</template>

<style scoped>
</style>
