# Çıktı 4 — 3 Kişilik Ekip İçin Çakışmasız Görev Paylaşımı & Sprint Planı (Yeni Başlayan Kılavuzlu)

> **Ekip Modeli:** 3 Kişi × 6 Hafta (3 Faz × 2 Hafta Sprint) → Uçtan uca oynanabilir, %100 CC0 + Blender MCP sanatlı, LevelPlay + Unity IAP entegreli MVP.
> **Yeni Başlayan Güvencesi:** Unity'yi ve Git'i ilk kez kullanan bir ekip için **hangi programa tıklanacağı, sahneye dokunmadan nasıl çalışılacağı ve akşam işin nasıl teslim edileceği** adım adım yazılmıştır.

---

## 0. Başlamadan Önce: 1. Gün Kurulumu (GitHub Desktop ile Sıfır Terminal)

Terminal komutlarıyla boğuşmamak için 3 kişi de ücretsiz **GitHub Desktop** (`https://desktop.github.com`) kurar:

1. **Sadece Kişi 1 Yapar (İlk 1 Saat):**
   * [03-sifirdan-unity-rehberi.md](03-sifirdan-unity-rehberi.md) **Adım 1 → Adım 4**'ü uygular (`EcoFarmTycoon` URP 3D projesi + 6 paket + `_Project` klasörleri + `Force Text` + `Visible Meta Files`).
   * Proje köküne standart **Unity `.gitignore`** dosyası koyar *(mutlaka `Library/`, `Temp/`, `Obj/`, `Logs/`, `Build/`, `UserSettings/` satırlarını içerir)*.
   * GitHub Desktop'ta `File > Add local repository` → `Publish repository` ile GitHub'a yükler, `develop` dalını (branch) açar ve Kişi 2 ile Kişi 3'ü depoya ekler.
2. **Kişi 2 ve Kişi 3 Yapar (10 Dakika):**
   * GitHub Desktop'ta `File > Clone repository` → `EcoFarmTycoon` seçip bilgisayarına indirir.
   * Unity Hub açar → **`Projects > Add > Add project from disk`** → indirilen `EcoFarmTycoon` klasörünü seçip açar *(ilk açılışta `Library` klasörü otomatik oluşur, 3–5 dk sürer — normaldir!)*.

---

## 1. Net Roller ve Değişmez Sahiplik Matrisi

> **Altın Kural:** İki kişi aynı anda aynı `.unity` sahnesini veya aynı `.prefab` dosyasını açıp kaydetmez! Aşağıdaki tablo kimin hangi klasörde "patron" olduğunu gösterir:

| Rol | Ana Sorumluluk Alanı | Sadece Bu Kişinin Düzenlediği Klasörler | Kendi Deneme Sahnesi |
|---|---|---|---|
| **Kişi 1 — Dünya, Sanat & Ses** | **Tek `FarmMain.unity` sahibi**, CC0 & `[BLENDER MCP]` 3D modeller, Palette Atlas, URP ışık/shader, Kamera, VFX & Ses | `Scenes/FarmMain.unity`<br>`Art/**` · `Audio/**`<br>`Prefabs/World/**`<br>`Prefabs/Buildings/**`<br>`Scripts/Camera/**` · `Scripts/Audio/**` | `Scenes/Dev/Dev_ArtSandbox.unity` |
| **Kişi 2 — Oynanış, AI & Kamyon** | Ana Çiftçi Joystick & Taşıma, Çalışan AI (`NavMesh`), Tarla/Sera/İşleme, Ambar, Parsel açma, Engel, Taş Ocağı, 3D Kamyon | `Prefabs/Actors/**`<br>`Scripts/Player/**` · `Scripts/Workers/**`<br>`Scripts/World/**` · `Scripts/Production/**`<br>`Scripts/Commerce/DeliveryTruckController.cs` | `Scenes/Dev/Dev_GameplaySandbox.unity` |
| **Kişi 3 — Ekonomi, UI & Monetizasyon** | Tüm `ScriptableObject` veri kartları, `Boot.unity`, Portrait HUD & 7 Bottom Sheet, Pazar/PC mantığı, Save/Çevrimdışı, Seviye/Görev/Boost/Taş/Rebirth, LevelPlay & IAP | `Scenes/Boot.unity` · `Data/**`<br>`Prefabs/UI/**`<br>`Scripts/Core/**` · `Scripts/Data/**`<br>`Scripts/Economy/**` · `Scripts/Progression/**`<br>`Scripts/Monetization/**` · `Scripts/UI/**`<br>`Scripts/Commerce/Market* & FarmPC*` | `Scenes/Dev/Dev_UISandbox.unity` |

---

## 2. Çakışma Yaşamadan Günlük Çalışma Rutini (4 Adım)

### Sabah (İşe Başlarken — 1 Dakika)
1. Unity kapalıyken GitHub Desktop'ta **`Current Branch > develop`** seç → **`Fetch origin`** → **`Pull origin`** tıkla (arkadaşlarının dün eklediklerini al).
2. **`Current Branch > New Branch`** tıkla, adını rolüne göre koy:
   * Kişi 1: `p1/sera-modeli` | Kişi 2: `p2/calisan-ai` | Kişi 3: `p3/pazar-paneli`

### Gün İçi (Unity'de Çalışırken — Sahneyi Bozmadan Nasıl Çalışılır?)
* **Kişi 1:** `Assets/_Project/Scenes/FarmMain.unity` sahnesini açıp dünyayı kurar. Kişi 2 ve Kişi 3'ün hazırladığı Prefab'ları sahneye yerleştirir.
* **Kişi 2 (Ana Sahneye Dokunmadan):**
  1. `Assets/_Project/Scenes/Dev/Dev_GameplaySandbox.unity` sahnesini çift tıklayıp açar.
  2. `PlayerFarmer.prefab`, `WorkerFarmer.prefab` veya `DeliveryTruck.prefab` dosyasına çift tıklar (**Prefab Mode** açılır), scriptlerini bağlar, `Ctrl+S` ile kaydedip `<` okundan çıkar, kendi `Dev_GameplaySandbox` sahnesinde `▶ Play` basıp test eder.
  3. **Sihir:** Kişi 1 bu Prefab'ı `FarmMain.unity` içine 1 kez koyduğu için Kişi 2'nin Prefab'da yaptığı tüm geliştirmeler `FarmMain.unity`'ye **otomatik yansır** — çakışma `0`!
* **Kişi 3 (Ana Sahneye Dokunmadan):**
  1. `Assets/_Project/Scenes/Dev/Dev_UISandbox.unity` sahnesini açar.
  2. Tüm UI'ı tek kalıp olan **`Assets/_Project/Prefabs/UI/UI_MasterRoot.prefab`** içinde düzenler; tüm fiyatları/görevleri `Assets/_Project/Data/` içindeki `ScriptableObject` kartlarında ayarlar.
  3. Kişi 1 `UI_MasterRoot.prefab`'ı `FarmMain.unity` sahnesine 1 kez bırakır; Kişi 3'ün sonraki tüm UI değişiklikleri sahneye hiç dokunmadan oyuna otomatik gelir!

### Akşam (İşi Teslim Ederken — 2 Dakika)
1. Unity'de **`Ctrl+S`** (Mac: `Cmd+S`) bas ve **`Console`** penceresinde **0 kırmızı hata** olduğunu doğrula.
2. GitHub Desktop'a geç → sol listedeki değişikliklere bak *(Kişi 2/3 listede yanlışlıkla `FarmMain.unity` görürse sağ tık → **`Discard changes`** yapar!)*.
3. Alt sol kutuya kısa açıklama yaz (ör. `Pazar bottom sheet eklendi`) → **`Commit to p3/...`** → **`Push origin`** → **`Create Pull Request`** (hedef: `develop`) → ekip arkadaşın onaylayıp **`Merge`** basar.

---

## 3. Faz ve Hafta Bazlı Sprint Planı (6 Hafta — 3 Faz)

Her görevin yanında **"Unity'de Tam Nereye Girip Ne Yapacaksın?"** ve **"Bittiği Nasıl Anlaşılır?"** açıkça verilmiştir.

---

### FAZ 1 (Hafta 1–2) — Temel Kurulum, Veri Kartları ve İlk Oynanabilir Döngü

#### Hafta 1: İskelet, Renk Paleti, Veri Kontratları ve Ana Çiftçi

* **Kişi 1 (Dünya & Sanat):**
  * **Yapılacak:** Unity 6 URP projeyi kur, 6 paketi yükle, `_Project` klasörlerini ve `.gitignore`'u oluşturup GitHub'a yükle. Blender MCP Kart 0 ile `T_FarmPalette_512.png` üret, `M_FarmPalette_Lit` + `SG_CropWind` + `SG_EcoGlass` + `M_SolarPanel_Lit` oluştur. `FarmMain.unity` içine zemin + 8 parselin yerini gösteren düz kare zeminleri, güneş ışığını (`Global Volume`) ve `Cinemachine` izometrik kamerayı kur.
  * **Unity'de Yol:** `File > Build Profiles` · `Window > Package Manager` · `Assets/_Project/Art/Palettes/` · `Scenes/FarmMain.unity`.
  * **Bitti Sayılır:** `FarmMain.unity`'de `▶ Play` basınca sıcak güneş ışıklı 3D izometrik zemin 0 hatayla görünüyor.

* **Kişi 2 (Oynanış):**
  * **Yapılacak:** `Dev_GameplaySandbox.unity` aç. Geçici kapsül karakterle `PlayerFarmer.prefab` oluştur → `FloatingJoystick` + `FarmerController` + `CarryStackController` (sırtta taşınan kutu yığını) ekle. `CropPlot` (Buğday 4 sn büyüme + yaklaşınca otomatik biçme), `BarnStorage` (bırakma + kapasite) ve `ProcessingBuilding` (Değirmen: 2 Buğday → 1 Un) yaz.
  * **Unity'de Yol:** `Scenes/Dev/Dev_GameplaySandbox.unity` · `Scripts/Player/` · `Scripts/Production/` · `Prefabs/Actors/PlayerFarmer.prefab`.
  * **Bitti Sayılır:** Sandbox'ta fare/parmak sürükleyince karakter yürüyor, tarlaya girince buğdayı biçip sırtına alıyor, değirmene/ambara bırakıyor.

* **Kişi 3 (Veri & UI):**
  * **Yapılacak (ÖNCELİK #1 — Gün 1–2):** `Scripts/Core/GameEvents.cs` ve 7 `ScriptableObject` C# dosyasını (`ProductSO`…`EconomyBalanceSO`) yazıp `develop`'a hemen gönder! Ardından `Data/` klasöründe sağ tık → `Create > EcoFarm > ...` ile 5 ürün ve `EconomyBalanceSO` kartlarını doldur. `CurrencyManager`, `EconomyCalculator`, `SaveManager` ve `UI_MasterRoot.prefab` içine `SafeAreaFitter` + Üst HUD (Para/Zümrüt/Taş/Seviye) + Alt 5 Sekme Çubuğu yap.
  * **Unity'de Yol:** `Scripts/Core/` · `Scripts/Data/` · `Data/Products/` · `Prefabs/UI/UI_MasterRoot.prefab` · `Scenes/Dev/Dev_UISandbox.unity`.
  * **Bitti Sayılır:** `Device Simulator`'da iPhone 15 seçilince Üst HUD ve Alt Sekmeler çentik altına girmeden temiz duruyor.

> **Hafta 1 Devir-Teslim:** Gün 2'de Kişi 3 veri şemalarını (`GameEvents` + `ScriptableObject`) teslim eder; Gün 5'te Kişi 1 `PlayerFarmer.prefab` ve `UI_MasterRoot.prefab` kalıplarını `FarmMain.unity`'ye sürükleyip ilk birleşimi yapar.

#### Hafta 2: İlk Oynanabilir Döngü (CC0 Sanat + Parsel Açma + Pazar + Kayıt)

* **Kişi 1:** Çıktı 2'deki tüm CC0 paketlerini indir, `Art/Models/CC0/` klasörlerine at, `Materials` sekmesinden `M_FarmPalette_Lit`'e bağla. Parsel 1–4'teki Çağ 1 binalarını (`Farmhouse`, `BarnSilo`, `Mill`, `Bakery`, `Market`, `FarmPC`, `StoneQuarry`) Prefab yapıp `FarmMain.unity`'ye diz; `NavMeshSurfaceRoot > Bake` bas.
* **Kişi 2:** `ParcelController` & `ParcelManager` (Para ile kilit açma + 3D fiyat tabelası), `ClearableObstacle` (yaklaşınca ağaç/kaya kırma + `NavMeshObstacle Carve` kalkması) ve `StoneQuarry` (Taş toplama) yaz; Fırın (Ekmek) ve Sera (Çilek) bağlantısını bitir.
* **Kişi 3:** `MarketStallManager` + **Pazar Bottom Sheet** (ürün/miktar seç → 8 sn satış → kasadan topla) yap. `Boot.unity` sahnesini kur; `SaveManager` ile Para/Taş/Parsel/Ambar kayıt & yükleme ve `Tests/EditMode/EconomyTests.cs` testlerini yaz.

> **Faz 1 Sonu Ortak Test Kontrol Listesi (Hafta 2 Cuma):**
> - [ ] `Boot.unity`'den `▶ Play` basınca `FarmMain.unity` 0 kırmızı hatayla açılıyor.
> - [ ] Joystick ile Buğday biçilip Değirmen → Un → Fırın → Ekmek → Ambar akışı tamamlanıyor.
> - [ ] Pazar panelinden ürün satılıp kasadan Para toplanıyor.
> - [ ] Parsel 2 ve 3 Para ile açılıyor, kayalar kırılıyor, Taş Ocağından Taş geliyor.
> - [ ] Play'i kapatıp tekrar açınca Para, Taş, açık parseller ve ambar eksiksiz geri yükleniyor.

---

### FAZ 2 (Hafta 3–4) — Çalışan AI, PC & 3D Kamyon, 3 Çağ Evrimi, Boost, Taş Mağazası & Rebirth

#### Hafta 3: Çalışan Otomasyonu, Çiftlik PC & 3D Nakliye Kamyonu

* **Kişi 1:** `[BLENDER MCP]` Kart 1–6'yı ürettir (`BLD_Greenhouse_Era2/3`, `BLD_BarnSilo_Era2/3`, `BLD_FarmPC_Era1..3`, `VEH_Truck_Era3`, `BLD_StoneQuarry_Era1..3`), `Art/Models/BlenderMCP/` içine aktar ve Prefab yap. `FarmMain.unity`'de kamyon yol noktalarını (`RoadWaypoint_01..06`) koy. Karakterlere CC0 `Idle/Run/CarryRun/Harvest/Mine` `AnimatorController` kur.
* **Kişi 2:** `WorkerAgent` (`NavMeshAgent` FSM: Hasat → İşleme Besle → Ambara Taşı → Taş Ocağı), `WorkerTaskBoard` ve `WorkerManager` (1→12 çalışan alımı + hız/kapasite yükseltme) yaz. `DeliveryTruckController` ile 3D kamyonun yoldan gelişi, tekerlek dönüşü, yükleme ve gidişini yap.
* **Kişi 3:** `FarmPCOrderManager` (3 dinamik müşteri siparişi, +%40–60 Para + XP) + **Çiftlik PC Bottom Sheet** + **Geliştir (Çalışan/Bina/Kamyon) Bottom Sheet** tasarla. `LevelManager` ve `QuestManager` (30 kısa görev + HUD görev şeridi) yaz.

#### Hafta 4: 3 Çağ Evrimi, Zümrüt Boostları, Özel Taş Mağazası & Rebirth

* **Kişi 1:** `[BLENDER MCP]` Kart 7–10'u ürettir (`BLD_JuiceWorkshop_Era1..3`, `BLD_Market_Era3`, `BLD_Mill/Bakery/Farmhouse_Era2/3`, `BLD_CropPlot/LoadingDock_Era1..3`). 11 binanın `BuildingSO` kartlarında `Era1 / Era2 / Era3` Prefab kutularını sürükle-bırak doldur; Parsel 5–8 yerleşimini `FarmMain.unity`'de bitirip `NavMeshSurface > Bake` güncelle.
* **Kişi 2:** `EraEvolutionManager` (Çağ atlayınca kamera geniş açı + dalga halinde `Prefab-Swap` + kamyon ve çalışan eko-yelek dönüşümü) yaz. Taş Mağazası #3 (Taş Ocağı Otomasyonu) ve `2x Hız` boost bağlantısını tamamla.
* **Kişi 3:** `BoostManager` (`5/10/30 dk` üst üste eklenen `2x Hız`/`2x Para` + `Anlık Para`) + **Mağaza Paneli**; `StoneShopManager` (8 tek seferlik kalıcı öğe) + **Taş Mağazası Paneli**; `RebirthManager` (Çağ 3 + `250K`, `6^n` eşik, sıfırlama + korunanlar) + **Rebirth Paneli** yap.

> **Faz 2 Sonu Ortak Test Kontrol Listesi (Hafta 4 Cuma):**
> - [ ] Çalışanlar (1→12) NavMesh'te takılmadan tarla/sera/değirmen/taş ocağı çalıştırıyor.
> - [ ] Çiftlik PC siparişi onaylanınca 3D kamyon yoldan gelip yüklenip gidiyor, +%40–60 Para + XP veriyor.
> - [ ] Çağ 1 → 2 → 3 geçişinde tüm binalar, yollar ve kamyon modern/eko 3D modele dönüşüyor.
> - [ ] Zümrüt Boostları geri sayımla 2x hız/para veriyor; tekrar alınınca süreye ekleniyor.
> - [ ] Taş Mağazası öğeleri 1 kez alınıp kilitleniyor; Rebirth sonrası Zümrüt/Taş/Taş Mağazası korunup yeni tur `2.0x` başlıyor.

---

### FAZ 3 (Hafta 5–6) — Ses/Juice, Çevrimdışı Kazanç, LevelPlay & IAP, Optimizasyon ve Mobil Build

#### Hafta 5: Atmosfer/Juice, İkonlar, Çevrimdışı Kazanç & Monetizasyon

* **Kişi 1:** 12 ürün/kaynak ikonunu Blender'da `256×256` PNG render alıp `SA_Icons` Sprite Atlas'a ekle. `MainAudioMixer` (`Master/BGM/SFX`), `AudioManager` ve tüm CC0 SFX/BGM'leri bağla (Ayarlar'da tek tık Sessiz dahil). Hasat/kaya/nakit/çağ atlama parçacıklarını (`VfxPool`) ve `JuiceFeedbackController` (pop/haptic) kur.
* **Kişi 2:** İlk 5 Dakika Akışı (FTUE): Oyunu ilk açan oyuncuyu Buğday → Ambar → Pazar → İlk Çalışan yönlendiren 3D ok (`WaypointArrow`) ekle. Taşınan ürünlerde ve çalışan döngüsünde havuzlama (Object Pooling) ile `0 B` GC temizliği yap.
* **Kişi 3:** `OfflineEarningsCalculator` (max 8 saat, Ambar dolumu + `%40`/`%65` taşma nakdi) + **Hoş Geldin Popup'ı**. **Unity LevelPlay** (`LevelPlayAdService` — 4 ödüllü reklam + `RemoveAds` bypass) ve **Unity IAP v5** (`UnityIapService`, `StoreController` — 5 paket + iOS **Restore Purchases**) entegre et.

#### Hafta 6: Dengeleme, Gerçek Telefon Testi ve İlk Android/iOS Build

* **Kişi 1:** `Window > Analysis > Profiler` ve gerçek telefonda `60 FPS`, `≤ 75 Draw Call`, `≤ 70k Tris` doğrulamasını yap; [03-sifirdan-unity-rehberi.md](03-sifirdan-unity-rehberi.md) **Adım 13** ile Android `.apk`/`.aab` ve (Mac'te) iOS Xcode build'ini al.
* **Kişi 2:** 30 dk kesintisiz oynanış stres testi (12 çalışan + 8 parsel + kamyon + Çağ 3 + Rebirth); takılma/NavMesh/joystick kenar hatalarını kapat.
* **Kişi 3:** Ekonomi simülasyonu ile `EconomyBalanceSO` ince ayarını yap; gerçek telefonda **LevelPlay Test Suite**, Google Play / Apple **IAP Sandbox** ve Save yedekleme/geri yükleme testlerini tamamla.

> **Faz 3 Sonu Final Çıkış Kapısı (MVP Release Checklist — Hafta 6 Cuma):**
> - [ ] Unity Console **0 Error**, tüm Edit Mode birim testleri yeşil.
> - [ ] `Device Simulator` ve gerçek telefonda 9:16 + çentikli 19.5:9 ekranlarda UI taşması yok.
> - [ ] Orta segment telefonda **60 FPS**, `≤ 75 Draw Call`, `≤ 70k Tris`.
> - [ ] Telefon saatini +3 saat ileri sarma testinde Çevrimdışı Kazanç (Ambar + `%40`/`%65` taşma + `2x` reklam) hatasız çalışıyor.
> - [ ] LevelPlay Test Suite cihazda yeşil; uçak modunda reklam butonları çökmeden gizleniyor/pasifleşiyor.
> - [ ] Unity IAP v5 Sandbox'ta tüm Zümrüt paketleri, Starter Eco, `Remove Ads` ve `Restore Purchases` eksiksiz çalışıyor.
> - [ ] Lisans denetimi: Proje klasöründe CC0 dışı **0 dosya** bulunuyor.
