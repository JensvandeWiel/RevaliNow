<script lang="ts" setup>
import Menu from "@/components/ui/Menu.vue";
</script>

<template>
  <div class="flex min-h-screen bg-base-200">
    <Menu/>
    <main class="flex-1 p-4">
      <RouterView/>
    </main>
  </div>
</template>
