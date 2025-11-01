<script lang="ts" setup>
import { computed } from 'vue';

interface Props {
  isLoading: boolean;
  currentPage: number;
  totalPages: number;
  pageSize: number;
  totalCount: number;
  pageSizes?: number[];
  emptyMessage?: string;
}

interface Emits {
  'next-page': [];
  'previous-page': [];
  'go-to-page': [pageNumber: number];
  'change-page-size': [pageSize: number];
}

const props = withDefaults(defineProps<Props>(), {
  emptyMessage: 'Geen items gevonden',
  pageSizes: () => [5, 10, 25, 50],
});

const emit = defineEmits<Emits>();

const canGoNext = computed(() => props.currentPage < props.totalPages);
const canGoPrevious = computed(() => props.currentPage > 1);
</script>

<template>
  <div class="flex flex-col h-full gap-4">
    <!-- Loading State -->
    <div v-if="isLoading" class="flex justify-center items-center py-8 flex-1">
      <span class="loading loading-spinner loading-lg"></span>
    </div>

    <!-- Empty State -->
    <div v-else-if="totalCount === 0" class="text-center py-8 flex-1">
      <p class="text-gray-500">{{ emptyMessage }}</p>
    </div>

    <!-- Table Slot - Scrollable -->
    <div v-else class="overflow-auto flex-1">
      <slot />
    </div>

    <!-- Pagination Controls - Always Visible -->
    <div class="flex flex-col md:flex-row items-center justify-between gap-4 pt-4 border-t border-gray-300 px-2 flex-shrink-0">
      <!-- Page Size Selector -->
      <div class="flex items-center gap-2">
        <select
          aria-label="Items per pagina"
          class="select select-bordered select-sm"
          :value="pageSize"
          @change="emit('change-page-size', Number(($event.target as HTMLSelectElement).value))"
        >
          <option v-for="size in pageSizes" :key="size" :value="size">
            {{ size }}
          </option>
        </select>
      </div>

      <!-- Page Info -->
      <div class="text-sm text-gray-600">
        Pagina {{ currentPage }} van {{ totalPages }} ({{ totalCount }} items totaal)
      </div>

      <!-- Pagination Buttons -->
      <div class="join">
        <button
          class="join-item btn btn-sm"
          @click="emit('previous-page')"
          :disabled="!canGoPrevious"
        >
          «
        </button>
        <button class="join-item btn btn-sm">
          {{ currentPage }} / {{ totalPages }}
        </button>
        <button
          class="join-item btn btn-sm"
          @click="emit('next-page')"
          :disabled="!canGoNext"
        >
          »
        </button>
      </div>
    </div>
  </div>
</template>
