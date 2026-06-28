<script setup lang="ts">
import { RouterLink } from 'vue-router'
import { siteConfig } from '../config/siteConfig'
</script>

<template>
  <section class="hero-section">
    <p class="eyebrow">{{ siteConfig.weddingDate }}</p>
    <h1>{{ siteConfig.heroTitle }}</h1>
    <p class="lead">{{ siteConfig.introText }}</p>

    <div class="hero-actions" aria-label="Wedding information pages">
      <RouterLink class="button primary" to="/program">View program</RouterLink>
      <RouterLink class="button" to="/accommodation">Accommodation</RouterLink>
      <RouterLink class="button" to="/menu">Food menu</RouterLink>
    </div>
  </section>

  <section class="card-grid" aria-label="Wedding information highlights">
    <article
      v-for="highlight in siteConfig.homeHighlights"
      :key="highlight.title"
      class="info-card"
    >
      <h2>{{ highlight.title }}</h2>
      <p>{{ highlight.text }}</p>
    </article>
  </section>
</template>
