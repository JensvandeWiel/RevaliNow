<script setup lang="ts">
import { computed, ref } from 'vue';
import type { ExercisePerDayViewDto } from '@/types/exercise';
import { Play, CheckCircle2, Clock, AlertCircle, Loader, RotateCcw } from 'lucide-vue-next';
import { useExercisesStore } from '@/stores/exercises-store';

interface Props {
  exercise: ExercisePerDayViewDto;
  showVideo?: boolean;
  showCompleteButton?: boolean;
  showCheckbox?: boolean;
  showCompleteButtons?: boolean;
}

const props = withDefaults(defineProps<Props>(), {
  showVideo: true,
  showCompleteButton: false,
  showCheckbox: false,
  showCompleteButtons: false,
});

const exercisesStore = useExercisesStore();
const isCompletingExercise = ref(false);

// Check if exercise is active (start date has passed)
const isExerciseActive = computed(() => {
  const startDate = new Date(props.exercise.startDate);
  const today = new Date();
  today.setHours(0, 0, 0, 0);
  startDate.setHours(0, 0, 0, 0);
  return startDate <= today;
});

// Check if exercise can be toggled (only if active)
const canToggleExercise = computed(() => {
  return isExerciseActive.value;
});

const isYoutubeUrl = computed(() => {
  return props.exercise.videoUrl.includes('youtube.com') || props.exercise.videoUrl.includes('youtu.be');
});

const isPlaceholder = computed(() => {
  return props.exercise.videoUrl.toLowerCase().includes('placeholder');
});

const youtubeEmbedUrl = computed(() => {
  if (!isYoutubeUrl.value) return '';

  const url = props.exercise.videoUrl;
  let videoId: string = '';

  if (url.includes('youtube.com/watch?v=')) {
    videoId = url.split('v=')[1]?.split('&')[0] ?? '';
  } else if (url.includes('youtu.be/')) {
    videoId = url.split('youtu.be/')[1]?.split('?')[0] ?? '';
  }

  return videoId ? `https://www.youtube.com/embed/${videoId}` : '';
});

const statusBadge = computed(() => {
  return props.exercise.isCompleted
    ? { color: 'badge-success', text: 'Afgerond', icon: CheckCircle2 }
    : { color: 'badge-warning', text: 'Nog te doen', icon: Clock };
});

const StatusIcon = statusBadge.value.icon;

const formattedStartDate = computed(() => {
  return new Date(props.exercise.startDate).toLocaleDateString('nl-NL', {
    year: 'numeric',
    month: 'long',
    day: 'numeric',
  });
});

const formattedEndDate = computed(() => {
  return new Date(props.exercise.endDate).toLocaleDateString('nl-NL', {
    year: 'numeric',
    month: 'long',
    day: 'numeric',
  });
});

const handleCompleteExercise = async () => {
  isCompletingExercise.value = true;
  try {
    await exercisesStore.completeExercise(props.exercise.exercisePlanId);
  } finally {
    isCompletingExercise.value = false;
  }
};

const handleUncompleteExercise = async () => {
  isCompletingExercise.value = true;
  try {
    await exercisesStore.uncompleteExercise(props.exercise.exercisePlanId);
  } finally {
    isCompletingExercise.value = false;
  }
};

const handleToggleCheckbox = async (checked: boolean) => {
  if (!canToggleExercise.value) return;

  isCompletingExercise.value = true;
  try {
    if (checked) {
      // Mark as complete
      await exercisesStore.completeExercise(props.exercise.exercisePlanId);
    } else {
      // Mark as incomplete
      await exercisesStore.uncompleteExercise(props.exercise.exercisePlanId);
    }
  } finally {
    isCompletingExercise.value = false;
  }
};

const isCheckboxChecked = computed(() => {
  return props.exercise.frequencyCompletedCount >= props.exercise.frequencyPerDay;
});

const isExerciseCompleted = computed(() => {
  return props.exercise.frequencyCompletedCount >= props.exercise.frequencyPerDay;
});
</script>

<template>
  <div class="card bg-base-100 shadow-md hover:shadow-lg transition-shadow">
    <div class="card-body">
      <!-- Header with Title and Status -->
      <div class="flex items-start justify-between gap-4">
        <div class="flex-1">
          <h2 class="card-title text-xl">{{ exercise.name }}</h2>
          <div :class="['badge', statusBadge.color, 'gap-2', 'mt-2']">
            <StatusIcon class="w-4 h-4" />
            {{ statusBadge.text }}
          </div>
        </div>
      </div>

      <!-- Description -->
      <p class="text-base-content/80 mt-4">{{ exercise.description }}</p>

      <!-- Video Section -->
      <div v-if="showVideo" class="mt-4">
        <!-- YouTube Embed -->
        <div v-if="youtubeEmbedUrl" class="w-full max-w-md mx-auto">
          <div class="aspect-video bg-black rounded-lg overflow-hidden">
            <iframe
              :src="youtubeEmbedUrl"
              title="Exercise Video"
              class="w-full h-full"
              frameborder="0"
              allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture"
              allowfullscreen
            ></iframe>
          </div>
        </div>

        <!-- Placeholder Video Link -->
        <div v-else-if="isPlaceholder" class="bg-base-200 rounded-lg p-4 flex flex-col items-center justify-center gap-3 max-w-sm mx-auto">
          <Play class="w-10 h-10 text-base-content/50" />
          <p class="text-base-content/70 text-sm">Geen instructievideo beschikbaar</p>
          <a
            v-if="exercise.videoUrl"
            :href="exercise.videoUrl"
            target="_blank"
            rel="noopener noreferrer"
            class="link link-primary text-sm"
          >
            Bekijk externe video →
          </a>
        </div>

        <!-- External Link -->
        <div v-else class="bg-base-200 rounded-lg p-4 flex items-center justify-between max-w-sm mx-auto">
          <div>
            <p class="font-semibold text-sm">Instructievideo</p>
            <p class="text-xs text-base-content/70">Externe link naar video</p>
          </div>
          <a
            :href="exercise.videoUrl"
            target="_blank"
            rel="noopener noreferrer"
            class="btn btn-sm btn-primary gap-2"
          >
            <Play class="w-4 h-4" />
            Bekijk
          </a>
        </div>
      </div>

      <!-- Exercise Details Grid -->
      <div class="grid grid-cols-2 md:grid-cols-4 gap-3 mt-6">
        <div class="bg-base-200 rounded-lg p-3">
          <p class="text-xs text-base-content/60 font-semibold">HERHALINGEN</p>
          <p class="text-lg font-bold mt-1">{{ exercise.repetitions }}</p>
        </div>

        <div class="bg-base-200 rounded-lg p-3">
          <p class="text-xs text-base-content/60 font-semibold">SERIES</p>
          <p class="text-lg font-bold mt-1">{{ exercise.sets }}</p>
        </div>

        <div class="bg-base-200 rounded-lg p-3">
          <p class="text-xs text-base-content/60 font-semibold">FREQUENTIE/DAG</p>
          <p class="text-lg font-bold mt-1">{{ exercise.frequencyPerDay }}</p>
        </div>

        <div class="bg-base-200 rounded-lg p-3">
          <p class="text-xs text-base-content/60 font-semibold">VOLTOOID</p>
          <p class="text-lg font-bold mt-1">{{ exercise.frequencyCompletedCount }}/{{ exercise.frequencyPerDay }}</p>
        </div>
      </div>

      <!-- Date Range -->
      <div class="grid grid-cols-2 gap-4 mt-4">
        <div>
          <p class="text-xs text-base-content/60 font-semibold">STARTDATUM</p>
          <p class="text-sm mt-1">{{ formattedStartDate }}</p>
        </div>
        <div>
          <p class="text-xs text-base-content/60 font-semibold">EINDDATUM</p>
          <p class="text-sm mt-1">{{ formattedEndDate }}</p>
        </div>
      </div>

      <!-- Notes Section -->
      <div v-if="exercise.notes" class="mt-4 alert alert-info">
        <AlertCircle class="w-5 h-5 flex-shrink-0" />
        <div>
          <p class="font-semibold">Opmerkingen</p>
          <p class="text-sm mt-1">{{ exercise.notes }}</p>
        </div>
      </div>

      <!-- Complete Button -->
      <div v-if="showCompleteButton" class="mt-6">
        <button
          @click="handleCompleteExercise"
          :disabled="isCompletingExercise"
          class="btn btn-primary w-full gap-2"
        >
          <template v-if="isCompletingExercise">
            <Loader class="w-4 h-4 animate-spin" />
            Bezig met afronden...
          </template>
          <template v-else>
            <CheckCircle2 class="w-4 h-4" />
            Markeer als afgerond
          </template>
        </button>
      </div>

      <!-- Complete Buttons Section (Dashboard style) -->
      <div v-if="showCompleteButtons" class="mt-6">
        <div class="flex gap-2 items-center">
          <!-- Complete Button -->
          <button
            class="btn btn-sm btn-primary flex-1"
            :disabled="isExerciseCompleted || isCompletingExercise"
            @click="handleCompleteExercise"
          >
            <template v-if="isCompletingExercise">
              <Loader class="w-4 h-4 animate-spin" />
              <span class="hidden sm:inline">Bezig...</span>
            </template>
            <template v-else-if="isExerciseCompleted">
              <CheckCircle2 class="w-4 h-4" />
              <span class="hidden sm:inline">✓ Klaar</span>
            </template>
            <template v-else>
              <span>Voltooi 1</span>
            </template>
          </button>

          <!-- Undo Button -->
          <button
            v-if="props.exercise.frequencyCompletedCount > 0"
            class="btn btn-sm btn-ghost"
            :disabled="isCompletingExercise"
            @click="handleUncompleteExercise"
            title="Ongedaan maken"
          >
            <RotateCcw class="w-4 h-4" />
          </button>
        </div>

        <!-- Progress Bar -->
        <div v-if="props.exercise.frequencyPerDay > 1" class="mt-3">
          <progress
            class="progress progress-success w-full"
            :value="props.exercise.frequencyCompletedCount"
            :max="props.exercise.frequencyPerDay"
          ></progress>
          <span class="text-xs ml-2">{{ props.exercise.frequencyCompletedCount }}/{{ props.exercise.frequencyPerDay }}</span>
        </div>
      </div>

      <!-- Checkbox for Completion (if enabled) -->
      <div v-if="showCheckbox" class="mt-4">
        <label class="flex items-center gap-2">
          <input
            type="checkbox"
            :checked="isCheckboxChecked"
            @change="handleToggleCheckbox(($event.target as HTMLInputElement).checked)"
            class="checkbox checkbox-primary"
            :disabled="!canToggleExercise"
          />
          <span class="text-sm" v-if="!canToggleExercise">Oefening nog niet actief</span>
        </label>
      </div>
    </div>
  </div>
</template>

<style scoped>
</style>
