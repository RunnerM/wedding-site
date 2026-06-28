<script setup lang="ts">
import { ref } from 'vue'
import { RouterLink, RouterView } from 'vue-router'
import { siteConfig } from './config/siteConfig'

const isMobileMenuOpen = ref(false)

function toggleMobileMenu() {
  isMobileMenuOpen.value = !isMobileMenuOpen.value
}

function closeMobileMenu() {
  isMobileMenuOpen.value = false
}
</script>

<template>
  <div class="site-shell">
    <header class="site-header">
      <div class="header-row">
        <RouterLink class="brand" to="/" @click="closeMobileMenu">
          <span class="brand-mark">{{ siteConfig.brandMark }}</span>
          <span>
            <span class="brand-title">{{ siteConfig.coupleNames }}</span>
            <span class="brand-date">{{ siteConfig.weddingDate }}</span>
          </span>
        </RouterLink>

        <button
          class="nav-toggle"
          type="button"
          :aria-expanded="isMobileMenuOpen"
          aria-controls="site-navigation"
          :aria-label="isMobileMenuOpen ? 'Close navigation menu' : 'Open navigation menu'"
          @click="toggleMobileMenu"
        >
          <span aria-hidden="true"></span>
          <span aria-hidden="true"></span>
          <span aria-hidden="true"></span>
        </button>
      </div>

      <nav
        id="site-navigation"
        class="site-nav"
        :class="{ 'is-open': isMobileMenuOpen }"
        aria-label="Main navigation"
      >
        <RouterLink
          v-for="item in siteConfig.navigation"
          :key="item.path"
          :to="item.path"
          @click="closeMobileMenu"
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
