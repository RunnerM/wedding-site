<script setup lang="ts">
import { siteConfig } from '../config/siteConfig'
</script>

<template>
  <section class="page-heading">
    <p class="eyebrow">{{ siteConfig.menu.optionName }}</p>
    <h1>{{ siteConfig.menu.title }}</h1>
    <p class="lead">{{ siteConfig.menu.intro }}</p>
  </section>

  <section class="menu-card" aria-label="Wedding dinner menu">
    <article
      v-for="course in siteConfig.menu.courses"
      :key="course.course"
      class="menu-course"
    >
      <h2>{{ course.course }}</h2>
      <ul>
        <li v-for="item in course.items" :key="item">{{ item }}</li>
      </ul>
    </article>
  </section>
</template>
