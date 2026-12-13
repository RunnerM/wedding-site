<script setup lang="ts">
import MenuCourse from '../components/content/MenuCourse.vue'
import PageHeading from '../components/content/PageHeading.vue'
import AppCard from '../components/ui/AppCard.vue'
import { siteConfig } from '../config/siteConfig'
</script>

<template>
  <PageHeading
    :eyebrow="siteConfig.menu.optionName"
    :title="siteConfig.menu.title"
    :intro="siteConfig.menu.intro"
  />

  <AppCard tag="section" class="menu-card" aria-label="Wedding dinner menu">
    <MenuCourse
      v-for="course in siteConfig.menu.courses"
      :key="course.course"
      :course="course.course"
      :items="course.items"
    />
  </AppCard>
</template>

<style scoped>
.menu-card {
  display: grid;
  max-width: 780px;
  gap: 0;
  margin: 0 auto;
  overflow: hidden;
}
</style>
