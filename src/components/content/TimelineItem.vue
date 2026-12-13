<script setup lang="ts">
defineProps<{
  time: string
  location: string
  title: string
  description: string
}>()
</script>

<template>
  <article class="timeline-item">
    <div class="timeline-time">{{ time }}</div>
    <div class="timeline-content">
      <p class="location">{{ location }}</p>
      <h2>{{ title }}</h2>
      <p>{{ description }}</p>
    </div>
  </article>
</template>

<style scoped>
.timeline-item {
  position: relative;
  display: grid;
  grid-template-columns: 140px 1fr;
  gap: 22px;
  align-items: start;
}

.timeline-time {
  position: relative;
  z-index: 1;
  display: grid;
  width: 92px;
  min-height: 92px;
  place-items: center;
  border: 1px solid var(--color-primary-soft-border);
  border-radius: 50%;
  background: var(--color-linen);
  color: var(--color-primary);
  font-family: var(--font-heading);
  font-size: 1.25rem;
  box-shadow: var(--shadow-card);
}

.timeline-content {
  padding: 26px;
  border: 1px solid var(--color-border);
  border-radius: var(--radius-card);
  background: var(--color-card);
  box-shadow: var(--shadow-card);
  backdrop-filter: blur(10px);
}

.location {
  margin: 0 0 10px;
  color: var(--color-primary);
  font-size: 0.78rem;
  font-weight: 800;
  letter-spacing: 0.16em;
  text-transform: uppercase;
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
  margin: 0 0 16px;
  color: var(--color-text-muted);
}

p:last-child {
  margin-bottom: 0;
}

@media (max-width: 820px) {
  .timeline-item {
    grid-template-columns: 70px 1fr;
    gap: 14px;
  }

  .timeline-time {
    width: 70px;
    min-height: 70px;
    font-size: 1rem;
  }
}

@media (max-width: 520px) {
  .timeline-item {
    grid-template-columns: 1fr;
  }

  .timeline-time {
    width: auto;
    min-height: auto;
    padding: 10px 16px;
    border-radius: 999px;
  }
}
</style>
