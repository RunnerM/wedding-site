<script setup lang="ts">
withDefaults(
  defineProps<{
    tag?: string
  }>(),
  {
    tag: 'section',
  },
)
</script>

<template>
  <component :is="tag" class="app-card">
    <slot />
  </component>
</template>

<style scoped>
.app-card {
  border: 1px solid var(--color-border);
  border-radius: var(--radius-card);
  background: var(--color-card);
  box-shadow: var(--shadow-card);
  backdrop-filter: blur(10px);
}
</style>
