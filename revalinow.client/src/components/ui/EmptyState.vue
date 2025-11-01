<script setup lang="ts">
interface Props {
  message: string;
}

defineProps<Props>();
</script>

<template>
  <div class="card bg-base-100">
    <div class="card-body text-center">
      <p class="text-base-content/70">{{ message }}</p>
    </div>
  </div>
</template>

<style scoped>
</style>

