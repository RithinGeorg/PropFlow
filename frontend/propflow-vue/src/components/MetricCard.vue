<script setup lang="ts">
defineProps<{
  title: string;
  value: string | number;
  helper?: string;
}>();
</script>

<template>
  <section class="metric-card">
    <span>{{ title }}</span>
    <strong>{{ value }}</strong>
    <small v-if="helper">{{ helper }}</small>
  </section>
</template>
