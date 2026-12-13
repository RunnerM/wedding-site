<script setup lang="ts">
import { ref } from 'vue'
import { RouterLink } from 'vue-router'
import { siteConfig } from '../../config/siteConfig'
import AppButton from '../ui/AppButton.vue'

const isMobileMenuOpen = ref(false)

function toggleMobileMenu() {
  isMobileMenuOpen.value = !isMobileMenuOpen.value
}

function closeMobileMenu() {
  isMobileMenuOpen.value = false
}
</script>

<template>
  <header class="site-header">
    <div class="header-row">
      <RouterLink class="brand" to="/" @click="closeMobileMenu">
        <span class="brand-mark">{{ siteConfig.brandMark }}</span>
        <span>
          <span class="brand-title">{{ siteConfig.coupleNames }}</span>
          <span class="brand-date">{{ siteConfig.weddingDate }}</span>
        </span>
      </RouterLink>

      <AppButton
        class="nav-toggle"
        variant="secondary"
        :aria-expanded="isMobileMenuOpen"
        aria-controls="site-navigation"
        :aria-label="isMobileMenuOpen ? 'Close navigation menu' : 'Open navigation menu'"
        @click="toggleMobileMenu"
      >
        <span aria-hidden="true"></span>
        <span aria-hidden="true"></span>
        <span aria-hidden="true"></span>
      </AppButton>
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
</template>

<style scoped>
.site-header {
  position: sticky;
  top: 16px;
  z-index: 10;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 24px;
  padding: 14px 18px;
  border: 1px solid var(--color-border);
  border-radius: 999px;
  background: var(--color-header-surface);
  box-shadow: var(--shadow-card);
  backdrop-filter: blur(18px);
}

.header-row {
  display: flex;
  align-items: center;
  gap: 16px;
}

.brand {
  display: inline-flex;
  align-items: center;
  gap: 12px;
  text-decoration: none;
}

.brand-mark {
  display: grid;
  width: 48px;
  height: 48px;
  place-items: center;
  border-radius: 50%;
  background: var(--gradient-primary);
  color: var(--color-on-primary);
  font-family: var(--font-heading);
  font-size: 0.95rem;
  letter-spacing: 0.06em;
  box-shadow: var(--shadow-brand);
}

.brand-title,
.brand-date {
  display: block;
}

.brand-title {
  font-family: var(--font-heading);
  font-size: 1.18rem;
  line-height: 1.1;
}

.brand-date {
  color: var(--color-text-muted);
  font-size: 0.78rem;
  letter-spacing: 0.08em;
  text-transform: uppercase;
}

.site-nav {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  justify-content: flex-end;
}

.site-nav a {
  padding: 10px 14px;
  border-radius: 999px;
  color: var(--color-text-muted);
  font-size: 0.95rem;
  font-weight: 700;
  text-decoration: none;
  transition:
    background 180ms ease,
    color 180ms ease,
    transform 180ms ease;
}

.site-nav a:hover,
.site-nav a:focus-visible,
.site-nav a.router-link-active {
  background: var(--color-accent-wash);
  color: var(--color-primary);
}

.site-nav a:hover {
  transform: translateY(-1px);
}

.nav-toggle {
  display: none;
  width: 46px;
  height: 46px;
  min-height: 46px;
  flex: 0 0 auto;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 5px;
  padding: 0;
  border: 1px solid var(--color-primary-soft-border);
  border-radius: 50%;
  background: var(--color-control-surface);
  color: var(--color-primary);
  box-shadow: var(--shadow-button);
}

.nav-toggle span {
  width: 20px;
  height: 2px;
  border-radius: 999px;
  background: currentColor;
  transition:
    opacity 180ms ease,
    transform 180ms ease;
}

.nav-toggle:hover,
.nav-toggle:focus-visible {
  background: var(--color-accent-wash);
  outline: 2px solid transparent;
}

.nav-toggle[aria-expanded='true'] span:nth-child(1) {
  transform: translateY(7px) rotate(45deg);
}

.nav-toggle[aria-expanded='true'] span:nth-child(2) {
  opacity: 0;
}

.nav-toggle[aria-expanded='true'] span:nth-child(3) {
  transform: translateY(-7px) rotate(-45deg);
}

@media (max-width: 820px) {
  .site-header {
    position: static;
    flex-direction: column;
    align-items: stretch;
    border-radius: 28px;
  }

  .header-row {
    width: 100%;
    justify-content: center;
  }

  .site-nav {
    justify-content: center;
  }
}

@media (max-width: 520px) {
  .site-header {
    gap: 12px;
  }

  .header-row {
    justify-content: space-between;
  }

  .brand {
    min-width: 0;
    justify-content: flex-start;
  }

  .nav-toggle {
    display: inline-flex;
  }

  .site-nav {
    display: none;
    width: 100%;
    flex-direction: column;
    align-items: stretch;
    gap: 8px;
    justify-content: flex-start;
    padding-top: 4px;
  }

  .site-nav.is-open {
    display: flex;
  }

  .site-nav a {
    width: 100%;
    padding: 12px 16px;
    text-align: center;
  }
}
</style>
