<script setup lang="ts">
import { ChevronLeft, ChevronRight } from 'lucide-vue-next';

interface Props {
  currentPage: number;
  totalPages: number;
  totalCount: number;
  isLoading: boolean;
}

interface Emits {
  (e: 'previous'): void;
  (e: 'next'): void;
  (e: 'go-to-page', page: number): void;
}

defineProps<Props>();
defineEmits<Emits>();
</script>

<template>
  <div v-if="totalPages > 1" class="card bg-base-100">
    <div class="card-body">
      <div class="flex flex-col md:flex-row items-center justify-between gap-4">
        <div class="text-sm text-base-content/70">
          Pagina {{ currentPage }} van {{ totalPages }}
          <span class="ml-2 font-semibold">({{ totalCount }} oefeningen)</span>
        </div>

        <div class="flex flex-wrap items-center justify-center gap-2">
          <button
            @click="$emit('previous')"
            :disabled="currentPage === 1 || isLoading"
            class="btn btn-sm btn-outline gap-2"
          >
            <ChevronLeft class="w-4 h-4" />
            Vorige
          </button>

          <div class="flex gap-1">
            <button
              v-for="page in totalPages"
              :key="page"
              @click="$emit('go-to-page', page)"
              :disabled="isLoading"
              :class="[
                'btn btn-xs',
                currentPage === page
                  ? 'btn-primary'
                  : 'btn-outline'
              ]"
            >
              {{ page }}
            </button>
          </div>

          <button
            @click="$emit('next')"
            :disabled="currentPage === totalPages || isLoading"
            class="btn btn-sm btn-outline gap-2"
          >
            Volgende
            <ChevronRight class="w-4 h-4" />
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
</style>

