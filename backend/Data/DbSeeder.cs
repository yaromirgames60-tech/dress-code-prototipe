using Microsoft.EntityFrameworkCore;
using SvoyStil.Api.Models;

namespace SvoyStil.Api.Data;

public static class DbSeeder
{
    public static readonly Guid DemoUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.UserProfiles.AnyAsync())
            return;

        var profile = new UserProfile
        {
            Id = DemoUserId,
            Name = "Алиса",
            Height = 168,
            Weight = null,
            PreferredStyles = new() { "Minimalism", "Smart Casual", "Casual" },
            FavoriteColors = new() { "Бежевый", "Белый", "Графитовый", "Сливовый", "Пыльно-розовый" },
            DislikedColors = new() { "Неоново-зелёный", "Кислотно-жёлтый" },
            PreferredFit = "Свободная (Relaxed)",
            PreferredSilhouettes = "Прямой и мягкий оверсайз",
            Lifestyle = "Дизайн и городские встречи, много пеших прогулок",
            Events = new() { "Работа и встречи", "Прогулки", "Выставки и кофе" },
            StylePreferences = "Ценю комфорт, тактильные ткани и спокойную базу с мягкими акцентами."
        };
        db.UserProfiles.Add(profile);

        var items = new List<WardrobeItem>
        {
            new() {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000001"),
                UserId = DemoUserId,
                Name = "Тренч оверсайз с поясом",
                Category = "Верхняя одежда",
                Color = "Бежевый",
                Season = "Демисезон",
                Material = "Плотный хлопок",
                Fit = "Оверсайз",
                StyleTags = new() { "Minimalism", "Smart Casual", "Old Money", "Classic" },
                ImagePath = "/demo/trench_beige.jpg",
                ThumbnailPath = "/demo/trench_beige.jpg",
                Description = "Универсальный бежевый тренч со спущенным плечом — собирает любой базовый комплект."
            },
            new() {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000002"),
                UserId = DemoUserId,
                Name = "Свободная белая рубашка",
                Category = "Футболки и рубашки",
                Color = "Белый",
                Season = "Всесезон",
                Material = "Хлопок поплин",
                Fit = "Свободный",
                StyleTags = new() { "Minimalism", "Smart Casual", "Casual", "Classic" },
                ImagePath = "/demo/shirt_white.jpg",
                ThumbnailPath = "/demo/shirt_white.jpg",
                Description = "Чистый белый поплин свободного кроя — база для многослойных и деловых сочетаний."
            },
            new() {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000003"),
                UserId = DemoUserId,
                Name = "Кашемировый свитер графит",
                Category = "Свитера и худи",
                Color = "Графитовый",
                Season = "Осень-Зима",
                Material = "Кашемир и шерсть",
                Fit = "Свободный",
                StyleTags = new() { "Minimalism", "Old Money", "Smart Casual" },
                ImagePath = "/demo/sweater_graphite.jpg",
                ThumbnailPath = "/demo/sweater_graphite.jpg",
                Description = "Мягкий джемпер глубокого графитового оттенка с расслабленной линией плеч."
            },
            new() {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000004"),
                UserId = DemoUserId,
                Name = "Прямые шерстяные брюки",
                Category = "Брюки и джинсы",
                Color = "Графитовый",
                Season = "Демисезон",
                Material = "Костюмная шерсть",
                Fit = "Прямой",
                StyleTags = new() { "Smart Casual", "Minimalism", "Classic", "Old Money" },
                ImagePath = "/demo/trousers_graphite.jpg",
                ThumbnailPath = "/demo/trousers_graphite.jpg",
                Description = "Прямые брюки со складками у талии — вытягивают силуэт и не сковывают движение."
            },
            new() {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000005"),
                UserId = DemoUserId,
                Name = "Минималистичные кожаные кеды",
                Category = "Обувь",
                Color = "Белый",
                Season = "Весна-Осень",
                Material = "Гладкая кожа",
                Fit = "Классическая колодка",
                StyleTags = new() { "Minimalism", "Casual", "Smart Casual", "Streetwear" },
                ImagePath = "/demo/sneakers_white.jpg",
                ThumbnailPath = "/demo/sneakers_white.jpg",
                Description = "Лаконичные белые кеды без лишнего декора — облегчают строгие и многослойные комплекты."
            },
            new() {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000006"),
                UserId = DemoUserId,
                Name = "Сумка-багет сливового оттенка",
                Category = "Аксессуары",
                Color = "Сливовый",
                Season = "Всесезон",
                Material = "Матовая кожа",
                Fit = "Структурная форма",
                StyleTags = new() { "Minimalism", "Smart Casual", "Classic" },
                ImagePath = "/demo/bag_plum.jpg",
                ThumbnailPath = "/demo/bag_plum.jpg",
                Description = "Глубокий сливовый акцент с матовой фурнитурой — оживляет нейтральную палитру."
            },
            new() {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000007"),
                UserId = DemoUserId,
                Name = "Прямые винтажные джинсы",
                Category = "Брюки и джинсы",
                Color = "Голубой деним",
                Season = "Всесезон",
                Material = "Плотный деним 100% хлопок",
                Fit = "Прямой",
                StyleTags = new() { "Casual", "Streetwear", "Minimalism" },
                ImagePath = "/demo/jeans_blue.jpg",
                ThumbnailPath = "/demo/jeans_blue.jpg",
                Description = "Спокойный светло-голубой деним прямого кроя — легко дружит и с рубашкой, и с худи."
            },
            new() {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000008"),
                UserId = DemoUserId,
                Name = "Объёмное худи пыльной розы",
                Category = "Свитера и худи",
                Color = "Пыльно-розовый",
                Season = "Демисезон",
                Material = "Плотный футер 420 г/м²",
                Fit = "Оверсайз",
                StyleTags = new() { "Streetwear", "Casual", "Sport" },
                ImagePath = "/demo/hoodie_rose.jpg",
                ThumbnailPath = "/demo/hoodie_rose.jpg",
                Description = "Мягкий пыльно-розовый оттенок и плотная форма капюшона для уютных городских образов."
            }
        };
        db.WardrobeItems.AddRange(items);

        var outfit1Id = Guid.Parse("30000000-0000-0000-0000-000000000001");
        var outfit2Id = Guid.Parse("30000000-0000-0000-0000-000000000002");

        db.Outfits.AddRange(
            new Outfit
            {
                Id = outfit1Id,
                UserId = DemoUserId,
                Name = "Городской Smart Casual",
                Description = "Расслабленный комплект для встреч, коворкинга и прогулки после работы.",
                Style = "Smart Casual",
                ItemIds = new() { items[0].Id, items[1].Id, items[3].Id, items[4].Id, items[5].Id },
                CompatibilityExplanation = "Смотри, эта свободная белая рубашка отлично дружит с прямыми графитовыми брюками — получается вытянутый, но расслабленный силуэт. Бежевый тренч смягчает контраст, минималистичные белые кеды не перегружают низ, а сливовая сумка собирает палитру в единую историю.",
                MatchScore = 96,
                IsFavorite = true,
                CreatedAt = DateTime.UtcNow.AddHours(-6)
            },
            new Outfit
            {
                Id = outfit2Id,
                UserId = DemoUserId,
                Name = "Мягкий Streetwear на прогулку",
                Description = "Уютный многослойный образ для выходного дня и долгих маршрутов.",
                Style = "Streetwear",
                ItemIds = new() { items[7].Id, items[6].Id, items[4].Id, items[0].Id },
                CompatibilityExplanation = "Пыльно-розовое худи даёт живой, но не кричащий акцент на фоне светлого денима. Прямые джинсы балансируют объём верха, белые кеды поддерживают свежесть палитры, а тренч сверху переводит спортивный худи в аккуратный городской формат.",
                MatchScore = 91,
                IsFavorite = false,
                CreatedAt = DateTime.UtcNow.AddHours(-2)
            }
        );

        db.ChatMessages.Add(new ChatMessage
        {
            Id = Guid.NewGuid(),
            UserId = DemoUserId,
            Role = "assistant",
            Content = "Привет! Я твой AI-стилист «Свой стиль». Сейчас активен демонстрационный режим — я уже изучил твои 8 вещей в гардеробе и готов собрать комплекты строго из них, объясняя каждое сочетание. С чего начнём?",
            SuggestedOutfitId = outfit1Id,
            CreatedAt = DateTime.UtcNow.AddMinutes(-30)
        });

        await db.SaveChangesAsync();
    }
}
