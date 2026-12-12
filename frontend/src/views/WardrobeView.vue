<template>
  <div class="page">
    <div class="row-between">
      <h1>Мой гардероб</h1>
      <button class="btn-primary" @click="showModal = true">+ Добавить</button>
    </div>

    <div class="filters">
      <button v-for="c in ['Все', ...CATEGORIES]" :key="c" class="chip" :class="{ active: activeCat === c }" @click="activeCat = c">
        {{ c }}
      </button>
    </div>

    <div v-if="filtered.length === 0" class="card empty">
      <p>В этой категории пока пусто. Загрузи фото вещи на вешалке или ровном фоне — AI сам распознает характеристики.</p>
    </div>

    <div v-else class="grid">
      <article v-for="item in filtered" :key="item.id" class="card item-card">
        <img :src="item.thumbnailUrl" :alt="item.name" loading="lazy" />
        <div class="info">
          <strong>{{ item.name }}</strong>
          <span>{{ item.category }} · {{ item.color }}</span>
          <div class="tags">
            <span v-for="t in item.styleTags.slice(0, 2)" :key="t" class="tag">{{ t }}</span>
          </div>
        </div>
        <button class="del" @click="store.removeWardrobeItem(item.id)">Удалить</button>
      </article>
    </div>

    <div v-if="showModal" class="modal-backdrop" @click.self="showModal = false">
      <div class="card modal">
        <h2>Новая вещь</h2>
        <input type="file" accept="image/jpeg,image/png,image/webp" @change="onFile" />
        <button class="btn-secondary" @click="recognizeAi" :disabled="!previewUrl">Распознать с помощью AI</button>
        <input v-model="form.name" placeholder="Название вещи" />
        <select v-model="form.category">
          <option v-for="c in CATEGORIES" :key="c" :value="c">{{ c }}</option>
        </select>
        <input v-model="form.color" placeholder="Цвет" />
        <input v-model="form.season" placeholder="Сезон" />
        <input v-model="form.material" placeholder="Материал" />
        <input v-model="form.fit" placeholder="Фасон / посадка" />
        <div class="actions">
          <button class="btn-secondary" @click="showModal = false">Отмена</button>
          <button class="btn-primary" @click="saveItem">Сохранить</button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, reactive, ref } from 'vue';
import { useAppStore } from '../stores/appStore';
import { CATEGORIES } from '../types';

const store = useAppStore();
const activeCat = ref('Все');
const showModal = ref(false);
const previewUrl = ref('');
const selectedFile = ref<File | undefined>();

const form = reactive({
  name: '',
  category: 'Футболки и рубашки',
  color: 'Белый',
  season: 'Всесезон',
  material: 'Хлопок',
  fit: 'Свободный',
  styleTags: ['Minimalism', 'Casual'],
  description: ''
});

const filtered = computed(() =>
  activeCat.value === 'Все' ? store.wardrobe : store.wardrobe.filter((i) => i.category === activeCat.value)
);

function onFile(e: Event) {
  const file = (e.target as HTMLInputElement).files?.[0];
  if (!file) return;
  if (!['image/jpeg', 'image/png', 'image/webp'].includes(file.type) || file.size > 8 * 1024 * 1024) return;
  selectedFile.value = file;
  previewUrl.value = URL.createObjectURL(file);
}

function recognizeAi() {
  form.name = form.name || 'Распознанная базовая вещь (Demo AI)';
  form.color = 'Бежевый';
  form.fit = 'Свободный';
  form.styleTags = ['Minimalism', 'Smart Casual'];
}

async function saveItem() {
  if (!form.name.trim()) return;
  await store.addWardrobeItem({
    ...form,
    imageUrl: previewUrl.value || '/demo/shirt_white.jpg',
    thumbnailUrl: previewUrl.value || '/demo/shirt_white.jpg'
  }, selectedFile.value);
  showModal.value = false;
  form.name = '';
  previewUrl.value = '';
}
</script>

<style scoped>
.page { padding: 16px; display: flex; flex-direction: column; gap: 14px; }
.row-between { display: flex; justify-content: space-between; align-items: center; }
.filters { display: flex; gap: 8px; overflow-x: auto; padding-bottom: 4px; }
.grid { display: grid; grid-template-columns: repeat(2, 1fr); gap: 12px; }
.item-card { padding: 10px; display: flex; flex-direction: column; gap: 8px; }
.item-card img { width: 100%; aspect-ratio: 1; object-fit: cover; border-radius: 12px; }
.info { display: flex; flex-direction: column; gap: 2px; font-size: 13px; }
.info span { color: var(--text-secondary); font-size: 12px; }
.tags { display: flex; gap: 4px; flex-wrap: wrap; margin-top: 4px; }
.tag { background: var(--bg); padding: 2px 8px; border-radius: 999px; font-size: 11px; }
.del { border: none; background: transparent; color: var(--accent-pink); font-size: 12px; text-align: left; cursor: pointer; }
.modal-backdrop { position: fixed; inset: 0; background: rgba(48, 42, 51, 0.45); display: grid; place-items: center; padding: 16px; z-index: 100; }
.modal { width: 100%; max-width: 390px; display: flex; flex-direction: column; gap: 10px; }
.modal input, .modal select { padding: 10px 12px; border: 1px solid var(--border); border-radius: 12px; font: inherit; }
.actions { display: flex; justify-content: flex-end; gap: 8px; margin-top: 6px; }
</style>
