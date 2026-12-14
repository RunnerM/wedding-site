<script setup lang="ts">
import { RouterView } from 'vue-router'
import PageBackground from './components/layout/PageBackground.vue'
import SiteFooter from './components/layout/SiteFooter.vue'
import SiteHeader from './components/layout/SiteHeader.vue'
</script>

<template>
  <PageBackground />

  <div class="site-shell">
    <SiteHeader />

    <main>
      <RouterView />
    </main>

    <SiteFooter />
  </div>
</template>

<style scoped>
.site-shell {
  position: relative;
  z-index: 1;
  grid-area: 1 / 1;
  display: flex;
  flex-direction: column;
  width: min(1120px, calc(100% - 32px));
  min-height: 100vh;
  margin: 0 auto;
  padding: 24px 0 32px;
}

main {
  flex: 1;
  padding: 72px 0 48px;
}

@media (max-width: 820px) {
  .site-shell {
    width: min(100% - 20px, 1120px);
    padding-top: 10px;
  }

  main {
    padding-top: 42px;
  }
}
</style>
