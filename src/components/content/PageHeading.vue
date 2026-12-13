<script setup lang="ts">
defineProps<{
  eyebrow?: string
  title: string
  intro: string
}>()
</script>

<template>
  <section class="page-heading">
    <p v-if="eyebrow" class="eyebrow">{{ eyebrow }}</p>
    <h1>{{ title }}</h1>
    <p class="lead">{{ intro }}</p>
    <slot />
  </section>
</template>

<style scoped>
.page-heading {
  max-width: 840px;
  margin: 0 auto 42px;
  text-align: center;
}

.eyebrow {
  margin: 0 0 10px;
  color: var(--color-primary);
  font-size: 0.78rem;
  font-weight: 800;
  letter-spacing: 0.16em;
  text-transform: uppercase;
}

h1 {
  max-width: 760px;
  margin: 0 auto 22px;
  color: var(--color-text);
  font-family: var(--font-heading);
  font-size: clamp(3rem, 8vw, 6.8rem);
  font-weight: 500;
  line-height: 1.08;
  letter-spacing: -0.06em;
}

.lead {
  max-width: 700px;
  margin: 0 auto;
  color: var(--color-text-soft);
  font-size: clamp(1.05rem, 2vw, 1.25rem);
}

.page-heading :deep(.app-button) {
  margin-top: 28px;
}
</style>
