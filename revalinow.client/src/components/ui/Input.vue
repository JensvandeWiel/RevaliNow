<script lang="ts" setup>
import { computed } from 'vue'

interface InputProps {
  modelValue?: string | number
  type?: string
  variant?:
    | 'neutral'
    | 'primary'
    | 'secondary'
    | 'accent'
    | 'info'
    | 'success'
    | 'warning'
    | 'error'
  style?: 'ghost'
  size?: 'xs' | 'sm' | 'md' | 'lg' | 'xl'
  disabled?: boolean
  placeholder?: string
  class?: string
}

const props = defineProps<InputProps>()
const emit = defineEmits(['update:modelValue'])

const classes = computed(() => {
  const base = ['input']
  if (props.variant) base.push(`input-${props.variant}`)
  if (props.style) base.push(`input-${props.style}`)
  if (props.size) base.push(`input-${props.size}`)
  if (props.class) base.push(props.class)
  return base.join(' ')
})

function onInput(e: Event) {
  const target = e.target as HTMLInputElement
  emit('update:modelValue', target.value)
}
</script>

<template>
  <input
    :type="props.type ?? 'text'"
    :value="props.modelValue"
    :disabled="props.disabled"
    :placeholder="props.placeholder"
    :class="classes"
    @input="onInput"
    v-bind="$attrs"
  />
</template>

<style scoped>
/* Add custom styles if needed */
</style>
