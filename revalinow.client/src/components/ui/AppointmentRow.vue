<script lang="ts" setup>
import type { AppointmentDto } from '@/types/appointment';

interface Props {
  appointment: AppointmentDto;
}

defineProps<Props>();

const formatDate = (dateString: string) => {
  return new Date(dateString).toLocaleDateString('nl-NL', {
    year: 'numeric',
    month: 'long',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  });
};

const formatDuration = (minutes: number) => {
  const hours = Math.floor(minutes / 60);
  const mins = minutes % 60;
  if (hours > 0) {
    return `${hours}h ${mins}m`;
  }
  return `${mins}m`;
};
</script>

<template>
  <tr>
    <td>{{ formatDate(appointment.date) }}</td>
    <td>{{ appointment.appointmentType }}</td>
    <td>{{ formatDuration(appointment.durationInMinutes) }}</td>
    <td>
      <div class="badge" :class="appointment.status === 'Scheduled' ? 'badge-success' : 'badge-neutral'">
        {{ appointment.status == 'Scheduled' ? 'Gepland' : 'Voltooid' }}
      </div>
    </td>
  </tr>
</template>

