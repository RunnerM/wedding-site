<script setup lang="ts">
import { siteConfig } from '../../config/siteConfig'
</script>

<template>
  <footer class="site-footer">
    <p>{{ siteConfig.footerText }}</p>
  </footer>
</template>

<style scoped>
.site-footer {
  padding: 26px 0 0;
  text-align: center;
}

.site-footer p {
  color: var(--color-primary);
  font-family: var(--font-heading);
  font-size: 1.15rem;
  margin-bottom: 0.5rem;
}
</style>
