import { createRouter, createWebHistory } from 'vue-router';
import HomeView from '../views/HomeView.vue';
import WardrobeView from '../views/WardrobeView.vue';
import StylistView from '../views/StylistView.vue';
import OutfitDetailView from '../views/OutfitDetailView.vue';
import TryOnView from '../views/TryOnView.vue';
import HistoryView from '../views/HistoryView.vue';
import ProfileView from '../views/ProfileView.vue';

export const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', component: HomeView },
    { path: '/stylist', component: StylistView },
    { path: '/wardrobe', component: WardrobeView },
    { path: '/outfits/:id', component: OutfitDetailView },
    { path: '/try-on', component: TryOnView },
    { path: '/history', component: HistoryView },
    { path: '/profile', component: ProfileView }
  ]
});
