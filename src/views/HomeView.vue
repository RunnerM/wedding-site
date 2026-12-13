<script setup lang="ts">
import InfoCard from '../components/content/InfoCard.vue'
import PageHeading from '../components/content/PageHeading.vue'
import AppButton from '../components/ui/AppButton.vue'
import { siteConfig } from '../config/siteConfig'
</script>

<template>
  <PageHeading
    class="hero-section"
    :eyebrow="siteConfig.weddingDate"
    :title="siteConfig.heroTitle"
    :intro="siteConfig.introText"
  >
    <div class="hero-actions" aria-label="Esküvői információs oldalak">
      <AppButton variant="primary" to="/program">Program</AppButton>
      <AppButton to="/accommodation">Szállás</AppButton>
      <AppButton to="/menu">Menü</AppButton>
    </div>
  </PageHeading>

  <section class="card-grid" aria-label="Esküvői információs kiemelések">
    <InfoCard
      v-for="highlight in siteConfig.homeHighlights"
      :key="highlight.title"
      :title="highlight.title"
      :text="highlight.text"
    />
  </section>
</template>

<style scoped>
.hero-section {
  position: relative;
  overflow: hidden;
  margin: 0 auto;
  padding: 72px 40px;
  border: 1px solid var(--color-border);
  border-radius: 42px;
  background:
    linear-gradient(var(--color-hero-surface), var(--color-hero-surface-end)),
    var(--leaf-pattern),
    radial-gradient(circle at top right, var(--color-hero-accent), transparent 26rem);
  background-position:
    center,
    calc(100% + 60px) -70px,
    top right;
  background-repeat: no-repeat;
  background-size:
    auto,
    390px 390px,
    auto;
  box-shadow: var(--shadow-soft);
}

.hero-actions {
  display: flex;
  flex-wrap: wrap;
  gap: 14px;
  justify-content: center;
  margin-top: 36px;
}

.card-grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 18px;
  margin-top: 28px;
}

@media (max-width: 820px) {
  .hero-section {
    padding: 48px 22px;
    border-radius: 30px;
  }

  .card-grid {
    grid-template-columns: 1fr;
  }
}

@media (max-width: 520px) {
  .hero-actions,
  .hero-actions :deep(.app-button) {
    width: 100%;
  }
}
</style>
