import { defineStore } from 'pinia';
import { ref } from 'vue';
import type { UserProfile, WardrobeItem, Outfit, ChatMessage } from '../types';
import { api } from '../services/api';
import { DEMO_PROFILE, DEMO_WARDROBE, INITIAL_DEMO_OUTFITS, INITIAL_DEMO_CHAT, buildDemoOutfit } from '../services/demoData';

export const useAppStore = defineStore('app', () => {
  const profile = ref<UserProfile>({ ...DEMO_PROFILE });
  const wardrobe = ref<WardrobeItem[]>([...DEMO_WARDROBE]);
  const outfits = ref<Outfit[]>([...INITIAL_DEMO_OUTFITS]);
  const chatMessages = ref<ChatMessage[]>([...INITIAL_DEMO_CHAT]);
  const backendConnected = ref(false);
  const isGenerating = ref(false);
  const statusStep = ref('');

  async function init() {
    try {
      const [p, w, o, c] = await Promise.all([
        api.getProfile() as Promise<UserProfile>,
        api.getWardrobe() as Promise<WardrobeItem[]>,
        api.getOutfits() as Promise<Outfit[]>,
        api.getChatHistory() as Promise<ChatMessage[]>
      ]);
      profile.value = p;
      wardrobe.value = w;
      outfits.value = o;
      chatMessages.value = c;
      backendConnected.value = true;
    } catch {
      backendConnected.value = false;
    }
  }

  async function saveProfile(updated: UserProfile) {
    profile.value = { ...updated };
    if (backendConnected.value) {
      profile.value = (await api.updateProfile(updated)) as UserProfile;
    }
  }

  async function addWardrobeItem(item: Omit<WardrobeItem, 'id' | 'createdAt'>, file?: File) {
    if (backendConnected.value) {
      const fd = new FormData();
      fd.append('Name', item.name);
      fd.append('Category', item.category);
      fd.append('Color', item.color);
      fd.append('Season', item.season);
      fd.append('Material', item.material);
      fd.append('Fit', item.fit);
      fd.append('Description', item.description);
      item.styleTags.forEach((t) => fd.append('StyleTags', t));
      if (file) fd.append('image', file);
      const created = (await api.createWardrobeItem(fd)) as WardrobeItem;
      wardrobe.value.unshift(created);
      return created;
    }
    const localItem: WardrobeItem = {
      ...item,
      id: `local-${Date.now()}`,
      createdAt: new Date().toISOString()
    };
    wardrobe.value.unshift(localItem);
    return localItem;
  }

  async function removeWardrobeItem(id: string) {
    wardrobe.value = wardrobe.value.filter((i) => i.id !== id);
    if (backendConnected.value) {
      await api.deleteWardrobeItem(id);
    }
  }

  async function sendStylistMessage(text: string) {
    if (isGenerating.value || !text.trim()) return;
    isGenerating.value = true;
    statusStep.value = 'Анализирую твой гардероб и предпочтения...';

    chatMessages.value.push({
      id: `u-${Date.now()}`,
      role: 'user',
      content: text.trim(),
      createdAt: new Date().toISOString(),
      isDemoMode: profile.value.isDemoMode
    });

    try {
      if (backendConnected.value) {
        statusStep.value = 'Подбираю гармоничные сочетания...';
        const reply = (await api.sendChat(text.trim())) as ChatMessage;
        chatMessages.value.push(reply);
        if (reply.suggestedOutfit) outfits.value.unshift(reply.suggestedOutfit);
      } else {
        await new Promise((r) => setTimeout(r, 450));
        statusStep.value = 'Проверяю цветовую гармонию и пропорции...';
        await new Promise((r) => setTimeout(r, 450));
        const outfit = buildDemoOutfit(wardrobe.value, profile.value, text.trim());
        outfits.value.unshift(outfit);
        chatMessages.value.push({
          id: `a-${Date.now()}`,
          role: 'assistant',
          content: `Собрал для тебя «${outfit.name}» из твоих вещей! ${outfit.compatibilityExplanation}`,
          suggestedOutfit: outfit,
          createdAt: new Date().toISOString(),
          isDemoMode: true
        });
      }
    } finally {
      isGenerating.value = false;
      statusStep.value = '';
    }
  }

  async function toggleFavorite(outfitId: string) {
    const found = outfits.value.find((o) => o.id === outfitId);
    if (found) found.isFavorite = !found.isFavorite;
    if (backendConnected.value) {
      await api.toggleFavorite(outfitId);
    }
  }

  return {
    profile,
    wardrobe,
    outfits,
    chatMessages,
    backendConnected,
    isGenerating,
    statusStep,
    init,
    saveProfile,
    addWardrobeItem,
    removeWardrobeItem,
    sendStylistMessage,
    toggleFavorite
  };
});
