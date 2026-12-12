<template>
  <div class="page">
    <header class="head">
      <h1>AI-стилист</h1>
      <span class="badge">{{ store.profile.isDemoMode ? 'Demo Mode' : store.profile.activeAiProvider }}</span>
    </header>

    <div class="prompts">
      <button v-for="p in quickPrompts" :key="p" class="chip" :disabled="store.isGenerating" @click="send(p)">{{ p }}</button>
    </div>

    <div class="messages">
      <div v-for="m in store.chatMessages" :key="m.id" class="bubble" :class="m.role">
        <p>{{ m.content }}</p>
        <RouterLink v-if="m.suggestedOutfit" :to="`/outfits/${m.suggestedOutfit.id}`" class="outfit-box">
          <strong>{{ m.suggestedOutfit.name }}</strong>
          <span>{{ m.suggestedOutfit.items.length }} вещей из гардероба · {{ m.suggestedOutfit.matchScore }}%</span>
        </RouterLink>
      </div>
      <div v-if="store.isGenerating" class="bubble assistant">{{ store.statusStep }}</div>
    </div>

    <form class="composer" @submit.prevent="send(input)">
      <input v-model="input" placeholder="Спроси стилиста или попроси заменить вещь..." :disabled="store.isGenerating" />
      <button class="btn-primary" type="submit" :disabled="store.isGenerating">Отправить</button>
    </form>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue';
import { useAppStore } from '../stores/appStore';

const store = useAppStore();
const input = ref('');
const quickPrompts = [
  'Подбери образ на каждый день',
  'Создай более элегантный образ',
  'Хочу попробовать что-то новое',
  'Что надеть на прогулку?',
  'Сделай образ в стиле streetwear'
];

async function send(text: string) {
  if (!text.trim()) return;
  input.value = '';
  await store.sendStylistMessage(text);
}
</script>

<style scoped>
.page { padding: 16px; display: flex; flex-direction: column; gap: 12px; min-height: calc(100vh - 96px); }
.head { display: flex; justify-content: space-between; align-items: center; }
.badge { background: var(--light-pink); color: var(--primary-dark); padding: 4px 10px; border-radius: 999px; font-size: 11px; font-weight: 600; }
.prompts { display: flex; gap: 8px; overflow-x: auto; padding-bottom: 4px; }
.messages { flex: 1; display: flex; flex-direction: column; gap: 10px; }
.bubble { max-width: 88%; padding: 12px 14px; border-radius: 18px; font-size: 14px; line-height: 1.45; }
.bubble.assistant { background: var(--surface); border: 1px solid var(--border); align-self: flex-start; }
.bubble.user { background: var(--primary-dark); color: #fff; align-self: flex-end; }
.outfit-box { display: flex; flex-direction: column; gap: 2px; margin-top: 10px; padding: 10px 12px; background: var(--light-pink); border-radius: 12px; text-decoration: none; color: var(--primary-dark); font-size: 13px; }
.composer { display: flex; gap: 8px; }
.composer input { flex: 1; padding: 12px 14px; border-radius: 999px; border: 1px solid var(--border); background: var(--surface); font: inherit; }
</style>
