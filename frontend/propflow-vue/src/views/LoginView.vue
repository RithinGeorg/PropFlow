<script setup lang="ts">
import { ref } from 'vue';
import { useRouter } from 'vue-router';
import { login } from '../services/apiClient';

const router = useRouter();
const email = ref('demo@propflow.local');
const password = ref('Password123!');
const loading = ref(false);
const error = ref('');

async function submit() {
  loading.value = true;
  error.value = '';

  try {
    await login(email.value, password.value);
    router.push('/dashboard');
  } catch (err) {
    error.value = err instanceof Error ? err.message : 'Login failed';
  } finally {
    loading.value = false;
  }
}
</script>

<template>
  <div class="center-page">
    <form class="card login-card" @submit.prevent="submit">
      <h2>Sign in</h2>
      <p>Use the demo account to explore the property management workflow.</p>

      <label>
        Email
        <input v-model="email" type="email" autocomplete="username" />
      </label>

      <label>
        Password
        <input v-model="password" type="password" autocomplete="current-password" />
      </label>

      <button class="primary-button" type="submit" :disabled="loading">
        {{ loading ? 'Signing in...' : 'Sign in' }}
      </button>

      <div v-if="error" class="error-box">{{ error }}</div>
    </form>
  </div>
</template>
