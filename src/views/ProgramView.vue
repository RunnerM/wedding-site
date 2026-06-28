<script setup lang="ts">
import { siteConfig } from '../config/siteConfig'
</script>

<template>
  <section class="page-heading">
    <p class="eyebrow">{{ siteConfig.coupleNames }}</p>
    <h1>{{ siteConfig.program.title }}</h1>
    <p class="lead">{{ siteConfig.program.intro }}</p>
  </section>

  <section class="timeline" aria-label="Wedding day program">
    <article
      v-for="entry in siteConfig.program.timeline"
      :key="`${entry.time}-${entry.title}`"
      class="timeline-item"
    >
      <div class="timeline-time">{{ entry.time }}</div>
      <div class="timeline-content">
        <p class="location">{{ entry.location }}</p>
        <h2>{{ entry.title }}</h2>
        <p>{{ entry.description }}</p>
      </div>
    </article>
  </section>
</template>
