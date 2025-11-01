<script lang="ts" setup>
import { ref } from 'vue';
import { useNotesStore } from '@/stores/notes-store';
import Button from './Button.vue';
import Modal from './Modal.vue';
import type { NoteDTO } from '@/stores/notes-store';

const props = defineProps<{ note: NoteDTO }>();
const note = props.note;
const notesStore = useNotesStore();

const isEditing = ref(false);
const draft = ref(note.content);
const isSubmitting = ref(false);
const error = ref('');
const showDeleteModal = ref(false);

const enterEdit = () => {
  draft.value = note.content;
  error.value = '';
  isEditing.value = true;
};

const cancelEdit = () => {
  isEditing.value = false;
  draft.value = note.content;
  error.value = '';
};

const save = async () => {
  if (!draft.value.trim()) {
    error.value = 'Beschrijving mag niet leeg zijn';
    return;
  }
  isSubmitting.value = true;
  try {
    await notesStore.updateNote(note.id, { content: draft.value });
    isEditing.value = false;
  } catch (e: any) {
    error.value = notesStore.error || (e?.message ?? 'Kon niet opslaan');
  } finally {
    isSubmitting.value = false;
  }
};

const openDeleteModal = () => {
  showDeleteModal.value = true;
};

const confirmDelete = async () => {
  isSubmitting.value = true;
  try {
    await notesStore.deleteNote(note.id);
    showDeleteModal.value = false;
  } catch (e: any) {
    error.value = notesStore.error || (e?.message ?? 'Kon niet verwijderen');
  } finally {
    isSubmitting.value = false;
  }
};

const cancelDelete = () => {
  showDeleteModal.value = false;
};

const formatDate = (dateString: string) => {
  return new Date(dateString).toLocaleDateString('nl-NL', {
    year: 'numeric',
    month: 'long',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  });
};
</script>

<template>
  <tr v-if="!isEditing">
    <td>{{ formatDate(note.createdAt) }}</td>
    <td>{{ note.content }}</td>
    <td class="text-right">
      <div class="flex justify-end gap-2">
        <Button size="sm" :style="'ghost'" @click="enterEdit">Bewerken</Button>
        <Button size="sm" :style="'ghost'" @click="openDeleteModal">Verwijderen</Button>
      </div>
    </td>
  </tr>

  <tr v-else>
    <td colspan="3">
      <div class="space-y-2 py-4">
        <div class="text-sm font-semibold">{{ formatDate(note.createdAt) }}</div>
        <textarea v-model="draft" class="textarea textarea-bordered w-full" rows="3" :disabled="isSubmitting"></textarea>
        <div v-if="error" class="text-sm text-error">{{ error }}</div>
        <div class="flex gap-2">
          <Button size="sm" @click="save" :disabled="isSubmitting">{{ isSubmitting ? 'Opslaan...' : 'Opslaan' }}</Button>
          <Button size="sm" :style="'ghost'" @click="cancelEdit" :disabled="isSubmitting">Annuleren</Button>
        </div>
      </div>
    </td>
  </tr>

  <Modal
    :open="showDeleteModal"
    title="Activiteit verwijderen"
    message="Weet je zeker dat je deze activiteit wilt verwijderen? Deze actie kan niet ongedaan gemaakt worden."
    confirmText="Verwijderen"
    cancelText="Annuleren"
    isDangerous
    @confirm="confirmDelete"
    @cancel="cancelDelete"
  />
</template>
