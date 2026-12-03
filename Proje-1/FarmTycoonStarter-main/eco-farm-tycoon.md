# Eco Farm Tycoon — 3D İzometrik Mobil Idle Tycoon Master Planı

> **Durum:** PLANLAMA AŞAMASI (Henüz kod yazılmadı)
> **Proje Tipi:** `MOBILE` (iOS & Android — Dikey / Portrait 9:16 — Unity URP 3D)
> **Hedef:** Başlangıçta joystick ile doğrudan kontrol edilen sıcak bir klasik 3D çiftlikten, çalışanlar ve otomasyonla **Modern Ekolojik Çiftliğe** evrilen uzun soluklu bir **3D İzometrik Mobil Idle Tycoon**.

---

## 1. Overview (Özet & Karar Özeti)

Bu plan, önceki 2D izometrik tasarım fikrini tüm kritik kararları netleştirerek **Unity (URP 3D) Dikey Mobil 3D İzometrik** bir oyuna dönüştürür.

| Karar Alanı | Onaylanan Yön |
|---|---|
| **Boyut & Kamera** | **3D İzometrik** (Dar FOV perspektif veya ortografik izometrik kamera, 35°–45° eğim) |
| **Platform & Yön** | **Unity (URP 3D)** — Mobil **Dikey (Portrait)**, tek elle oynanabilir UI & alt çekmece panelleri |
| **3D Sanat Tarzı** | **Stylized Low/Mid-Poly Sıcak Diorama** — Ortak Palette/Gradient Atlas + cam sera & güneş paneli parlaklık aksanları |
| **Asset Üretim Hattı** | **%100 CC0 Asset Politikası + Blender MCP** — Tüm 3D, UI, ikon, SFX ve müzik assetleri kesinlikle **CC0** (ticari kullanıma serbest, atıf gerektirmez); CC0 paketlerde eksik kalan özel Klasik→Eko 3D binalar/kamyonlar **Blender MCP** ile üretilip ortak palete bağlanır |
| **Ekip & Rehberlik** | **3 Kişilik Ekip Görev Paylaşımı** (çakışmasız paralel çalışma) + **Unity'yi Hiç Bilmeyenler İçin Sıfırdan Adım Adım Rehber** |
| **Kontrol & Otomasyon** | Başlangıçta **floating joystick ile Ana Çiftçi kontrolü** (hasat/taşıma/keşif); ilerledikçe **Çiftçi Çalışanlar & modern sistemlerle kademeli otomasyon** |
| **Keşif & Taş Kaynağı** | Parseller **Para** ile açılır + içindeki engeller temizlenir + haritada keşfedilen **Taş Ocağı / Mineral Noktasından** ölçülü hızda **Taş** toplanır |
| **Satış & Lojistik** | **Pazar Alanı** (esnek, hızlı 1x satış) + **Çiftlik PC & 3D Kamyon** (+%40–60 kâr & ana XP) |
| **Çevrimdışı Kazanç** | Çalışanlar ambar dolana kadar ürün üretir; ambar dolarsa taşan üretim **%40 toptancı oranıyla** pasif nakit olarak dönüşte toplanır |
| **Zümrüt Boost Paketleri** | **5 dk / 10 dk / 30 dk süreli** `2x Hız` ve `2x Kazanç` paketleri + `Anlık Para` (satın alındığı an başlar, süre üst üste eklenebilir) |
| **Evrim & MVP Ürünleri** | **3 Evrim Çağı** (`Klasik → Yarı-Modern → Ekolojik Modern`), MVP'de yalnızca **Tarım** (`Buğday → Un → Ekmek`) ve **Sera** (`Sera Ürünü → Organik İşlenmiş Ürün`) |
| **Monetizasyon & Save** | MVP'de **Ödüllü Reklamlar** (`Unity LevelPlay`) + **Temel IAP** (`Unity IAP`: Zümrüt paketleri, Reklam Kaldırma) + şifreli lokal `JSON` kayıt |
| **UI & Ses** | Sıcak yuvarlatılmış mobil Tycoon UI (`uGUI` + `TextMeshPro` + 3D render/AI ikonlar) + CC0/hafif SFX & akustik müzik |

---

## 2. Revize Edilmiş Yeni Master Prompt (Otonom AI + %100 CC0 + Blender MCP + 3 Kişilik Ekip + Sıfırdan Unity Rehberi)

Aşağıdaki metin, başka bir yapay zekâya veya doğrudan geliştirme oturumuna verdiğinizde **tüm aşamalara kendisi karar veren, %100 CC0 assetleri araştırıp seçen, eksikleri Blender MCP ile üretecek şekilde planlayan, Unity'yi hiç bilmeyen birine adım adım anlatan ve 3 kişiye net görev paylaşımı yapan** nihai Master Prompt'tur:

> **ROLÜN VE KARAR ALMA KURALIN:**
> Sen bu projenin **Baş Oyun Yönetmeni, Kıdemli Unity Mimarı, Asset Koordinatörü ve 3 Kişilik Ekip Liderisin**. Aşağıdaki oyun kurgusunda **hiçbir aşamayı ucu açık, muğlak veya "sonra karar verilir" bırakma**. "İsterseniz A veya B seçebilirsiniz" demek yerine her aşama için **en doğru tek kararı kendin ver**, kısa gerekçesini yaz ve doğrudan uygulanabilir hale getir.
>
> ---
>
> ### OYUN VİZYONU VE SABİT ÇEKİRDEK KURGU
> Klondike Adventures'ın renkli, sıcak ve keşif odaklı çiftlik atmosferinden ilham alan; başlangıçtaki klasik bir çiftlikten oyuncu ilerledikçe modern ve ekolojik bir çiftliğe (cam seralar, dikey tarım kuleleri, güneş panelleri, akıllı sulama ve otomasyon sistemleri) dönüşen, **Unity (URP 3D)** üzerinde **Mobil Dikey (Portrait 9:16)** formatta çalışan uzun soluklu bir **3D İzometrik Idle Tycoon** oyunu geliştiriyoruz.
>
> **1. 3D İzometrik Görsel Stil, Harita Keşfi ve 3 Evrim Çağı:**
> - Oyun 2D değil, **Stylized Low/Mid-Poly Sıcak Diorama** sanat yönünde **3D İzometrik** olarak kurulacak; mobil 60 FPS hedefi için ortak renk paleti dokusu (Palette/Gradient Atlas) kullanılacak, modern çağda cam seralar ve güneş panelleri için hafif yansıma/parlaklık aksanları ve rüzgârda sallanan ekin shader'ı eklenecektir.
> - Dikey (Portrait) mobil ekranda tek elle rahat yönetim sağlanacak; varsayılan kamera Ana Çiftçi'yi izometrik açıyla yumuşakça takip ederken oyuncu istediğinde serbest harita kaydırma/yakınlaştırma (pan/zoom) ile parselleri inceleyebilecektir.
> - Başlangıçtaki ana çiftlik alanından başlayarak **Para** ile yeni parseller/bölgeler açılacak, doğal engeller (3D ağaçlar, kayalar, çalılıklar) temizlendikçe yeni tarım/sera alanları ve özel **Taş Ocağı / Mineral Noktaları** ortaya çıkacaktır.
> - Evrim **3 ana çağ** üzerinden görsel ve işlevsel olarak ilerleyecektir: **Çağ 1: Klasik Çiftlik → Çağ 2: Yarı-Modern Çiftlik → Çağ 3: Ekolojik Modern Çiftlik**.
> - İlk oynanabilir sürümde (MVP) yalnızca **Tarım** (`Buğday → Un → Ekmek`) ve **Sera** (`Organik Sera Ürünü → Organik İşlenmiş Ürün/İçecek`) zincirleri bulunacak; veri-odaklı (`ScriptableObject`) mimari sayesinde sonraki zincirler kolayca eklenebilecektir.
>
> **2. Tempo, Orantılı İlerleme ve Sade Sistem Mimarisi:**
> - Oyun kısa sürede tükenen değil, uzun vadeli ve kalıcı ilerleme sunan bir yapıda olacaktır.
> - Tüm sistemler (parsel açma, bina/tarla/sera, çalışan ve kamyon yükseltmeleri, satış/teslimat gelirleri, seviye ödülleri, Zümrüt boost paketleri, Taş Mağazası, Rebirth çarpanları, ödüllü reklamlar ve IAP) tek bir merkezi matematiksel ölçekle orantılı ilerleyecek; hiçbir sistem ekonomiyi kırmayacaktır.
> - Karmaşık hastalık, zararlı veya mikro tüketim sayaçları (su, gübre, yakıt, enerji barı vb.) eklenmeden akıcı, sade ve okunabilir bir deneyim korunacaktır.
>
> **3. Kontrol Edilebilir Ana Çiftçi ve Kademeli Otomasyon (Çiftçi Çalışanlar):**
> - Başlangıçta oyuncu tek başparmak **floating joystick** ile **Ana Çiftçi**'yi 3D haritada doğrudan kontrol ederek olgun ekinleri biçecek, sırtında/kucağında taşıyarak değirmen, fırın, sera atölyesi ve ambara götürecek, engelleri temizleyip yeni parselleri açacaktır.
> - İlerledikçe işe alınan **Çiftçi Çalışanlar** (NavMesh ile haritada hararetli şekilde koşturan 3D karakterler) hasat, taşıma, üretim besleme ve taş ocağı toplama görevlerini kademeli olarak **otonom** hale getirecektir. Ana Çiftçi her aşamada kontrol edilebilir kalacak ve hız/hasat bonusuyla aktif katkı verecektir.
> - Çalışan sayısı, koşu hızı, hasat hızı ve taşıma kapasitesi ekonomiyle orantılı şekilde yükseltilecektir.
>
> **4. Manuel Satış (Pazar Alanı) ve Çiftlik PC'si + 3D Kamyon Lojistiği:**
> - Hasat edilen ve işlenen ürünler anında paraya dönüşmeyip **Ambar/Silo**da birikecektir.
> - **Pazar Alanı (Yol Kenarı Tezgâhı → Eko-Pazar):** Oyuncu Pazar'a yaklaştığında veya dokunduğunda açılan alt panelden elindeki ürünleri istediği miktarda satışa koyacak ve kısa sürede biriken nakdi kendisi toplayacaktır (esnek, hızlı likidite, 1x standart fiyat).
> - **Çiftlik PC'si (Sipariş Terminali) & 3D Nakliye Kamyonu:** Oyuncu PC'den müşterilerin paket siparişlerini onaylayacak; 3D animasyonlu kamyon yoldan yükleme alanına gelecek, ürünler yüklenip kamyon yola çıktığında Pazar'a göre **+%40–60 daha yüksek toplu Para ve ana XP** kazandıracaktır.
> - Kamyonun kapasitesi, geliş-gidiş hızı ve teslimat kazancı kademeli geliştirilecek; çağ atladıkça kamyon ve yükleme alanı 3D olarak modernleşecektir (eski kamyonet → nakliye kamyonu → elektrikli eko-kamyon).
>
> **5. Kaynaklar, Taş Ocağı, Süreli Zümrüt Boost Paketleri ve Seviye Ödülleri:**
> - **Para:** Pazar satışları, PC/kamyon siparişleri, görevler ve seviye atlamalardan kazanılan ana kaynak.
> - **Zümrüt:** Seviye atlamalar, kilometre taşı görevleri, ödüllü reklamlar ve temel IAP paketleriyle ölçülü kazanılan nadir kaynak. Zümrüt ile **5 dk / 10 dk / 30 dk süreli "2x Hız"** ve **"2x Para/Kazanç"** boost paketleri ile **Anlık Para** paketleri satın alınabilecektir (alındığı an devreye girer, üst üste alınırsa süresi eklenir).
> - **Taş:** Haritada yeni parsellerle keşfedilen **Taş Ocağı / Mineral Noktasından** ölçülü hızda toplanan (ve görev/kaya temizlemeyle desteklenen), yalnızca Özel Mağaza'da kullanılan stratejik kaynak.
> - **Seviye Ödülleri:** Seviye arttıkça mevcut ekonomik ölçekle uyumlu, abartısız Para ve ölçülü Zümrüt ödülü verilecektir.
>
> **6. Döngüsel Olmayan Özel Taş Mağazası ve Zorlayıcı Rebirth Sistemi:**
> - **Özel Taş Mağazası:** Tekrarlanan sınırsız yükseltmeler yerine, Taş ile bir kez satın alınan ve kalıcı etki/modernleşme sağlayan tek seferlik özel öğelerden oluşacaktır.
> - **Rebirth (Prestij):** Uzun vadeli emek gerektiren, her Rebirth'te hedef eşiği üstel artan ve sıfırlama sonrasında güçlü kalıcı kazanç/hız çarpanı kazandıran sistemdir. Zümrüt, Özel Taş Mağazası kazanımları ve kalıcı IAP hakları Rebirth sonrası korunacaktır.
>
> **7. Atmosfer, Kısa Görevler, "Juice", Çevrimdışı Kazanç ve Mobil Monetizasyon:**
> - Rüzgârda sallanan 3D buğday başakları, yumuşak gündüz ışık/gölge akışı, parlayan cam seralar ve güneş panelleri, ürün toplama/satış/kamyon/seviye atlama anlarında dokunsal SFX, 3D parçacıklar ve animasyon geri bildirimleri ("juice") ile sıcak yuvarlatılmış mobil Tycoon UI (uGUI) tasarlanacaktır.
> - **Kayıpsız Çevrimdışı Kazanç:** Oyuncu kapalıyken çalışanlar ambar dolana kadar ürün üretir; ambar dolduğunda taşan üretim boşa gitmeyip **%40 toptancı oranıyla** pasif nakit olarak birikir ve dönüş ekranında tek tıkla (veya **Ödüllü Reklamla 2x**) toplanır.
> - **MVP Monetizasyonu:** Oyuncu deneyimini bozmayan **Ödüllü Reklamlar** (Unity LevelPlay — 2x çevrimdışı kazanç, ücretsiz 5 dk boost, ek sipariş yenileme/kamyon hızlandırma) ve **Temel IAP** (Unity IAP — Zümrüt paketleri ve Reklam Kaldırma) doğrudan entegre edilecektir.
>
> ---
>
> ### ZORUNLU ASSET POLİTİKASI (%100 CC0 + BLENDER MCP)
> - Oyunda kullanılacak **TÜM harici assetleri (3D modeller, karakterler, UI öğeleri, ikonlar, fontlar, SFX ses efektleri ve arka plan müziği) kendin araştırıp seçeceksin**.
> - **Kesin Lisans Kuralı:** Harici tüm assetler **%100 CC0 (Public Domain — ticari kullanıma serbest, atıf bile gerektirmeyen)** olmak zorundadır (ör. Kenney, Quaternius, KayKit CC0, Poly Pizza CC0, OpenGameArt CC0, Freesound CC0, Poly Haven CC0 vb.). Lisansı CC0 olmayan (CC-BY, ücretli, ticari kısıtlı vb.) hiçbir paketi seçme.
> - Seçtiğin her asseti şu tabloyla ver: **Asset Adı | Kullanım Yeri (Çağ/Sistem) | Kaynak / Paket Adı & Linki | Lisans (`CC0`) | Unity Klasör Yolu**.
> - **Blender MCP Kuralı:** Hazır CC0 paketlerde birebir bulunmayan veya oyuna kimliğini veren özel 3D modeller (ör. Çağ 2/3 Cam Sera, Dikey Tarım Kulesi, Güneş Panelli Eko-Silo, Çiftlik PC Terminali, Elektrikli Eko-Kamyon, Eko-Mineral İstasyonu ve seçilen CC0 modellerin tek ortak Palette Atlas'a uyarlanması) için **`[BLENDER MCP]`** etiketi koy. Her `[BLENDER MCP]` modeli için Blender MCP ile doğrudan ürettirebileceğimiz teknik kartı yaz (metre cinsinden ölçü, pivot konumu, üçgen/poligon sınırı, ortak materyal/palet kuralı, `.fbx`/`.glb` export ayarları ve Blender MCP üretim promptu/komut özeti).
>
> ---
>
> ### SENDEN İSTEDİĞİM 4 KESİN ÇIKTI
>
> **Çıktı 1 — Kesin Kararlar, Mimari ve Ekonomi Tasarımı:**
> - Unity sürümü, URP ayarları, sahne yapısı, klasör düzeni, ScriptableObject veri şemaları, 3 Çağ görsel/işlevsel evrim kuralları, tüm orantılı ekonomi/seviye/boost/taş mağazası/rebirth/çevrimdışı/monetizasyon formülleri ve Portrait mobil ekran akışının kesin kararlarını çıkar.
>
> **Çıktı 2 — %100 CC0 Asset Manifesti + `[BLENDER MCP]` Üretim Kartları:**
> - 3D çevre/doğa/bina/karakter, UI seti & ikonlar, fontlar, SFX ses efektleri ve arka plan müziği için somut, gerçek **CC0** paketleri/kaynakları kendin bulup listele; eksik/özel 3D modeller için `[BLENDER MCP]` üretim kartlarını eksiksiz hazırla.
>
> **Çıktı 3 — Unity'yi Hiç Bilmeyen Biri İçin Sıfırdan Adım Adım Rehber:**
> - Unity'yi hayatında ilk kez açacak birinin tek başına uygulayabileceği sadelikte baştan sona kılavuz yaz: Unity Hub & doğru sürüm/Android-iOS modül kurulumu → URP 3D proje açma → Package Manager'dan paket kurma → klasör oluşturma → CC0 ve Blender MCP `.fbx`/`.glb` assetlerini Unity'ye aktarma (scale, materyal, rig ayarları) → izometrik kamera ve gün ışığı kurma → Prefab oluşturma → NavMesh Bake etme → C# script açıp Inspector'da sürükle-bırak bağlama → Portrait UI Canvas & Safe Area ayarlama → Play Mode testi → LevelPlay & IAP test modu → ilk Android/iOS build alma.
> - Menü yollarını açık yaz (`Window > Package Manager > ...`) ve geçen her teknik terimi (Prefab, NavMesh, ScriptableObject, URP vb.) ilk geçtiği yerde 1 kısa cümleyle sade Türkçeyle açıkla.
>
> **Çıktı 4 — 3 Kişilik Ekip İçin Çakışmasız Görev Paylaşımı & Sprint Planı:**
> - İşi **3 kişiye** net rollerle böl (**Kişi 1: 3D Dünya, Sahne, CC0 & Blender MCP Assetler, Kamera/Işık/Ses** | **Kişi 2: Oynanış, Ana Çiftçi Joystick, Çalışan AI/NavMesh, Tarım/Sera, Parsel/Taş Ocağı & 3D Kamyon** | **Kişi 3: Ekonomi/Veri, Tüm Portrait UI/Paneller, Pazar/PC Arayüzü, Save/Çevrimdışı, Görevler, Rebirth & LevelPlay/IAP**).
> - Her faz/hafta için 3 kişinin **tam olarak hangi klasör/prefab/script üzerinde çalışacağını**, Git ve Unity sahne çakışması (merge conflict) yaşamadan paralel ilerleme kurallarını (ör. tek ana sahneyi kimin düzenleyeceği, diğerlerinin kendi Prefab/Test sahnesinde çalışması), **devir-teslim bağımlılıklarını** ve faz sonu ortak test kontrol listesini çıkar.

---

## 3. Project Type & Success Criteria

- **Project Type:** `MOBILE` (Unity 6 URP 3D — iOS & Android — Portrait 9:16)

### Ölçülebilir Başarı Kriterleri (MVP Definition of Done)
1. **Performans:** Orta segment mobil cihaz profilinde (ve Unity Profiler'da) **60 FPS**, aktif sahnede **≤ 80 Draw Call (SetPass ≤ 35)**, toplam görünür üçgen sayısı **≤ 60k–90k tris**, GC spike = 0 (havuzlama/object pooling ile).
2. **İlk 5 Dakika Akışı (FTUE):** Oyuncu oyunu açtığı ilk 30 saniyede joystick ile Ana Çiftçi'yi yürütüp buğday biçebilir, ambara koyabilir, Pazar'dan satabilir ve ilk çalışanını/parselini açabilir.
3. **Tam Oynanabilir Döngü:** Tarım (`Buğday → Un → Ekmek`) + Sera (`Sera Ürünü → Organik İçecek`), 3 Çağ görsel dönüşümü (Prefab-Swap), Taş Ocağı, Pazar + PC/3D Kamyon, 5/10/30 dk Zümrüt Boostları, Tek Seferlik Taş Mağazası, Rebirth ve Çevrimdışı Kazanç uçtan uca hatasız çalışır.
4. **Kayıt Güvenilirliği:** Oyun kapatılıp açıldığında tüm parsel, bina, çağ, envanter, aktif boost süreleri, görevler, Taş Mağazası ve Rebirth çarpanları kayıpsız geri yüklenir; çevrimdışı süre doğru hesaplanır.
5. **Monetizasyon Doğrulaması:** Unity LevelPlay (Rewarded Ads) ve Unity IAP (Zümrüt paketleri + Remove Ads) Editor mock modunda ve cihaz test/sandbox ortamında hatasız tetiklenir.

---

## 4. Tech Stack & Unity Paketleri

| Katman | Teknoloji / Paket | Gerekçe |
|---|---|---|
| **Oyun Motoru** | **Unity 6 (LTS) — URP 3D** (`com.unity.render-pipelines.universal`) | Mobil SRP Batcher performansı, Shader Graph (rüzgâr/cam/güneş paneli) ve hafif URP post-processing |
| **Programlama** | **C#** (Veri-odaklı `ScriptableObject` + Olay tabanlı mimari) | Yeni ürün/çağ/görev eklemek için sıfır kod değişikliği |
| **Girdi (Input)** | **Unity Input System** (`com.unity.inputsystem`) | Dokunmatik floating joystick + çift parmak pinch zoom + harita pan desteği |
| **Kamera** | **Cinemachine 3** (`com.unity.cinemachine`) | Ana Çiftçi yumuşak izometrik takip ↔ serbest Harita Modu geçişi |
| **Navigasyon (AI)** | **AI Navigation / NavMesh** (`com.unity.ai.navigation`) | Parsel açıldıkça dinamik NavMesh güncellemesi (`NavMeshSurface`) ile 3D çalışan yol bulma |
| **UI Sistemi** | **uGUI + TextMeshPro** (`com.unity.ugui`, `com.unity.textmeshpro`) | Mobil dikey alt-çekmece (bottom-sheet) animasyonları, floating text juice ve güvenli ekran alanı (Safe Area) uyumu |
| **Animasyon & Juice** | **DOTween / PrimeTween** (veya hafif özel Tween yardımcısı) | Bina yükselme, çağ dönüşümü pop-efekti, ürün uçuşu, UI zıplama hissiyatı |
| **3D Modelleme** | **Blender MCP + AI 3D + CC0 + Mixamo** | Ortak Palette Atlas üzerinden tutarlı low/mid-poly diorama modelleri |
| **Reklamlar** | **Unity LevelPlay / Ads Mediation** (`com.unity.services.levelplay`) | Ödüllü reklamlar (2x offline, boost, Zümrüt), gizlilik/ATT/GDPR uyumu |
| **Uygulama İçi Satın Alma** | **Unity IAP v5** (`com.unity.purchasing`, `StoreController`) | Zümrüt paketleri & Reklam Kaldırma, yerel/platform doğrulama |
| **Kayıt Sistemi** | Lokal `JSON` (`Application.persistentDataPath` + atomic write + backup + checksum) | Çevrimdışı güvenilirlik ve bozulma koruması |

---

## 5. 3D Görsel Stil, Bütçe ve Tam Asset Manifesti

### 5.1 Görsel Kurallar & Performans Bütçesi
- **Renk Paleti (Warm Eco Palette Atlas — 256×256 veya 512×512 PNG):**
  - *Çağ 1 (Klasik):* Sıcak toprak kahveleri, altın buğday sarısı, doğal çam yeşili, kiremit kırmızı/turuncu, ahşap beji.
  - *Çağ 2 (Yarı-Modern):* Temiz galvaniz gri, krem-beyaz cepheler, canlı yaprak yeşili, turkuaz cam aksanları.
  - *Çağ 3 (Ekolojik Modern):* Parlak kırık beyaz kompozit, zümrüt/nane yeşili, fotovoltaik koyu lacivert-mavi güneş panelleri, yarı saydam parlak sera camı, sıcak bambu-ahşap detaylar.
  - *(Kural: Aşırı neon/mor/soğuk siberpunk tonlar kullanılmayacak; her çağda güneşli, ferah, Klondike sıcaklığı korunacak.)*
- **Materyal Disiplini (SRP Batcher):**
  - `M_FarmPalette_Lit` (Tüm opak low-poly bina/prop/karakterler — 1 ortak materyal!)
  - `M_CropWind_Lit` (Shader Graph — vertex rüzgâr sallanması, GPU Instancing açık)
  - `M_EcoGlass_Trans` (Cam seralar & modern pencereler — hafif Fresnel parlaklığı)
  - `M_SolarPanel_Lit` (Güneş panelleri — hafif specular güneş yansıması)
  - `M_Water_Stylized` (Akıllı sulama & kenar dere/su dekoru)
- **Poligon Bütçeleri (Üçgen / Tris):**
  - Ana Çiftçi / Çalışan karakteri: `1.200 – 2.200 tris`
  - Tekil Bina (Değirmen, Fırın, Ambar, Sera): `800 – 2.500 tris`
  - Nakliye Kamyonu: `1.500 – 3.000 tris`
  - Ekin öbeği / Çevre ağacı / Kaya: `150 – 500 tris`

### 5.2 3D Bina & Yapı Asset Listesi (3 Evrim Çağı — Prefab Swap)

| Yapı ID | Çağ 1 (Klasik) | Çağ 2 (Yarı-Modern) | Çağ 3 (Ekolojik Modern) | Üretim Kaynağı |
|---|---|---|---|---|
| `BLD_Farmhouse` | Ahşap çiftlik evi | Verandalı modern ev | Güneş panelli eko-villa | Blender / AI 3D |
| `BLD_BarnSilo` | Kırmızı ahşap ambar | Metal tahıl silosu | Güneş panelli akıllı eko-silo | Blender / AI 3D |
| `BLD_CropPlot` | Sürülmüş toprak tarla | Damla sulamalı çerçeveli tarla | Akıllı sensörlü hidro-tarla | Blender (Modüler) |
| `BLD_Mill` | Ahşap yel değirmeni (dönen kanat) | Elektrikli un değirmeni | Sessiz eko-tahıl işleme ünitesi | Blender / AI 3D |
| `BLD_Bakery` | Taş/tuğla köy fırını (dumanlı) | Modern fırın/pastane | Cam cepheli eko-gıda fırını | Blender / AI 3D |
| `BLD_Greenhouse` | Küçük ahşap/naylon fide serası | Alüminyum cam sera | Dikey tarım kuleli kubbe cam sera | Blender / AI 3D |
| `BLD_JuiceWorkshop` | Ahşap meyve presi tezgâhı | Modern sıkım/paketleme atölyesi | Otomatik organik eko-atölye | Blender / AI 3D |
| `BLD_Market` | Yol kenarı ahşap tente tezgâh | Cam vitrinli çiftlik pazarı | Güneş panelli Eko-Pazar pavyonu | Blender / AI 3D |
| `BLD_FarmPC` | Eski masaüstü bilgisayar kulübesi | Modern lojistik ofis terminali | Holografik/dokunmatik Akıllı Eko-Terminal | Blender / AI 3D |
| `BLD_LoadingDock` | Toprak/ahşap yükleme rampası | Beton lojistik platform | Şarj istasyonlu eko-lojistik alanı | Blender (Modüler) |
| `BLD_StoneQuarry` | Klasik kazma/vagonlu taş ocağı | Mekanize taş kırıcı ünite | Güneş enerjili Eko-Mineral İstasyonu | Blender / AI 3D |

### 5.3 Karakterler, Araçlar, Ürünler ve Çevre Assetleri

| Kategori | Assetler | Kaynak & Pipeline |
|---|---|---|
| **Karakterler** | 1 Ana Çiftçi (şapkalı, sıcak kıyafetli) + 2–3 renk varyasyonlu Çiftçi Çalışan (Çağ 3'te şık eko-yelek aksanı) | CC0 Stylized Humanoid (KayKit / Quaternius) + **Mixamo** animasyonları (`Idle`, `Run`, `CarryRun`, `Harvest/Chop`, `Celebrate`) |
| **Araçlar (3 Çağ)** | `VEH_Truck_Era1` (eski pikap/kamyonet), `VEH_Truck_Era2` (kasalı nakliye kamyonu), `VEH_Truck_Era3` (beyaz-yeşil elektrikli eko-kamyon) | Blender / AI 3D (ortak palet, dönen tekerlekler, kasa doluluk göstergesi) |
| **Bitkiler & Ürün Propları (Stack)** | Buğday (3 büyüme aşaması: filiz → yeşil → altın başak), Sera Bitkisi (Domates/Çilek — 3 aşama); 3D taşınabilir paketler: Buğday destesi, Un çuvalı, Ekmek sepeti, Sera kasası, Organik içecek şişesi, Taş bloğu | Blender (düşük poli, instancing uyumlu) |
| **Çevre & Engeller** | Modüler zemin karoları (çim, toprak yol → taş yol → güneş panelli eko yol), çitler, 3 tip ağaç, 2 tip çalılık, 3 tip kırılabilir kaya/taş yığını, dekoratif çiçek/güneş paneli direkleri | CC0 Nature Kit (Kenney / Quaternius) + ortak `M_FarmPalette_Lit` materyaline yeniden eşleme |
| **VFX / Shader** | Rüzgârda buğday sallanma shader'ı, hasat yaprak/başak parçacıkları, kaya kırılma tozu, para/zümrüt/taş uçuş parçacıkları, çağ atlama ışıltı patlaması, kamyon egzoz/eko-parıltı izi | Unity URP Shader Graph + Particle System (havuzlanmış) |

### 5.4 UI & Ses Asset Manifesti

| Kategori | İçerik | Kaynak & Stil |
|---|---|---|
| **UI Arayüz Seti** | Sıcak yuvarlatılmış butonlar, krem/parşömen & eko-yeşil kartlar, progress barlar, kilit/bildirim rozetleri, joystick halkası, alt navigasyon sekmeleri | Özel 9-slice vektör/PNG UI seti (Sıcak ahşap/krem → modern temiz vurgular; mor/siberpunk yok) |
| **Ürün & Kaynak İkonları** | Para, Zümrüt, Taş, XP, Buğday, Un, Ekmek, Sera Meyvesi, Organik İçecek, 2x Hız, 2x Kazanç, Kamyon, Çalışan, Rebirth ikonu (16–20 ikon) | 3D modellerin Unity/Blender izometrik render'ı veya tutarlı AI Stylized ikon üretimi (256×256 PNG, Sprite Atlas) |
| **SFX (Ses Efektleri)** | Ekin biçme (hışırtı + yumuşak pop), ürün bırakma/alma, kaya kırma, parsel açılma fanfarı, pazar kasa sesi, PC tık/onay, kamyon motor/korna (Era 3'te yumuşak elektrikli vınlama), yükseltme, seviye atlama, Rebirth | CC0 SFX kütüphaneleri (Kenney Audio / Freesound CC0) + AudioMixer grupları (`Master`, `BGM`, `SFX`) + tek tık Sessiz |
| **Müzik (BGM)** | 1 sıcak, rahatlatıcı, döngüsel akustik gitar/ukulele çiftlik melodisi (mobilde düşük bellek, `Streaming` load type) | CC0 / Telifsiz sıcak akustik döngü |

---

## 6. Ekonomi, Orantılı Formüller & Sistem Dengesi

> **Temel Kural:** Tüm maliyetler ve kazançlar tek bir **Ekonomi Ölçek Çarpanı** (`EraMultiplier` × `RebirthMultiplier` × `ActiveBoosts`) etrafında bağlanır. Böylece 1. dakikada da 20. saatte de aynı "sweet spot" temposu korunur.

### 6.1 Ürün Değerleri ve Üretim Zinciri (MVP: Tarım + Sera)
| Zincir | Ürün | Temel Süre | Temel Pazar Fiyatı (`P_base`) | PC/Kamyon Değeri (`1.45x`) |
|---|---|---|---|---|
| **Tarım (Başlangıç)** | Buğday (Hammadde) | 4 sn / öbek | `5` Para | `~7.2` Para + XP |
| **Tarım (İşleme 1)** | Un (`2 Buğday → 1 Un`) | 6 sn | `18` Para | `~26` Para + XP |
| **Tarım (İşleme 2)** | Ekmek (`2 Un → 1 Ekmek`) | 10 sn | `52` Para | `~75` Para + XP |
| **Sera (Parsel 3+)** | Organik Çilek/Domates | 8 sn / öbek | `30` Para | `~44` Para + XP |
| **Sera (İşleme)** | Organik İçecek (`2 Sera Ürünü → 1 İçecek`) | 12 sn | `95` Para | `~138` Para + XP |

- **Çağ Çarpanları (`EraMultiplier`):** Çağ 1 (Klasik) = `1.0x`, Çağ 2 (Yarı-Modern) = `2.2x`, Çağ 3 (Ekolojik Modern) = `5.0x`.

### 6.2 Yükseltme Maliyet & Verim Formülleri (Bina, Çalışan, Kamyon, Ambar)
- **Maliyet Eğrisi:**
  `Cost(lvl) = BaseCost * (GrowthRate ^ (lvl - 1))`
  - Çalışan sayısı (`1 → 12`): `GrowthRate = 1.65` (her yeni çalışan haritada belirgin fark yaratır)
  - Hız / Kapasite / Bina Seviyesi: `GrowthRate = 1.18 – 1.24`
  - Verim Artışı: `Output(lvl) = BaseOutput * (1 + 0.20 * (lvl - 1))` (maliyet üstel, verim kontrollü artar → yeni çağ, sera, taş mağazası ve Rebirth her zaman anlamlı kalır!)
- **Parsel Açma (Harita Keşfi — 8–10 MVP Parseli):**
  - Parsel 1 (Başlangıç): Açık (Buğday + Ambar + Pazar + PC + Yükleme Alanı)
  - Parsel 2: Değirmen & Ek Tarla (`150` Para)
  - Parsel 3: **İlk Taş Ocağı / Mineral Noktası** & Kayalık Alan (`500` Para)
  - Parsel 4: Fırın & Geniş Tarım Alanı (`1.400` Para)
  - Parsel 5: **İlk Sera Parseli** (`4.000` Para — Çağ 2 geçiş kapısı)
  - Parsel 6: Organik Sıkım/Sera Atölyesi (`12.000` Para)
  - Parsel 7: İkinci Taş Damarı + Büyük Tarla (`35.000` Para)
  - Parsel 8: Dikey Tarım & Güneş Paneli Eko Parseli (`100.000` Para — Çağ 3 zirve alanı)

### 6.3 Taş Ocağı & Döngüsel Olmayan Özel Taş Mağazası
- **Taş Kazanım Hızı:** Taş Ocağı taban hızı `1 Taş / 20 sn` (Ana Çiftçi veya atanan işçi toplar; artı haritadaki kaya engelleri tek seferlik `3–8 Taş`, görevler `5–15 Taş` verir).
- **Tek Seferlik Özel Mağaza (8 MVP Öğesi — Alındıktan Sonra Kalıcı, Tekrar Alınmaz, Rebirth'te Korunur):**
  1. *Verimli Hasat Orakları* (`15 Taş`): Tüm hasat hızı kalıcı `+%20`
  2. *Genişletilmiş Ambar Rafları* (`25 Taş`): Ambar kapasitesi kalıcı `+%35`
  3. *Taş Ocağı Otomasyonu* (`40 Taş`): Taş Ocağına özel otomatik toplayıcı açılır
  4. *Akıllı Sulama Sistemi* (`60 Taş`): Ekin/sera büyüme süresi kalıcı `-%20`
  5. *Eko-Lojistik Navigasyonu* (`90 Taş`): Kamyon gidiş-geliş hızı kalıcı `+%25`
  6. *Organik Sertifika Mührü* (`130 Taş`): Pazar & PC sipariş satış değeri kalıcı `+%25`
  7. *Güneş Enerjisi Şebekesi* (`200 Taş`): Tüm işleme binaları (Değirmen, Fırın, Atölye) kalıcı `+%30` hızlı
  8. *Eko-Çiftlik Akıllı Yönetimi* (`300 Taş`): Çevrimdışı taşma nakit oranı `%40 → %65` çıkar

### 6.4 Seviye, XP ve Zümrüt Boost Paketleri
- **XP Gereksinimi:** `XPNeeded(lvl) = Round(100 * (1.28 ^ (lvl - 1)))`
- **Seviye Ödülü:**
  - Para: `Mevcut 3 Dakikalık Ortalama Gelir` (hiçbir zaman ekonomiyi bozmaz ama her zaman tatmin eder)
  - Zümrüt: Her seviyede `3–5 Zümrüt`, her 5. seviyede milestone `15 Zümrüt`
- **Süreli Zümrüt Boost Paketleri (Satın Alındığı An Başlar, Süre Birikir):**
  - `2x Hız (5 dk)`: `10 Zümrüt` | `(10 dk)`: `18 Zümrüt` | `(30 dk)`: `45 Zümrüt`
  - `2x Para/Kazanç (5 dk)`: `12 Zümrüt` | `(10 dk)`: `22 Zümrüt` | `(30 dk)`: `55 Zümrüt`
  - `Anlık Para Paketi`: `15 Zümrüt → 30 Dakikalık Net Gelir` | `40 Zümrüt → 2 Saatlik Net Gelir`

### 6.5 Zorlayıcı Rebirth (Prestij) Formülü
- **İlk Rebirth Eşiği:** Toplam yaşam boyu kazanılan Para `≥ 250.000` **ve** Çağ 3'e ulaşma (uzun vadeli, gerçekten emek isteyen eşik).
- **Sonraki Eşikler:** `RebirthThreshold(n) = 250_000 * (6 ^ n)`
- **Kalıcı Prestij Çarpanı:** `RebirthMultiplier(n) = 1 + (0.75 * n) + (0.25 * n^1.35)` (1. Rebirth ≈ `2.0x`, 2. Rebirth ≈ `3.14x`, 3. Rebirth ≈ `4.35x` — tatmin edici ama üstel enflasyonu kontrol altında tutar).
- **Sıfırlananlar:** Para, Parseller, Binalar, Çalışanlar, Kamyon seviyesi, Envanter, Çağ (Çağ 1'e döner).
- **Korunanlar:** Zümrüt, Taş, Özel Taş Mağazası kazanımları, Rebirth Çarpanı, Seviye/Kilometre taşları ve IAP Reklam Kaldırma hakkı.

### 6.6 Çevrimdışı Kazanç & MVP Monetizasyon Dengesi
- **Çevrimdışı Hesaplama:** Maksimum birikim süresi `8 saat` (başlangıç). Çalışan hızlarına göre önce Ambar dolana kadar en değerli aktif ürünler birikir; kalan süredeki üretim **%40 toptancı oranıyla** pasif nakit olarak hesaplanır.
- **Ödüllü Reklam Noktaları (`Unity LevelPlay` — Zorunlu Reklam / Interstitial YOK, %100 Oyuncu Seçimli):**
  1. Çevrimdışı Kazanç penceresinde **"Reklam İzle → 2x Nakit Al"**
  2. Zümrüt Mağazasında günde/saatte sınırlı **"Ücretsiz 5 dk 2x Hız / Kazanç"**
  3. PC Sipariş Terminalinde **"Siparişleri Anında Yenile / Bonus Sipariş Çağır"**
  4. Kamyon yoldayken **"Kamyonu Anında Getir"**
- **Temel IAP Paketleri (`Unity IAP v5`):**
  - `iap_emeralds_small` (60 Zümrüt), `iap_emeralds_medium` (180 Zümrüt), `iap_emeralds_large` (500 Zümrüt)
  - `iap_starter_eco` (Tek seferlik Başlangıç Eko Paketi: 100 Zümrüt + 30 dk 2x Hız + 25 Taş)
  - `iap_remove_ads` (Reklam Kaldırma — Ödüllü reklam ödüllerini reklam izlemeden tek tıkla alma hakkı!)

---

## 7. Ekran & Oynanış Akışı (Portrait 9:16 UX)

```
┌─────────────────────────────────────┐
│ [Seviye/XP Bar] [Para] [Zümrüt] [Taş]│  ← Üst HUD (Safe Area uyumlu)
│ [Aktif Görev Şeridi] [2x Boost Timer]│  ← Kompakt hedef & aktif bufflar
├─────────────────────────────────────┤
│                                     │
│     3D İZOMETRİK ÇİFTLİK DÜNYASI    │  ← Ana Çiftçi + Çalışanlar + Kamyon
│     (Cinemachine Takip / Pan-Zoom)  │    (Dünya içi 3D ikonlar & baloncuklar)
│                                     │
│  [Harita Bakışı]        [Ses/Ayar]  │  ← Sağ/Sol yan hızlı kısayollar
│       (Floating Joystick Alanı)     │  ← Alt yarıda dokunulan yerde beliren joystick
├─────────────────────────────────────┤
│ [Pazar] [PC] [Geliştir] [Taş] [Mağaza]│ ← Alt Sabit Sekme Çubuğu (Bottom Sheets)
└─────────────────────────────────────┘
```

- **Alt Çekmece (Bottom Sheet) Panelleri:** Tüm yönetim ekranları (`Pazar`, `PC Siparişleri`, `Çalışan/Kamyon/Bina Yükseltme`, `Özel Taş Mağazası`, `Zümrüt Boost & IAP`, `Rebirth`, `Çevrimdışı Özet`) ekranın alt %45–65'ini açarak üstte 3D çiftliğin yaşamaya devam ettiğini gösterir!

---

## 8. Unity Proje Klasör Yapısı

```text
Assets/
├── _Project/
│   ├── Art/
│   │   ├── Palettes/              # M_FarmPalette_Lit + ortak renk paleti dokusu
│   │   ├── Models/
│   │   │   ├── Buildings/         # Era1 / Era2 / Era3 modüler prefab modelleri
│   │   │   ├── Characters/        # Ana Çiftçi, Çalışanlar + Mixamo klip/avatar
│   │   │   ├── Vehicles/          # Era1 / Era2 / Era3 kamyon modelleri
│   │   │   ├── Crops/             # Buğday & Sera bitkileri (3 aşama) + 3D ürün stackleri
│   │   │   └── Environment/       # Zemin, yol, ağaç, kaya, Taş Ocağı
│   │   ├── Shaders/               # SG_CropWind, SG_EcoGlass, SG_SolarPanel
│   │   ├── UI/                    # Yuvarlatılmış 9-slice sprite'lar + ürün ikonları + SpriteAtlas
│   │   └── VFX/                   # Parçacık prefabları (havuzlanmış)
│   ├── Audio/
│   │   ├── BGM/                   # Sıcak akustik çiftlik müziği
│   │   ├── SFX/                   # Hasat, kasa, kaya, kamyon, seviye, UI SFX
│   │   └── Mixers/                # MainAudioMixer.mixer
│   ├── Data/                      # ScriptableObject veri varlıkları (Data-Driven!)
│   │   ├── Products/              # Wheat, Flour, Bread, Berry, OrganicJuice
│   │   ├── Buildings/             # Her binanın 3 çağ prefabı + maliyet/hız eğrisi
│   │   ├── Parcels/               # Parsel maliyet, engel ve açılan özellik tanımları
│   │   ├── StoneShop/             # 8 tek seferlik Taş Mağazası öğesi
│   │   ├── BoostsAndIAP/          # 5/10/30 dk Zümrüt boostları + IAP katalog tanımları
│   │   └── Quests/                # Kısa görevler & kilometre taşları
│   ├── Prefabs/                   # Oynanışa hazır tüm 3D & UI prefabları
│   ├── Scenes/
│   │   ├── Boot.unity             # Servis başlatma, Save/Ads/IAP init
│   │   └── FarmMain.unity         # Ana 3D izometrik çiftlik sahnesi
│   └── Scripts/
│       ├── Core/                  # GameManager, EventBus, EconomyConfig, TimeService, SaveSystem
│       ├── Camera/                # IsometricCameraController (Follow ↔ Map Pan/Zoom)
│       ├── Player/                # FarmerController (Floating Joystick), CarryStack, AutoInteract
│       ├── Workers/               # WorkerAgent (FSM + NavMesh), WorkerManager
│       ├── World/                 # ParcelManager, ObstacleClearable, StoneQuarry, EraEvolutionManager
│       ├── Production/            # CropPlot, ProcessingBuilding, BarnStorage
│       ├── Commerce/              # MarketStallManager, FarmPCOrderManager, DeliveryTruckController
│       ├── Progression/           # LevelManager, BoostManager, StoneShopManager, RebirthManager, QuestManager
│       ├── Monetization/          # IAdService, LevelPlayAdService, IIapService, UnityIapService, EditorMocks
│       ├── UI/                    # HudController, BottomSheetRouter, Panels/*, FloatingTextPool
│       └── Audio/                 # AudioManager, JuiceFeedback
└── Plugins/                       # Third-party / Mobile Dependency Resolver
```

---

## 9. MVP Geliştirme Görev Dağılımı (Task Breakdown)

> **Not:** Her görev küçük, doğrulanabilir ve sırayla oynanabilir kilometre taşları üretir. Uygulama aşamasına geçildiğinde her aşama kendi git dalında (branch) ilerletilir.

### Faz 1 — Temel Kurulum & 3D İzometrik Sahne İskeleti (P0)
| Task ID | Görev Adı | Agent & Skill | Bağımlılık | INPUT → OUTPUT → VERIFY |
|---|---|---|---|---|
| `T1.1` | Unity 6 URP 3D Mobil (Portrait) Proje Kurulumu | `@game-developer` (`using-unity`, `new-unity-project`) | - | Boş workspace → Unity 6 URP 3D projesi, iOS/Android 9:16 ayarları, temel paketler (`InputSystem`, `Cinemachine`, `AI Navigation`, `uGUI/TMP`), `Assets/_Project/` klasör yapısı → Unity Editor hatasız açılır, Play Mode 0 hata. |
| `T1.2` | Ortak Renk Paleti, Aydınlatma & Shader Temeli | `@game-developer` (`using-unity`, `urp-postprocessing`, `craft-game-floors`) | `T1.1` | Renk paleti tanımı → `M_FarmPalette_Lit`, `SG_CropWind`, `SG_EcoGlass`, `SG_SolarPanel` + sıcak gün ışığı/gölge URP profili → Test sahnesinde rüzgârda sallanan ekin & parlak cam materyal 60 FPS render olur. |
| `T1.3` | İzometrik Kamera (Takip ↔ Harita Pan/Zoom) & Ana Çiftçi Joystick | `@game-developer` (`using-unity`, `game-development`) | `T1.1` | `InputSystem` + `Cinemachine` → `FarmerController` (floating joystick + görsel taşıma stack'i) + `IsometricCameraController` (çift parmak zoom & Harita Bakışı) → Mobilde/Simulator'da tek başparmakla akıcı hareket + kamera geçişi. |

### Faz 2 — Çekirdek Veri Mimarisi, Kaynaklar & Kayıt Sistemi (P0)
| Task ID | Görev Adı | Agent & Skill | Bağımlılık | INPUT → OUTPUT → VERIFY |
|---|---|---|---|---|
| `T2.1` | ScriptableObject Veri Şemaları & Ekonomi Çekirdeği | `@game-developer` (`clean-code`, `game-development`) | `T1.1` | Bölüm 6 formülleri → `ProductSO`, `BuildingSO`, `ParcelSO`, `StoneShopItemSO`, `QuestSO`, `EconomyBalanceSO`, `CurrencyManager` (Para/Zümrüt/Taş) → Edit Mode birim testleriyle tüm maliyet/kazanç eğrileri doğrulanır. |
| `T2.2` | Şifreli Lokal Save Sistemi & Çevrimdışı Süre Hesaplayıcı | `@game-developer` (`clean-code`, `testing-patterns`) | `T2.1` | Oyun durumu modeli → `SaveManager` (atomic JSON + backup) ve `OfflineEarningsCalculator` (Ambar sınırı + %40 taşma koruması, max 8 saat) → Zaman ileri sarma testinde doğru ürün + nakit özeti üretilir. |

### Faz 3 — Tarım, Sera, Keşif, Taş Ocağı & Çalışan Otomasyonu (P1)
| Task ID | Görev Adı | Agent & Skill | Bağımlılık | INPUT → OUTPUT → VERIFY |
|---|---|---|---|---|
| `T3.1` | Tarla, Sera, İşleme Binaları & Ambar/Silo Döngüsü | `@game-developer` (`game-development`) | `T1.3`, `T2.1` | `ProductSO` & `BuildingSO` → `CropPlot` (Buğday + Sera), `ProcessingBuilding` (Değirmen, Fırın, Organik Atölye), `BarnStorage` (kapasite + görsel doluluk) → Ana Çiftçi ekin biçer, işler ve ambara bırakır. |
| `T3.2` | Parsel Açma, Engel Temizleme & Taş Ocağı Sistemi | `@game-developer` (`using-unity`, `initialize-ai-navigation`) | `T3.1` | `ParcelSO` & `NavMeshSurface` → Para ile parsel kilit açma, 3D ağaç/kaya temizleme, keşfedilen `StoneQuarry` üzerinden ölçülü Taş toplama + dinamik NavMesh güncelleme → Yeni parsel açılınca yollar açılır, çalışanlar yeni alana yürür, Taş birikir. |
| `T3.3` | 3D Çiftçi Çalışanlar (FSM + NavMesh) & Kademeli Otomasyon | `@game-developer` (`using-unity`, `initialize-ai-navigation`) | `T3.2` | `WorkerAgent` FSM (`Idle → Harvest → Haul → Quarry → Rest`) + `WorkerManager` → Çalışan alımı ve hız/kapasite yükseltmeleri → Birden fazla çalışan çarpışmadan hararetli şekilde hasat/taşıma yapar, oyuncu bıraksa da çiftlik işler. |

### Faz 4 — Pazar Alanı, Çiftlik PC & 3D Kamyon Lojistiği (P1)
| Task ID | Görev Adı | Agent & Skill | Bağımlılık | INPUT → OUTPUT → VERIFY |
|---|---|---|---|---|
| `T4.1` | Pazar Alanı (Manuel Satış & Nakit Toplama) | `@game-developer` (`using-unity`, `ui-ugui`) | `T3.1` | `BarnStorage` → `MarketStallManager` + Pazar Alt-Çekmece UI (ürün/miktar seçimi, kısa satış süreci, kasadan manuel nakit toplama) → Ambardan düşer, satış tamamlanınca Para toplanır. |
| `T4.2` | Çiftlik PC Sipariş Terminali & Animasyonlu 3D Nakliye Kamyonu | `@game-developer` (`game-development`, `ui-ugui`) | `T3.1` | `FarmPCOrderManager` + `DeliveryTruckController` → PC'den paket sipariş onayı, 3D kamyonun yoldan gelişi, yükleme, gidişi, +%45 kâr + XP + kamyon yükseltmeleri (kapasite/hız/bonus) → Sipariş onaylanınca kamyon sahnede animasyonlu gelip teslimatı tamamlar. |

### Faz 5 — Evrim Çağları, Zümrüt Boostları, Taş Mağazası, Görevler & Rebirth (P1)
| Task ID | Görev Adı | Agent & Skill | Bağımlılık | INPUT → OUTPUT → VERIFY |
|---|---|---|---|---|
| `T5.1` | 3 Çağ Görsel & İşlevsel Evrim Sistemi (`EraEvolutionManager`) | `@game-developer` (`game-development`) | `T3.2`, `T4.2` | Bina/kamyon 3 çağ prefabları → Çağ 1→2→3 geçiş yöneticisi, kamera odak + parlama VFX ile 3D prefab dönüşümü → Çağ atlayınca tüm aktif binalar, kamyon ve çevre aksanları modern/eko görünümüne geçer. |
| `T5.2` | Seviye/XP, Kısa Görevler, Süreli Zümrüt Boostları (5/10/30 dk) | `@game-developer` (`clean-code`, `ui-ugui`) | `T2.1`, `T4.2` | `LevelManager`, `QuestManager`, `BoostManager` (stackable zamanlayıcılı 2x Hız / 2x Para + Anlık Para) → Zümrüt harcayınca HUD geri sayımı başlar, üretim & gelir gerçek zamanlı 2x olur, kapat-açta süre korunur. |
| `T5.3` | Tek Seferlik Özel Taş Mağazası & Zorlayıcı Rebirth Sistemi | `@game-developer` (`clean-code`, `ui-ugui`) | `T3.2`, `T5.1`, `T5.2` | `StoneShopManager` (8 kalıcı öğe) + `RebirthManager` (eşik kontrolü, sıfırlama + kalıcı çarpan) → Taş öğeleri tekrar alınamaz, Rebirth sonrası Zümrüt/Taş/Mağaza korunurken yeni döngü kalıcı çarpanla başlar. |

### Faz 6 — 3D Hibrit Asset Üretimi, Sıcak UI & Juice (P2)
| Task ID | Görev Adı | Agent & Skill | Bağımlılık | INPUT → OUTPUT → VERIFY |
|---|---|---|---|---|
| `T6.1` | 3D Asset Üretimi & Entegrasyonu (CC0 + Mixamo + Blender/AI 3D) | `@game-developer` (`using-unity`, `craft-game-floors`) | `T1.2`, `T5.1` | Bölüm 5 Asset Manifesti → Tüm Çağ 1/2/3 binaları, kamyonları, taş ocağı, doğa engelleri ve Mixamo animasyonlu karakterler tek `M_FarmPalette_Lit` ile prefablara bağlanır → Görsel tutarlılık & mobil poligon/draw-call bütçesi sağlanır. |
| `T6.2` | Sıcak Yuvarlatılmış Portrait UI, İkonlar, SFX, Müzik & Juice | `@game-developer` (`using-unity`, `ui-ugui`, `audio-setup-mixers`, `optimize-audio`) | `T4.1`, `T5.3` | Portrait HUD + tüm Bottom Sheet'ler, ürün ikonları (`SpriteAtlas`), `AudioManager` (AudioMixer + sessize alma), parçacık/floating text havuzları → 9:16 ve 19.5:9 (çentikli) mobil ekranlarda taşma/kesilme yok, her aksiyon sesli ve tatmin edici. |

### Faz 7 — Monetizasyon (LevelPlay + Unity IAP) & Dengeleme (P2)
| Task ID | Görev Adı | Agent & Skill | Bağımlılık | INPUT → OUTPUT → VERIFY |
|---|---|---|---|---|
| `T7.1` | Unity LevelPlay Ödüllü Reklam Entegrasyonu | `@game-developer` (`using-unity`, `levelplay-unity-integration`) | `T2.2`, `T5.2` | `com.unity.services.levelplay` → `IAdService` + `LevelPlayAdService` (Editor mock + Android/iOS Test Suite, ATT/GDPR hazırlığı) → 4 ödüllü reklam noktasında ödül hatasız verilir, reklam yoksa buton kibar şekilde gizlenir/devre dışı kalır. |
| `T7.2` | Unity IAP v5 Entegrasyonu (Zümrüt Paketleri & Reklam Kaldırma) | `@game-developer` (`using-unity`, `implement-in-app-purchases`) | `T2.1`, `T7.1` | `com.unity.purchasing` v5 (`StoreController`) → `IIapService` + `UnityIapService` (Zümrüt paketleri, Starter Eco, `RemoveAds`, Restore Purchases) → FakeStore / Sandbox testinde satın alma ve geri yükleme eksiksiz çalışır. |
| `T7.3` | Ekonomi Simülasyonu & Playtest Denge Ayarı | `@game-developer` (`game-development`, `performance-profiling`) | `T6.2`, `T7.2` | Editör içi hızlı simülasyon aracı (1 saat / 24 saat / 1. Rebirth testi) → `EconomyBalanceSO` ince ayarı → Sıkışma (deadlock) veya enflasyon patlaması olmadan akıcı tempo doğrulanır. |

---

## 10. Phase X: Final Verification Checklist (Tamamlama Kapısı)

> 🔴 Tüm maddeler fiilen çalıştırılıp doğrulanmadan proje tamamlandı olarak işaretlenmeyecektir.

- [ ] **Unity Derleme & Testler:** 0 derleme hatası, 0 kritik uyarı; ekonomi, çevrimdışı kazanç, boost zamanlayıcı ve Rebirth için Edit Mode birim testleri yeşil.
- [ ] **Mobil Performans (Unity Profiler — Portrait):** 60 FPS hedefi, ≤ 80 Draw Call, Object Pooling aktif (hasat/para/UI metinlerinde GC alloc yok), `SpriteAtlas` ve `Audio` sıkıştırma ayarları yapılmış.
- [ ] **Çözünürlük & Safe Area:** 16:9, 19.5:9 (iPhone çentik/Dynamic Island) ve 20:9 Android dikey ekranlarda UI taşması/çakışması yok.
- [ ] **Save & Çevrimdışı Güvenliği:** Uygulama zorla kapatılıp açıldığında veri kaybı yok; 10 dk / 2 saat / 12 saat ileri tarih testinde Ambar + %40 taşma nakit hesabı doğru.
- [ ] **Evrim & Asset Bütünlüğü:** Çağ 1 → Çağ 2 → Çağ 3 geçişinde tüm binalar/kamyonlar/seralar görsel ve materyal olarak tutarlı (pembe/eksik materyal yok, z-fighting yok).
- [ ] **Monetizasyon Doğrulaması:** LevelPlay Test Suite / Mock ödüllü reklam akışı + Unity IAP FakeStore/Sandbox satın alma & Restore Purchases (iOS zorunluluğu) başarılı.
- [ ] **Clean Code & Kurallar:** Veri-odaklı `ScriptableObject` yapısı korunmuş, sessize alma (mute) çalışıyor, uygulama gizli anahtar/token sızdırmıyor.
- [ ] **Mobil Build Testi:** Android (`.apk` / `.aab`) ve/veya iOS Xcode projesi hatasız derleniyor.

---

### Sonraki Adımlar
1. Bu dosyadaki (`eco-farm-tycoon.md`) revize promptu ve asset/ekonomi kararlarını inceleyin.
2. Değiştirmek istediğiniz herhangi bir rakam, bina veya mekanik varsa güncelleyelim.
3. Onay verdiğinizde **Faz 1 (`T1.1` — Unity 6 URP 3D Portrait kurulumu)** ile geliştirmeye başlayabiliriz!
