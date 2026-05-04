<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue';
import { createProperty, getProperties, raiseMaintenanceRequest } from '../services/apiClient';
import type { PropertyDto } from '../types';

const properties = ref<PropertyDto[]>([]);
const error = ref('');
const success = ref('');

const newProperty = reactive({
  address: '',
  suburb: '',
  state: 'QLD',
  postCode: '',
  weeklyRent: 600
});

const maintenance = reactive({
  propertyId: '',
  summary: '',
  description: '',
  priority: 'Medium'
});

async function load() {
  properties.value = await getProperties();
  if (!maintenance.propertyId && properties.value.length > 0) {
    maintenance.propertyId = properties.value[0].id;
  }
}

onMounted(async () => {
  try {
    await load();
  } catch (err) {
    error.value = err instanceof Error ? err.message : 'Failed to load properties';
  }
});

async function addProperty() {
  error.value = '';
  success.value = '';

  try {
    await createProperty({ ...newProperty });
    success.value = 'Property created.';
    newProperty.address = '';
    newProperty.suburb = '';
    newProperty.postCode = '';
    newProperty.weeklyRent = 600;
    await load();
  } catch (err) {
    error.value = err instanceof Error ? err.message : 'Failed to create property';
  }
}

async function addMaintenance() {
  error.value = '';
  success.value = '';

  try {
    await raiseMaintenanceRequest(maintenance.propertyId, {
      summary: maintenance.summary,
      description: maintenance.description,
      priority: maintenance.priority
    });
    success.value = 'Maintenance request raised.';
    maintenance.summary = '';
    maintenance.description = '';
    await load();
  } catch (err) {
    error.value = err instanceof Error ? err.message : 'Failed to raise maintenance request';
  }
}
</script>

<template>
  <section class="page-header">
    <div>
      <h2>Properties</h2>
      <p>Create properties and raise maintenance requests.</p>
    </div>
  </section>

  <div v-if="error" class="error-box">{{ error }}</div>
  <div v-if="success" class="success-box">{{ success }}</div>

  <div class="two-column">
    <form class="card form-card" @submit.prevent="addProperty">
      <h3>Add property</h3>
      <label>Address <input v-model="newProperty.address" required /></label>
      <label>Suburb <input v-model="newProperty.suburb" required /></label>
      <label>State <input v-model="newProperty.state" required /></label>
      <label>Post code <input v-model="newProperty.postCode" required /></label>
      <label>Weekly rent <input v-model.number="newProperty.weeklyRent" type="number" min="1" required /></label>
      <button class="primary-button" type="submit">Create property</button>
    </form>

    <form class="card form-card" @submit.prevent="addMaintenance">
      <h3>Raise maintenance</h3>
      <label>
        Property
        <select v-model="maintenance.propertyId" required>
          <option v-for="property in properties" :key="property.id" :value="property.id">
            {{ property.address }} - {{ property.suburb }}
          </option>
        </select>
      </label>
      <label>Summary <input v-model="maintenance.summary" required /></label>
      <label>Description <textarea v-model="maintenance.description" required></textarea></label>
      <label>
        Priority
        <select v-model="maintenance.priority">
          <option>Low</option>
          <option>Medium</option>
          <option>High</option>
          <option>Urgent</option>
        </select>
      </label>
      <button class="primary-button" type="submit">Raise request</button>
    </form>
  </div>

  <section class="card table-card">
    <h3>Portfolio</h3>
    <table>
      <thead>
        <tr>
          <th>Address</th>
          <th>Suburb</th>
          <th>Status</th>
          <th>Rent</th>
          <th>Open maintenance</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="property in properties" :key="property.id">
          <td>{{ property.address }}</td>
          <td>{{ property.suburb }}</td>
          <td><span class="pill">{{ property.status }}</span></td>
          <td>${{ property.weeklyRent }}</td>
          <td>{{ property.openMaintenanceCount }}</td>
        </tr>
      </tbody>
    </table>
  </section>
</template>
