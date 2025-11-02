<script setup lang="ts">
import { ref } from 'vue';
import { usePainIndicationStore } from '@/stores/pain-indication-store';
import { AlertCircle, Plus, Loader } from 'lucide-vue-next';

const painIndicationStore = usePainIndicationStore();
const painLevel = ref(5);
const explanation = ref('');
const isSubmitting = ref(false);
const successMessage = ref('');

const handleSubmit = async () => {
  if (painLevel.value < 0 || painLevel.value > 10) {
    painIndicationStore.setError('Pijnwaarde moet tussen 0 en 10 liggen');
    return;
  }

  isSubmitting.value = true;
  successMessage.value = '';

  try {
    await painIndicationStore.createPainIndication(painLevel.value, explanation.value);
    successMessage.value = 'Pijnindicatie succesvol opgeslagen!';
    painLevel.value = 5;
    explanation.value = '';

    // Hide success message after 3 seconds
    setTimeout(() => {
      successMessage.value = '';
    }, 3000);
  } catch (error) {
    console.error('Failed to save pain indication:', error);
  } finally {
    isSubmitting.value = false;
  }
};

const painLevelDescription = (level: number): string => {
  const descriptions: { [key: number]: string } = {
    0: 'Geen pijn',
    1: 'Minimale pijn',
    2: 'Zeer lichte pijn',
    3: 'Lichte pijn',
    4: 'Matige pijn',
    5: 'Matige pijn',
    6: 'Vrij ernstige pijn',
    7: 'Ernstige pijn',
    8: 'Zeer ernstige pijn',
    9: 'Bijna ondraaglijke pijn',
    10: 'Ondraaglijke pijn',
  };
  return descriptions[level] || '';
};

const painLevelColor = (level: number): string => {
  if (level <= 2) return 'bg-success';
  if (level <= 4) return 'bg-warning';
  if (level <= 6) return 'bg-accent';
  if (level <= 8) return 'bg-error';
  return 'bg-error';
};
</script>

<template>
  <div class="card bg-base-100">
    <div class="card-body">
      <h2 class="card-title text-lg">Pijnindicatie invoeren</h2>

      <!-- Error State -->
      <div v-if="painIndicationStore.error" class="alert alert-error mt-4">
        <AlertCircle class="w-5 h-5" />
        <span>{{ painIndicationStore.error }}</span>
      </div>

      <!-- Success State -->
      <div v-if="successMessage" class="alert alert-success mt-4">
        <Plus class="w-5 h-5" />
        <span>{{ successMessage }}</span>
      </div>

      <form @submit.prevent="handleSubmit" class="mt-4 space-y-4">
        <!-- Pain Level Slider -->
        <div class="form-control w-full">
          <label class="label">
            <span class="label-text font-semibold">Pijnwaarde: <span class="text-lg font-bold">{{ painLevel }}/10</span></span>
          </label>

          <div :class="['py-3 px-4 rounded-lg text-center mb-4', painLevelColor(painLevel)]">
            <p class="font-semibold text-black">{{ painLevelDescription(painLevel) }}</p>
          </div>

          <input
            v-model.number="painLevel"
            type="range"
            min="0"
            max="10"
            class="range range-sm w-full"
            step="1"
            aria-label="Pijnwaarde"
          />

          <div class="flex justify-between text-xs text-base-content/60 mt-2 px-2">
            <span>Geen pijn</span>
            <span>Ondraaglijke pijn</span>
          </div>
        </div>

        <!-- Explanation -->
        <div class="form-control w-full">
          <label class="label">
            <span class="label-text font-semibold">Toelichting (optioneel)</span>
          </label>
          <textarea
            v-model="explanation"
            class="textarea textarea-bordered w-full"
            placeholder="Bijv. 'Pijn na het traplopen' of 'Pijn in linkerknie'"
            maxlength="250"
            rows="3"
          ></textarea>
          <label class="label">
            <span class="label-text-alt">{{ explanation.length }}/250</span>
          </label>
        </div>

        <!-- Submit Button -->
        <button
          type="submit"
          :disabled="isSubmitting"
          class="btn btn-primary w-full gap-2"
        >
          <template v-if="isSubmitting">
            <Loader class="w-4 h-4 animate-spin" />
            Opslaan...
          </template>
          <template v-else>
            <Plus class="w-4 h-4" />
            Pijnindicatie opslaan
          </template>
        </button>
      </form>
    </div>
  </div>
</template>

<style scoped>
</style>
