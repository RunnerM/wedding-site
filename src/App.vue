<script setup lang="ts">
import { RouterLink, RouterView } from 'vue-router'
import { siteConfig } from './config/siteConfig'
</script>

<template>
  <div class="site-shell">
    <header class="site-header">
      <RouterLink class="brand" to="/">
        <span class="brand-mark">{{ siteConfig.brandMark }}</span>
        <span>
          <span class="brand-title">{{ siteConfig.coupleNames }}</span>
          <span class="brand-date">{{ siteConfig.weddingDate }}</span>
        </span>
      </RouterLink>

      <nav class="site-nav" aria-label="Main navigation">
        <RouterLink
          v-for="item in siteConfig.navigation"
          :key="item.path"
          :to="item.path"
        >
          {{ item.label }}
        </RouterLink>
      </nav>
    </header>

    <main>
      <RouterView />
    </main>

    <footer class="site-footer">
      <p>{{ siteConfig.footerText }}</p>
    </footer>
  </div>
</template>
