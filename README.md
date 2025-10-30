# 🧰 UstaPlatform

**Amaç:**  
Arcadia şehrindeki vatandaşları, tesisatçı, elektrikçi, marangoz gibi bağımsız uzmanlarla eşleştiren; dinamik fiyatlama, akıllı rota planlama ve genişletilebilir mimariye sahip açık uçlu bir platform geliştirmek.

---

## 🚀 Proje Özeti

Arcadia Belediyesi’nin eski “Uzman Kayıt Sistemi” çökmüş ve vatandaşlar ustalara ulaşamaz hale gelmiştir.  
UstaPlatform, bu sorunu çözmek için geliştirilen modüler bir sistemdir.  
Vatandaş talep oluşturur → uygun usta bulunur → iş emri oluşturulur → fiyat hesaplanır → ustanın çizelgesine eklenir → rota planlanır.

---

## 🧩 Katmanlı Mimari

Proje, **SOLID prensiplerine** uygun olarak çok projeli bir yapıda tasarlanmıştır:

| Katman                        | Açıklama                                                              |
| ----------------------------- | --------------------------------------------------------------------- |
| `UstaPlatform.Domain`         | Temel varlık sınıfları (Usta, Vatandaş, Talep, İşEmri, Rota, Çizelge) |
| `UstaPlatform.Abstractions`   | Ortak arayüzler (IPricingRule, IRepository vb.)                       |
| `UstaPlatform.Pricing`        | Fiyat kuralları (HaftaSonuEkUcreti, AcilCagri vb.)                    |
| `UstaPlatform.Infrastructure` | PricingEngine, veri erişimi ve yardımcı sınıflar                      |
| `UstaPlatform.App`            | Konsol uygulaması – sistemin ana çalışma akışı                        |

---

## ⚙️ Teknik Özellikler

- **C# 12 / .NET 8** kullanılarak geliştirilmiştir.
- `init-only` özellikleriyle ID gibi alanlar sadece başlatma anında atanabilir.
- `Schedule` sınıfında `Indexer` kullanılarak `Schedule[DateOnly]` şeklinde erişim mümkündür.
- `Route` sınıfı, özel bir `IEnumerable<(int X, int Y)>` koleksiyonudur.
- Fiyat hesaplama **plug-in mimarisi** ile yapılır:  
  Yeni bir kural eklemek için sadece yeni bir `.dll` dosyasını `plugins` klasörüne bırakmak yeterlidir.

---

## 🔌 Plug-in (Eklenti) Mimarisi

1. Tüm fiyatlandırma kuralları `IPricingRule` arayüzünü uygular.
2. `PricingEngine`, belirtilen klasördeki tüm DLL’leri tarar.
3. Bulduğu her kuralı sırayla uygular:
   ```
   Toplam = TemelFiyat + Kural1 + Kural2 + ...
   ```
4. Örnek:
   - `HaftaSonuEkUcreti.dll`
   - `AcilCagriUcreti.dll`
   - `LoyaltyDiscount.dll`  
     gibi kurallar eklenebilir.

---

## 🧪 Demo Senaryosu

**Adımlar:**

1. Uygulama çalıştırılır.
2. `plugins` klasörüne yeni bir kural (örneğin `LoyaltyDiscountRule.dll`) eklenir.
3. Uygulama, bu yeni DLL’yi otomatik algılar.
4. Konsol çıktısı örneği:
   ```
   UstaPlatform Demo Başlıyor...
   Loading plugins from /plugins
   WorkOrder oluşturuldu: Usta=Ahmet, Fiyat=₺250.00
   - Ahmet için planlı iş: Mutfak su sızdırıyor @ 2025-10-23 14:42
   Planlanan rota durak sayısı: 2
   Demo tamamlandı.
   ```

---

## 🧠 Öğrenilenler ve Deneyim

- SOLID prensiplerinin pratikte nasıl uygulanacağı.
- Eklenti tabanlı mimaride bağımlılık tersine çevrimi (DIP).
- Reflection kullanarak dinamik sınıf yükleme.
- Domain nesneleri ile genişletilebilir tasarım.

---

## 👤 Geliştirici

**Muhammet Emin Yılmaz**  
Bilgisayar Mühendisliği  
Yozgat Bozok Üniversitesi
