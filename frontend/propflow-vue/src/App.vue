<script setup lang="ts">
import { useRouter } from 'vue-router';
import { logout } from './services/apiClient';

const router = useRouter();

function signOut() {
  logout();
  router.push('/login');
}
</script>

<template>
  <div class="app-shell">
    <aside class="sidebar">
      <h1>PropFlow</h1>
      <p>Property management demo</p>

      <nav>
        <RouterLink to="/dashboard">Dashboard</RouterLink>
        <RouterLink to="/properties">Properties</RouterLink>
        <RouterLink to="/maintenance">Maintenance</RouterLink>
      </nav>

      <button class="secondary-button" @click="signOut">Logout</button>
    </aside>

    <main class="content">
      <RouterView />
    </main>
  </div>
</template>
