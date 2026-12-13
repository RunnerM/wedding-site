<script setup lang="ts">
import AccommodationCard from '../components/content/AccommodationCard.vue'
import PageHeading from '../components/content/PageHeading.vue'
import AppButton from '../components/ui/AppButton.vue'
import { siteConfig } from '../config/siteConfig'
</script>

<template>
  <PageHeading
    :title="siteConfig.accommodation.title"
    :intro="siteConfig.accommodation.intro"
  >
    <div class="page-heading__action">
      <AppButton
        variant="primary"
        :href="siteConfig.accommodation.roomAssignmentsDownload.href"
        :download="siteConfig.accommodation.roomAssignmentsDownload.fileName"
      >
        {{ siteConfig.accommodation.roomAssignmentsDownload.label }}
      </AppButton>
    </div>
  </PageHeading>

  <section class="accommodation-list" aria-label="Accommodation options">
    <AccommodationCard
      v-for="option in siteConfig.accommodation.options"
      :key="option.name"
      :name="option.name"
      :travel-time="option.travelTime"
      :address="option.address"
      :navigation="option.navigation"
      :notes="option.notes"
      :maps-url="option.mapsUrl"
    />
  </section>
</template>

<style scoped>
.accommodation-list {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 18px;
  margin: 0 auto;
}

@media (max-width: 820px) {
  .accommodation-list {
    grid-template-columns: 1fr;
  }
}
</style>
