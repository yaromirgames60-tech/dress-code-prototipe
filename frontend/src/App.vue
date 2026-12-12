<template>
  <div class="app-shell">
    <BottomNav />
    <main>
      <RouterView />
    </main>
  </div>
</template>

<script setup lang="ts">
import { onMounted } from 'vue';
import BottomNav from './components/BottomNav.vue';
import { useAppStore } from './stores/appStore';

const store = useAppStore();
onMounted(() => store.init());
</script>
