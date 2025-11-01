<script setup lang="ts">
interface Props {
  message?: string;
}

withDefaults(defineProps<Props>(), {
  message: 'Laden...',
});
</script>

<template>
  <div class="card bg-base-100">
    <div class="card-body">
      <div class="flex items-center justify-center gap-2">
        <span class="loading loading-spinner loading-lg"></span>
        <span>{{ message }}</span>
      </div>
    </div>
  </div>
</template>

<style scoped>
</style>

