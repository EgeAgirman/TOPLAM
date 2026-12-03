# Çıktı 2 — %100 CC0 Asset Manifesti + `[BLENDER MCP]` Üretim Kartları (Adım Adım İçe Aktarma Kılavuzlu)

> **Kesin Lisans Politikası:** Tüm harici 3D, 2D, UI, Font, SFX ve BGM assetleri **%100 CC0 1.0 Universal (Public Domain)** lisanslıdır. **CC-BY, SIL OFL, Mixamo, ücretli veya ticari kısıtlı hiçbir asset seçilmemiştir.**
> **Yeni Başlayanlar İçin:** Her tablonun hemen altında **"İndirdiğin `.zip` dosyasını Unity'ye tam olarak nasıl atacaksın?"** adım adım yazılmıştır.

---

## 1. %100 CC0 Harici Asset Manifesti

### 1.1 3D Modeller (Doğa, Tarım, Klasik Binalar, Karakterler, Araçlar)

| Asset Adı | Kullanım Yeri (Çağ/Sistem) | Kaynak / Paket Adı & Linki | Lisans (`CC0`) | Unity Klasör Yolu |
|---|---|---|---|---|
| **Ağaçlar, Kayalar, Çalılar, Çitler, Zemin Karoları** | Tüm Çağlar — Harita zemini, parsel engelleri, çevre dekoru | **Kenney — Nature Kit** (`https://kenney.nl/assets/nature-kit`) | `CC0 1.0` | `Assets/_Project/Art/Models/CC0/Kenney_NatureKit/` |
| **Stilize Çam/Yapraklı Ağaçlar, Çiçekler, Yosunlu Kayalar** | Tüm Çağlar — Klondike sıcak diorama atmosfer katmanı | **Quaternius — Stylized Nature MegaKit** (`https://quaternius.com/packs/stylizednaturemegakit.html`) | `CC0 1.0` | `Assets/_Project/Art/Models/CC0/Quaternius_Nature/` |
| **Buğday (3 Büyüme Aşaması) & Çilek/Sera Bitkileri (3 Aşama)** | Çağ 1–3 — `CropPlot` & `Greenhouse` ekin öbekleri | **Quaternius — Ultimate Crops Pack** (`https://quaternius.com/packs/ultimatecropspack.html`) | `CC0 1.0` | `Assets/_Project/Art/Models/CC0/Quaternius_Crops/` |
| **Klasik Çiftlik Evi, Ahşap Ambar, Yel Değirmeni, Taş Fırın Temeli** | Çağ 1 (Klasik) — `BLD_Farmhouse`, `BLD_BarnSilo`, `BLD_Mill`, `BLD_Bakery` | **Quaternius — Medieval Village MegaKit** (`https://quaternius.com/packs/medievalvillagemegakit.html`) | `CC0 1.0` | `Assets/_Project/Art/Models/CC0/Quaternius_Village/` |
| **Yol Kenarı Pazar Tezgâhı, Kasalar, Raflar, Yazar Kasa** | Çağ 1 & Çağ 2 — `BLD_Market` (Pazar Alanı) | **Kenney — Mini Market** (`https://kenney.nl/assets/mini-market`) | `CC0 1.0` | `Assets/_Project/Art/Models/CC0/Kenney_MiniMarket/` |
| **Taş Blokları, Cevher Yığınları, Sandıklar, Kaynak Paketleri** | Çağ 1–3 — `BLD_StoneQuarry`, kaya engelleri ve taşınan Taş propları | **KayKit — Resource Bits** (`https://kaylousberg.itch.io/resource-bits`) | `CC0 1.0` | `Assets/_Project/Art/Models/CC0/KayKit_ResourceBits/` |
| **Ekmek Somunu, Meyve Kasaları, İçecek Şişesi, Gıda Propları** | Çağ 1–3 — Çiftçi sırtında/kucağında taşınan 3D ürün stack modelleri | **Kenney — Food Kit** (`https://kenney.nl/assets/food-kit`) | `CC0 1.0` | `Assets/_Project/Art/Models/CC0/Kenney_FoodKit/` |
| **Eski Kamyonet (Pikap) & Kasalı Nakliye Kamyonu** | Çağ 1 (`VEH_Truck_Era1`) & Çağ 2 (`VEH_Truck_Era2`) — 3D Kamyon Lojistiği | **Kenney — Car Kit** (`https://kenney.nl/assets/car-kit`) | `CC0 1.0` | `Assets/_Project/Art/Models/CC0/Kenney_CarKit/` |
| **Ana Çiftçi & Çiftçi Çalışanlar (Rigged Humanoid + Hazır Animasyonlar)** | Tüm Çağlar — Ana Çiftçi ve 12 Çalışan (`Idle`, `Walk`, `Run`, `Interact`, `Pickup`) | **Quaternius — Universal Base Characters** (`https://quaternius.com/packs/universalbasecharacters.html`) | `CC0 1.0` | `Assets/_Project/Art/Models/CC0/Quaternius_Characters/` |
| **Alternatif/Ek Stilize Animasyon Klip Seti** | Tüm Çağlar — Çalışan `Chop/Mine`, `CarryRun`, `Cheer/Celebrate` animasyonları | **KayKit — Character Animations** (`https://kaylousberg.itch.io/kaykit-character-animations`) | `CC0 1.0` | `Assets/_Project/Art/Models/CC0/KayKit_Animations/` |

#### 🧭 Yeni Başlayan Kılavuzu — İndirilen 3D `.zip` Paketini Unity'ye Nasıl Atarsın?
1. Linkten `.zip` dosyasını indir ve bilgisayarında klasöre çıkart.
2. İçinde genellikle `FBX format`, `GLB format`, `OBJ format` gibi klasörler olur → **yalnızca `FBX format` (veya `.fbx` dosyalarının olduğu)** klasörü kullan; diğer formatları Unity'ye atıp projeyi şişirme!
3. İhtiyacın olan `.fbx` dosyalarını fareyle seç, Unity'nin altındaki **Project** penceresinde tabloda yazan hedef klasörün içine sürükleyip bırak.
4. Sürüklediğin `.fbx` dosyalarına Unity'de tıkla → sağdaki **Inspector**'da:
   * **Bina/Ağaç/Kaya/Kamyon:** `Rig` sekmesi → `Animation Type = None` → **`Apply`**. Sonra `Materials` sekmesi → her satıra **`M_FarmPalette_Lit`** sürükle → **`Apply`**. *(Model pembe görünürse tek çözümü budur!)*
   * **Karakter/Animasyon:** `Rig` sekmesi → `Animation Type = Humanoid` → **`Apply`**.
5. *Neden Mixamo Yok?* Mixamo CC0 değildir; Quaternius + KayKit %100 CC0 olarak tüm animasyonları karşılar.

---

### 1.2 2D UI, İkonlar, VFX Dokuları ve Fontlar (%100 CC0)

| Asset Adı | Kullanım Yeri (Çağ/Sistem) | Kaynak / Paket Adı & Linki | Lisans (`CC0`) | Unity Klasör Yolu |
|---|---|---|---|---|
| **Yuvarlatılmış Butonlar, Paneller, Progress Bar, Joystick Çemberi** | Tüm Portrait HUD & 7 Bottom Sheet Paneli | **Kenney — UI Pack** (`https://kenney.nl/assets/ui-pack`) | `CC0 1.0` | `Assets/_Project/Art/UI/Sprites/Kenney_UIPack/` |
| **Sistem İkonları (Ayar, Ses, Harita, Kilit, Hız, Yıldız, Kamyon, Sepet)** | Üst HUD, Alt Sekme Çubuğu, Buton İkonları | **Kenney — Game Icons** (`https://kenney.nl/assets/game-icons`) | `CC0 1.0` | `Assets/_Project/Art/UI/Icons/Kenney_GameIcons/` |
| **Parçacık Dokuları (Duman, Parıltı, Yıldız, Yaprak, Toz Halkası)** | Hasat, Kaya Kırma, Kamyon İzi, Çağ Atlama VFX | **Kenney — Particle Pack** (`https://kenney.nl/assets/particle-pack`) | `CC0 1.0` | `Assets/_Project/Art/VFX/Kenney_Particles/` |
| **Ana UI Fontu (Başlık & Gövde — Bold / SemiBold / Regular)** | Tüm Türkçe/İngilizce UI metinleri (TextMeshPro SDF) | **Aileron — dot colon / Sora Sagano** (`https://dotcolon.net/font/aileron/` & `https://fontlibrary.org/en/font/aileron`) | `CC0 1.0` | `Assets/_Project/Art/UI/Fonts/Aileron_CC0/` |
| **Yedek (Fallback) Türkçe Glif Fontu** | `ğ, ü, ş, ı, İ, ö, ç` eksiksiz SDF fallback desteği | **Vegur — dot colon / Sora Sagano** (`https://fontlibrary.org/en/font/vegur`) | `CC0 1.0` | `Assets/_Project/Art/UI/Fonts/Vegur_CC0/` |
| **Kalın Sayısal Sayaç & Rozet Fontu** | HUD Para/Zümrüt/Taş sayaçları, `+45` floating text | **Kenney — Kenney Fonts** (`https://kenney.nl/assets/kenney-fonts`) | `CC0 1.0` | `Assets/_Project/Art/UI/Fonts/Kenney_Fonts/` |

#### 🧭 Yeni Başlayan Kılavuzu — UI Görseli ve Fontu Unity'ye Nasıl Tanıtırsın?
1. **UI PNG'leri (ÖNEMLİ):** Sürüklediğin PNG buton/ikon dosyalarına Unity'de tıkla → Inspector'da en üstteki **`Texture Type`** değerini **`Default`** yerine **`Sprite (2D and UI)`** yap → **`Apply`** tıkla! *(Bunu yapmazsan UI Image kutusuna sürükleyemezsin.)*
2. **Sprite Atlas (Performans):** `Assets/_Project/Art/UI/Icons/` klasörüne sağ tık → **`Create > 2D > Sprite Atlas`** → adını **`SA_Icons`** koy → Inspector'da **`Objects for Packing`** listesine `Icons` klasörünü sürükle → **`Pack Preview`** tıkla.
3. **Font (`.otf`/`.ttf` → TextMeshPro):** Ham font dosyası Unity'de doğrudan `TMP_Text` kutusuna girmez! Üst menüden **`Window > TextMeshPro > Font Asset Creator`** aç → `Aileron-Bold.otf` seç → Türkçe karakterlerle **`Generate Font Atlas`** → **`Save`** de *(detaylı karakter listesi [03-sifirdan-unity-rehberi.md](03-sifirdan-unity-rehberi.md) Adım 5.4'te)*.
4. **12 Ürün/Kaynak İkonu (Buğday, Un, Ekmek, Çilek, Smoothie, Para, Zümrüt, Taş, 2x Hız, 2x Para, Rebirth, Çalışan):** Dışarıdan indirilmez; Kişi 1 Blender'da kendi modellerimizden `256×256` şeffaf PNG render alır (`Assets/_Project/Art/UI/Icons/Rendered/`).

---

### 1.3 Ses Efektleri (SFX) ve Arka Plan Müziği (BGM) (%100 CC0)

| Asset Adı | Kullanım Yeri (Çağ/Sistem) | Kaynak / Paket Adı & Linki | Lisans (`CC0`) | Unity Klasör Yolu |
|---|---|---|---|---|
| **UI Tık, Panel Aç/Kapa, Boost Aktif, PC Onay Sesleri** | Tüm butonlar, Bottom Sheet, Çiftlik PC | **Kenney — Interface Sounds** (`https://kenney.nl/assets/interface-sounds`) | `CC0 1.0` | `Assets/_Project/Audio/SFX/Interface/` |
| **Kaya Kırma, Ağaç Kesme, Ürün Kasa Bırakma, Kamyon Kapısı** | Engel temizleme, Taş Ocağı, Ambar/Kamyon yükleme | **Kenney — Impact Sounds** (`https://kenney.nl/assets/impact-sounds`) | `CC0 1.0` | `Assets/_Project/Audio/SFX/Impact/` |
| **Nakit/Kasa Şıngırtısı, Hasat Hışırtısı, Çanta/Ambar Sesi** | Pazar satışı, Buğday/Çilek hasadı, Kasa toplama | **Kenney — RPG Audio** (`https://kenney.nl/assets/rpg-audio`) | `CC0 1.0` | `Assets/_Project/Audio/SFX/FarmAndCash/` |
| **Seviye Atlama, Parsel Açılma, Çağ Evrimi, Rebirth Fanfarları** | Kilometre taşları ve büyük ödül anları | **Kenney — Music Jingles** (`https://kenney.nl/assets/music-jingles`) | `CC0 1.0` | `Assets/_Project/Audio/SFX/Jingles/` |
| **PC Bildirim Bipi & Çağ 3 Elektrikli Kamyon Yumuşak Vınlaması** | Çiftlik PC yeni sipariş, Çağ 3 Eko-Kamyon | **Kenney — Digital Audio** (`https://kenney.nl/assets/digital-audio`) | `CC0 1.0` | `Assets/_Project/Audio/SFX/Digital/` |
| **Ana Çiftlik Akustik Müziği (Döngüsel)** | Tüm Çağlar — Sıcak, rahatlatıcı çiftlik BGM | **Gone Fishin' — Memoraphile** (`https://opengameart.org/content/gone-fishin`) | `CC0 1.0` | `Assets/_Project/Audio/BGM/BGM_FarmMain.ogg` |
| **İkinci Köy/Çiftlik Varyasyon Müziği (Döngüsel)** | Opsiyonel 2. parça / Çağ 1–2 huzurlu melodi | **Town Theme RPG — cynicmusic** (`https://opengameart.org/content/town-theme-rpg`) | `CC0 1.0` | `Assets/_Project/Audio/BGM/BGM_VillageWarm.ogg` |

#### 🧭 Yeni Başlayan Kılavuzu — Sesleri Unity'ye Nasıl Ayarlarsın?
* **BGM (`.ogg`):** Dosyaya tıkla → Inspector'da **`Load Type = Streaming`** (telefon RAM'i dolmasın diye), `Compression Format = Vorbis`, `Quality = 70` → **`Apply`**.
* **SFX (`.ogg`/`.wav`):** Dosyaları topluca seç → **`Force To Mono = Açık`**, **`Load Type = Decompress On Load`** → **`Apply`**.

---

## 2. `[BLENDER MCP]` Nedir ve Yeni Başlayan Biri Nasıl Kullanır?

> **Kısa Açıklama:** Blender'da elle 3D model çizmen gerekmez! Blender uygulamasını açıp Blender MCP eklentisini aktif ettiğinde, bu sohbet penceresinden bana **"Kart 1'deki `BLD_Greenhouse_Era2` modelini Blender MCP ile üret ve `Assets/_Project/Art/Models/BlenderMCP/` klasörüne `.fbx` olarak kaydet"** demen yeterlidir. Ben Blender'da Python koduyla modeli oluşturur, renklendirir, ölçeğini ayarlar ve Unity'nin okuyacağı `.fbx` dosyası olarak klasöre hazır bırakırım; sen sadece Unity'ye dönüp sahneye sürüklersin!

### 2.1 Tüm `[BLENDER MCP]` Modelleri İçin Değişmez Teknik Kurallar
* **Birim Sistemi:** `1 Blender Unit = 1 Unity Meter`, `Apply All Transforms` zorunlu.
* **Yönlendirme:** Ön cephe `-Y` → Unity FBX export'ta `Forward: -Z`, `Up: Y`, `Bake Axis Conversion = True`.
* **Pivot Konumu:** Her binada/araçta **taban merkez `(0,0,0)`** (yerle tam sıfır oturması için); dönen parçalar (değirmen kanadı, kamyon tekerlekleri) kendi merkezinde alt child obje olur.
* **Materyal & UV Kuralı:** Opak yüzeyler 1. slot `M_FarmPalette_Lit` (`T_FarmPalette_512.png` hücre merkezine UV-pin), camlar 2. slot `M_EcoGlass_Trans`, güneş panelleri 3. slot `M_SolarPanel_Lit`.
* **Export (`.fbx`):** `Selected Objects = True`, `Smoothing = Face`, `Embed Media = False`, `Add Leaf Bones = False`.

### 2.2 `[BLENDER MCP]` Üretim Kartları (11 Kart)

#### Kart 0 — `[BLENDER MCP]` Ortak Renk Paleti Atlası & CC0 Batch Remapper (`T_FarmPalette_512.png`)
* **Çıktı:** `Assets/_Project/Art/Palettes/T_FarmPalette_512.png` (`512×512 PNG`, 16×16 renk ızgarası)
* **Renk Blokları:** Çağ 1 sıcak toprak (`#8B5A3C`), buğday altını (`#E8B931`), ahşap beji (`#D6A873`), kiremit kırmızı (`#C8553D`), çam yeşili (`#4E8B4A`). Çağ 2 krem beyaz (`#F4EFE6`), galvaniz gri (`#A9B4B8`), yaprak yeşili (`#5BB365`), turkuaz cam (`#7AD7D0`). Çağ 3 eko-beyaz (`#F8FAF7`), zümrüt yeşili (`#2EA86F`), bambu ahşap (`#CFA16A`), güneş paneli laciverti (`#1E3A5F`), çilek kırmızısı (`#E23D4B`).
* **Blender MCP Yönergesi:** *"512×512 PNG renk paletini 32×32 hücreler halinde üretip `T_FarmPalette_512.png` olarak kaydet; ardından seçili CC0 `.fbx` modellerin tüm materyallerini `M_FarmPalette_Lit`'e çevirip en yakın renk hücresine UV-map et."*

#### Kart 1 — `[BLENDER MCP]` `BLD_Greenhouse_Era2` (Alüminyum Cam Sera)
* **Ölçü (G×D×Y):** `6.0 × 4.5 × 3.4 m` | **Pivot:** Taban merkez | **Tris:** `≤ 1.600`
* **Materyaller:** `M_FarmPalette_Lit` + `M_EcoGlass_Trans`
* **Export:** `Assets/_Project/Art/Models/BlenderMCP/BLD_Greenhouse_Era2.fbx`
* **Blender MCP Yönergesi:** *"6×4.5×3.4 m boyutunda low-poly beşik çatılı alüminyum çerçeveli cam sera; içinde 2 sıra yükseltilmiş toprak yatak, ön açık çift kapı ve üst havalandırma penceresi. Çerçeve `M_FarmPalette_Lit`, camlar `M_EcoGlass_Trans`, ≤ 1.600 tris, FBX export."*

#### Kart 2 — `[BLENDER MCP]` `BLD_Greenhouse_Era3` (Dikey Tarım Kuleli Kubbe Cam Sera)
* **Ölçü:** `6.5 × 5.0 × 4.6 m` | **Pivot:** Taban merkez | **Tris:** `≤ 2.400`
* **Materyaller:** `M_FarmPalette_Lit` + `M_EcoGlass_Trans` + `M_SolarPanel_Lit`
* **Export:** `Assets/_Project/Art/Models/BlenderMCP/BLD_Greenhouse_Era3.fbx`
* **Blender MCP Yönergesi:** *"6.5×5.0×4.6 m jeodezik cam sera kubbesi; içinde 4 katlı dikey hidroponik tarım kulesi, bambu giriş çerçevesi, arka tepede 2 küçük güneş paneli. ≤ 2.400 tris, 3 ortak materyal."*

#### Kart 3 — `[BLENDER MCP]` `BLD_BarnSilo_Era2` & `BLD_BarnSilo_Era3` (Metal Silo & Güneş Panelli Eko-Silo)
* **Ölçü:** `5.0 × 4.5 × 5.2 m` | **Pivot:** Taban merkez | **Tris:** `≤ 1.800` (her biri)
* **Materyaller:** Era2: `M_FarmPalette_Lit` | Era3: `M_FarmPalette_Lit` + `M_SolarPanel_Lit` + `M_EcoGlass_Trans`
* **Export:** `BLD_BarnSilo_Era2.fbx`, `BLD_BarnSilo_Era3.fbx`
* **Blender MCP Yönergesi:** *"Era2: ikiz galvaniz silindirik silo (12 kenarlı) + boşaltma çatısı. Era3: eko-beyaz & bambu kaplamalı akıllı silo, eğimli güneş paneli çatısı, ön yüzünde 4 kademeli şeffaf seviye penceresi."*

#### Kart 4 — `[BLENDER MCP]` `BLD_FarmPC_Era1 / Era2 / Era3` (Çiftlik PC Sipariş Terminali — 3 Çağ)
* **Ölçü:** `2.4 × 2.0 × 2.4 m` | **Pivot:** Taban merkez | **Tris:** `≤ 1.100` (her biri)
* **Materyaller:** `M_FarmPalette_Lit` + `M_EcoGlass_Trans` (Era3) + `M_SolarPanel_Lit` (Era3)
* **Export:** `BLD_FarmPC_Era1.fbx`, `Era2.fbx`, `Era3.fbx`
* **Blender MCP Yönergesi:** *"Era1: ahşap kulübe masası üzerinde CRT ekranlı masaüstü PC ve sipariş panosu. Era2: temiz beyaz-turkuaz çift ekranlı lojistik standı. Era3: üstü güneş panelli bambu gölgelik altında eğimli dev dokunmatik Akıllı Eko-Terminal."*

#### Kart 5 — `[BLENDER MCP]` `VEH_Truck_Era3` (Elektrikli Eko-Kamyon)
* **Ölçü:** `2.4 × 5.4 × 2.6 m` | **Pivot:** Taban merkez | **Tris:** `≤ 2.400`
* **Alt Objeler:** `Body`, `Wheel_FL`, `Wheel_FR`, `Wheel_RL`, `Wheel_RR` (tekerlek pivotları kendi merkezinde), `CargoSlot_01..04`.
* **Materyaller:** `M_FarmPalette_Lit` + `M_EcoGlass_Trans` + `M_SolarPanel_Lit`
* **Export:** `Assets/_Project/Art/Models/BlenderMCP/VEH_Truck_Era3.fbx`
* **Blender MCP Yönergesi:** *"Yuvarlatılmış eko-beyaz & zümrüt yeşili elektrikli nakliye kamyonu; 4 ayrı tekerlek kendi merkez pivotunda, arkada kasa + 4 yük slotu noktası, kasa tavanında ince güneş paneli."*

#### Kart 6 — `[BLENDER MCP]` `BLD_StoneQuarry_Era1 / Era2 / Era3` (Taş Ocağı → Kırıcı → Eko-Mineral İstasyonu)
* **Ölçü:** `5.5 × 5.5 × 3.2 m` | **Pivot:** Taban merkez | **Tris:** `≤ 1.800`
* **Materyaller:** `M_FarmPalette_Lit` + `M_SolarPanel_Lit` (Era3)
* **Export:** `BLD_StoneQuarry_Era1.fbx`, `Era2.fbx`, `Era3.fbx`
* **Blender MCP Yönergesi:** *"Era1: kayalık tepecikte ahşap destekli maden girişi, ray ve taş vagonu. Era2: konveyör bantlı metal taş kırıcı. Era3: güneş panelli sessiz Eko-Mineral İstasyonu ve kesilmiş taş paletleri."*

#### Kart 7 — `[BLENDER MCP]` `BLD_JuiceWorkshop_Era1 / Era2 / Era3` (Organik Sıkım & Eko-Atölye)
* **Ölçü:** `4.2 × 3.8 × 3.2 m` | **Pivot:** Taban merkez | **Tris:** `≤ 1.700`
* **Materyaller:** `M_FarmPalette_Lit` + `M_EcoGlass_Trans` + `M_SolarPanel_Lit`
* **Export:** `BLD_JuiceWorkshop_Era1.fbx`, `Era2.fbx`, `Era3.fbx`
* **Blender MCP Yönergesi:** *"Era1: tente altında ahşap meyve presi ve fıçılar. Era2: çelik tanklı, önü camlı sıkım atölyesi. Era3: eko-beyaz & bambu cepheli, çatısı güneş panelli, şeffaf cam tankında pembe-kırmızı smoothie görünen otomatik atölye."*

#### Kart 8 — `[BLENDER MCP]` `BLD_Market_Era3` (Güneş Panelli Eko-Pazar Pavyonu)
* **Ölçü:** `5.2 × 3.6 × 3.3 m` | **Pivot:** Taban merkez | **Tris:** `≤ 1.700`
* **Materyaller:** `M_FarmPalette_Lit` + `M_EcoGlass_Trans` + `M_SolarPanel_Lit`
* **Export:** `Assets/_Project/Art/Models/BlenderMCP/BLD_Market_Era3.fbx`
* **Blender MCP Yönergesi:** *"Açık hava Eko-Pazar pavyonu: bambu kolonlar, eğimli güneş panelli pergola çatı, önde 4 ürün vitrini ve sağ köşede dijital kasa standı."*

#### Kart 9 — `[BLENDER MCP]` `BLD_Mill_Era2/3`, `BLD_Bakery_Era2/3`, `BLD_Farmhouse_Era2/3`
* **Ölçü:** Mill `4.5×4.5×5.5 m` | Bakery `4.5×4.0×3.4 m` | Farmhouse `5.5×5.0×4.2 m` | **Tris:** `≤ 2.000` (her biri)
* **Export:** `BLD_{Mill|Bakery|Farmhouse}_{Era2|Era3}.fbx`
* **Blender MCP Yönergesi:** *"Çağ 2'de krem-beyaz modern cephe; Çağ 3'te eko-beyaz kompozit + bambu veranda + geniş cam + güneş panelleri + çatı yeşillendirmesi. Değirmende dönen kanat/türbin ayrı child obje olsun."*

#### Kart 10 — `[BLENDER MCP]` `BLD_CropPlot_Era1..3`, `BLD_LoadingDock_Era1..3`, `PROP_SolarLamp`
* **Ölçü:** CropPlot `3.0×3.0×0.25 m` | LoadingDock `4.0×6.5×0.4 m` | SolarLamp `0.6×0.6×2.6 m` | **Tris:** `≤ 450`
* **Export:** `BLD_CropPlot_Era{1..3}.fbx`, `BLD_LoadingDock_Era{1..3}.fbx`, `PROP_SolarLamp.fbx`
* **Blender MCP Yönergesi:** *"Tarla: Era1 toprak çerçeve; Era2 siyah damla sulama borulu çerçeve; Era3 sensör direkli hidroponik yatak. Yükleme alanı: Era1 ahşap rampa; Era2 sarı şeritli beton platform; Era3 şarj direkli eko platform."*
