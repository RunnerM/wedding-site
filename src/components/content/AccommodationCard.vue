<script setup lang="ts">
import AppButton from '../ui/AppButton.vue'
import AppCard from '../ui/AppCard.vue'

defineProps<{
  name: string
  travelTime: string
  address: string
  navigation: string
  notes: string
  mapsUrl: string
}>()
</script>

<template>
  <AppCard tag="article" class="accommodation-card">
    <div>
      <p class="location">{{ travelTime }}</p>
      <h2>{{ name }}</h2>
      <p class="address">{{ address }}</p>
    </div>
    <p>{{ navigation }}</p>
    <p>{{ notes }}</p>
    <AppButton
      class="accommodation-card__link"
      variant="text"
      :href="mapsUrl"
      target="_blank"
      rel="noreferrer"
    >
      Open in Google Maps
    </AppButton>
  </AppCard>
</template>

<style scoped>
.accommodation-card {
  display: flex;
  min-height: 100%;
  flex-direction: column;
  gap: 16px;
  padding: 28px;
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
  margin: 0;
  color: var(--color-text-muted);
}

.address {
  color: var(--color-text);
  font-weight: 700;
}

.accommodation-card__link {
  margin-top: auto;
}
</style>
