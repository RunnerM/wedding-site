<script setup lang="ts">
import { siteConfig } from '../config/siteConfig'
</script>

<template>
  <section class="page-heading">
    <p class="eyebrow">Stay nearby</p>
    <h1>{{ siteConfig.accommodation.title }}</h1>
    <p class="lead">{{ siteConfig.accommodation.intro }}</p>
    <a
      class="button primary"
      :href="siteConfig.accommodation.roomAssignmentsDownload.href"
      :download="siteConfig.accommodation.roomAssignmentsDownload.fileName"
    >
      {{ siteConfig.accommodation.roomAssignmentsDownload.label }}
    </a>
  </section>

  <section class="accommodation-list" aria-label="Accommodation options">
    <article
      v-for="option in siteConfig.accommodation.options"
      :key="option.name"
      class="accommodation-card"
    >
      <div>
        <p class="location">{{ option.travelTime }}</p>
        <h2>{{ option.name }}</h2>
        <p class="address">{{ option.address }}</p>
      </div>

      <p>{{ option.navigation }}</p>
      <p>{{ option.notes }}</p>

      <a
        class="text-link"
        :href="option.mapsUrl"
        target="_blank"
        rel="noreferrer"
      >
        Open in Google Maps
      </a>
    </article>
  </section>
</template>
