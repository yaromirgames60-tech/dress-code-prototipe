<template>
  <div class="page">
    <h1>Виртуальная примерка</h1>
    <div class="card form">
      <label>Выберите комплект</label>
      <select v-model="selectedOutfitId">
        <option v-for="o in store.outfits" :key="o.id" :value="o.id">{{ o.name }} ({{ o.style }})</option>
      </select>

      <label>Загрузите свою фотографию (JPG/PNG/WebP до 8 МБ)</label>
      <input type="file" accept="image/jpeg,image/png,image/webp" @change="onPhoto" />
      <img v-if="photoPreview" :src="photoPreview" class="preview" alt="Предпросмотр" />

      <label class="consent">
        <input type="checkbox" v-model="consent" />
        <span>Я согласен(а) на передачу фотографии в специализированный сервис FASHN VTON для генерации примерки.</span>
      </label>

      <button class="btn-primary" :disabled="!photoPreview || !consent" @click="runTryOn">Примерить</button>
    </div>

    <div v-if="resultMessage" class="card notice">
      <strong>Статус FASHN VTON API</strong>
      <p>{{ resultMessage }}</p>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue';
import { useRoute } from 'vue-router';
import { useAppStore } from '../stores/appStore';

const route = useRoute();
const store = useAppStore();
const selectedOutfitId = ref((route.query.outfitId as string) || store.outfits[0]?.id || '');
const photoPreview = ref('');
const consent = ref(false);
const resultMessage = ref('');

function onPhoto(e: Event) {
  const file = (e.target as HTMLInputElement).files?.[0];
  if (!file) return;
  photoPreview.value = URL.createObjectURL(file);
}

function runTryOn() {
  resultMessage.value =
    'Виртуальная примерка работает через FASHN VTON API или локальную FASHN VTON 1.5. Сейчас активен Demo Mode (FASHN_API_KEY не настроен), поэтому генерация изображения примерки недоступна. Все остальные функции AI-стилиста работают полностью.';
}
</script>

<style scoped>
.page { padding: 16px; display: flex; flex-direction: column; gap: 14px; }
.form { display: flex; flex-direction: column; gap: 12px; }
select, input[type='file'] { padding: 10px; border: 1px solid var(--border); border-radius: 12px; font: inherit; }
.preview { width: 100%; max-height: 260px; object-fit: cover; border-radius: 14px; }
.consent { display: flex; gap: 8px; font-size: 12px; color: var(--text-secondary); align-items: flex-start; }
.notice p { font-size: 13px; margin-top: 6px; line-height: 1.5; color: var(--text-secondary); }
</style>
