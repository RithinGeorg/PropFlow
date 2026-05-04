<script setup lang="ts">
import { onMounted, ref } from 'vue';
import { assignMaintenanceRequest, getMaintenanceRequests, resolveMaintenanceRequest } from '../services/apiClient';
import type { MaintenanceRequestDto } from '../types';

const requests = ref<MaintenanceRequestDto[]>([]);
const error = ref('');
const success = ref('');

async function load() {
  requests.value = await getMaintenanceRequests();
}

onMounted(async () => {
  try {
    await load();
  } catch (err) {
    error.value = err instanceof Error ? err.message : 'Failed to load maintenance requests';
  }
});

async function assign(requestId: string) {
  error.value = '';
  success.value = '';

  try {
    await assignMaintenanceRequest(requestId, 'Gold Coast Plumbing Co');
    success.value = 'Request assigned.';
    await load();
  } catch (err) {
    error.value = err instanceof Error ? err.message : 'Failed to assign request';
  }
}

async function resolve(requestId: string) {
  error.value = '';
  success.value = '';

  try {
    await resolveMaintenanceRequest(requestId);
    success.value = 'Request resolved.';
    await load();
  } catch (err) {
    error.value = err instanceof Error ? err.message : 'Failed to resolve request';
  }
}
</script>

<template>
  <section class="page-header">
    <div>
      <h2>Maintenance</h2>
      <p>Assign and resolve tenant or owner maintenance requests.</p>
    </div>
  </section>

  <div v-if="error" class="error-box">{{ error }}</div>
  <div v-if="success" class="success-box">{{ success }}</div>

  <section class="card table-card">
    <table>
      <thead>
        <tr>
          <th>Property</th>
          <th>Summary</th>
          <th>Priority</th>
          <th>Status</th>
          <th>Assigned to</th>
          <th>Actions</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="request in requests" :key="request.id">
          <td>{{ request.propertyAddress }}</td>
          <td>
            <strong>{{ request.summary }}</strong>
            <small>{{ request.description }}</small>
          </td>
          <td><span class="pill">{{ request.priority }}</span></td>
          <td><span class="pill">{{ request.status }}</span></td>
          <td>{{ request.assignedTo ?? '-' }}</td>
          <td class="action-cell">
            <button class="small-button" :disabled="request.status === 'Resolved'" @click="assign(request.id)">
              Assign
            </button>
            <button class="small-button" :disabled="request.status === 'Resolved'" @click="resolve(request.id)">
              Resolve
            </button>
          </td>
        </tr>
      </tbody>
    </table>
  </section>
</template>
