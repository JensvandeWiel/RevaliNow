<script lang="ts" setup>
import { ref } from 'vue';
import { useNotesStore } from '@/stores/notes-store';
import Button from './Button.vue';
import Label from './Label.vue';

const notesStore = useNotesStore();
const content = ref('');
const isSubmitting = ref(false);
const error = ref('');

const handleSubmit = async () => {
  error.value = '';

  if (!content.value.trim()) {
    error.value = 'Voer een activiteitsbeschrijving in';
    return;
  }

  isSubmitting.value = true;

  try {
    await notesStore.createNote({
      content: content.value,
    });
    content.value = '';
  } catch (e) {
    error.value = notesStore.error || 'Er is een fout opgetreden';
  } finally {
    isSubmitting.value = false;
  }
};
</script>

<template>
  <div class="card bg-base-100">
    <div class="card-body">
      <h2 class="card-title">Nieuwe activiteit toevoegen</h2>

      <form @submit.prevent="handleSubmit" class="space-y-4">
        <div class="flex flex-col">
          <Label for="activity-content">Beschrijving van de activiteit</Label>
          <textarea
            id="activity-content"
            v-model="content"
            class="textarea textarea-bordered"
            placeholder="Bijv. Boodschappen gedaan, Wandeling gemaakt van 20 minuten..."
            rows="3"
            :disabled="isSubmitting"
          ></textarea>
          <label class="label">
            <span class="label-text-alt">{{ content.length }}/500 tekens</span>
          </label>
        </div>

        <div v-if="error" class="alert alert-error">
          <span>{{ error }}</span>
        </div>

        <Button
          type="submit"
          variant="primary"
          :disabled="isSubmitting"
          class="w-full"
        >
          {{ isSubmitting ? 'Bezig met opslaan...' : 'Activiteit opslaan' }}
        </Button>
      </form>
    </div>
  </div>
</template>
