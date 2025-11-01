<script lang="ts" setup>
import type { PainIndication } from '@/types/painIndication';

interface Props {
  indication: PainIndication;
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
</script>

<template>
  <tr>
    <td>{{ formatDate(indication.createdAt) }}</td>
    <td>
      <div class="flex items-center gap-2">
        <div class="badge badge-lg" :class="indication.painLevel > 6 ? 'badge-error' : indication.painLevel > 3 ? 'badge-warning' : 'badge-success'">
          {{ indication.painLevel }}/10
        </div>
      </div>
    </td>
    <td>{{ indication.explanation || '-' }}</td>
  </tr>
</template>

