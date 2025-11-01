<script lang="ts" setup>
import {useUserStore} from "@/stores/user-store.ts";
import {usePainIndicationStore} from "@/stores/pain-indication-store.ts";
import {onMounted} from "vue";
import PainIndicationsTable from "@/components/ui/PainIndicationsTable.vue";

const userStore = useUserStore();
const painIndicationsStore = usePainIndicationStore();

onMounted(async () => {
  if (!painIndicationsStore.isLoaded) {
    await painIndicationsStore.fetchPainIndications({
      pageNumber: 1,
      pageSize: 10,
    });
  }
});
</script>

<template>
<div class="grid grid-cols-1 gap-4 h-full flex flex-col">
  <div class="card bg-base-100">
    <div class="card-body">
      <h2 class="card-title">Welkom bij RevaliNow, {{userStore.fullName}}!</h2>
      <p>Gebruik het menu aan de linkerkant om te navigeren.</p>
    </div>
  </div>

  <div class="card bg-base-100 flex-1 flex flex-col overflow-hidden">
    <div class="card-body flex flex-col h-full overflow-auto">
      <h2 class="card-title">Pijnregistraties</h2>

      <div class="overflow-auto flex-1">
        <PainIndicationsTable
          :indications="painIndicationsStore.painIndications"
          :isLoading="painIndicationsStore.isLoading"
          :currentPage="painIndicationsStore.currentPage"
          :totalPages="painIndicationsStore.totalPages"
          :pageSize="painIndicationsStore.pageSize"
          :totalCount="painIndicationsStore.totalCount"
          @next-page="painIndicationsStore.nextPage"
          @previous-page="painIndicationsStore.previousPage"
          @change-page-size="painIndicationsStore.changePageSize"
        />
      </div>
    </div>
  </div>
</div>
</template>

<style scoped>

</style>
