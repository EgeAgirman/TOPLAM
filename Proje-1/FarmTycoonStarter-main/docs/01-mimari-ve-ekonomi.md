# Çıktı 1 — Kesin Kararlar, Mimari ve Ekonomi Tasarımı (Unity Yeni Başlayanlara Uygun)

> **Proje:** Eco Farm Tycoon (3D İzometrik Mobil Idle Tycoon — Portrait 9:16)
> **Karar Politikası:** Bu belgedeki her madde tek ve kesin karardır; belirsiz seçenek bırakılmamıştır.
> **Yeni Başlayan Notu:** Bu belgedeki her Unity ayarının yanında **"Unity'de Nerede?"** menü yolu da yazılmıştır. Unity arayüzünü ilk kez görüyorsan önce [03-sifirdan-unity-rehberi.md](03-sifirdan-unity-rehberi.md) belgesindeki **Bölüm 0**'ı oku!

---

## 1. Motor, URP 3D ve Platform Kesin Kararları

| Alan | Kesin Karar | Unity'de Nerede Ayarlanır? | Kısa Gerekçe |
|---|---|---|---|
| **Unity Sürümü** | **Unity 6.0 LTS (`6000.0.xx LTS`)** — 3 kişi aynı tam sürümü kilitler | Unity Hub → `Installs > Install Editor > Official releases` | 2 yıl kararlılık, Android/iOS build, LevelPlay ve IAP v5 tam uyumu |
| **Render Pipeline** | **Universal Render Pipeline (URP 3D — Mobile Renderer)** | Yeni proje açarken şablon: `Universal 3D` | Mobil 60 FPS, tek materyalle SRP Batcher, Shader Graph (rüzgâr/cam) |
| **Hedef Ekran Formatı** | **Portrait 9:16** (`1080×1920`, `Match = 0.5`), `Default Orientation = Portrait` | `Edit > Project Settings > Player > Resolution and Presentation` + `Canvas Scaler` | Tek elle başparmak kullanımı, çentikli telefonlara Safe Area ile uyum |
| **Kamera Projeksiyonu** | **Dar FOV Perspektif İzometrik** (`FOV = 25°`, `X = 42°`, `Y = 45°`, mesafe `28 m`, Pan/Zoom `18–48 m`) | `Hierarchy > Main Camera` (`Field of View = 25`) + `CM_FollowFarmer` (`Rotation = 42, 45, 0`) | 3D diorama derinliğini ve yumuşak gölge hacmini bozulmadan korur |
| **Hedef Performans** | **60 FPS**, `≤ 75 Draw Call`, `≤ 30 SetPass`, `≤ 70.000 Tris`, `0 B` hot-loop GC | `Game` penceresi sağ üst → `Stats` butonu + `Window > Analysis > Profiler` | Orta segment telefonlarda ısınmadan akıcı deneyim |
| **Tween / Juice Motoru** | **Proje içi hafif `TweenHelper.cs`** (`AnimationCurve` + sıfır alloc) | `Assets/_Project/Scripts/Core/TweenHelper.cs` | Harici lisans/sürüm bağımlılığı sıfır; tüm pop/uçuş animasyonları |
| **Kayıt Sistemi** | Lokal **JSON** (`JsonUtility`), atomic yazma (`.tmp → .bak → .json`) + SHA-256, her **30 sn** + kritik işlemlerde + oyun alta alınınca | `Assets/_Project/Scripts/Core/SaveManager.cs` (telefon klasörüne otomatik yazar) | Çevrimdışı %100 güvenilir, çökme anında kayıt bozulmaz |

### 1.1 URP Mobil Ayarları — Unity'de Tam Olarak Nereye Tıklanır?
1. **Aktif URP Ayar Dosyasını Bul:** Üst menüden **`Edit > Project Settings > Graphics`** aç → en üstteki **`Default Render Pipeline`** kutusunda yazan dosyaya (ör. `Mobile_RPAsset`) çift tıkla *(alttaki Project penceresinde seni direkt o dosyaya götürür)*.
2. **Sağdaki `Inspector` Panelinde Şu Ayarları Yap:**
   * `Rendering > SRP Batcher`: **İşaretli (Açık)** *(Aynı materyali kullanan objeleri tek seferde çizip FPS'i uçurur)*
   * `Quality > HDR`: **Kapalı** *(Mobilde pil ve bellek tasarrufu)*
   * `Quality > Anti Aliasing (MSAA)`: **`2x`** *(Kenar tırtıklarını temizler)*
   * `Quality > Render Scale`: **`1.0`** *(Düşük cihaz profilinde `0.85`)*
   * `Lighting > Main Light`: `Cast Shadows = İşaretli`, `Shadow Resolution = 1024`
   * `Lighting > Additional Lights`: **`Disabled`** *(Sadece tek güneş ışığı kullanıyoruz)*
   * `Shadows > Max Distance`: **`55`**, `Cascade Count`: **`2`**, `Soft Shadows`: **`Low`**
3. **Sıcak Klondike Renkleri (`Global Volume`):**
   * `Hierarchy` boş alana sağ tık → **`Volume > Global Volume`** → Inspector'da `Profile` yanındaki **`New`** butonuna bas → **`Add Override`** ile sırayla ekle:
     * `Tonemapping` → `Mode = ACES`
     * `Color Adjustments` → `Post Exposure = +0.15`, `Saturation = +12`, `Contrast = +6`
     * `Bloom` → `Threshold = 1.15`, `Intensity = 0.25`, `Scatter = 0.55`
   * **Unutma:** `Hierarchy > Main Camera` seç → Inspector > `Rendering > Post Processing` kutusunu **İŞARETLE**!

### 1.2 5 Sabit Materyal Kuralı (Başka Materyal Açılmaz!)
Tüm materyaller `Assets/_Project/Art/Palettes/` klasörüne sağ tık → **`Create > Material`** (veya Shader Graph için **`Create > Shader Graph > URP > Lit Shader Graph`**) ile oluşturulur:

| # | Materyal Adı | Shader Türü | Unity Inspector Ayarı | Nerede Kullanılır? |
|---|---|---|---|---|
| 1 | **`M_FarmPalette_Lit`** | `URP/Lit` | `Base Map = T_FarmPalette_512.png`, `Smoothness = 0.12`, `Enable GPU Instancing = Açık` | Tüm opak binalar, karakterler, kamyonlar, ağaçlar, kayalar, zemin |
| 2 | **`M_CropWind_Lit`** | `SG_CropWind` *(Shader Graph)* | `Simple Time → Multiply(2.2) → Sine → Multiply(Vertex.Y * 0.12)` ile `Position.X` ofseti; `GPU Instancing = Açık` | Buğday ve sera bitkileri (rüzgârda yumuşak salınım) |
| 3 | **`M_EcoGlass_Trans`** | `SG_EcoGlass` *(Shader Graph)* | `Surface Type = Transparent`, turkuaz-beyaz `%32 Alpha` + `Fresnel Effect (Power 3.5)` | Çağ 2/3 cam seralar, modern pencereler, PC ekranı |
| 4 | **`M_SolarPanel_Lit`** | `URP/Lit` | Koyu lacivert `#1E3A5F`, `Metallic = 0.25`, `Smoothness = 0.78` | Çağ 3 güneş panelleri (güneşte hafif parlar) |
| 5 | **`M_Water_Stylized`** | `SG_Water` *(Shader Graph)* | Açık turkuaz `#5BC8E8`, `Time` ile yavaş UV kaydırma | Akıllı sulama ve kenar dere dekoru |

---

## 2. Sahne Yapısı ve Kesin Klasör Düzeni

### 2.1 İki Sahneli Mimari *(Sahne = Unity'de bir seviye/ekran dosyası, `.unity`)*
* **Sahneler Nereye Eklenir?** Üst menüden **`File > Build Profiles`** → **`Scene List`** kutusuna sırayla sürüklenir:
  1. **`Boot.unity`** *(Sıra 0 — İlk Açılan Sahne)*: Oyuncu bunu 0.5 saniye görür. İçinde yalnızca `AppBootstrap` boş nesnesi vardır (`DontDestroyOnLoad` ile kapanmaz). Kayıt dosyasını okur, ses/reklam/IAP sistemlerini başlatır, çevrimdışı süreyi hesaplar ve otomatik olarak `FarmMain.unity` sahnesine geçer.
  2. **`FarmMain.unity`** *(Sıra 1 — Ana 3D Çiftlik Sahnesi)*: Oyunun tamamı bu tek sahnede döner. Sol `Hierarchy` paneli dağınık olmasın diye şu **6 boş ayırıcı klasör-nesne** (`Create Empty`, konum `0,0,0`) ile düzenlenir:
     * `--- SYSTEMS ---` (Yönetici C# scriptlerini taşıyan boş nesneler: `GameLoop`, `ParcelManager`, `WorkerManager`, `EraEvolutionManager`, `MarketStallManager`, `FarmPCOrderManager`, `BoostManager`, `QuestManager`, `StoneShopManager`, `RebirthManager`)
     * `--- LIGHTING & CAMERA ---` (`Directional Light`, `Global Volume`, `Main Camera`, `CM_FollowFarmer`, `CM_FreeMap`)
     * `--- WORLD ---` (`NavMeshSurfaceRoot`, `RoadAndDock`, `Parcel_01_Start` … `Parcel_08_EcoPeak`)
     * `--- ACTORS ---` (`PlayerFarmer`, `WorkersContainer`, `DeliveryTruckRig`)
     * `--- POOLS ---` (`VfxPool`, `FloatingTextPool`, `ProductVisualPool`)
     * `--- UI ---` (`UI_MasterRoot` prefabı + `EventSystem`)
* **Geliştirici Test Sahneleri *(Build Listesine EKLENMEZ)*:**
  * `Assets/_Project/Scenes/Dev/Dev_ArtSandbox.unity` (Kişi 1'in model/ışık deneme odası)
  * `Assets/_Project/Scenes/Dev/Dev_GameplaySandbox.unity` (Kişi 2'nin çiftçi/çalışan/kamyon deneme odası)
  * `Assets/_Project/Scenes/Dev/Dev_UISandbox.unity` (Kişi 3'ün UI/menü deneme odası)

### 2.2 Kesin Klasör Yapısı (`Project` Penceresinde Oluşturulur)
```text
Assets/
├── _Project/
│   ├── Art/
│   │   ├── Palettes/              # T_FarmPalette_512.png + 5 ana .mat materyali
│   │   ├── Models/
│   │   │   ├── CC0/               # İndirilen ham CC0 paketleri (Kenney, Quaternius, KayKit)
│   │   │   └── BlenderMCP/        # Blender MCP ile üretilen özel .fbx modeller
│   │   ├── Shaders/               # SG_CropWind, SG_EcoGlass, SG_Water
│   │   ├── UI/
│   │   │   ├── Sprites/           # CC0 UI parçaları (9-slice buton/panel)
│   │   │   ├── Icons/             # 256x256 şeffaf ürün/kaynak ikonları + SA_Icons.spriteatlasv2
│   │   │   └── Fonts/             # Aileron CC0, Vegur CC0, Kenney Fonts CC0 + TMP SDF Assetler
│   │   └── VFX/                   # Parçacık efekt prefabları
│   ├── Audio/
│   │   ├── BGM/                   # Gone Fishin' CC0, Town Theme RPG CC0
│   │   ├── SFX/                   # Kenney Interface, Impact, RPG, Jingles, Digital
│   │   └── Mixers/                # MainAudioMixer.mixer
│   ├── Data/                      # ScriptableObject veri kartları (.asset dosyaları — Kişi 3)
│   │   ├── Balance/               # EconomyBalanceSO.asset
│   │   ├── Products/              # SO_Prod_Wheat, Flour, Bread, Strawberry, Smoothie
│   │   ├── Buildings/             # SO_Bld_Farmhouse .. SO_Bld_StoneQuarry (11 bina)
│   │   ├── Parcels/               # SO_Parcel_01 .. SO_Parcel_08
│   │   ├── StoneShop/             # SO_Stone_01 .. SO_Stone_08
│   │   ├── Boosts/                # SO_Boost_Speed5/10/30, Cash5/10/30, InstantCash30m/2h
│   │   ├── Quests/                # SO_Quest_001 .. SO_Quest_030
│   │   └── IAP/                   # SO_IAP_Catalog.asset
│   ├── Prefabs/
│   │   ├── World/                 # Parsel kalıpları, engeller, Taş Ocağı
│   │   ├── Buildings/             # Era1/Era2/Era3 bina kalıpları
│   │   ├── Actors/                # PlayerFarmer, WorkerFarmer, DeliveryTruck
│   │   └── UI/                    # UI_MasterRoot, HUD, 7 Bottom Sheet, Popup'lar
│   ├── Scenes/
│   │   ├── Boot.unity
│   │   ├── FarmMain.unity
│   │   └── Dev/
│   ├── Scripts/
│   │   ├── Core/                  # GameEvents, SaveManager, TimeService, TweenHelper, BigNumberFormatter
│   │   ├── Data/                  # ScriptableObject C# şemaları
│   │   ├── Economy/               # CurrencyManager, EconomyCalculator, OfflineEarningsCalculator
│   │   ├── Camera/                # IsometricCameraController
│   │   ├── Player/                # FarmerController, CarryStackController, FloatingJoystick
│   │   ├── Workers/               # WorkerAgent, WorkerManager, WorkerTaskBoard
│   │   ├── World/                 # ParcelController, ParcelManager, ClearableObstacle, StoneQuarry, EraEvolutionManager
│   │   ├── Production/            # CropPlot, ProcessingBuilding, BarnStorage
│   │   ├── Commerce/              # MarketStallManager, FarmPCOrderManager, DeliveryTruckController
│   │   ├── Progression/           # LevelManager, BoostManager, StoneShopManager, RebirthManager, QuestManager
│   │   ├── Monetization/          # IAdService, LevelPlayAdService, IIapService, UnityIapService
│   │   ├── UI/                    # SafeAreaFitter, HudView, BottomSheetController, Panels/*
│   │   └── Audio/                 # AudioManager, JuiceFeedbackController
│   └── Tests/
│       └── EditMode/              # Ekonomi, Offline, Boost, Rebirth, Save birim testleri
└── Plugins/                       # Android/iOS Mobile Dependency Resolver (otomatik oluşur)
```

---

## 3. Veri-Odaklı `ScriptableObject` Şemaları

> **Yeni Başlayanlar İçin Açıklama:** `ScriptableObject`, Excel satırı gibi çalışan bir Unity veri kartıdır. Aşağıdaki 7 C# dosyası `Assets/_Project/Scripts/Data/` içine bir kez yazılır. Sonrasında fiyat, süre veya yeni ürün eklemek için kod açılmaz; Unity'de `Assets/_Project/Data/...` klasörüne **sağ tık → `Create > EcoFarm > ...`** diyerek kart oluşturulur ve sayılar Inspector kutularına yazılır!

```csharp
// 1. ProductSO — Create > EcoFarm > Product
public enum ProductCategory { RawCrop, ProcessedCrop, GreenhouseCrop, ProcessedGreenhouse }
[CreateAssetMenu(menuName = "EcoFarm/Product")]
public class ProductSO : ScriptableObject {
    public string id;                     // "prod_wheat", "prod_flour", "prod_bread", "prod_strawberry", "prod_smoothie"
    public string displayNameTr;
    public ProductCategory category;
    public Sprite icon;
    public GameObject carriedPropPrefab;  // Çiftçinin sırtında/kucağında taşıdığı 3D model
    public double baseMarketPrice;        // 1x Pazar satış fiyatı
    public float baseCycleSeconds;        // Büyüme veya işleme temel süresi
    public int xpOnDeliver;               // PC/Kamyon teslimatında birim XP
    public ProductSO inputProduct;        // Hammadde ise boş bırakılır
    public int inputAmount;               // İşleme için gereken girdi adedi (2)
}

// 2. BuildingSO — Create > EcoFarm > Building
public enum BuildingType { Farmhouse, BarnSilo, CropPlot, Mill, Bakery, Greenhouse, JuiceWorkshop, Market, FarmPC, LoadingDock, StoneQuarry }
[CreateAssetMenu(menuName = "EcoFarm/Building")]
public class BuildingSO : ScriptableObject {
    public string id;
    public string displayNameTr;
    public BuildingType type;
    public GameObject era1Prefab;         // Çağ 1: Klasik
    public GameObject era2Prefab;         // Çağ 2: Yarı-Modern
    public GameObject era3Prefab;         // Çağ 3: Ekolojik Modern
    public ProductSO producedProduct;
    public double baseUpgradeCost;
    public float costGrowthRate;          // 1.18 – 1.24
    public float outputPerLevelBonus;     // 0.20 (+%20/seviye)
    public int maxLevel;                  // 25
}

// 3. ParcelSO — Create > EcoFarm > Parcel
[CreateAssetMenu(menuName = "EcoFarm/Parcel")]
public class ParcelSO : ScriptableObject {
    public int parcelIndex;               // 1..8
    public string parcelNameTr;
    public double unlockCostCash;
    public int requiredEra;               // 1, 2 veya 3
    public int obstacleCount;             // Temizlenecek 3D ağaç/kaya/çalı sayısı
    public int totalStoneFromObstacles;   // Engel temizlemeden gelen tek seferlik Taş
    public bool unlocksStoneQuarry;
    public BuildingSO[] unlockedBuildings;
}

// 4. StoneShopItemSO — Create > EcoFarm > Stone Shop Item
public enum StonePerkType { HarvestSpeed, BarnCapacity, AutoQuarry, CropGrowthSpeed, TruckSpeed, SaleValue, ProcessingSpeed, OfflineOverflowRate }
[CreateAssetMenu(menuName = "EcoFarm/Stone Shop Item")]
public class StoneShopItemSO : ScriptableObject {
    public string id;
    public string titleTr;
    public string descriptionTr;
    public Sprite icon;
    public int stoneCost;
    public StonePerkType perkType;
    public float bonusValue;              // Ör. 0.20 = +%20
    public int requiredEra;
}

// 5. BoostPackageSO — Create > EcoFarm > Boost Package
public enum BoostType { Speed2x, Cash2x, InstantCash }
[CreateAssetMenu(menuName = "EcoFarm/Boost Package")]
public class BoostPackageSO : ScriptableObject {
    public string id;
    public BoostType boostType;
    public int emeraldCost;
    public int durationMinutes;           // 5, 10, 30 (InstantCash için 30 veya 120 dk eşdeğeri)
    public bool eligibleForRewardedAd;    // Sadece 5 dk paketlerde true
}

// 6. QuestSO — Create > EcoFarm > Quest
public enum QuestGoalType { HarvestProduct, ProcessProduct, SellAtMarket, CompleteTruckOrder, UnlockParcel, HireWorker, UpgradeBuilding, MineStone, ReachEra }
[CreateAssetMenu(menuName = "EcoFarm/Quest")]
public class QuestSO : ScriptableObject {
    public string id;
    public int orderIndex;
    public string titleTr;
    public QuestGoalType goalType;
    public string targetId;
    public int targetAmount;
    public float rewardCashMinutes;       // Dinamik: X dakikalık ortalama gelir
    public int rewardEmeralds;
    public int rewardStone;
    public int rewardXp;
}

// 7. EconomyBalanceSO — Create > EcoFarm > Economy Balance
[CreateAssetMenu(menuName = "EcoFarm/Economy Balance")]
public class EconomyBalanceSO : ScriptableObject {
    public double[] eraMultipliers = { 1.0, 2.2, 5.0 };
    public float pcTruckBonusMin = 1.40f;
    public float pcTruckBonusMax = 1.60f;
    public double workerBaseCost = 120;
    public float workerCostGrowth = 1.65f;
    public int maxWorkers = 12;
    public double firstRebirthCashThreshold = 250000;
    public float rebirthThresholdExponentBase = 6.0f;
    public float baseOfflineOverflowRate = 0.40f;
    public float maxOfflineHours = 8.0f;
}
```

---

## 4. 3 Evrim Çağı — Görsel ve İşlevsel Geçiş Kuralları

Çağ geçişi hem ekonomi çarpanını (`EraMultiplier`) büyütür hem de sahnedeki tüm aktif binaları, kamyonu ve yolları otomatik olarak bir sonraki çağın 3D Prefab'ıyla değiştirir (**Prefab-Swap**).

| Çağ | Geçiş Şartı (Kesin) | `EraMultiplier` | Görsel Dönüşüm (Prefab-Swap) | İşlevsel Açılış |
|---|---|---|---|---|
| **Çağ 1: Klasik Çiftlik** | Oyun başlangıcı (Parsel 1 açık) | **`1.0x`** | Ahşap ev, kırmızı ambar, sürülmüş toprak tarla, yel değirmeni, taş köy fırını, ahşap pazar tezgâhı, eski masaüstü PC kulübesi, eski kamyonet, toprak yol | Tarım zinciri (`Buğday → Un → Ekmek`), Pazar, PC & Kamyon, ilk 4 çalışan, ilk Taş Ocağı (Parsel 3) |
| **Çağ 2: Yarı-Modern Çiftlik** | **Parsel 5 (İlk Sera)** açılır **VE** Oyuncu Seviyesi **≥ 8** **VE** Çağ Geçiş Butonu (`6.000 Para`) onaylanır | **`2.2x`** | Verandalı modern ev, metal silo, damla sulamalı tarla, elektrikli değirmen, modern fırın, **alüminyum cam sera**, cam vitrinli pazar, modern lojistik ofisi, kasalı nakliye kamyonu, taş parke yol | Sera zinciri (`Organik Çilek → Organik Smoothie`), çalışan tavanı `8`, kamyon hız/kapasite 2. kademe, Taş Mağazası orta kademe |
| **Çağ 3: Ekolojik Modern Çiftlik** | **Parsel 8 (Eko Zirve)** açılır **VE** Oyuncu Seviyesi **≥ 16** **VE** Çağ Geçiş Butonu (`120.000 Para`) onaylanır | **`5.0x`** | Güneş panelli eko-villa, güneş panelli akıllı eko-silo, sensörlü hidro-tarla, sessiz eko-değirmen, cam cepheli eko-fırın, **dikey tarım kuleli kubbe cam sera**, güneş panelli Eko-Pazar, dokunmatik Akıllı Eko-Terminal, **elektrikli eko-kamyon**, güneş enerjili Eko-Mineral İstasyonu, güneş panelli eko yol | Çalışan tavanı `12`, çalışanlara eko-yelek görünümü, **Rebirth kapısı açılır**, en yüksek gelir ölçeği |

---

## 5. Merkezi Orantılı Ekonomi ve Sistem Formülleri

### 5.1 Tek Birleşik Kazanç Ölçeği
Her satış ve teslimatın nihai değeri tek formülden hesaplanır:
$$V_{\text{final}} = P_{\text{base}} \times M_{\text{era}} \times M_{\text{rebirth}} \times M_{\text{stoneSale}} \times M_{\text{boostCash}} \times M_{\text{channel}}$$
* $M_{\text{era}} \in \{1.0,\ 2.2,\ 5.0\}$
* $M_{\text{rebirth}}(n) = 1 + 0.75n + 0.25n^{1.35}$ (R0 → `1.0x`, R1 → `2.0x`, R2 → `3.14x`, R3 → `4.35x`)
* $M_{\text{stoneSale}} = 1.0$ (Organik Sertifika Mührü alınınca `1.25`)
* $M_{\text{boostCash}} = 1.0$ (2x Para boost aktifken `2.0`)
* $M_{\text{channel}}$: Pazar Alanı = **`1.0`**, Çiftlik PC & Kamyon = **`1.40 – 1.60`** (`1.40 + 0.02 * (TruckProfitLvl - 1)`, tavan `1.60`).

### 5.2 MVP Ürün Zincirleri (Tarım + Sera)

| Zincir | Ürün | Girdi | Temel Süre | `P_base` (Pazar 1x) | PC/Kamyon (1.45x) | Birim XP |
|---|---|---|---|---|---|---|
| **Tarım** | Buğday (`prod_wheat`) | — | 4.0 sn / öbek | `5` Para | `7` Para | `2 XP` |
| **Tarım** | Un (`prod_flour`) | 2 Buğday | 6.0 sn | `18` Para | `26` Para | `6 XP` |
| **Tarım** | Ekmek (`prod_bread`) | 2 Un | 10.0 sn | `52` Para | `75` Para | `16 XP` |
| **Sera** | Organik Çilek (`prod_strawberry`) | — | 8.0 sn / öbek | `30` Para | `44` Para | `10 XP` |
| **Sera** | Organik Smoothie (`prod_smoothie`) | 2 Çilek | 12.0 sn | `95` Para | `138` Para | `28 XP` |

### 5.3 Yükseltme, Parsel, Çalışan ve Kamyon Eğrileri
* **Bina / Ambar / Kamyon Maliyeti:** $\text{Cost}(L) = \text{BaseCost} \times r^{(L - 1)}$
  * İşleme/Üretim hızı: $r = 1.22$, her seviye hız çarpanı `1 + 0.20 * (L - 1)` (Max $L = 25$).
  * Ambar kapasitesi: Başlangıç `40` birim, her seviye `+25` birim ($r = 1.20$, `BaseCost = 80`).
  * Kamyon: Kapasite (`12 → +6/lvl`, `BaseCost = 140`, $r = 1.24$), Gidiş-dönüş süresi (`28 sn → -%5/lvl`, taban `8 sn`, `BaseCost = 160`, $r = 1.22$), Teslimat bonusu (`1.40x → 1.60x`, 10 seviye, `BaseCost = 250`, $r = 1.30$).
* **Çiftçi Çalışanlar (1 → 12 Çalışan):**
  * Yeni Çalışan: $\text{Cost}(k) = 120 \times 1.65^{(k - 1)}$ (1. çalışan `120`, 2. `198`, 3. `327` … 12. `~29.600` Para).
  * Global Yükseltmeler: Koşu Hızı (`3.2 → 6.5 m/s`, `BaseCost = 150`, $r = 1.24$), Hasat Hızı (`+%15/lvl`, `BaseCost = 180`, $r = 1.24$), Taşıma Kapasitesi (`3 → 15`, `BaseCost = 200`, $r = 1.26$).
  * **Ana Çiftçi Aktif Bonusu:** Her zaman çalışanların **`1.35x`** koşu hızına, **`1.50x`** hasat hızına ve **`+4`** taşıma kapasitesine sahiptir.
* **8 MVP Parseli:**

| Parsel | Açılış Maliyeti | Gerekli Çağ | Engel & Tek Seferlik Taş | Açılan İçerik |
|---|---|---|---|---|
| **Parsel 1** | `0` (Açık) | Çağ 1 | 2 çalı (`0 Taş`) | Ana Ev, Buğday Tarlası #1, Ambar, Pazar, Çiftlik PC, Yükleme Alanı |
| **Parsel 2** | `150` Para | Çağ 1 | 3 ağaç + 2 çalı (`4 Taş`) | Un Değirmeni + Buğday Tarlası #2 |
| **Parsel 3** | `500` Para | Çağ 1 | 4 kaya + 2 ağaç (`12 Taş`) | **Taş Ocağı #1** + Kayalık Keşif Alanı |
| **Parsel 4** | `1.400` Para | Çağ 1 | 3 ağaç + 3 kaya (`10 Taş`) | Fırın (Ekmek) + Buğday Tarlası #3 |
| **Parsel 5** | `4.000` Para | Çağ 1 → **2 Kapısı** | 4 ağaç + 3 kaya (`14 Taş`) | **Organik Sera #1 (Çilek)** + Çağ 2 Geçiş Kilidi |
| **Parsel 6** | `12.000` Para | Çağ 2 | 4 ağaç + 4 kaya (`18 Taş`) | Organik İçecek Atölyesi (Smoothie) + Sera #2 |
| **Parsel 7** | `35.000` Para | Çağ 2 | 5 kaya + 3 ağaç (`24 Taş`) | **Taş Damarı #2** + Büyük Hidro-Tarla |
| **Parsel 8** | `100.000` Para | Çağ 2 → **3 Kapısı** | 5 kaya + 4 ağaç (`30 Taş`) | **Dikey Tarım Kulesi & Güneş Çiftliği** + Çağ 3 Geçiş Kilidi |

### 5.4 Taş Ocağı ve Döngüsel Olmayan Özel Taş Mağazası (8 Kalıcı Öğe)
* **Taş Kazanım Hızı:** Taş Ocağı taban **`1 Taş / 20 sn`** (Parsel 7 ile `2 Taş / 20 sn`) + engellerden `112 Taş` + görevlerden `~180 Taş`.
* **8 Tek Seferlik Öğe *(Tekrar alınmaz, Rebirth sonrası korunur)*:**
  1. Verimli Hasat Orakları (`15 Taş`): Tüm hasat hızı kalıcı `+%20` (Çağ 1)
  2. Genişletilmiş Ambar Rafları (`25 Taş`): Ambar kapasitesi kalıcı `+%35` (Çağ 1)
  3. Taş Ocağı Otomasyonu (`40 Taş`): Taş Ocağına özel otomatik toplayıcı (Çağ 1)
  4. Akıllı Sulama Sistemi (`60 Taş`): Büyüme süresi kalıcı `-%20` (Çağ 2)
  5. Eko-Lojistik Navigasyonu (`90 Taş`): Kamyon gidiş-geliş süresi kalıcı `-%25` (Çağ 2)
  6. Organik Sertifika Mührü (`130 Taş`): Pazar & PC satış değeri kalıcı `+%25` (Çağ 2)
  7. Güneş Enerjisi Şebekesi (`200 Taş`): Tüm işleme hızı kalıcı `+%30` (Çağ 3)
  8. Akıllı Eko-Yönetim (`300 Taş`): Çevrimdışı taşma nakit oranı `%40 → %65` (Çağ 3)

### 5.5 Seviye/XP, Zümrüt Boostları, Rebirth, Çevrimdışı & Monetizasyon
* **XP & Seviye Ödülü:** $\text{XPNeeded}(L) = \text{Round}(100 \times 1.28^{(L - 1)})$; Ödül = `3 Dakikalık Güncel Ortalama Gelir` (Min `100`) + her seviyede `4 Zümrüt` (her 5. seviyede `15 Zümrüt`).
* **Süreli Zümrüt Boostları *(Alındığı an başlar, süre birikir)*:**
  * `2x Hız`: `5 dk = 10` | `10 dk = 18` | `30 dk = 45 Zümrüt`
  * `2x Kazanç`: `5 dk = 12` | `10 dk = 22` | `30 dk = 55 Zümrüt`
  * `Anlık Para`: `15 Zümrüt = 30 dk net gelir` | `40 Zümrüt = 2 saat net gelir`
* **Rebirth:** İlk eşik `250.000` toplam Para + Çağ 3; sonraki eşikler $250{,}000 \times 6^n$. Kalıcı çarpan $1 + 0.75n + 0.25n^{1.35}$ + her Rebirth `+%8` hız. **Korunanlar:** Zümrüt, Taş, 8 Taş Mağazası öğesi, Rebirth çarpanı, Seviye ve IAP hakları.
* **Kayıpsız Çevrimdışı Kazanç:** Max `8 saat`, min `2 dk`. Çalışanlar önce Ambarı doldurur, taşan üretim `%40` (Taş #8 ile `%65`) oranla pasif nakde döner; dönüşte tek tıkla (veya Ödüllü Reklamla `2x`) toplanır.
* **LevelPlay (`com.unity.services.levelplay`):** Zorunlu reklam YOK; sadece 4 ödüllü reklam (`offline_2x`, `boost_speed5`, `boost_cash5`, `truck_instant`).
* **Unity IAP v5 (`com.unity.purchasing`, `StoreController`):** `iap_emeralds_60` ($1.99), `iap_emeralds_180` ($4.99), `iap_emeralds_500` ($11.99), `iap_starter_eco` ($2.99), `iap_remove_ads` ($6.99 — 4 ödüllü reklam ödülünü reklamsız tek tıkla alma) + iOS zorunlu **Restore Purchases** butonu.

---

## 6. Portrait 9:16 Mobil Ekran Akışı (Tek Elle UX)

```text
┌─────────────────────────────────────────┐
│ [Lv.4 ████░░]  [🪙 1.4K] [💎 35] [🪨 18]│  ← Üst HUD (SafeArea Top)
│ [Görev: 5 Un Üret (3/5) → 🪙420] [⚡4:12]│  ← Kompakt Görev + Aktif Boost
├─────────────────────────────────────────┤
│       3D İZOMETRİK ÇİFTLİK DÜNYASI      │  ← Ana Çiftçi + Çalışanlar + Kamyon
│ [🗺️ Harita]                 [⚙️ Ayarlar]│
│       (Dokunulan yerde beliren          │
│        Floating Joystick Alanı)         │
├─────────────────────────────────────────┤
│ [Pazar] [PC] [Geliştir] [Taş] [Mağaza]  │  ← Alt Sabit Sekme Çubuğu (Bottom Sheets)
└─────────────────────────────────────────┘
```
* Alt sekmelere basınca ekranın **alt %55'ini** kaplayan yuvarlatılmış Bottom Sheet açılır; üstteki 3D çiftlik canlı çalışmaya devam eder.
