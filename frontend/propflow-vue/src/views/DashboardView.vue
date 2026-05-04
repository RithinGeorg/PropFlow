<script setup lang="ts">
import { onMounted, ref } from 'vue';
import MetricCard from '../components/MetricCard.vue';
import { getDashboard } from '../services/apiClient';
import type { DashboardDto } from '../types';

const dashboard = ref<DashboardDto | null>(null);
const error = ref('');

onMounted(async () => {
  try {
    dashboard.value = await getDashboard();
  } catch (err) {
    error.value = err instanceof Error ? err.message : 'Failed to load dashboard';
  }
});
</script>

<template>
  <section class="page-header">
    <div>
      <h2>Dashboard</h2>
      <p>Operational view for a property manager.</p>
    </div>
  </section>

  <div v-if="error" class="error-box">{{ error }}</div>

  <div v-if="dashboard" class="metric-grid">
    <MetricCard title="Total properties" :value="dashboard.totalProperties" helper="Managed portfolio" />
    <MetricCard title="Occupied" :value="dashboard.occupiedProperties" helper="Active leases" />
    <MetricCard title="Open maintenance" :value="dashboard.openMaintenanceRequests" helper="Needs action" />
    <MetricCard title="Average rent" :value="`$${dashboard.averageWeeklyRent}`" helper="Weekly" />
  </div>

  <section class="card explanation-card">
    <h3>What this demonstrates</h3>
    <p>
      The backend uses clean application services, domain entities, JWT authentication, EF Core, SQLite,
      CORS configuration for Vue, and an outbox background processor for event-driven design.
    </p>
  </section>
</template>
