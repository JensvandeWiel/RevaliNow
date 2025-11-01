<script setup lang="ts">
import { computed } from 'vue';
import type { PainIndication } from '@/types/painIndication';
import { Chart as ChartJS, CategoryScale, LinearScale, BarElement, Title, Tooltip, Legend } from 'chart.js';
import { Bar } from 'vue-chartjs';

ChartJS.register(CategoryScale, LinearScale, BarElement, Title, Tooltip, Legend);

interface Props {
  painIndications: PainIndication[];
}

const props = defineProps<Props>();

// Reverse and limit to last 14 days for better visualization
const chartData = computed(() => {
  const sorted = [...props.painIndications].reverse().slice(0, 14);
  return sorted;
});

const averagePainLevel = computed(() => {
  if (chartData.value.length === 0) return 0;
  const sum = chartData.value.reduce((acc, p) => acc + p.painLevel, 0);
  return (sum / chartData.value.length).toFixed(1);
});

const maxPainLevel = computed(() => {
  if (chartData.value.length === 0) return 0;
  return Math.max(...chartData.value.map(p => p.painLevel));
});

const formatDate = (date: string): string => {
  const d = new Date(date);
  return d.toLocaleDateString('nl-NL', { month: 'short', day: 'numeric' });
};

const chartOptions = {
  responsive: true,
  maintainAspectRatio: false,
  indexAxis: 'x' as const,
  plugins: {
    legend: {
      display: false,
    },
    title: {
      display: false,
    },
    tooltip: {
      callbacks: {
        label: function(context: any) {
          return 'Pijnwaarde: ' + context.parsed.y + '/10';
        }
      }
    }
  },
  scales: {
    y: {
      beginAtZero: true,
      max: 10,
      ticks: {
        stepSize: 1,
      },
    },
    x: {
      ticks: {
        font: {
          size: 11,
        }
      }
    }
  },
};

const chartDataConfig = computed(() => ({
  labels: chartData.value.map(p => formatDate(p.createdAt)),
  datasets: [
    {
      label: 'Pijnwaarde',
      data: chartData.value.map(p => p.painLevel),
      backgroundColor: chartData.value.map(p => {
        if (p.painLevel <= 2) return 'rgb(16, 185, 129)'; // success - green
        if (p.painLevel <= 4) return 'rgb(245, 158, 11)'; // warning - yellow
        if (p.painLevel <= 6) return 'rgb(6, 182, 212)'; // accent - cyan
        if (p.painLevel <= 8) return 'rgb(239, 68, 68)'; // error - red
        return 'rgb(220, 38, 38)'; // darker red
      }),
      borderRadius: 4,
      borderSkipped: false,
    },
  ],
}));
</script>

<template>
  <div class="card bg-base-100">
    <div class="card-body">
      <h2 class="card-title text-lg">Pijnhistorie</h2>

      <div v-if="chartData.length === 0" class="text-center py-8">
        <p class="text-base-content/70">Geen pijnregistraties beschikbaar</p>
      </div>

      <div v-else>
        <!-- Statistics -->
        <div class="grid grid-cols-2 gap-3 mb-6">
          <div class="bg-base-200 rounded-lg p-3">
            <p class="text-xs text-base-content/60 font-semibold">GEMIDDELDE</p>
            <p class="text-2xl font-bold mt-1">{{ averagePainLevel }}/10</p>
          </div>
          <div class="bg-base-200 rounded-lg p-3">
            <p class="text-xs text-base-content/60 font-semibold">MAXIMUM</p>
            <p class="text-2xl font-bold mt-1">{{ maxPainLevel }}/10</p>
          </div>
        </div>

        <!-- Chart -->
        <div class="w-full h-80">
          <Bar :data="chartDataConfig" :options="chartOptions" />
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
</style>
