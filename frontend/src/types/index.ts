export interface UserProfile {
  id: string;
  name: string;
  height?: number | null;
  weight?: number | null;
  preferredStyles: string[];
  favoriteColors: string[];
  dislikedColors: string[];
  preferredFit: string;
  preferredSilhouettes: string;
  lifestyle: string;
  events: string[];
  stylePreferences: string;
  aiProcessingConsent: boolean;
  isDemoMode: boolean;
  activeAiProvider: string;
  activeTryOnProvider: string;
}

export interface WardrobeItem {
  id: string;
  name: string;
  category: string;
  color: string;
  season: string;
  material: string;
  fit: string;
  styleTags: string[];
  description: string;
  imageUrl: string;
  thumbnailUrl: string;
  createdAt: string;
}

export interface Outfit {
  id: string;
  name: string;
  description: string;
  style: string;
  itemIds: string[];
  items: WardrobeItem[];
  compatibilityExplanation: string;
  matchScore: number;
  missingCategories: string[];
  createdAt: string;
  isFavorite: boolean;
}

export interface ChatMessage {
  id: string;
  role: 'user' | 'assistant';
  content: string;
  suggestedOutfit?: Outfit | null;
  createdAt: string;
  isDemoMode: boolean;
}

export interface TryOnResponse {
  id: string;
  outfitId: string;
  originalPhotoUrl: string;
  resultImageUrl?: string | null;
  status: string;
  message: string;
  isDemoMode: boolean;
  createdAt: string;
}

export const CATEGORIES = [
  'Верхняя одежда',
  'Футболки и рубашки',
  'Свитера и худи',
  'Брюки и джинсы',
  'Обувь',
  'Аксессуары'
] as const;

export const STYLE_DIRECTIONS = [
  { id: 'Casual', label: 'Casual', hint: 'Удобная база на каждый день' },
  { id: 'Streetwear', label: 'Streetwear', hint: 'Объём, слои и городской ритм' },
  { id: 'Minimalism', label: 'Minimalism', hint: 'Чистые линии и спокойные тона' },
  { id: 'Old Money', label: 'Old Money', hint: 'Благородные ткани и тихая роскошь' },
  { id: 'Techwear', label: 'Techwear', hint: 'Технологичность и функциональность' },
  { id: 'Smart Casual', label: 'Smart Casual', hint: 'Баланс делового и свободного' },
  { id: 'Classic', label: 'Classic', hint: 'Выверенные силуэты вне времени' },
  { id: 'Sport', label: 'Sport', hint: 'Динамика, комфорт и лёгкость' },
  { id: 'Grunge', label: 'Grunge', hint: 'Фактурность, контраст и дерзость' },
  { id: 'Avant-garde', label: 'Avant-garde', hint: 'Нестандартный крой и эксперименты' }
] as const;
