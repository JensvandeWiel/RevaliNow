<script setup lang="ts">
import { onMounted } from 'vue';
import { usePainIndicationStore } from '@/stores/pain-indication-store';
import PainIndicationForm from '@/components/ui/PainIndicationForm.vue';
import PainIndicationChart from '@/components/ui/PainIndicationChart.vue';
import PainIndicationsTable from '@/components/ui/PainIndicationsTable.vue';

const painIndicationsStore = usePainIndicationStore();

onMounted(async () => {
  // Always fetch, since other pages might fetch it but not have 50 entries
  await painIndicationsStore.fetchPainIndications({
    pageNumber: 1,
    pageSize: 50,
  });
});
</script>

<template>
  <div class="flex flex-col gap-4 h-full w-full pb-4">
    <!-- Header -->
    <div class="card bg-base-100 flex-shrink-0">
      <div class="card-body">
        <h1 class="card-title text-2xl">Pijnmonitoring</h1>
        <p class="text-base-content/70">Volg je pijnbeleving dagelijks en deel deze met je revalidatiearts</p>
      </div>
    </div>

    <!-- Pain Indication Form -->
    <PainIndicationForm />

    <!-- Pain Indication Chart -->
    <PainIndicationChart
      :pain-indications="painIndicationsStore.painIndications"
    />

    <!-- Pain Indications Table -->
    <div class="card bg-base-100 flex flex-col overflow-hidden flex-1">
      <div class="card-body flex flex-col h-full overflow-auto">
        <h2 class="card-title">Alle pijnregistraties</h2>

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
  <div class="card bg-base-100">
    <div class="card-body flex flex-col h-full">
      <h2 class="card-title">Recente pijnregistraties</h2>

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
</template>

<style scoped>
</style>
