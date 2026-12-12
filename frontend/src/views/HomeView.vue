<template>
  <div class="page">
    <header class="hero card">
      <div class="badge">Demo Mode • AI-стилист</div>
      <h1>Привет, {{ store.profile.name }}!</h1>
      <p class="muted">Твои направления: {{ store.profile.preferredStyles.join(' · ') }}</p>
      <div class="stats">
        <div><strong>{{ store.wardrobe.length }}</strong><span>вещей в гардеробе</span></div>
        <div><strong>{{ store.outfits.length }}</strong><span>собранных образов</span></div>
      </div>
      <RouterLink to="/stylist" class="btn-primary full">Собрать образ</RouterLink>
    </header>

    <section class="card tip">
      <h3>Совет от AI-стилиста</h3>
      <p>Смотри, сегодня отлично сработает контраст фактур: свободный хлопок + прямой силуэт брюк и лаконичная обувь. Один акцент сливового или пыльно-розового оттенка оживит весь комплект.</p>
    </section>

    <section class="section">
      <div class="row-between">
        <h2>Последние образы</h2>
        <RouterLink to="/history" class="link">Все</RouterLink>
      </div>
      <div class="outfit-list">
        <RouterLink v-for="o in store.outfits.slice(0, 3)" :key="o.id" :to="`/outfits/${o.id}`" class="card outfit-mini">
          <div class="thumbs">
            <img v-for="it in o.items.slice(0, 4)" :key="it.id" :src="it.thumbnailUrl" :alt="it.name" loading="lazy" />
          </div>
          <div class="meta">
            <strong>{{ o.name }}</strong>
            <span class="pill">{{ o.style }} · {{ o.matchScore }}%</span>
          </div>
        </RouterLink>
      </div>
    </section>
  </div>
</template>

<script setup lang="ts">
import { useAppStore } from '../stores/appStore';
const store = useAppStore();
</script>

<style scoped>
.page { display: flex; flex-direction: column; gap: 16px; padding: 16px; }
.badge { display: inline-block; background: var(--light-pink); color: var(--primary-dark); font-size: 11px; font-weight: 600; padding: 4px 10px; border-radius: 999px; margin-bottom: 10px; }
h1 { font-size: 24px; margin-bottom: 4px; }
.muted { color: var(--text-secondary); font-size: 13px; }
.stats { display: grid; grid-template-columns: 1fr 1fr; gap: 12px; margin: 16px 0; }
.stats div { background: var(--bg); padding: 12px; border-radius: var(--radius-sm); display: flex; flex-direction: column; }
.stats strong { font-size: 20px; color: var(--primary-dark); }
.stats span { font-size: 12px; color: var(--text-secondary); }
.full { width: 100%; text-decoration: none; }
.tip h3 { font-size: 15px; margin-bottom: 6px; color: var(--primary); }
.tip p { font-size: 13px; line-height: 1.5; }
.row-between { display: flex; justify-content: space-between; align-items: center; margin-bottom: 10px; }
.link { color: var(--accent-pink); font-size: 13px; font-weight: 600; text-decoration: none; }
.outfit-list { display: grid; gap: 12px; }
.outfit-mini { text-decoration: none; color: inherit; display: flex; flex-direction: column; gap: 10px; }
.thumbs { display: grid; grid-template-columns: repeat(4, 1fr); gap: 6px; }
.thumbs img { width: 100%; aspect-ratio: 1; object-fit: cover; border-radius: 10px; background: var(--bg); }
.meta { display: flex; justify-content: space-between; align-items: center; font-size: 14px; }
.pill { background: var(--light-pink); color: var(--primary-dark); font-size: 11px; font-weight: 600; padding: 4px 8px; border-radius: 999px; }
</style>
