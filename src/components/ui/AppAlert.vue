<script setup lang="ts">
withDefaults(
  defineProps<{
    variant?: 'error' | 'status'
  }>(),
  {
    variant: 'status',
  },
)
</script>

<template>
  <p
    class="app-alert"
    :class="`app-alert--${variant}`"
    :role="variant === 'error' ? 'alert' : 'status'"
    :aria-live="variant === 'status' ? 'polite' : undefined"
  >
    <slot />
  </p>
</template>

<style scoped>
.app-alert {
  margin: 0;
  font-size: 0.9rem;
  font-weight: 700;
}

.app-alert--error {
  color: var(--color-error);
}

.app-alert--status {
  color: var(--color-primary);
}
</style>
