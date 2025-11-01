<script lang="ts" setup>
import { computed } from 'vue';

interface Props {
  open: boolean;
  title: string;
  message: string;
  confirmText?: string;
  cancelText?: string;
  isDangerous?: boolean;
}

interface Emits {
  'confirm': [];
  'cancel': [];
}

const props = withDefaults(defineProps<Props>(), {
  confirmText: 'Bevestigen',
  cancelText: 'Annuleren',
  isDangerous: false,
});

props;

const emit = defineEmits<Emits>();

const modalId = computed(() => `modal-${Math.random().toString(36).substr(2, 9)}`);
</script>

<template>
  <dialog :id="modalId" :open="open" class="modal">
    <div class="modal-box">
      <h3 class="font-bold text-lg">{{ title }}</h3>
      <p class="py-4">{{ message }}</p>
      <div class="modal-action">
        <button class="btn" @click="emit('cancel')">{{ cancelText }}</button>
        <button
          class="btn"
          :class="isDangerous ? 'btn-error' : 'btn-primary'"
          @click="emit('confirm')"
        >
          {{ confirmText }}
        </button>
      </div>
    </div>
  </dialog>
</template>

