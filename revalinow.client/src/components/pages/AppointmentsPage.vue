<script lang="ts" setup>
import { onMounted, ref } from 'vue';
import AppointmentsTable from '@/components/ui/AppointmentsTable.vue';
import { useAppointmentsStore } from '@/stores/appointments-store';

const appointmentsStore = useAppointmentsStore();
const activeTab = ref<'future' | 'past'>('future');

onMounted(async () => {
  await appointmentsStore.fetchFutureAppointments(1, 10);
  await appointmentsStore.fetchPastAppointments(1, 10);
});

const switchTab = (tab: 'future' | 'past') => {
  activeTab.value = tab;
};
</script>

<template>
  <div class="flex flex-col gap-4 h-full w-full pb-4">
    <!-- Header -->
    <div class="card bg-base-100 flex-shrink-0">
      <div class="card-body">
        <h1 class="card-title text-2xl">Mijn Afspraken</h1>
        <p class="text-base-content/70">Bekijk je geplande en voltooide revalidatiesessies</p>
        <div class="tabs tabs-box">
          <button
            class="tab"
            :class="activeTab === 'future' && 'tab-active'"
            @click="switchTab('future')"
          >
            Toekomstige Afspraken
          </button>
          <button
            class="tab"
            :class="activeTab === 'past' && 'tab-active'"
            @click="switchTab('past')"
          >
            Eerdere Afspraken
          </button>
        </div>
      </div>
    </div>

    <!-- Future Appointments Table -->
    <div v-if="activeTab === 'future'" class="card bg-base-100 flex-1">
      <div class="card-body flex flex-col h-full">
        <h2 class="card-title">Toekomstige Afspraken</h2>

        <div class="overflow-auto flex-1">
          <AppointmentsTable
            :appointments="appointmentsStore.futureAppointments"
            :isLoading="appointmentsStore.isLoading"
            :currentPage="appointmentsStore.currentFuturePage"
            :totalPages="appointmentsStore.totalFuturePages"
            :pageSize="appointmentsStore.pageSize"
            :totalCount="appointmentsStore.totalFutureCount"
            emptyMessage="Geen toekomstige afspraken gepland"
            @next-page="appointmentsStore.nextFuturePage"
            @previous-page="appointmentsStore.previousFuturePage"
            @change-page-size="appointmentsStore.changeFuturePageSize"
          />
        </div>
      </div>
    </div>

    <!-- Past Appointments Table -->
    <div v-if="activeTab === 'past'" class="card bg-base-100 flex-1">
      <div class="card-body flex flex-col h-full">
        <h2 class="card-title">Eerdere Afspraken</h2>

        <div class="overflow-auto flex-1">
          <AppointmentsTable
            :appointments="appointmentsStore.pastAppointments"
            :isLoading="appointmentsStore.isLoading"
            :currentPage="appointmentsStore.currentPastPage"
            :totalPages="appointmentsStore.totalPastPages"
            :pageSize="appointmentsStore.pageSize"
            :totalCount="appointmentsStore.totalPastCount"
            emptyMessage="Geen eerdere afspraken gevonden"
            @next-page="appointmentsStore.nextPastPage"
            @previous-page="appointmentsStore.previousPastPage"
            @change-page-size="appointmentsStore.changePastPageSize"
          />
        </div>
      </div>
    </div>
  </div>
</template>
