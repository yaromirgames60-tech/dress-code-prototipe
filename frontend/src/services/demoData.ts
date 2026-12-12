import type { UserProfile, WardrobeItem, Outfit, ChatMessage } from '../types';

export const DEMO_PROFILE: UserProfile = {
  id: '11111111-1111-1111-1111-111111111111',
  name: 'Алиса',
  height: 168,
  weight: null,
  preferredStyles: ['Minimalism', 'Smart Casual', 'Casual'],
  favoriteColors: ['Бежевый', 'Белый', 'Графитовый', 'Сливовый', 'Пыльно-розовый'],
  dislikedColors: ['Неоново-зелёный'],
  preferredFit: 'Свободная (Relaxed)',
  preferredSilhouettes: 'Прямой и мягкий оверсайз',
  lifestyle: 'Дизайн, встречи в городе и долгие прогулки',
  events: ['Работа и встречи', 'Прогулки', 'Кафе и выставки'],
  stylePreferences: 'Ценю комфорт, тактильные ткани и спокойную базу с одним мягким акцентом.',
  aiProcessingConsent: false,
  isDemoMode: true,
  activeAiProvider: 'mock',
  activeTryOnProvider: 'mock'
};

export const DEMO_WARDROBE: WardrobeItem[] = [
  {
    id: '20000000-0000-0000-0000-000000000001',
    name: 'Тренч оверсайз с поясом',
    category: 'Верхняя одежда',
    color: 'Бежевый',
    season: 'Демисезон',
    material: 'Плотный хлопок',
    fit: 'Оверсайз',
    styleTags: ['Minimalism', 'Smart Casual', 'Old Money', 'Classic'],
    description: 'Универсальный бежевый тренч со спущенным плечом.',
    imageUrl: '/demo/trench_beige.jpg',
    thumbnailUrl: '/demo/trench_beige.jpg',
    createdAt: new Date().toISOString()
  },
  {
    id: '20000000-0000-0000-0000-000000000002',
    name: 'Свободная белая рубашка',
    category: 'Футболки и рубашки',
    color: 'Белый',
    season: 'Всесезон',
    material: 'Хлопок поплин',
    fit: 'Свободный',
    styleTags: ['Minimalism', 'Smart Casual', 'Casual', 'Classic'],
    description: 'Чистый белый поплин свободного кроя.',
    imageUrl: '/demo/shirt_white.jpg',
    thumbnailUrl: '/demo/shirt_white.jpg',
    createdAt: new Date().toISOString()
  },
  {
    id: '20000000-0000-0000-0000-000000000003',
    name: 'Кашемировый свитер графит',
    category: 'Свитера и худи',
    color: 'Графитовый',
    season: 'Осень-Зима',
    material: 'Кашемир и шерсть',
    fit: 'Свободный',
    styleTags: ['Minimalism', 'Old Money', 'Smart Casual'],
    description: 'Мягкий джемпер глубокого графитового оттенка.',
    imageUrl: '/demo/sweater_graphite.jpg',
    thumbnailUrl: '/demo/sweater_graphite.jpg',
    createdAt: new Date().toISOString()
  },
  {
    id: '20000000-0000-0000-0000-000000000004',
    name: 'Прямые шерстяные брюки',
    category: 'Брюки и джинсы',
    color: 'Графитовый',
    season: 'Демисезон',
    material: 'Костюмная шерсть',
    fit: 'Прямой',
    styleTags: ['Smart Casual', 'Minimalism', 'Classic', 'Old Money'],
    description: 'Прямые брюки со складками у талии.',
    imageUrl: '/demo/trousers_graphite.jpg',
    thumbnailUrl: '/demo/trousers_graphite.jpg',
    createdAt: new Date().toISOString()
  },
  {
    id: '20000000-0000-0000-0000-000000000005',
    name: 'Минималистичные кожаные кеды',
    category: 'Обувь',
    color: 'Белый',
    season: 'Весна-Осень',
    material: 'Гладкая кожа',
    fit: 'Классическая колодка',
    styleTags: ['Minimalism', 'Casual', 'Smart Casual', 'Streetwear'],
    description: 'Лаконичные белые кеды без лишнего декора.',
    imageUrl: '/demo/sneakers_white.jpg',
    thumbnailUrl: '/demo/sneakers_white.jpg',
    createdAt: new Date().toISOString()
  },
  {
    id: '20000000-0000-0000-0000-000000000006',
    name: 'Сумка-багет сливового оттенка',
    category: 'Аксессуары',
    color: 'Сливовый',
    season: 'Всесезон',
    material: 'Матовая кожа',
    fit: 'Структурная форма',
    styleTags: ['Minimalism', 'Smart Casual', 'Classic'],
    description: 'Глубокий сливовый акцент с матовой фурнитурой.',
    imageUrl: '/demo/bag_plum.jpg',
    thumbnailUrl: '/demo/bag_plum.jpg',
    createdAt: new Date().toISOString()
  },
  {
    id: '20000000-0000-0000-0000-000000000007',
    name: 'Прямые винтажные джинсы',
    category: 'Брюки и джинсы',
    color: 'Голубой деним',
    season: 'Всесезон',
    material: 'Плотный деним',
    fit: 'Прямой',
    styleTags: ['Casual', 'Streetwear', 'Minimalism'],
    description: 'Спокойный светло-голубой деним прямого кроя.',
    imageUrl: '/demo/jeans_blue.jpg',
    thumbnailUrl: '/demo/jeans_blue.jpg',
    createdAt: new Date().toISOString()
  },
  {
    id: '20000000-0000-0000-0000-000000000008',
    name: 'Объёмное худи пыльной розы',
    category: 'Свитера и худи',
    color: 'Пыльно-розовый',
    season: 'Демисезон',
    material: 'Плотный футер',
    fit: 'Оверсайз',
    styleTags: ['Streetwear', 'Casual', 'Sport'],
    description: 'Мягкий пыльно-розовый оттенок и плотная форма капюшона.',
    imageUrl: '/demo/hoodie_rose.jpg',
    thumbnailUrl: '/demo/hoodie_rose.jpg',
    createdAt: new Date().toISOString()
  }
];

export function buildDemoOutfit(wardrobe: WardrobeItem[], profile: UserProfile, prompt: string, excludeIds: string[] = []): Outfit {
  const q = prompt.toLowerCase();
  const style = q.includes('streetwear') || q.includes('стрит')
    ? 'Streetwear'
    : q.includes('элегант') || q.includes('делов')
      ? 'Smart Casual'
      : q.includes('прогул') || q.includes('каждый день')
        ? 'Casual'
        : profile.preferredStyles[0] || 'Minimalism';

  const pick = (cats: string[]) => {
    const list = wardrobe
      .filter((i) => cats.includes(i.category))
      .sort((a, b) => {
        const sa = (a.styleTags.includes(style) ? 20 : 0) - (excludeIds.includes(a.id) ? 15 : 0);
        const sb = (b.styleTags.includes(style) ? 20 : 0) - (excludeIds.includes(b.id) ? 15 : 0);
        return sb - sa;
      });
    return list[0];
  };

  const outer = pick(['Верхняя одежда']);
  const top = pick(['Футболки и рубашки', 'Свитера и худи']);
  const bottom = pick(['Брюки и джинсы']);
  const shoes = pick(['Обувь']);
  const acc = pick(['Аксессуары']);

  const selected = [outer, top, bottom, shoes, acc].filter(Boolean) as WardrobeItem[];
  const missing: string[] = [];
  if (!top) missing.push('Верх');
  if (!bottom) missing.push('Низ');
  if (!shoes) missing.push('Обувь');

  return {
    id: crypto.randomUUID ? crypto.randomUUID() : `outfit-${Date.now()}`,
    name: q.includes('streetwear') ? 'Свежий городской Streetwear' : q.includes('элегант') ? 'Сдержанный Smart Casual' : `Образ в стиле ${style}`,
    description: 'Собран строго из реальных вещей твоего гардероба (Demo Mode).',
    style,
    itemIds: selected.map((x) => x.id),
    items: selected,
    compatibilityExplanation:
      selected.length > 0
        ? `Смотри, связка (${selected.map((x) => x.name.toLowerCase()).join(' + ')}) отлично балансирует силуэт и оттенки в духе ${style}. Свободный крой сохраняет комфорт, а спокойная база позволяет не перегружать комплект.`
        : 'Добавь вещи в гардероб, чтобы я собрал реальный комплект.',
    matchScore: missing.length === 0 ? 94 : Math.max(68, 90 - missing.length * 10),
    missingCategories: missing,
    createdAt: new Date().toISOString(),
    isFavorite: false
  };
}

export const INITIAL_DEMO_OUTFITS: Outfit[] = [
  buildDemoOutfit(DEMO_WARDROBE, DEMO_PROFILE, 'Создай более элегантный образ'),
  buildDemoOutfit(DEMO_WARDROBE, DEMO_PROFILE, 'Сделай образ в стиле streetwear')
];

export const INITIAL_DEMO_CHAT: ChatMessage[] = [
  {
    id: 'msg-welcome',
    role: 'assistant',
    content: 'Привет! Я твой AI-стилист «Свой стиль». Сейчас активен Demo Mode — я уже вижу 8 вещей в твоём гардеробе и собираю комплекты строго по их реальным ID. Подсказать образ на сегодня?',
    suggestedOutfit: INITIAL_DEMO_OUTFITS[0],
    createdAt: new Date().toISOString(),
    isDemoMode: true
  }
];
