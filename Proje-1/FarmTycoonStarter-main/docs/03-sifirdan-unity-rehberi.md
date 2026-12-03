# Çıktı 3 — Unity'yi Hiç Bilmeyenler İçin "Elimden Tut" Sıfırdan Adım Adım Rehber

> **Kimler İçin?** Hayatında ilk kez Unity açan 3 kişilik ekibin tamamı için yazıldı.
> **Söz:** Bu rehberde hiçbir butonun yeri gizli kalmaz ("şu ayarı yap" yerine **"ekranın sağ üstünde X'e tıkla, aşağı kaydır, Y kutusunu işaretle"** şeklinde anlatılır).
> **Sözlük Kuralı:** Her teknik terim ilk geçtiği yerde **kalın** yazılır ve hemen yanında 1 kısa cümleyle sade Türkçeyle açıklanır.

---

## BÖLÜM 0 — Unity Ekranı Haritası ve Temel Fare/Klavye Kontrolleri

Unity'yi açtığında karşına 5 ana kutu (panel) çıkacak. Nereye bakacağını bilmek işin yarısıdır:

```text
┌────────────────────────────────────────────────────────────────────────────┐
│ ÜST MENÜ: File | Edit | Assets | GameObject | Component | Window | Help    │
│ ÜST ÇUBUK: [ ▶ Play ] [ ⏸ Pause ] [ ⏭ Step ]                               │
├───────────────┬─────────────────────────────────────────┬──────────────────┤
│ HIERARCHY     │  SCENE (3D Çalışma)  |  GAME (Telefon)  │ INSPECTOR        │
│ (Sol Panel)   │                                         │ (Sağ Panel)      │
│               │  Sol üstteki 4 araç:                    │                  │
│ O anki        │  [Q] El (Kaydır)  [W] Taşı (Oklar)      │ Seçtiğin nesnenin│
│ sahnedeki     │  [E] Döndür       [R] Büyüt/Küçült      │ TÜM ayarları     │
│ tüm nesneler  │                                         │ buradadır:       │
│ (Kamera, Işık,│  3D dünyayı burada kurarsın.            │ • Konum/Boyut    │
│ Çiftçi, Ev)   │  "Game" sekmesi oyuncunun göreceğidir.  │ • Renk/Materyal  │
│               │                                         │ • C# Scriptleri  │
├───────────────┴─────────────────────────────────────────┴──────────────────┤
│ PROJECT (Alt Sol: Bilgisayarındaki klasörler/dosyalar) | CONSOLE (Hatalar) │
└────────────────────────────────────────────────────────────────────────────┘
```

### 3D Sahnede (Scene Penceresinde) Gezinme Tuşları
* **Etrafa Bakma / Uçma:** **Sağ fare tuşuna basılı tut** + fareyi çevir. Basılı tutarken **`W A S D`** tuşlarıyla sahnede uçarsın (`Shift` hızlandırır).
* **Bir Nesnenin Etrafında Dönme:** Sol panelden (`Hierarchy`) bir nesneye tıkla, sonra **`F`** tuşuna bas (kamera anında o nesneye odaklanır). **`Alt` (Mac: `Option`) + Sol fare tuşu** ile etrafında dön.
* **Yakınlaş / Uzaklaş:** Fare tekerleğini çevir.
* **Nesne Taşı / Döndür / Ölçekle:** Nesneye tıkla → **`W`** (kırmızı/yeşil/mavi oklarla taşı), **`E`** (döndür), **`R`** (büyüt/küçült).
* **Kaydetme (EN ÖNEMLİ KISAYOL):** Her 2–3 dakikada bir **`Ctrl + S`** (Mac: **`Cmd + S`**) bas! Sahne adının yanında yıldız `*` varsa henüz kaydedilmemiş demektir.
* **Kırmızı Hata Nerede Görünür?** Alttaki **`Console`** sekmesine tıkla *(görmüyorsan üst menüden `Window > General > Console`)*. Kırmızı ikonlu satırlar oyunun çalışmasını engelleyen hatalardır; sarı olanlar sadece uyarıdır.

---

## ADIM 1 — Unity Hub, Unity 6.0 LTS ve Mobil Modül Kurulumu

1. Tarayıcıdan **`https://unity.com/download`** aç ve **Unity Hub**'ı *(farklı Unity sürümlerini ve projelerini tek pencereden yöneten başlatıcı)* indirip kur.
2. Unity Hub'ı aç → sağ üstten/ortadan ücretsiz **Unity ID** hesabı açıp giriş yap → **Unity Personal (Ücretsiz)** lisansını onayla.
3. Sol menüde **`Installs`** → sağ üstte mavi **`Install Editor`** butonuna tıkla.
4. **`Official releases`** sekmesinde **`6000.0.xx LTS`** yazan en güncel sürümü seç *(LTS = Long Term Support: 2 yıl destekli, en kararlı sürüm)*.
   * **Ekip Kuralı:** 3 kişi aynı gün aynı tam sürüm numarasını (örneğin üçü de `6000.0.48f1`) kurar; biri farklı sürüm kurarsa proje açılırken uyarı ve dosya farkı çıkar.
5. Açılan **`Add modules`** (Modüller) penceresinde şu 3 kutuyu işaretle ve **`Install`** tıkla:
   * **`Android Build Support`** → solundaki oka basıp altındaki **`OpenJDK`** ve **`Android SDK & NDK Tools`** kutularının da işaretli olduğundan emin ol *(Android telefonlara oyun çıktısı almak için)*.
   * **`iOS Build Support`** *(iPhone/iPad için; final derlemesi yalnızca Mac bilgisayarda Xcode ile alınır)*.
   * **`Visual Studio`** (Windows) veya **`Visual Studio Code`** (Mac/Windows — C# kodlarını yazacağımız editör).
6. İndirme 10–20 dakika sürebilir; bitince sol menüde `Installs` altında kurulu görünecektir.

---

## ADIM 2 — URP 3D Proje Açma ve Dikey (Portrait 9:16) Mobil Ayarı

*(Not: Yeni projeyi ilk gün yalnızca **Kişi 1** açıp Git'e yükler; Kişi 2 ve Kişi 3 Git'ten indirip Unity Hub'da **`Projects > Add > Add project from disk`** ile açar.)*

1. Unity Hub'da **`Projects`** → sağ üstte **`New project`** tıkla.
2. Üstte **`Editor Version`** olarak kurduğun `6000.0.xx LTS` sürümünü seç.
3. Ortadaki şablon listesinden **`Universal 3D`** (URP) seç *(URP = Universal Render Pipeline: Unity'nin mobilde yüksek FPS, sıcak ışık ve özel ekin/cam efektleri veren modern grafik motorudur)*.
4. Sağ altta **`Project name`**: **`EcoFarmTycoon`** yaz, bilgisayarında Türkçe karakter/boşluk olmayan bir klasör seç (ör. `C:\Projects\` veya `/Users/ad/Projects/`) → **`Create project`** tıkla.
5. **Android Hedefine Geçiş (EN BAŞTA YAPILIR!):**
   * Üst menüden **`File > Build Profiles`** tıkla *(Build Profile: oyunun Android'e mi iOS'a mı PC'ye mi üretileceğini seçen pencere)*.
   * Sol listeden **`Android`** tıkla → sağ üstteki **`Switch Platform`** butonuna bas (1–2 dk sürer). *(Bunu baştan yapmazsan reklam testleri Editör'de çalışmaz!)*
6. **Ekranı Dikey (Portrait) Kilitleme:**
   * Üst menüden **`Edit > Project Settings`** aç → sol menüden **`Player`** seç.
   * Sağda Android robot ikonunun seçili olduğundan emin ol → **`Resolution and Presentation`** başlığına tıkla → **`Default Orientation`** değerini **`Portrait`** yap.
7. **Game Penceresini 9:16 Telefon Boyutuna Alma:**
   * Ortadaki **`Game`** sekmesine tıkla.
   * Sol üstteki **`Free Aspect`** yazan açılır menüye tıkla → en alttaki **`+`** butonuna bas.
   * `Label`: **`Portrait 1080x1920`**, `Type`: **`Fixed Resolution`**, `Width`: **`1080`**, `Height`: **`1920`** yaz → **`OK`** de ve listeden bunu seç. Artık ekranın tam bir dikey telefon ekranı gibi görünür!

---

## ADIM 3 — Package Manager'dan 6 Gerekli Paketi Kurma

**Package Manager** *(Unity'nin resmi eklenti mağazasıdır; joystick, kamera, yol bulma, reklam ve satın alma eklentilerini buradan tek tıkla kurarsın)*:

1. Üst menüden **`Window > Package Manager`** aç.
2. Sol sütunda **`Unity Registry`** seçeneğine tıkla.
3. Sağ üstteki arama kutusuna aşağıdaki 5 paketi tek tek yaz, listeden seçip sağ alttaki **`Install`** butonuna bas:
   1. **`Input System`** *(Dokunmatik joystick ve çift parmak zoom için. Kurulum bitince "Backend değişsin mi, yeniden başlatılsın mı?" sorusu çıkar → **`Yes`** de, Unity kapanıp tekrar açılır.)*
   2. **`Cinemachine`** *(Kameranın Ana Çiftçiyi yumuşakça takip etmesi ve Harita Moduna geçmesi için.)*
   3. **`AI Navigation`** *(Çalışanların binaların etrafından dolaşıp yol bulması için.)*
   4. **`Ads Mediation`** *(Unity LevelPlay ödüllü reklamları için. **DİKKAT:** `Advertisement Legacy` veya `Ads IAP Mediation Adaptor` DEĞİL, tam adı **`Ads Mediation`** olanı kur! Kurulurken "Mobile Dependency Resolver import edilsin mi?" çıkarsa **`Import`** de.)*
   5. **`In-App Purchasing`** *(Unity IAP v5 — Zümrüt paketleri ve Reklam Kaldırma için.)*
4. **TextMeshPro Temel Dosyalarını Yükleme:**
   * Üst menüden **`Window > TextMeshPro > Import TMP Essential Resources`** tıkla *(TextMeshPro: oyundaki tüm yazıların her telefon ekranında pürüzsüz görünmesini sağlayan yazı motorudur)* → açılan pencerede **`Import`** tıkla ve pencereyi kapat.
5. **Doğrulama:** `Console` sekmesinde kırmızı hata yoksa Adım 3 tamamdır!

---

## ADIM 4 — Proje Klasörlerini Oluşturma ve Git Ayarı

1. Önce Git çakışmasını önleyen 2 Unity ayarını aç:
   * **`Edit > Project Settings > Editor`** yoluna git.
   * **`Version Control > Mode`** = **`Visible Meta Files`** olsun.
   * **`Asset Serialization > Mode`** = **`Force Text`** olsun.
2. Alttaki **`Project`** penceresinde sol sütundaki **`Assets`** klasörüne sağ tıkla → **`Create > Folder`** → adını **`_Project`** yaz *(başındaki `_` klasörümüzü her zaman en üstte tutar)*.
3. `_Project` klasörünün içine çift tıklayıp gir; sağ tık → **`Create > Folder`** ile şu 6 ana klasörü aç:
   * `Art` *(içine: `Palettes`, `Models`, `Shaders`, `UI`, `VFX` — `Models` içine `CC0` ve `BlenderMCP`; `UI` içine `Sprites`, `Icons`, `Fonts`)*
   * `Audio` *(içine: `BGM`, `SFX`, `Mixers`)*
   * `Data` *(içine: `Balance`, `Products`, `Buildings`, `Parcels`, `StoneShop`, `Boosts`, `Quests`, `IAP`)*
   * `Prefabs` *(içine: `World`, `Buildings`, `Actors`, `UI`)*
   * `Scenes` *(içine: `Dev`)*
   * `Scripts` *(içine: `Core`, `Data`, `Economy`, `Camera`, `Player`, `Workers`, `World`, `Production`, `Commerce`, `Progression`, `Monetization`, `UI`, `Audio`)*

---

## ADIM 5 — CC0 ve `[BLENDER MCP]` Assetlerini Unity'ye Aktarma

### 5.1 Ortak Renk Paleti ve Ana Materyali Kurma
**Material (Materyal)** *(bir 3D modelin rengini, parlaklığını ve yüzey kaplamasını belirleyen boya dosyasıdır)*:

1. `T_FarmPalette_512.png` dosyasını bilgisayarından tutup Unity'deki `Assets/_Project/Art/Palettes/` klasörünün içine sürükleyip bırak.
2. Unity içinde o PNG dosyasına bir kez tıkla → sağdaki **`Inspector`** panelinde:
   * `Texture Type`: **`Default`**
   * `Wrap Mode`: **`Clamp`**
   * `Filter Mode`: **`Point (no filter)`** *(renkler bulanıklaşmasın diye)*
   * `Advanced > Generate Mip Maps`: **İşareti KALDIR**
   * En altta `Compression`: **`None`** → sağ alttaki **`Apply`** butonuna bas!
3. Aynı `Palettes/` klasöründe boş yere sağ tık → **`Create > Material`** → adını **`M_FarmPalette_Lit`** koy.
4. `M_FarmPalette_Lit` seçiliyken sağdaki **Inspector**'da:
   * En üstte `Shader`: **`Universal Render Pipeline > Lit`** olduğundan emin ol.
   * `Surface Inputs > Base Map` yazısının solundaki küçük kare kutuya `T_FarmPalette_512.png` dosyasını sürükleyip bırak.
   * `Smoothness` kaydırıcısını **`0.12`** yap (sıcak, mat low-poly görünüm).
   * En alttaki **`Advanced Options > Enable GPU Instancing`** kutusunu **İŞARETLE** (yüksek FPS için).

### 5.2 3D Bina / Doğa / Araç `.fbx` Dosyası Aktarma
**FBX** *(3D modellerin şeklini ve varsa animasyonlarını taşıyan standart dosya uzantısıdır)*:

1. İndirdiğin CC0 `.zip` dosyasını bilgisayarında aç; içindeki `.fbx` dosyalarını Unity'deki ilgili klasöre (`Assets/_Project/Art/Models/CC0/...` veya `BlenderMCP/`) sürükle.
2. Unity'de o `.fbx` dosyasına bir kez tıkla → sağdaki **Inspector**'da üstte 4 sekme göreceksin (`Model | Rig | Animation | Materials`):
   * **`Model` sekmesi:** `Scale Factor = 1`, `Convert Units = İşaretli`, `Import BlendShapes / Cameras / Lights` = **İşaretsiz**.
   * **`Rig` sekmesi** *(Rig: karakterin hareket etmesini sağlayan kemik iskeleti)*: Bina, ağaç, kaya ve kamyon için `Animation Type = None`.
   * **`Materials` sekmesi:** `Location = Use External Materials (Legacy)` değil **`Use Embedded Materials`** kalsın; alttaki **`On Demand Remap`** listesinde her satırın sağındaki kutuya **`M_FarmPalette_Lit`** (cam parçası varsa `M_EcoGlass_Trans`, güneş paneli varsa `M_SolarPanel_Lit`) sürükle → alttaki **`Apply`** butonuna bas!
   * *(Not: Eğer model sahnede **parlak pembe/mor** görünüyorsa, eski Built-in materyali kalmış demektir; `Materials` sekmesinden `M_FarmPalette_Lit` atayıp `Apply` basınca anında düzelir!)*

### 5.3 Karakter ve Animasyon `.fbx` Aktarma (Ana Çiftçi & Çalışanlar)
1. Quaternius karakter `.fbx` dosyasını seç → Inspector > **`Rig`** sekmesi → `Animation Type`: **`Humanoid`**, `Avatar Definition`: **`Create From This Model`** → **`Apply`**.
2. KayKit animasyon `.fbx` dosyalarını seç → `Rig` sekmesinde yine **`Humanoid`** → **`Apply`**.
3. **`Animation`** sekmesine geç → aşağıda `Clips` listesinden yürüyüş/koşu/bekleme (`Idle`, `Run`, `CarryRun`) klipleri için **`Loop Time`** kutusunu **işaretle** (durmadan tekrar etsin diye); tek seferlik `Harvest`/`Celebrate` için kapalı bırak → **`Apply`**.

### 5.4 Ses (SFX / BGM) ve Font (Türkçe Destekli) Aktarma
1. **Müzik (`BGM_FarmMain.ogg`):** `Audio/BGM/` klasörüne sürükle → tıkla → Inspector'da **`Load Type = Streaming`**, `Compression Format = Vorbis`, `Quality = 70` → **`Apply`**.
2. **Ses Efektleri (SFX):** `Audio/SFX/` klasörüne sürükle → hepsini `Shift` ile seç → Inspector'da **`Force To Mono = İşaretli`**, **`Load Type = Decompress On Load`** → **`Apply`**.
3. **AudioMixer Oluşturma** *(oyuncunun Müzik ve Efekt sesini ayrı ayrı kapatabilmesi için ses mikseri)*:
   * `Assets/_Project/Audio/Mixers/` klasörüne sağ tık → **`Create > Audio > Audio Mixer`** → adı **`MainAudioMixer`**.
   * Çift tıkla → sol `Groups` yanında **`+`** basıp `Master` altına **`BGM`** ve **`SFX`** isimli 2 grup ekle.
4. **CC0 Fontu (`Aileron` & `Vegur`) TextMeshPro'ya Çevirme:**
   * `.otf`/`.ttf` font dosyalarını `Assets/_Project/Art/UI/Fonts/` içine sürükle.
   * Üst menüden **`Window > TextMeshPro > Font Asset Creator`** aç.
   * `Source Font File`: `Aileron-Bold.otf` seç.
   * `Character Set`: **`Custom Characters`** seç ve içine şu Türkçe + standart karakterleri yapıştır:
     `ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789.,!?+-*/%():;'"çÇğĞıİöÖşŞüÜ₺€$ `
   * **`Generate Font Atlas`** tıkla → bitince **`Save`** diyerek `Fonts/` klasörüne `Aileron-Bold SDF` olarak kaydet. Aynı işlemi `Vegur-Bold.otf` için de yapıp `Aileron-Bold SDF` Inspector'ındaki **`Fallback Font Assets`** listesine ekle!

---

## ADIM 6 — Sıcak Gün Işığı, İzometrik Kamera ve URP Kalite Ayarları

1. Üst menüden **`File > New Scene`** → **`Basic (URP)`** seç → **`Create`**.
2. Hemen kaydet: **`File > Save As`** → `Assets/_Project/Scenes/` içine **`FarmMain`** yazıp kaydet.
3. **URP Grafik Ayarını Yapma:**
   * `Project` penceresinde `Assets/Settings/` klasörüne git *(URP şablonu otomatik oluşturur)*.
   * `Mobile_RPAsset` (veya `PC_RPAsset` hangisi aktifse — `Edit > Project Settings > Graphics` üstündeki kutuda yazar) dosyasına tıkla → Inspector'da:
     * `Rendering > SRP Batcher`: **İşaretli**
     * `Quality > HDR`: **Kapalı** | `Anti Aliasing (MSAA)`: **`2x`**
     * `Shadows > Max Distance`: **`55`**, `Cascade Count`: **`2`**
4. **Güneş Işığı (`Directional Light`):**
   * Sol `Hierarchy` panelinde **`Directional Light`** tıkla.
   * Sağ `Inspector > Transform > Rotation`: **`X = 50, Y = -35, Z = 0`**.
   * `Light > Color` kutusuna tıkla, altındaki Hex kutusuna **`FFF4DC`** yaz; `Intensity`: **`1.25`**, `Shadow Type`: **`Soft Shadows`**.
   * Ortam ışığı için üst menüden **`Window > Rendering > Lighting`** → **`Environment`** sekmesi → `Environment Lighting > Source`: **`Gradient`** → Sky `#8FD3FF`, Equator `#FCE8C5`, Ground `#7A9A58`.
5. **Sıcak Renk Filtresi (`Global Volume`):**
   * `Hierarchy` boş alana sağ tık → **`Volume > Global Volume`**.
   * Inspector'da `Profile` yanındaki **`New`** butonuna tıkla.
   * Alttaki **`Add Override`** butonundan sırayla 3 efekt ekle:
     1. `Post-processing > Tonemapping` → `Mode` kutusunu işaretle → **`ACES`** seç.
     2. `Post-processing > Color Adjustments` → `Post Exposure = 0.15`, `Contrast = 6`, `Saturation = 12`.
     3. `Post-processing > Bloom` → `Threshold = 1.15`, `Intensity = 0.25`, `Scatter = 0.55`.
6. **İzometrik Kamera (`Cinemachine 3`):**
   * `Hierarchy`'de **`Main Camera`** seç → Inspector'da:
     * `Projection`: **`Perspective`**, **`Field of View = 25`**
     * `Rendering > Post Processing`: **İŞARETLE!** *(İşaretlemezsen renk/bloom görünmez)*
     * En alttan **`Add Component`** tıkla → `CinemachineBrain` yazıp ekle.
   * `Hierarchy`'de sağ tık → **`Cinemachine > Cinemachine Camera`** → adını **`CM_FollowFarmer`** yap.
   * Inspector'da:
     * `Transform > Rotation`: **`X = 42, Y = 45, Z = 0`**
     * `Position Control`: **`Follow`** → `Follow Offset`: **`X = -16, Y = 22, Z = -16`**, `Position Damping`: **`(1.2, 1.2, 1.2)`**.
     * `Tracking Target` kutusuna Ana Çiftçi oluşturulduğunda onu sürükleyeceksin.

---

## ADIM 7 — Prefab Oluşturma (Tekrar Kullanılabilir Kalıp)

**Prefab** *(Bir binayı, ağacı veya karakteri tüm parçaları ve ayarlarıyla "kalıp" olarak kaydetmektir; kalıbı bir kez değiştirirsen haritadaki tüm kopyaları otomatik güncellenir)*:

1. `Hierarchy`'de boş alana sağ tık → **`Create Empty`** → Inspector en üstteki isim kutusuna **`BLD_Mill_Era1`** yaz → `Transform` sağ üstündeki `⋮` menüsünden **`Reset`** tıkla (konum `0, 0, 0` olur).
2. `Project` penceresinden değirmen `.fbx` dosyasını tutup `Hierarchy`'deki `BLD_Mill_Era1` yazısının tam üstüne bırak (alt nesnesi / *child* olur).
3. Ana obje `BLD_Mill_Era1` seçiliyken sağda **`Add Component`** → `Box Collider` yazıp ekle *(Collider: nesnenin fiziksel duvarını belirler, çiftçi içinden geçemesin diye)*. `Edit Collider` ikonuna basıp yeşil kutuyu binanın tabanına oturt.
4. `BLD_Mill_Era1` objesini `Hierarchy`'den tutup alttaki `Assets/_Project/Prefabs/Buildings/` klasörüne sürükle.
5. `Hierarchy`'de adı **maviye** ve ikonu **mavi küpe** döndüyse Prefab hazırdır!
6. **Kalıbı Düzenleme:** Klasördeki mavi küpe çift tıkla (**Prefab Mode** açılır), düzenle, `Ctrl+S` yap ve `Hierarchy` sol üstündeki `<` geri okuna basarak ana sahneye dön.

---

## ADIM 8 — NavMesh Bake Etme (Çalışanların Yol Bulma Haritası)

**NavMesh** *(Yapay zekâlı çalışanların haritada nereden yürüyebileceğini ve hangi kayanın/binanın etrafından dolaşacağını gösteren mavi haritadır)*:

1. `Hierarchy`'de sağ tık → **`Create Empty`** → adını **`NavMeshSurfaceRoot`** koy (`Reset` yap).
2. Tüm zemin karolarını (ör. `Ground_Parcel01`, `Ground_Parcel02`…) bu `NavMeshSurfaceRoot` objesinin içine alt nesne olarak sürükle *(her zemin nesnesinde `Box Collider` veya `Mesh Collider` olmalıdır)*.
3. `NavMeshSurfaceRoot` seçiliyken Inspector > **`Add Component`** → **`NavMeshSurface`** ekle.
4. `NavMeshSurface` ayarları:
   * `Agent Type`: **`Humanoid`**
   * `Collect Objects`: **`Children`** (sadece kendi altındaki zeminleri tarar)
   * `Use Geometry`: **`Physics Colliders`** (daha hızlı ve temiz)
5. Temizlenecek kayalara, ağaçlara ve binalara **`Add Component > NavMeshObstacle`** ekle → **`Carve`** kutusunu **İŞARETLE** *(Carve: bu engel varken çalışan oradan geçemez; oyuncu kayayı kırdığı an yol otomatik açılır!)*.
6. `NavMeshSurfaceRoot` objesini seçip `NavMeshSurface` altındaki **`Bake`** butonuna bas. Scene penceresinde zeminin üstü **açık mavi** kaplandıysa yol bulma haritası hazırdır! *(Mavi görünmüyorsa Scene penceresinin sağ üstündeki `Gizmos` veya `AI Navigation` göz ikonunun açık olduğundan emin ol.)*
7. Çalışan karakter Prefab'ına **`Add Component > NavMeshAgent`** ekle (`Speed = 3.5`, `Radius = 0.35`, `Stopping Distance = 0.8`).

---

## ADIM 9 — C# Script Oluşturma, `ScriptableObject` ve Inspector'da Bağlama

**C# Script** *(Nesnelere "nasıl hareket edeceğini, ne zaman hasat yapacağını" öğreten kod dosyasıdır)* ve **ScriptableObject** *(Kod açmadan Inspector'dan ürün fiyatı/süresi gibi verileri girdiğin veri kartıdır)*:

1. `Project` penceresinde `Assets/_Project/Scripts/Player/` klasörüne sağ tık → **`Create > MonoBehaviour Script`** → adını **`FarmerController`** yazıp `Enter` bas *(DİKKAT: Dosya adı ile kodun içindeki `public class FarmerController` adı birebir aynı olmalıdır, yoksa Unity scripti nesneye bağlamaz!)*.
2. Dosyaya çift tıkla → Visual Studio / VS Code açılır → kodu yaz → **`Ctrl+S` (Mac: `Cmd+S`)** ile kaydet → Unity'ye dön.
3. Sağ altta dönen küçük çark bitince `Console` penceresinde kırmızı hata olmadığını kontrol et.
4. **Scripti Nesneye Takma:** `Hierarchy`'de `PlayerFarmer` seç → `FarmerController.cs` dosyasını `Project` penceresinden sürükleyip sağdaki `Inspector` boşluğuna bırak.
5. **Kabloları Bağlama (Sürükle-Bırak):** Scriptte `[SerializeField]` ile tanımlı her kutu Inspector'da boş alan olarak görünür (ör. `Joystick: None (FloatingJoystick)`). `Hierarchy`'deki `FloatingJoystick` objesini tutup o boş kutunun üstüne sürükleyip bırakman yeterlidir!
6. **Veri Kartı (`ScriptableObject`) Oluşturma:** `Assets/_Project/Data/Products/` klasörüne sağ tık → **`Create > EcoFarm > Product`** → adını `SO_Prod_Wheat` koy → sağdaki Inspector'da `Base Market Price = 5`, `Base Cycle Seconds = 4` yaz ve `Ctrl+S` ile kaydet.

---

## ADIM 10 — Portrait 9:16 UI Canvas ve Safe Area Kurulumu

**Canvas** *(Ekrandaki tüm buton, para sayacı ve menülerin durduğu 2D arayüz katmanı)* ve **Safe Area** *(Telefonların üst kamera çentiği ile alt kaydırma çubuğu dışında kalan güvenli alan)*:

1. `Hierarchy`'de boş alana sağ tık → **`UI > Canvas`** → adını **`Canvas_HUD`** koy *(Unity otomatik olarak altına bir `EventSystem` de ekler; tıklamaların çalışması için onu asla silme!)*.
2. `Canvas_HUD` seçiliyken sağdaki **Inspector**'da:
   * `Canvas > Render Mode`: **`Screen Space - Overlay`**
   * `Canvas Scaler > UI Scale Mode`: **`Scale With Screen Size`**
   * `Reference Resolution`: **`X = 1080, Y = 1920`**
   * `Screen Match Mode`: **`Match Width Or Height`**, **`Match = 0.5`**
3. `Canvas_HUD` üzerine sağ tık → **`Create Empty`** → adını **`SafeAreaRoot`** yap.
   * Inspector en üstteki **`Rect Transform`** karesine tıkla (sol üstteki hedef simgesi) → **`Alt + Shift`** basılı tutarak en sağ-alttaki **Stretch-Stretch** (dört köşeye yapışık) simgesine tıkla!
   * `Add Component` → **`SafeAreaFitter`** scriptini ekle *(çalıştığında telefonun çentik boyutunu otomatik okuyup arayüzü içeri çeker)*.
4. **Üst HUD ve Alt Sekme Çubuğu:**
   * `SafeAreaRoot` içine sağ tık → **`UI > Panel`** → adı `TopHudBar`. Rect Transform karesinden **`Alt + Shift` + Top-Stretch** seç, `Height = 140`.
   * `SafeAreaRoot` içine sağ tık → **`UI > Panel`** → adı `BottomNavBar`. Rect Transform karesinden **`Alt + Shift` + Bottom-Stretch** seç, `Height = 180`.
5. **9-Slice Yuvarlatılmış Buton (Bozulmadan Uzayan Kenarlar):**
   * `Kenney_UIPack` içindeki yuvarlatılmış bir buton PNG'sine tıkla → Inspector'da `Texture Type = Sprite (2D and UI)` → **`Apply`** → **`Open Sprite Editor`** butonuna bas → yeşil kenar çizgilerini 4 köşenin yuvarlak kısmının hemen içine çek (ör. `L=16, R=16, T=16, B=16`) → sağ üstten **`Apply`**.
   * UI `Image` bileşeninde `Image Type = Sliced` seçtiğinde buton ne kadar uzarsa uzasın köşeleri pürüzsüz kalır!

---

## ADIM 11 — Play Mode ve Gerçek Telefon Simülatörü Testi

1. Ekranın üst ortasındaki **`▶` (Play)** butonuna bas *(Play açıkken editör çubuğu koyulaşır)*.
   * **ALTIN UYARI:** Play Mode açıkken sahnede veya Inspector'da yaptığın TÜM değişiklikler Play'i kapattığında **otomatik silinir!** Kalıcı değişiklik yapmadan önce mutlaka Play'i durdur (`▶` tekrar bas).
2. **Çentikli iPhone/Android Görünüm Testi:**
   * Ortadaki `Game` sekmesinin sol üstünde **`Game ▾`** yazan açılır menüye tıkla ve **`Simulator`** seç.
   * Üst listeden `Apple iPhone 15` ve `Samsung Galaxy S23` seçerek üst para çubuğunun kamera çentiğinin altında kalmadığını ve alt sekmelerin parmakla rahat ulaşıldığını gör.
3. **FPS ve Performans Kontrolü:**
   * `Game` penceresine geri dön → sağ üstündeki **`Stats`** butonuna bas → `Batches ≤ 75`, `SetPass calls ≤ 30`, `Tris ≤ 70k` kontrolünü yap.

---

## ADIM 12 — LevelPlay (Ödüllü Reklam) ve Unity IAP v5 Test Modu

### 12.1 LevelPlay Ödüllü Reklam Testi
1. **Zorunlu Ön Kontrol:** **`File > Build Profiles`** penceresinde aktif platformun **`Android`** veya **`iOS`** olduğunu doğrula *(PC/Mac seçiliyse Editör'de mock reklam penceresi HİÇ açılmaz!)*.
2. Üst menüden **`Ads Mediation > Network Manager`** aç → güncel SDK/adaptörleri kontrol et.
3. Üst menüden **`Assets > Mobile Dependency Resolver > Android Resolver > Force Resolve`** tıkla (Android native kütüphaneleri indirilir; 0 hata ile bitmelidir).
4. `▶ Play` bas → Oyunda "Reklam İzle → 2x" butonuna tıkla → LevelPlay'in test (Mock) reklam penceresi açılır → kapatınca ödülün hesaba eklendiğini `Console` ve HUD'da gör.
5. **Gerçek Telefonda Doğrulama (Test Suite):** Geliştirme build'i alırken `LevelPlayInitializer` içinde `LevelPlay.SetMetaData("is_test_suite", "enable");` (Init öncesi) ve `LevelPlay.LaunchTestSuite();` (Init sonrası) açılır. *(Mağazaya yüklemeden önce bu 2 satır mutlaka silinir!)*

### 12.2 Unity IAP v5 Satın Alma Testi (FakeStore)
1. Unity Editör'de `▶ Play` bastığında `UnityIAPServices.StoreController()` otomatik olarak **FakeStore** (sahte ödeme simülatörü) ile çalışır.
2. Mağaza panelinde `60 Zümrüt` veya `Reklam Kaldırma` butonuna bas → ekranda çıkan gri FakeStore penceresinde **`Buy`** tıkla → Zümrüt bakiyenin anında arttığını gör.
3. Oyunu durdurup tekrar `▶ Play` yap → satın aldığın Zümrüt veya `Remove Ads` hakkının kayıttan eksiksiz geri yüklendiğini doğrula.

---

## ADIM 13 — İlk Android ve iOS Build (Telefona Kurulum)

### Android `.apk` (Test) ve `.aab` (Google Play) Alma
1. **`File > Build Profiles`** aç → **`Scene List`** kutusuna `Project` penceresinden sırayla önce **`Boot.unity`** (Index `0`), sonra **`FarmMain.unity`** (Index `1`) sürükle.
2. **`Edit > Project Settings > Player > Android > Other Settings`** yoluna git:
   * `Override Default Package Name` işaretle → `com.ekibiniz.ecofarmtycoon` yaz.
   * `Minimum API Level`: **`Android 8.0 'Oreo' (API level 26)`**
   * `Target API Level`: **`Automatic (highest installed)`**
   * `Scripting Backend`: **`IL2CPP`** *(C# kodunu telefon işlemcisi için çok hızlı makine koduna çevirir; Google Play zorunludur)*.
   * `Target Architectures`: **`ARM64`** kutusunu işaretle.
3. **`File > Build Profiles > Android`** ekranında:
   * Telefonuna direkt kurup denemek için **`Build App Bundle (Google Play)`** kutusu **KAPALI** olsun → **`Build`** tıkla → `EcoFarmTycoon_v0.1.apk` dosyasını seçtiğin klasöre üret (ilk build 5–10 dk sürer) → `.apk` dosyasını Android telefona atıp kur!
   * Google Play Console'a yüklerken o kutuyu **AÇ** ve `.aab` üret.

### iOS (iPhone / iPad) Build Alma *(Yalnızca Mac + Xcode)*
1. **`File > Build Profiles > iOS > Switch Platform`** tıkla.
2. **`Edit > Project Settings > Player > iOS > Other Settings`**:
   * `Bundle Identifier`: `com.ekibiniz.ecofarmtycoon`
   * `Target minimum iOS Version`: **`14.5`**
   * `Signing Team ID`: Apple Developer hesabındaki Team ID'yi gir.
3. **`Build`** tıkla → üretilen klasörde **`Unity-iPhone.xcworkspace`** dosyasını *(DİKKAT: `.xcodeproj` DEĞİL, `.xcworkspace`!)* çift tıklayıp **Xcode** ile aç → USB ile bağlı iPhone'u üstten seçip **`▶` (Run)** butonuna bas!

---

## BÖLÜM 14 — En Sık Yapılan 10 Acemi Hatası ve 10 Saniyede Çözümü

| # | Yaşadığın Sorun | Sebebi | 10 Saniyede Kesin Çözüm |
|---|---|---|---|
| 1 | **3D modelim parlak PEMBE / MOR görünüyor** | Model eski Built-in materyal ile gelmiştir | `.fbx` tıkla → Inspector `Materials` → `M_FarmPalette_Lit` sürükle → `Apply` bas |
| 2 | **Play'de ayarladığım her şey kayboldu!** | Play Mode açıkken düzenleme yaptın | Play'i durdur (`▶`), değişikliği Play kapalıyken yapıp `Ctrl+S` bas |
| 3 | **Scripti nesneye sürükleyince "Can't add script" diyor** | Dosya adı ile kod içindeki `class` adı farklı veya Console'da kırmızı hata var | `Console` sekmesindeki kırmızı hatayı çöz; dosya adıyla `class Adı`nı eşitle |
| 4 | **Canvas Scene penceresinde devasa görünüyor!** | 1 UI pikseli = 1 metre görünür, normaldir! | UI düzenlerken `Hierarchy`'de `Canvas_HUD` seç + `F` bas + üstten **`2D`** butonunu aç |
| 5 | **Butona basıyorum ama hiç tıklanmıyor** | Sahnede `EventSystem` silinmiş veya başka şeffaf bir Image önünü kapatıyor | `Hierarchy`'de `EventSystem` yoksa `UI > Event System` ekle; üstteki süs görsellerinde `Raycast Target` kapat |
| 6 | **Çalışan karakterim yürümüyor / donuyor** | `NavMesh` Bake edilmemiş veya karakter NavMesh dışında doğmuş | `NavMeshSurfaceRoot > Bake` bas; mavi alanın üzerinde durduğundan emin ol |
| 7 | **LevelPlay mock reklamı Editör'de hiç açılmıyor** | Build hedefi hâlâ Windows/Mac (Standalone) | `File > Build Profiles > Android > Switch Platform` yap |
| 8 | **Git'ten proje çekince her yer "Missing Script" oldu** | Biri `.meta` dosyasını commit etmeden göndermiş | Her zaman `Force Text` + `Visible Meta Files` açık tut ve `.meta` dosyalarını asla silme |
| 9 | **Modelim haritada dev gibi veya mikroskobik geldi** | Blender/CC0 ölçeği farklı | `.fbx` seç → `Model > Scale Factor` ayarını düzelt → `Apply` (Transform Scale ile oynama!) |
| 10 | **Sahnemdeki objeleri kaybettim, ekranda boş gökyüzü var** | Kamerayla çok uzağa uçtun | `Hierarchy`'de `FarmMain` zeminine tıkla, fareyi Scene üstüne getirip **`F`** tuşuna bas! |
