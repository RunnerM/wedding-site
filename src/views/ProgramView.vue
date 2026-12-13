<script setup lang="ts">
import PageHeading from '../components/content/PageHeading.vue'
import TimelineItem from '../components/content/TimelineItem.vue'
import { siteConfig } from '../config/siteConfig'
</script>

<template>
  <PageHeading
    :eyebrow="siteConfig.coupleNames"
    :title="siteConfig.program.title"
    :intro="siteConfig.program.intro"
  />

  <section class="timeline" aria-label="Wedding day program">
    <TimelineItem
      v-for="entry in siteConfig.program.timeline"
      :key="`${entry.time}-${entry.title}`"
      :time="entry.time"
      :location="entry.location"
      :title="entry.title"
      :description="entry.description"
    />
  </section>
</template>

<style scoped>
.timeline {
  position: relative;
  display: grid;
  gap: 22px;
  max-width: 840px;
  margin: 0 auto;
}

.timeline::before {
  position: absolute;
  top: 16px;
  bottom: 16px;
  left: 96px;
  width: 2px;
  background: var(--gradient-timeline);
  content: '';
}

@media (max-width: 820px) {
  .timeline::before {
    left: 35px;
  }
}

@media (max-width: 520px) {
  .timeline::before {
    display: none;
  }
}
</style>
