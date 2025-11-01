<script lang="ts" setup>
import type { ExercisePerDayViewDto } from '@/types/exercise';
import { useExercisesStore } from '@/stores/exercises-store';

interface Props {
  exercise: ExercisePerDayViewDto;
}

interface Emits {
  'complete': [exercisePlanId: number];
}

const props = defineProps<Props>();
const emit = defineEmits<Emits>();

const exercisesStore = useExercisesStore();

const handleComplete = () => {
  emit('complete', props.exercise.exercisePlanId);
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
      <button
        class="btn btn-sm flex items-center justify-center"
        :disabled="exercise.frequencyCompletedCount >= exercise.frequencyPerDay || exercisesStore.isRefreshing"
        :class="exercise.frequencyCompletedCount >= exercise.frequencyPerDay ? 'btn-success btn-disabled' : 'btn-primary'"
        @click="handleComplete"
      >
        <span v-if="exercisesStore.isRefreshing" class="loading loading-spinner loading-xs"></span>
        <span v-else-if="exercise.frequencyCompletedCount >= exercise.frequencyPerDay">✓ Klaar</span>
        <span v-else>Voltooi 1</span>
      </button>
    </td>
  </tr>
</template>

<style scoped>
</style>
