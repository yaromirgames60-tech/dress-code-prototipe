const API_BASE = import.meta.env.VITE_API_BASE_URL || '';

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const res = await fetch(`${API_BASE}${path}`, init);
  if (!res.ok) {
    const body = await res.json().catch(() => ({}));
    throw new Error(body.error || `Ошибка сервера (${res.status})`);
  }
  if (res.status === 204) return undefined as T;
  return res.json() as Promise<T>;
}

export const api = {
  getProfile: () => request('/api/profile'),
  updateProfile: (payload: unknown) => request('/api/profile', {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload)
  }),
  getWardrobe: (category?: string) => request(`/api/wardrobe${category && category !== 'Все' ? `?category=${encodeURIComponent(category)}` : ''}`),
  createWardrobeItem: (formData: FormData) => request('/api/wardrobe', { method: 'POST', body: formData }),
  deleteWardrobeItem: (id: string) => request(`/api/wardrobe/${id}`, { method: 'DELETE' }),
  analyzeClothing: (formData: FormData) => request('/api/wardrobe/analyze', { method: 'POST', body: formData }),
  getOutfits: () => request('/api/outfits'),
  generateOutfit: (payload: unknown) => request('/api/outfits/generate', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload)
  }),
  toggleFavorite: (id: string) => request(`/api/outfits/${id}/favorite`, { method: 'POST' }),
  getChatHistory: () => request('/api/stylist/chat'),
  sendChat: (message: string) => request('/api/stylist/chat', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ message })
  }),
  runTryOn: (formData: FormData) => request('/api/try-on', { method: 'POST', body: formData })
};
