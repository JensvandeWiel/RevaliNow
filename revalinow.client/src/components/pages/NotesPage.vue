<script lang="ts" setup>
import { onMounted } from 'vue';
import NoteForm from '@/components/ui/NoteForm.vue';
import NotesTable from '@/components/ui/NotesTable.vue';
import { useNotesStore } from '@/stores/notes-store';

const notesStore = useNotesStore();

onMounted(async () => {
  await notesStore.fetchNotes(1, 10);
});
</script>

<template>
  <div class="flex flex-col gap-4 h-full w-full pb-4">
    <!-- Header -->
    <div class="card bg-base-100 flex-shrink-0">
      <div class="card-body">
        <h1 class="card-title text-2xl">Activiteiten</h1>
        <p class="text-base-content/70">Log je dagelijkse activiteiten om je belasting en herstel bij te houden</p>
      </div>
    </div>

    <!-- Note Form -->
    <NoteForm />

    <!-- Notes Table -->
    <div class="card bg-base-100 flex-1">
      <div class="card-body flex flex-col h-full">
        <h2 class="card-title">Mijn activiteiten</h2>

        <div class="overflow-auto flex-1">
          <NotesTable
            :notes="notesStore.notesChronological"
            :isLoading="notesStore.isLoading"
            :currentPage="notesStore.currentPage"
            :totalPages="notesStore.totalPages"
            :pageSize="notesStore.pageSize"
            :totalCount="notesStore.totalCount"
            @next-page="notesStore.nextPage"
            @previous-page="notesStore.previousPage"
            @change-page-size="notesStore.changePageSize"
          />
        </div>
      </div>
    </div>
  </div>
</template>
