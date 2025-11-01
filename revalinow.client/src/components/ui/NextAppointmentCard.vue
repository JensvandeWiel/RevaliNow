<script lang="ts" setup>
import { computed } from "vue";
import type { AppointmentDto } from "@/types/appointment";
import { CalendarIcon, ClockIcon, AlertCircleIcon, InfoIcon } from "lucide-vue-next";

interface Props {
  appointment: AppointmentDto | null;
  isLoading: boolean;
}

const props = defineProps<Props>();

const formattedDate = computed(() => {
  if (!props.appointment) return "";
  const date = new Date(props.appointment.date);
  return date.toLocaleDateString("nl-NL", {
    weekday: "long",
    year: "numeric",
    month: "long",
    day: "numeric",
    hour: "2-digit",
    minute: "2-digit",
  });
});
</script>

<template>
  <div v-if="isLoading" class="flex items-center justify-center py-8">
    <span class="loading loading-spinner loading-lg"></span>
  </div>

  <div v-else-if="appointment" class="space-y-4">
    <div class="alert alert-info">
      <InfoIcon class="h-6 w-6" />
      <div>
        <h3 class="font-bold">Volgende afspraak</h3>
        <div class="text-sm">{{ formattedDate }}</div>
      </div>
    </div>

    <div class="space-y-2">
      <div class="flex items-center gap-2">
        <CalendarIcon class="h-5 w-5 text-primary" />
        <span class="font-semibold">Type:</span>
        <span>{{ appointment.appointmentType }}</span>
      </div>
      <div class="flex items-center gap-2">
        <ClockIcon class="h-5 w-5 text-primary" />
        <span class="font-semibold">Duur:</span>
        <span>{{ appointment.durationInMinutes }} minuten</span>
      </div>
    </div>
  </div>

  <div v-else class="alert alert-warning">
    <AlertCircleIcon class="h-6 w-6" />
    <span>Geen volgende afspraak gepland</span>
  </div>
</template>

<style scoped>
</style>
