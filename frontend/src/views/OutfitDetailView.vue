<template>
  <div v-if="outfit" class="page">
    <div class="row-between">
      <h1>{{ outfit.name }}</h1>
      <span class="pill">{{ outfit.matchScore }}% совпадение</span>
    </div>
    <p class="muted">{{ outfit.style }} · {{ outfit.description }}</p>

    <div class="card">
      <h3>Почему это работает</h3>
      <p class="explain">{{ outfit.compatibilityExplanation }}</p>
      <p v-if="outfit.missingCategories.length" class="warn">
        Не хватает категорий в гардеробе: {{ outfit.missingCategories.join(', ') }}.
      </p>
    </div>

    <div class="grid">
      <div v-for="item in outfit.items" :key="item.id" class="card item">
        <img :src="item.thumbnailUrl" :alt="item.name" />
        <strong>{{ item.name }}</strong>
        <span>{{ item.category }} · {{ item.color }}</span>
      </div>
    </div>

    <div class="actions">
      <button class="btn-secondary" @click="store.toggleFavorite(outfit.id)">
        {{ outfit.isFavorite ? 'В избранном' : 'Сохранить образ' }}
      </button>
      <RouterLink :to="`/try-on?outfitId=${outfit.id}`" class="btn-primary">Примерить</RouterLink>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue';
import { useRoute } from 'vue-router';
import { useAppStore } from '../stores/appStore';

const route = useRoute();
const store = useAppStore();
const outfit = computed(() => store.outfits.find((o) => o.id === route.params.id) || store.outfits[0]);
</script>

<style scoped>
.page { padding: 16px; display: flex; flex-direction: column; gap: 14px; }
.row-between { display: flex; justify-content: space-between; align-items: center; gap: 8px; }
.pill { background: var(--light-pink); color: var(--primary-dark); padding: 5px 10px; border-radius: 999px; font-size: 12px; font-weight: 600; }
.muted { color: var(--text-secondary); font-size: 13px; }
.explain { font-size: 14px; line-height: 1.5; margin-top: 6px; }
.warn { color: var(--accent-pink); font-size: 13px; margin-top: 8px; font-weight: 500; }
.grid { display: grid; grid-template-columns: repeat(2, 1fr); gap: 10px; }
.item { padding: 10px; display: flex; flex-direction: column; gap: 4px; font-size: 13px; }
.item img { width: 100%; aspect-ratio: 1; object-fit: cover; border-radius: 10px; }
.item span { color: var(--text-secondary); font-size: 12px; }
.actions { display: flex; gap: 10px; }
.actions > * { flex: 1; text-decoration: none; }
</style>
