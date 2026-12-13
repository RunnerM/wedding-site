<script setup lang="ts">
import AppCard from '../ui/AppCard.vue'

defineProps<{
  title: string
  text: string
}>()
</script>

<template>
  <AppCard tag="article" class="info-card">
    <h2>{{ title }}</h2>
    <p>{{ text }}</p>
  </AppCard>
</template>

<style scoped>
.info-card {
  padding: 28px;
}

h2 {
  margin: 0 0 12px;
  color: var(--color-text);
  font-family: var(--font-heading);
  font-size: clamp(1.45rem, 3vw, 2rem);
  font-weight: 500;
  line-height: 1.08;
}

p {
  margin: 0;
  color: var(--color-text-muted);
}
</style>
