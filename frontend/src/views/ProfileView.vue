<template>
  <div class="page">
    <h1>Профиль и стиль</h1>
    <form class="card form" @submit.prevent="save">
      <label>Имя</label>
      <input v-model="draft.name" />
      <div class="row2">
        <div><label>Рост (необязательно)</label><input v-model.number="draft.height" type="number" /></div>
        <div><label>Вес (необязательно)</label><input v-model.number="draft.weight" type="number" /></div>
      </div>

      <label>Предпочитаемые стили</label>
      <div class="chips">
        <button type="button" v-for="s in STYLE_DIRECTIONS" :key="s.id" class="chip"
          :class="{ active: draft.preferredStyles.includes(s.id) }" @click="toggleStyle(s.id)">
          {{ s.label }}
        </button>
      </div>

      <label>Посадка одежды</label>
      <input v-model="draft.preferredFit" />
      <label>Образ жизни</label>
      <input v-model="draft.lifestyle" />
      <label>Пожелания</label>
      <textarea v-model="draft.stylePreferences" rows="3"></textarea>

      <button class="btn-primary" type="submit">Сохранить анкету</button>
      <span v-if="saved" class="saved">Анкета обновлена!</span>
    </form>
  </div>
</template>

<script setup lang="ts">
import { reactive, ref } from 'vue';
import { useAppStore } from '../stores/appStore';
import { STYLE_DIRECTIONS } from '../types';

const store = useAppStore();
const draft = reactive({ ...store.profile, preferredStyles: [...store.profile.preferredStyles] });
const saved = ref(false);

function toggleStyle(id: string) {
  const idx = draft.preferredStyles.indexOf(id);
  if (idx >= 0) draft.preferredStyles.splice(idx, 1);
  else draft.preferredStyles.push(id);
}

async function save() {
  await store.saveProfile({ ...draft });
  saved.value = true;
  setTimeout(() => (saved.value = false), 2000);
}
</script>

<style scoped>
.page { padding: 16px; display: flex; flex-direction: column; gap: 14px; }
.form { display: flex; flex-direction: column; gap: 10px; }
label { font-size: 12px; font-weight: 600; color: var(--text-secondary); }
input, textarea { padding: 10px 12px; border: 1px solid var(--border); border-radius: 12px; font: inherit; width: 100%; }
.row2 { display: grid; grid-template-columns: 1fr 1fr; gap: 10px; }
.chips { display: flex; flex-wrap: wrap; gap: 6px; }
.saved { color: var(--primary); font-size: 13px; font-weight: 600; }
</style>
