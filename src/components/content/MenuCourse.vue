<script setup lang="ts">
defineProps<{
  course: string
  items: readonly string[]
}>()
</script>

<template>
  <article class="menu-course">
    <h2>{{ course }}</h2>
    <ul>
      <li v-for="item in items" :key="item">{{ item }}</li>
    </ul>
  </article>
</template>

<style scoped>
.menu-course {
  display: grid;
  grid-template-columns: 180px 1fr;
  gap: 24px;
  padding: 30px;
}

.menu-course + .menu-course {
  border-top: 1px solid var(--color-border);
}

h2 {
  margin: 0;
  color: var(--color-text);
  font-family: var(--font-heading);
  font-size: clamp(1.45rem, 3vw, 2rem);
  font-weight: 500;
  line-height: 1.08;
}

ul {
  display: grid;
  gap: 8px;
  margin: 0;
  padding-left: 20px;
  color: var(--color-text-muted);
}

@media (max-width: 820px) {
  .menu-course {
    grid-template-columns: 1fr;
    gap: 10px;
  }
}
</style>
