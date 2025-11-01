<script setup lang="ts">
import { computed, defineProps } from 'vue';

interface Props {
  selectedStatus: string | null;
  statusOptions: Array<{ value: string | null; label: string }>;
}

interface Emits {
  (e: 'status-change', status: string | null): void;
}

const props = defineProps<Props>();
defineEmits<Emits>();

const filteredStatusLabel = computed(() => {
  const option = props.statusOptions.find(opt => opt.value === props.selectedStatus);
  return option?.label || 'Alle oefeningen';
});
</script>

<template>
  <div class="card bg-base-100">
    <div class="card-body">
      <h2 class="text-lg font-semibold mb-3">Filter op status</h2>
      <div class="flex flex-wrap gap-2">
        <button
          v-for="option in statusOptions"
          :key="option.value || 'all'"
          @click="$emit('status-change', option.value)"
          :class="[
            'btn btn-sm',
            selectedStatus === option.value
              ? 'btn-primary'
              : 'btn-outline btn-primary'
          ]"
        >
          {{ option.label }}
        </button>
      </div>
      <p class="text-sm text-base-content/60 mt-3">
        Gekozen filter: <span class="font-semibold">{{ filteredStatusLabel }}</span>
      </p>
    </div>
  </div>
</template>

<style scoped>
</style>
