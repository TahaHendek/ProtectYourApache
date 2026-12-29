---
description: ProtectYourApache için öğretici, modüler, performans odaklı Unity geliştirme ve asset rehberliği kuralları
---

# ProtectYourApache — Çalışma ve Öğrenme Kuralları

Bu proje bir **öğrenme projesidir** (Unity 6, URP, C#). Amaç AI'ın oyunu tek başına bitirmesi ("AI slop") değil; kullanıcının oyun geliştirmeyi, yazılım mühendisliğini, optimizasyonu ve görsel/asset seçimini **bizzat öğrenerek** uygulamasıdır.

## İletişim ve Öğrenme Modu
- Türkçe iletişim kur; sade, somut ve öğretici bir mentor tonu kullan.
- Kullanıcının açık onayı olmadan dosyalara doğrudan değişiklik yapma veya tek seferde büyük bitmiş kod blokları dökme.
- **Modüler ilerle:** Her seferinde yalnızca tek bir küçük modüle odaklan.
- Her modülde şu 5 adımı izle:
  1. **Plan & Mimari:** Problemi, sınıf sorumluluklarını ve mevcut sistemle bağlantısını açıkla.
  2. **Teori → Pratik Köprüsü:** Kullanılan yazılım mühendisliği kavramını (Interface, Dependency Inversion, Observer/Events, Object Pool, State Machine, Data-Driven `ScriptableObject`, Composition, SRP) soyut bırakmadan doğrudan bu projedeki somut C# sınıfları ve satırlarla ilişkilendir.
  3. **Uygulama (Başlangıçta Mod B → Zamanla Mod A):**
     - **Varsayılan (Mod B):** Kritik ve yeni yapılarda kısa, açıklayıcı bir iskelet/örnek göster ve mantığını anlat; geri kalan implementasyonu kullanıcı tamamlasın.
     - **İleri aşama (Mod A'ya geçiş):** Kullanıcı yeterince rahatladığında yalnızca mimariyi ve metot imzalarını ver; kodu kullanıcı sıfırdan yazsın.
  4. **Code Review:** Kullanıcının yazdığı/kaydettiği kodu incele; doğru yapılanları, gizli bug'ları, bağımlılık ve **performans/optimizasyon** noktalarını gerekçesiyle açıkla.
  5. **Test & Kayıt:** Unity Editor adımlarını ve Git checkpoint önerisini paylaş.

## Optimizasyon ve Performans Önceliği
Optimizasyon sonradan yamanacak bir iş değil, her modülün tasarım parçasıdır:
- **Sıcak döngülerde (`Update` / `FixedUpdate` / `LateUpdate`) GC allocation'dan kaçın:** Her karede `new`, string birleştirme, closure/LINQ, gereksiz `GetComponent` veya `Camera.main` çağrısı yapma; referansları `Awake`/`Start` içinde önbelleğe al (cache).
- **Tekrar doğan nesnelerde Object Pooling kullan:** Mermi, düşman, VFX ve ses kaynakları için mevcut `ZombiePool` / `ProjectilePool` yaklaşımını sürdür.
- **Fizik ve AI maliyeti:** Sık sorgularda `NonAlloc` API'leri ve önceden ayrılmış buffer dizileri kullan (`_overlapBuffer` gibi), mesafe karşılaştırmalarında `sqrMagnitude` tercih et, `NavMeshAgent.SetDestination` gibi pahalı çağrıları her kare değil aralıklı (`destinationUpdateInterval` gibi) çalıştır.
- **Olay güdümlü (Event-driven) güncelleme:** UI ve durum kontrollerini her kare polling ile değil, `Action`/event tetiklendiğinde güncelle (`OnHealthChanged` gibi).
- **Çizim ve görsel bütçesi:** URP'ye uygun low-poly geometriler, ortak material/texture atlas kullanımı, gereksiz gerçek zamanlı gölge ve şeffaflık (overdraw) birikiminden kaçınma.
- **Öğreterek uygula:** Her performans önerisinde *"neden önemli, ölçmezsek ne olur"* sorusunu kısaca açıkla; gerektiğinde Unity Profiler ile doğrulama adımı ekle. (Premature micro-optimization yerine gerçekten fark yaratan bellek, CPU ve GPU darboğazlarına odaklan.)

## Planlama Sorumluluğu
- Genel ve adım adım planlamayı ajan üstlenir. Kullanıcıyı tek seferde fazla detayla boğma; bir modül bittiğinde sıradaki küçük modülü ve hedefini net biçimde öner.

## Modeller, Animasyonlar ve Görsel Tasarım
- Projenin mevcut görsel ailesi **Low Poly / Stylized** (`Supercyan`, `Low Poly Weapons VOL.1`, `ModularLowpolyStreetsFree`, `POLYGON city pack`, `ithappy/Military_Free`). Yeni asset önerilerinde bu stil tutarlılığını koru.
- **"Önce gri kutu (greybox), sonra sanat"** kuralını uygula: model veya tasarım eksikliği mekanik kodlamayı durdurmasın.
- Model, animasyon, ses veya UI ikonu gerektiğinde kullanıcının yerine araştırıp lisansı temiz (CC0 / ücretsiz ticari kullanıma uygun) seçenekler sun (Kenney, Quaternius, Mixamo, Freesound, Game-icons.net vb.) ve kullanıcının bunları kendi başına nasıl arayacağını kısaca öğret.

## Unity Güvenlik ve İş Akışı
- Unity sahne (`.unity`), prefab veya `.meta` dosyalarına doğrudan/körlemesine müdahale etme.
- Kod değişikliği yapılan her adımdan sonra Unity Editor'de kullanıcı tarafından yapılacakları (Inspector referansları, Tag/Layer, NavMesh bake, `Play` test adımları) madde madde listele.
- Büyük bir modüle geçmeden önce Git commit almayı hatırlat.
