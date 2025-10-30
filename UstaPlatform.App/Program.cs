using System;
using System.IO;
using System.Collections.Generic;
using UstaPlatform.Domain.Entities;
using UstaPlatform.Domain.Collections;
using UstaPlatform.Pricing;
using UstaPlatform.Domain.Helpers;
using UstaPlatform.Infrastructure.Matching;
using UstaPlatform.Infrastructure.Repositories;

class Program
{
    static void Main()
    {
        Console.WriteLine("UstaPlatform Demo Başlıyor...");

        // 1) Örnek ustalar (object initializer ve init-only kullanım örneği)
        var ustalar = new List<Usta>
        {
            new Usta { Name = "Ahmet", Specialty = "Tesisat", Rating = 4.7, CurrentLoad = 1 },
            new Usta { Name = "Mehmet", Specialty = "Elektrik", Rating = 4.9, CurrentLoad = 0 },
            new Usta { Name = "Ayşe", Specialty = "Tesisat", Rating = 4.5, CurrentLoad = 2 }
        };

        // 2) Matching service
        var matching = new UstaMatchingService(ustalar);

        // 3) Vatandaş ve Talep (init-only alanlar ile)
        var vatandas = new Citizen { Name = "Emin", Address = "Mah. 5. Sk", Location = (10, 20) };
        var talep = new Talep
        {
            Requester = vatandas,
            Description = "Mutfak su sızdırıyor",
            PreferredStart = DateTime.UtcNow.AddHours(3),
            RequiredSpecialty = "Tesisat"
        };

        var chosen = matching.FindBest(talep.RequiredSpecialty);
        if (chosen is null)
        {
            Console.WriteLine("Usta bulunamadı.");
            return;
        }

        var wo = new WorkOrder
        {
            Talep = talep,
            AssignedUsta = chosen,
            ScheduledAt = talep.PreferredStart
        };

        // 4) Pricing engine ve plugin yükleme
        var engine = new PricingEngine();

        var pluginFolder = Path.Combine(AppContext.BaseDirectory, "plugins");
        Console.WriteLine($"Loading plugins from {pluginFolder}");
        engine.LoadRulesFromFolder(pluginFolder);

        // (Opsiyonel) Lokal rule ekleme örneği:
        // engine.AddRule(new UstaPlatform.Pricing.Rules.WeekendSurchargeRule());

        decimal basePrice = 250m;
        decimal final = engine.CalculatePrice(basePrice, wo);
        wo.Price = final;

        Console.WriteLine($"WorkOrder oluşturuldu: Usta={wo.AssignedUsta}, Fiyat={wo.Price:0.00} ₺");


        // 5) Repository ve Schedule
        var repo = new InMemoryWorkOrderRepository();
        repo.Add(wo);

        var schedule = new Schedule();
        schedule.Add(wo);

        var day = DateOnly.FromDateTime(wo.ScheduledAt);
        foreach (var item in schedule[day])
        {
            Console.WriteLine($"- {item.AssignedUsta.Name} için planlı iş: {item.Talep.Description} @ {item.ScheduledAt:yyyy-MM-dd HH:mm}");
        }

        // 6) Rota örneği (collection initializer yerine Add kullandık)
        var route = new Route();
        route.Add(vatandas.Location.X, vatandas.Location.Y);
        route.Add(vatandas.Location.X + 2, vatandas.Location.Y + 3);

        Console.WriteLine($"Planlanan rota durak sayısı: {route.Count}");
        Console.WriteLine("Demo tamamlandı.");
    }
}
