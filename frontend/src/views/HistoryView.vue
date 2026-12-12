<template>
  <div class="page">
    <div class="row-between">
      <h1>История образов</h1>
      <button class="chip" :class="{ active: onlyFav }" @click="onlyFav = !onlyFav">Избранное</button>
    </div>
    <div class="list">
      <RouterLink v-for="o in items" :key="o.id" :to="`/outfits/${o.id}`" class="card entry">
        <strong>{{ o.name }}</strong>
        <span>{{ o.style }} · {{ o.items.length }} вещей · {{ o.matchScore }}%</span>
      </RouterLink>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, ref } from 'vue';
import { useAppStore } from '../stores/appStore';

const store = useAppStore();
const onlyFav = ref(false);
const items = computed(() => (onlyFav.value ? store.outfits.filter((o) => o.isFavorite) : store.outfits));
</script>

<style scoped>
.page { padding: 16px; display: flex; flex-direction: column; gap: 14px; }
.row-between { display: flex; justify-content: space-between; align-items: center; }
.list { display: flex; flex-direction: column; gap: 10px; }
.entry { text-decoration: none; color: inherit; display: flex; flex-direction: column; gap: 4px; }
.entry span { font-size: 12px; color: var(--text-secondary); }
</style>
