<script lang="ts" setup>
import { computed } from 'vue'

interface ButtonProps {
  variant?:
    | 'neutral'
    | 'primary'
    | 'secondary'
    | 'accent'
    | 'info'
    | 'success'
    | 'warning'
    | 'error'
  style?: 'outline' | 'dash' | 'soft' | 'ghost' | 'link'
  size?: 'xs' | 'sm' | 'md' | 'lg' | 'xl'
  block?: boolean
  wide?: boolean
  square?: boolean
  circle?: boolean
  active?: boolean
  disabled?: boolean
  type?: 'button' | 'submit' | 'reset'
  class?: string
}

const props = defineProps<ButtonProps>()

const classes = computed(() => {
  const base = ['btn']
  if (props.variant) base.push(`btn-${props.variant}`)
  if (props.style) base.push(`btn-${props.style}`)
  if (props.size) base.push(`btn-${props.size}`)
  if (props.block) base.push('btn-block')
  if (props.wide) base.push('btn-wide')
  if (props.square) base.push('btn-square')
  if (props.circle) base.push('btn-circle')
  if (props.active) base.push('btn-active')
  if (props.disabled) base.push('btn-disabled')
  if (props.class) base.push(props.class)
  return base.join(' ')
})
</script>

<template>
  <button
    :type="props.type ?? 'button'"
    :disabled="props.disabled"
    :class="classes"
    v-bind="$attrs"
  >
    <slot />
  </button>
</template>

