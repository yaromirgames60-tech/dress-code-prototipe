<template>
  <nav class="nav-bar">
    <RouterLink v-for="item in links" :key="item.to" :to="item.to" class="nav-item" active-class="active">
      <component :is="item.icon" :size="20" />
      <span>{{ item.label }}</span>
    </RouterLink>
  </nav>
</template>

<script setup lang="ts">
import { Home, Sparkles, Shirt, Clock, User } from 'lucide-vue-next';

const links = [
  { to: '/', label: 'Главная', icon: Home },
  { to: '/stylist', label: 'Стилист', icon: Sparkles },
  { to: '/wardrobe', label: 'Гардероб', icon: Shirt },
  { to: '/history', label: 'История', icon: Clock },
  { to: '/profile', label: 'Профиль', icon: User }
];
</script>

<style scoped>
.nav-bar {
  position: fixed;
  bottom: 0;
  left: 50%;
  transform: translateX(-50%);
  width: 100%;
  max-width: 430px;
  background: var(--surface);
  border-top: 1px solid var(--border);
  display: grid;
  grid-template-columns: repeat(5, 1fr);
  padding: 8px 4px 12px;
  z-index: 50;
}
.nav-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 4px;
  text-decoration: none;
  color: var(--text-secondary);
  font-size: 11px;
  font-weight: 500;
}
.nav-item.active { color: var(--primary); font-weight: 600; }
@media (min-width: 900px) {
  .nav-bar {
    position: sticky;
    top: 20px;
    left: auto;
    transform: none;
    max-width: 240px;
    height: fit-content;
    border: 1px solid var(--border);
    border-radius: var(--radius-lg);
    grid-template-columns: 1fr;
    gap: 6px;
    padding: 16px;
  }
  .nav-item {
    flex-direction: row;
    padding: 12px 14px;
    border-radius: var(--radius-sm);
    font-size: 14px;
  }
  .nav-item.active { background: var(--light-pink); color: var(--primary-dark); }
}
</style>
