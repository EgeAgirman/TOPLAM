using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace EcoFarm.Editor
{
    public static class EcoFarmSetupWizard
    {
        private const string PaletteTexPath = "Assets/_Project/Art/Palettes/T_FarmPalette_512.png";
        private const string PaletteNormalPath = "Assets/_Project/Art/Palettes/T_FarmPalette_Normal.png";
        private const string PaletteDir = "Assets/_Project/Art/Palettes";
        private const string ModelsDir = "Assets/_Project/Art/Models/BlenderMCP";
        private const string UiSpritesDir = "Assets/_Project/Art/UI/Sprites";
        private const string FarmMainScenePath = "Assets/_Project/Scenes/FarmMain.unity";
        private const string SessionAutoBuildKey = "EcoFarm_Phase1_AutoBuildChecked";
        private const string AutoBuildVersionPath = "ProjectSettings/EcoFarmSetupVersion.txt";
        private const string CurrentSetupVersion = "v3_realistic_props_2026";

        private struct SlotSpec
        {
            public string slotId;
            public string nameTr;
            public string perkTr;
            public int parcelIndex;
            public int sortOrder;
            public bool startsUnlocked;
            public double unlockCost;
            public double baseUpgradeCost;
            public Vector3 localPos;
            public GameObject buildingPrefab;
        }

        [InitializeOnLoadMethod]
        private static void RegisterAutoSetupOnFirstOpen()
        {
            if (Application.isBatchMode)
                return;

            EditorApplication.delayCall += TryAutoSetupIfMissing;
        }

        private static void TryAutoSetupIfMissing()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += TryAutoSetupIfMissing;
                return;
            }

            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            if (SessionState.GetBool(SessionAutoBuildKey, false))
                return;

            SessionState.SetBool(SessionAutoBuildKey, true);

            string appliedVersion = File.Exists(AutoBuildVersionPath) ? File.ReadAllText(AutoBuildVersionPath).Trim() : "";
            if (!File.Exists(FarmMainScenePath) || appliedVersion != CurrentSetupVersion)
            {
                File.WriteAllText(AutoBuildVersionPath, CurrentSetupVersion);
                Debug.Log($"[EcoFarmSetupWizard] Görsel paket ({CurrentSetupVersion}) algılandı; otomatik kurulum başlatılıyor...");
                BuildAll();
            }
        }

        [MenuItem("EcoFarm/Faz 1 Otomatik Kurulumu Çalıştır", priority = 10)]
        public static void RunFromMenu()
        {
            string msg = BuildAll();
            Debug.Log("[EcoFarmSetupWizard] " + msg);
        }

        [MenuItem("EcoFarm/Kayıt Dosyasını Sıfırla (Temiz Başlangıç)", priority = 30)]
        public static void ResetSaveDataFromMenu()
        {
            ResetSaveFiles();
            Debug.Log("[EcoFarmSetupWizard] Kayıt dosyaları temizlendi.");
        }

        public static void ResetSaveFiles()
        {
            string savePath = Path.Combine(Application.persistentDataPath, "ecofarm_save.json");
            if (File.Exists(savePath)) File.Delete(savePath);
            if (File.Exists(savePath + ".bak")) File.Delete(savePath + ".bak");
            if (File.Exists(savePath + ".tmp")) File.Delete(savePath + ".tmp");
        }

        public static string BuildAll()
        {
            EnsureDirectories();

            // 1. UI 9-slice rounded sprite & circle sprite
            Sprite roundedSprite = CreateOrUpdateRoundedSprite($"{UiSpritesDir}/SPR_RoundedCard.png", 64, 14, new Vector4(16, 16, 16, 16));
            Sprite circleSprite = CreateOrUpdateRoundedSprite($"{UiSpritesDir}/SPR_Circle.png", 64, 31, Vector4.zero);

            // 2. Palette texture, Normal Map & 5 canonical URP materials + FBX material remaps
            ConfigurePaletteTexture();
            Texture2D paletteTex = AssetDatabase.LoadAssetAtPath<Texture2D>(PaletteTexPath);
            Texture2D normalTex = AssetDatabase.LoadAssetAtPath<Texture2D>(PaletteNormalPath);

            Material matPalette = CreateOrUpdateLitMaterial($"{PaletteDir}/M_FarmPalette_Lit.mat", paletteTex, normalTex, Color.white, 0.22f, 0f, false);
            Material matCropWind = CreateOrUpdateLitMaterial($"{PaletteDir}/M_CropWind_Lit.mat", paletteTex, normalTex, Color.white, 0.20f, 0f, false);
            Material matEcoGlass = CreateOrUpdateLitMaterial($"{PaletteDir}/M_EcoGlass_Trans.mat", null, null, Hex("#7AD7D0", 0.36f), 0.85f, 0f, true);
            CreateOrUpdateLitMaterial($"{PaletteDir}/M_SolarPanel_Lit.mat", null, null, Hex("#1E3A5F"), 0.78f, 0.25f, false);
            CreateOrUpdateLitMaterial($"{PaletteDir}/M_Water_Stylized.mat", null, null, Hex("#5BC8E8"), 0.88f, 0f, false);

            ConfigureAllFbxModels(matPalette, matEcoGlass);

            // 3. URP Render Pipeline Assets & Warm Klondike Global Volume Profile
            ConfigureUrpAsset("Assets/Settings/Mobile_RPAsset.asset");
            ConfigureUrpAsset("Assets/Settings/PC_RPAsset.asset");
            VolumeProfile warmProfile = CreateOrUpdateVolumeProfile($"{PaletteDir}/WarmEcoVolumeProfile.asset");

            // 4. Carried Prop Prefabs
            GameObject carryWheat = CreateSimpleModelPrefab("PRP_Carry_Wheat", "Assets/_Project/Prefabs/World/PF_Carry_Wheat.prefab");
            GameObject carryFlour = CreateSimpleModelPrefab("PRP_Carry_Flour", "Assets/_Project/Prefabs/World/PF_Carry_Flour.prefab");
            GameObject carryBread = CreateSimpleModelPrefab("PRP_Carry_Bread", "Assets/_Project/Prefabs/World/PF_Carry_Bread.prefab");
            GameObject carryStrawberry = CreateSimpleModelPrefab("PRP_Carry_Strawberry", "Assets/_Project/Prefabs/World/PF_Carry_Strawberry.prefab");
            GameObject carrySmoothie = CreateSimpleModelPrefab("PRP_Carry_Smoothie", "Assets/_Project/Prefabs/World/PF_Carry_Smoothie.prefab");
            CreateSimpleModelPrefab("PRP_Carry_Stone", "Assets/_Project/Prefabs/World/PF_Carry_Stone.prefab");

            // 5. ScriptableObject Data Cards (Smooth, snappy cycle & price tuning!)
            EconomyBalanceSO balanceSO = CreateOrLoadSO<EconomyBalanceSO>("Assets/_Project/Data/Balance/EconomyBalanceSO.asset");
            EditorUtility.SetDirty(balanceSO);

            ProductSO prodWheat = CreateProduct("SO_Prod_Wheat", "prod_wheat", "Buğday", ProductCategory.RawCrop, 5.0, 3.0f, 2, null, 0, carryWheat);
            ProductSO prodFlour = CreateProduct("SO_Prod_Flour", "prod_flour", "Un", ProductCategory.ProcessedCrop, 18.0, 4.5f, 6, prodWheat, 2, carryFlour);
            ProductSO prodBread = CreateProduct("SO_Prod_Bread", "prod_bread", "Ekmek", ProductCategory.ProcessedCrop, 52.0, 7.0f, 16, prodFlour, 2, carryBread);
            ProductSO prodStrawberry = CreateProduct("SO_Prod_Strawberry", "prod_strawberry", "Organik Çilek", ProductCategory.GreenhouseCrop, 32.0, 5.5f, 10, null, 0, carryStrawberry);
            ProductSO prodSmoothie = CreateProduct("SO_Prod_Smoothie", "prod_smoothie", "Organik Smoothie", ProductCategory.ProcessedGreenhouse, 96.0, 8.0f, 28, prodStrawberry, 2, carrySmoothie);

            BuildingSO bldFarmhouse = CreateBuildingSO("SO_Bld_Farmhouse", "bld_farmhouse", "Çiftlik Evi", BuildingType.Farmhouse, null, 100);
            BuildingSO bldBarn = CreateBuildingSO("SO_Bld_BarnSilo", "bld_barn", "Ambar & Silo", BuildingType.BarnSilo, null, 35);
            BuildingSO bldCropPlot = CreateBuildingSO("SO_Bld_CropPlot", "bld_cropplot", "Buğday Tarlası", BuildingType.CropPlot, prodWheat, 25);
            BuildingSO bldMill = CreateBuildingSO("SO_Bld_Mill", "bld_mill", "Un Değirmeni", BuildingType.Mill, prodFlour, 90);
            BuildingSO bldBakery = CreateBuildingSO("SO_Bld_Bakery", "bld_bakery", "Köy Fırını", BuildingType.Bakery, prodBread, 320);
            BuildingSO bldGreenhouse = CreateBuildingSO("SO_Bld_Greenhouse", "bld_greenhouse", "Organik Sera", BuildingType.Greenhouse, prodStrawberry, 650);
            BuildingSO bldJuice = CreateBuildingSO("SO_Bld_JuiceWorkshop", "bld_juice", "Organik İçecek Atölyesi", BuildingType.JuiceWorkshop, prodSmoothie, 1100);
            BuildingSO bldMarket = CreateBuildingSO("SO_Bld_Market", "bld_market", "Pazar Alanı", BuildingType.Market, null, 30);
            BuildingSO bldFarmPC = CreateBuildingSO("SO_Bld_FarmPC", "bld_farmpc", "Çiftlik PC", BuildingType.FarmPC, null, 60);
            BuildingSO bldDock = CreateBuildingSO("SO_Bld_LoadingDock", "bld_dock", "Yükleme Alanı", BuildingType.LoadingDock, null, 120);
            BuildingSO bldQuarry = CreateBuildingSO("SO_Bld_StoneQuarry", "bld_quarry", "Taş Ocağı", BuildingType.StoneQuarry, null, 200);

            // 6. Gameplay Building, Starter Box, Actor & Obstacle Prefabs
            GameObject pfFarmhouse = BuildStaticBuildingPrefab("PF_Farmhouse_Era1", "BLD_Farmhouse_Era1", new Vector3(4.8f, 3.0f, 4.0f), true);
            GameObject pfStarterBox = BuildStarterSellBoxPrefab("PF_StarterSellBox", "BLD_StarterSellBox");
            GameObject pfBarn = BuildBarnPrefab("PF_BarnSilo_Era1", "BLD_BarnSilo_Era1");
            GameObject pfWheatPlot = BuildCropPlotPrefab("PF_CropPlot_Wheat", "BLD_CropPlot_Era1", "CRP_Wheat_Stage1", "CRP_Wheat_Stage2", "CRP_Wheat_Stage3", prodWheat, matCropWind);
            GameObject pfStrawberryPlot = BuildCropPlotPrefab("PF_Greenhouse_Strawberry", "BLD_Greenhouse_Era1", "CRP_Strawberry_Stage1", "CRP_Strawberry_Stage2", "CRP_Strawberry_Stage3", prodStrawberry, matCropWind);
            GameObject pfMill = BuildProcessingPrefab("PF_Mill_Era1", "BLD_Mill_Era1", "mill_01", bldMill, true);
            GameObject pfBakery = BuildProcessingPrefab("PF_Bakery_Era1", "BLD_Bakery_Era1", "bakery_01", bldBakery, false);
            GameObject pfMarket = BuildMarketPrefab("PF_Market_Era1", "BLD_Market_Era1");
            GameObject pfFarmPC = BuildStaticBuildingPrefab("PF_FarmPC_Era1", "BLD_FarmPC_Era1", new Vector3(2.3f, 2.2f, 1.9f), true, "Çiftlik PC\n(Faz 2)");
            GameObject pfDock = BuildStaticBuildingPrefab("PF_LoadingDock_Era1", "BLD_LoadingDock_Era1", new Vector3(3.8f, 0.4f, 5.6f), false);
            GameObject pfQuarry = BuildStoneQuarryPrefab("PF_StoneQuarry_Era1", "BLD_StoneQuarry_Era1");

            bldFarmhouse.era1Prefab = pfFarmhouse;
            bldBarn.era1Prefab = pfBarn;
            bldCropPlot.era1Prefab = pfWheatPlot;
            bldMill.era1Prefab = pfMill;
            bldBakery.era1Prefab = pfBakery;
            bldGreenhouse.era1Prefab = pfStrawberryPlot;
            bldMarket.era1Prefab = pfMarket;
            bldFarmPC.era1Prefab = pfFarmPC;
            bldDock.era1Prefab = pfDock;
            bldQuarry.era1Prefab = pfQuarry;
            EditorUtility.SetDirty(bldFarmhouse);
            EditorUtility.SetDirty(bldBarn);
            EditorUtility.SetDirty(bldCropPlot);
            EditorUtility.SetDirty(bldMill);
            EditorUtility.SetDirty(bldBakery);
            EditorUtility.SetDirty(bldGreenhouse);
            EditorUtility.SetDirty(bldMarket);
            EditorUtility.SetDirty(bldFarmPC);
            EditorUtility.SetDirty(bldDock);
            EditorUtility.SetDirty(bldQuarry);

            GameObject pfObsBush = BuildObstaclePrefab("PF_Obstacle_Bush", "ENV_Bush", 0, new Vector3(1.1f, 0.9f, 1.1f));
            GameObject pfObsTree = BuildObstaclePrefab("PF_Obstacle_Tree", "ENV_Tree_Pine", 1, new Vector3(1.3f, 2.8f, 1.3f));
            GameObject pfObsRock = BuildObstaclePrefab("PF_Obstacle_Rock", "ENV_Rock_Cluster", 2, new Vector3(1.6f, 1.2f, 1.5f));
            GameObject pfPlayer = BuildPlayerFarmerPrefab();

            // High-detail Decorative Prop Prefabs
            GameObject pfPropFence = CreateSimpleModelPrefab("PROP_Fence_Wood", "Assets/_Project/Prefabs/World/PF_Prop_Fence_Wood.prefab");
            GameObject pfPropBarrels = CreateSimpleModelPrefab("PROP_Barrel_Group", "Assets/_Project/Prefabs/World/PF_Prop_Barrel_Group.prefab");
            GameObject pfPropSacks = CreateSimpleModelPrefab("PROP_Sack_Pile", "Assets/_Project/Prefabs/World/PF_Prop_Sack_Pile.prefab");
            GameObject pfPropFlowers = CreateSimpleModelPrefab("PROP_Flower_Patch", "Assets/_Project/Prefabs/World/PF_Prop_Flower_Patch.prefab");
            GameObject pfPropCobble = CreateSimpleModelPrefab("PROP_Cobble_Path", "Assets/_Project/Prefabs/World/PF_Prop_Cobble_Path.prefab");

            // Smooth ~1.28x Parcel Ladder (no tedious jumps!)
            ParcelSO[] parcelSOs =
            {
                CreateParcelSO(1, "Başlangıç Çiftliği", 0, 1, 2, 0, false, new[] { bldFarmhouse, bldBarn, bldCropPlot, bldMarket, bldFarmPC, bldDock }),
                CreateParcelSO(2, "Değirmen & Doğu Tarlası", 95, 1, 5, 4, false, new[] { bldMill, bldCropPlot }),
                CreateParcelSO(3, "Taş Ocağı & Kayalık", 260, 1, 6, 12, true, new[] { bldQuarry }),
                CreateParcelSO(4, "Köy Fırını & Ekmek", 420, 1, 6, 10, false, new[] { bldBakery, bldCropPlot }),
                CreateParcelSO(5, "Organik Sera Bahçesi", 860, 1, 7, 14, false, new[] { bldGreenhouse }),
                CreateParcelSO(6, "Sera Vadisi #2", 1400, 1, 8, 18, false, new[] { bldGreenhouse }),
                CreateParcelSO(7, "Taş Damarı #2 & Tarla", 2400, 1, 8, 24, true, new[] { bldQuarry, bldCropPlot }),
                CreateParcelSO(8, "Eko Sera Zirvesi", 4500, 1, 9, 30, false, new[] { bldGreenhouse })
            };

            StoneShopItemSO[] stoneSOs =
            {
                CreateStoneSO("SO_Stone_01", "stone_harvest_speed", "Verimli Hasat Orakları", "Tüm hasat hızı kalıcı +%20", 15, StonePerkType.HarvestSpeed, 0.20f, 1),
                CreateStoneSO("SO_Stone_02", "stone_barn_shelves", "Genişletilmiş Ambar Rafları", "Ambar kapasitesi kalıcı +%35", 25, StonePerkType.BarnCapacity, 0.35f, 1),
                CreateStoneSO("SO_Stone_03", "stone_auto_quarry", "Taş Ocağı Otomasyonu", "Taş Ocağına özel otomatik toplayıcı", 40, StonePerkType.AutoQuarry, 1.0f, 1),
                CreateStoneSO("SO_Stone_04", "stone_smart_water", "Akıllı Sulama Sistemi", "Büyüme süresi kalıcı -%20", 60, StonePerkType.CropGrowthSpeed, 0.20f, 2),
                CreateStoneSO("SO_Stone_05", "stone_truck_nav", "Eko-Lojistik Navigasyonu", "Kamyon süresi kalıcı -%25", 90, StonePerkType.TruckSpeed, 0.25f, 2),
                CreateStoneSO("SO_Stone_06", "stone_organic_cert", "Organik Sertifika Mührü", "Satış değeri kalıcı +%25", 130, StonePerkType.SaleValue, 0.25f, 2),
                CreateStoneSO("SO_Stone_07", "stone_solar_grid", "Güneş Enerjisi Şebekesi", "İşleme hızı kalıcı +%30", 200, StonePerkType.ProcessingSpeed, 0.30f, 3),
                CreateStoneSO("SO_Stone_08", "stone_smart_eco", "Akıllı Eko-Yönetim", "Çevrimdışı taşma nakit oranı %40 -> %65", 300, StonePerkType.OfflineOverflowRate, 0.65f, 3)
            };

            BoostPackageSO[] boostSOs =
            {
                CreateBoostSO("SO_Boost_Speed5", "boost_speed_5", BoostType.Speed2x, 10, 5, true),
                CreateBoostSO("SO_Boost_Speed10", "boost_speed_10", BoostType.Speed2x, 18, 10, false),
                CreateBoostSO("SO_Boost_Speed30", "boost_speed_30", BoostType.Speed2x, 45, 30, false),
                CreateBoostSO("SO_Boost_Cash5", "boost_cash_5", BoostType.Cash2x, 12, 5, true),
                CreateBoostSO("SO_Boost_Cash10", "boost_cash_10", BoostType.Cash2x, 22, 10, false),
                CreateBoostSO("SO_Boost_Cash30", "boost_cash_30", BoostType.Cash2x, 55, 30, false),
                CreateBoostSO("SO_Boost_Instant30m", "boost_instant_30m", BoostType.InstantCash, 15, 30, false),
                CreateBoostSO("SO_Boost_Instant2h", "boost_instant_2h", BoostType.InstantCash, 40, 120, false)
            };

            ProductSO[] allProducts = { prodWheat, prodFlour, prodBread, prodStrawberry, prodSmoothie };
            BuildingSO[] allBuildings = { bldFarmhouse, bldBarn, bldCropPlot, bldMill, bldBakery, bldGreenhouse, bldJuice, bldMarket, bldFarmPC, bldDock, bldQuarry };

            GameDatabaseSO db = CreateOrLoadSO<GameDatabaseSO>("Assets/Resources/GameDatabaseSO.asset");
            db.balance = balanceSO;
            db.products = allProducts;
            db.buildings = allBuildings;
            db.parcels = parcelSOs;
            db.stoneShopItems = stoneSOs;
            db.boostPackages = boostSOs;
            EditorUtility.SetDirty(db);
            AssetDatabase.SaveAssets();

            // Define all step-by-step BuildableSlots in exact progression order (~1.28x smooth ladder!)
            SlotSpec[] allSlots =
            {
                // Parcel 1: ONLY Plot #1 starts unlocked! Market (20), Barn (35), Plot #2 (50), PC (70) are purchased one by one!
                new SlotSpec { slotId = "slot_plot_01", nameTr = "Buğday Tarlası #1", perkTr = "Büyüme hızı +%15 & bereket artışı", parcelIndex = 1, sortOrder = 10, startsUnlocked = true,  unlockCost = 0,    baseUpgradeCost = 25,  localPos = new Vector3(-3.4f, 0f, -1.2f), buildingPrefab = pfWheatPlot },
                new SlotSpec { slotId = "slot_market",  nameTr = "Pazar Alanı",       perkTr = "1.25x+ satış bonusu & hızlı satış", parcelIndex = 1, sortOrder = 20, startsUnlocked = false, unlockCost = 20,   baseUpgradeCost = 30,  localPos = new Vector3(2.2f, 0f, -4.8f),  buildingPrefab = pfMarket },
                new SlotSpec { slotId = "slot_barn",    nameTr = "Ambar & Silo",      perkTr = "+25 depo kapasitesi & hızlı boşaltma", parcelIndex = 1, sortOrder = 30, startsUnlocked = false, unlockCost = 35, baseUpgradeCost = 40, localPos = new Vector3(3.8f, 0f, 3.4f),  buildingPrefab = pfBarn },
                new SlotSpec { slotId = "slot_plot_02", nameTr = "Buğday Tarlası #2", perkTr = "Büyüme hızı +%15 & bereket artışı", parcelIndex = 1, sortOrder = 40, startsUnlocked = false, unlockCost = 50,   baseUpgradeCost = 35,  localPos = new Vector3(-3.4f, 0f, -4.8f), buildingPrefab = pfWheatPlot },
                new SlotSpec { slotId = "slot_farmpc",  nameTr = "Çiftlik PC Köşesi", perkTr = "Sipariş terminali hazırlığı",       parcelIndex = 1, sortOrder = 50, startsUnlocked = false, unlockCost = 70,   baseUpgradeCost = 55,  localPos = new Vector3(4.6f, 0f, -1.2f),  buildingPrefab = pfFarmPC },

                // Parcel 2 (Unlock: 95 Para)
                new SlotSpec { slotId = "slot_mill_01", nameTr = "Un Değirmeni",      perkTr = "2 Buğday -> 1 Un (İşleme hızı +%20)", parcelIndex = 2, sortOrder = 60, startsUnlocked = false, unlockCost = 125, baseUpgradeCost = 85,  localPos = new Vector3(1.8f, 0f, 2.2f),   buildingPrefab = pfMill },
                new SlotSpec { slotId = "slot_plot_03", nameTr = "Buğday Tarlası #3", perkTr = "Büyüme hızı +%15 & bereket artışı",  parcelIndex = 2, sortOrder = 70, startsUnlocked = false, unlockCost = 160, baseUpgradeCost = 95,  localPos = new Vector3(-2.4f, 0f, -1.6f), buildingPrefab = pfWheatPlot },
                new SlotSpec { slotId = "slot_plot_04", nameTr = "Buğday Tarlası #4", perkTr = "Büyüme hızı +%15 & bereket artışı",  parcelIndex = 2, sortOrder = 80, startsUnlocked = false, unlockCost = 205, baseUpgradeCost = 115, localPos = new Vector3(2.2f, 0f, -2.4f),  buildingPrefab = pfWheatPlot },

                // Parcel 3 (Unlock: 260 Para)
                new SlotSpec { slotId = "slot_quarry_01", nameTr = "Taş Ocağı #1",    perkTr = "Taş üretim hızı +%15 & +2 kapasite", parcelIndex = 3, sortOrder = 90, startsUnlocked = false, unlockCost = 330, baseUpgradeCost = 180, localPos = new Vector3(-1.2f, 0f, 2.4f),  buildingPrefab = pfQuarry },

                // Parcel 4 (Unlock: 420 Para)
                new SlotSpec { slotId = "slot_bakery_01", nameTr = "Köy Fırını",      perkTr = "2 Un -> 1 Ekmek (İşleme hızı +%20)", parcelIndex = 4, sortOrder = 100, startsUnlocked = false, unlockCost = 540, baseUpgradeCost = 300, localPos = new Vector3(-2.0f, 0f, 2.2f), buildingPrefab = pfBakery },
                new SlotSpec { slotId = "slot_plot_05",   nameTr = "Buğday Tarlası #5", perkTr = "Büyüme hızı +%15 & bereket artışı", parcelIndex = 4, sortOrder = 110, startsUnlocked = false, unlockCost = 680, baseUpgradeCost = 360, localPos = new Vector3(2.6f, 0f, 1.8f),  buildingPrefab = pfWheatPlot },

                // Parcel 5 (Unlock: 860 Para)
                new SlotSpec { slotId = "slot_greenhouse_01", nameTr = "Organik Sera #1 (Çilek)", perkTr = "Çilek büyüme hızı +%15 & bereket", parcelIndex = 5, sortOrder = 120, startsUnlocked = false, unlockCost = 1100, baseUpgradeCost = 600, localPos = new Vector3(0f, 0f, 1.4f), buildingPrefab = pfStrawberryPlot },

                // Parcel 6 (Unlock: 1400 Para)
                new SlotSpec { slotId = "slot_greenhouse_02", nameTr = "Organik Sera #2 (Çilek)", perkTr = "Çilek büyüme hızı +%15 & bereket", parcelIndex = 6, sortOrder = 130, startsUnlocked = false, unlockCost = 1850, baseUpgradeCost = 950, localPos = new Vector3(0f, 0f, 1.4f), buildingPrefab = pfStrawberryPlot },

                // Parcel 7 (Unlock: 2400 Para)
                new SlotSpec { slotId = "slot_quarry_02", nameTr = "Taş Ocağı #2",    perkTr = "Taş üretim hızı +%15 & +2 kapasite", parcelIndex = 7, sortOrder = 140, startsUnlocked = false, unlockCost = 3000, baseUpgradeCost = 1500, localPos = new Vector3(-1.8f, 0f, 2.0f), buildingPrefab = pfQuarry },
                new SlotSpec { slotId = "slot_plot_06",   nameTr = "Buğday Tarlası #6", perkTr = "Büyüme hızı +%15 & bereket artışı", parcelIndex = 7, sortOrder = 150, startsUnlocked = false, unlockCost = 3600, baseUpgradeCost = 1800, localPos = new Vector3(2.6f, 0f, -1.6f), buildingPrefab = pfWheatPlot },

                // Parcel 8 (Unlock: 4500 Para)
                new SlotSpec { slotId = "slot_greenhouse_03", nameTr = "Eko Sera Zirvesi", perkTr = "Çilek büyüme hızı +%15 & bereket", parcelIndex = 8, sortOrder = 160, startsUnlocked = false, unlockCost = 5600, baseUpgradeCost = 2800, localPos = new Vector3(0f, 0f, 1.4f), buildingPrefab = pfStrawberryPlot }
            };

            // 7. Portrait 9:16 UI_MasterRoot Prefab (with scrollable Upgrade Sheet & locked/unlocked Market handling!)
            GameObject pfUiMaster = BuildUiMasterPrefab(roundedSprite, circleSprite, allProducts, allSlots);

            // 8. Scenes: Boot.unity, Dev Sandboxes, and FarmMain.unity
            BuildBootScene(db);
            BuildDevSandboxScenes(warmProfile, pfPlayer, pfUiMaster, pfWheatPlot, pfMill, pfBarn);
            BuildFarmMainScene(
                db, warmProfile, matPalette,
                pfPlayer, pfUiMaster,
                pfFarmhouse, pfStarterBox, pfDock,
                pfObsBush, pfObsTree, pfObsRock,
                pfPropFence, pfPropBarrels, pfPropSacks, pfPropFlowers, pfPropCobble,
                parcelSOs, allSlots);

            // 9. EditorBuildSettings (0: Boot.unity, 1: FarmMain.unity)
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/_Project/Scenes/Boot.unity", true),
                new EditorBuildSettingsScene(FarmMainScenePath, true)
            };

            // Reset old save so user experiences clean 0-Cash progressive start immediately!
            ResetSaveFiles();

            File.WriteAllText(AutoBuildVersionPath, CurrentSetupVersion);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return "Detaylı 3D modeller, yüzey dokuları/normal map, çevre dekorları ve FarmMain.unity başarıyla güncellendi!";
        }

        private static void EnsureDirectories()
        {
            string[] dirs =
            {
                PaletteDir, ModelsDir, UiSpritesDir,
                "Assets/Resources",
                "Assets/_Project/Data/Balance",
                "Assets/_Project/Data/Products",
                "Assets/_Project/Data/Buildings",
                "Assets/_Project/Data/Parcels",
                "Assets/_Project/Data/StoneShop",
                "Assets/_Project/Data/Boosts",
                "Assets/_Project/Prefabs/World",
                "Assets/_Project/Prefabs/Buildings",
                "Assets/_Project/Prefabs/Actors",
                "Assets/_Project/Prefabs/UI",
                "Assets/_Project/Scenes",
                "Assets/_Project/Scenes/Dev"
            };
            foreach (string d in dirs)
            {
                if (!Directory.Exists(d))
                    Directory.CreateDirectory(d);
            }
        }

        private static Sprite CreateOrUpdateRoundedSprite(string assetPath, int size, int radius, Vector4 border)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float r = Mathf.Max(1f, radius);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float px = x + 0.5f;
                    float py = y + 0.5f;
                    float cx = Mathf.Clamp(px, r, size - r);
                    float cy = Mathf.Clamp(py, r, size - r);
                    float dist = Mathf.Sqrt((px - cx) * (px - cx) + (py - cy) * (py - cy));
                    float alpha = Mathf.Clamp01(r - dist + 0.5f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();
            File.WriteAllBytes(assetPath, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            var ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (ti != null)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.spriteBorder = border;
                ti.mipmapEnabled = false;
                ti.alphaIsTransparency = true;
                ti.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static void ConfigurePaletteTexture()
        {
            AssetDatabase.ImportAsset(PaletteTexPath, ImportAssetOptions.ForceUpdate);
            var ti = AssetImporter.GetAtPath(PaletteTexPath) as TextureImporter;
            if (ti != null)
            {
                ti.textureType = TextureImporterType.Default;
                ti.wrapMode = TextureWrapMode.Clamp;
                ti.filterMode = FilterMode.Bilinear;
                ti.anisoLevel = 4;
                ti.mipmapEnabled = true;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.SaveAndReimport();
            }

            if (File.Exists(PaletteNormalPath))
            {
                AssetDatabase.ImportAsset(PaletteNormalPath, ImportAssetOptions.ForceUpdate);
                var nti = AssetImporter.GetAtPath(PaletteNormalPath) as TextureImporter;
                if (nti != null)
                {
                    nti.textureType = TextureImporterType.NormalMap;
                    nti.wrapMode = TextureWrapMode.Clamp;
                    nti.filterMode = FilterMode.Bilinear;
                    nti.anisoLevel = 4;
                    nti.mipmapEnabled = true;
                    nti.textureCompression = TextureImporterCompression.Uncompressed;
                    nti.SaveAndReimport();
                }
            }
        }

        private static Material CreateOrUpdateLitMaterial(string path, Texture2D baseMap, Texture2D normalMap, Color baseColor, float smoothness, float metallic, bool transparent)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.shader = shader;
            }

            mat.SetColor("_BaseColor", baseColor);
            mat.SetTexture("_BaseMap", baseMap);
            mat.SetFloat("_Smoothness", smoothness);
            mat.SetFloat("_Metallic", metallic);
            if (normalMap != null)
            {
                mat.SetTexture("_BumpMap", normalMap);
                mat.SetFloat("_BumpScale", 0.90f);
                mat.EnableKeyword("_NORMALMAP");
            }
            else
            {
                mat.SetTexture("_BumpMap", null);
                mat.DisableKeyword("_NORMALMAP");
            }
            mat.enableInstancing = true;

            if (transparent)
            {
                mat.SetFloat("_Surface", 1f);
                mat.SetFloat("_Blend", 0f);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            }
            else
            {
                mat.SetFloat("_Surface", 0f);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
                mat.SetInt("_ZWrite", 1);
                mat.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = -1;
            }

            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void ConfigureAllFbxModels(Material matPalette, Material matGlass)
        {
            AssetDatabase.Refresh();
            string[] guids = AssetDatabase.FindAssets("t:Model", new[] { ModelsDir });
            foreach (string guid in guids)
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                var mi = AssetImporter.GetAtPath(p) as ModelImporter;
                if (mi == null) continue;

                mi.importCameras = false;
                mi.importLights = false;
                mi.importBlendShapes = false;
                mi.animationType = ModelImporterAnimationType.None;
                mi.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
                mi.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), "M_FarmPalette_Lit"), matPalette);
                mi.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), "M_EcoGlass_Trans"), matGlass);
                mi.SaveAndReimport();
            }
        }

        private static void ConfigureUrpAsset(string assetPath)
        {
            var urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(assetPath);
            if (urp == null) return;

            var so = new SerializedObject(urp);
            SetPropBool(so, "m_UseSRPBatcher", true);
            SetPropBool(so, "m_SupportsHDR", true);
            SetPropInt(so, "m_MSAA", 2);
            SetPropFloat(so, "m_RenderScale", 1.0f);
            SetPropInt(so, "m_MainLightShadowmapResolution", 1024);
            SetPropInt(so, "m_AdditionalLightsRenderingMode", 0);
            SetPropFloat(so, "m_ShadowDistance", 55f);
            SetPropInt(so, "m_ShadowCascadeCount", 2);
            SetPropBool(so, "m_SoftShadowsSupported", true);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(urp);
        }

        private static VolumeProfile CreateOrUpdateVolumeProfile(string path)
        {
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile != null)
                AssetDatabase.DeleteAsset(path);

            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);

            var tone = profile.Add<Tonemapping>(false);
            tone.active = true;
            tone.mode.overrideState = true;
            tone.mode.value = TonemappingMode.ACES;
            tone.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
            AssetDatabase.AddObjectToAsset(tone, profile);

            var colorAdj = profile.Add<ColorAdjustments>(false);
            colorAdj.active = true;
            colorAdj.postExposure.overrideState = true;
            colorAdj.postExposure.value = 0.15f;
            colorAdj.contrast.overrideState = true;
            colorAdj.contrast.value = 6f;
            colorAdj.saturation.overrideState = true;
            colorAdj.saturation.value = 12f;
            colorAdj.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
            AssetDatabase.AddObjectToAsset(colorAdj, profile);

            var bloom = profile.Add<Bloom>(false);
            bloom.active = true;
            bloom.threshold.overrideState = true;
            bloom.threshold.value = 1.15f;
            bloom.intensity.overrideState = true;
            bloom.intensity.value = 0.25f;
            bloom.scatter.overrideState = true;
            bloom.scatter.value = 0.55f;
            bloom.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
            AssetDatabase.AddObjectToAsset(bloom, profile);

            EditorUtility.SetDirty(profile);
            return profile;
        }

        private static GameObject CreateSimpleModelPrefab(string fbxName, string prefabPath)
        {
            var root = new GameObject(fbxName);
            AttachModel(root.transform, fbxName);
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            UnityEngine.Object.DestroyImmediate(root);
            return saved;
        }

        private static GameObject BuildStarterSellBoxPrefab(string prefabName, string fbxName)
        {
            var root = new GameObject(prefabName);
            AttachModel(root.transform, fbxName);

            var col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(1.6f, 1.0f, 1.2f);
            col.center = new Vector3(0f, 0.5f, 0f);

            var obs = root.AddComponent<NavMeshObstacle>();
            obs.shape = NavMeshObstacleShape.Box;
            obs.size = col.size;
            obs.center = col.center;
            obs.carving = true;

            TMP_Text label = CreateWorldLabel(root.transform, "WorldLabel", new Vector3(0f, 2.25f, 0f), "Köy Sipariş Kutusu\nAnında Sat (1x)", 2.7f);
            var box = root.AddComponent<StarterSellBox>();
            var so = new SerializedObject(box);
            so.FindProperty("sellRadius").floatValue = 2.7f;
            so.FindProperty("unloadInterval").floatValue = 0.14f;
            so.FindProperty("worldLabel").objectReferenceValue = label;
            so.ApplyModifiedPropertiesWithoutUndo();

            string path = $"Assets/_Project/Prefabs/Buildings/{prefabName}.prefab";
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return saved;
        }

        private static GameObject BuildStaticBuildingPrefab(string prefabName, string fbxName, Vector3 colliderSize, bool carveNavMesh, string optionalLabel = null)
        {
            var root = new GameObject(prefabName);
            AttachModel(root.transform, fbxName);
            var col = root.AddComponent<BoxCollider>();
            col.size = colliderSize;
            col.center = new Vector3(0f, colliderSize.y * 0.5f, 0f);

            if (carveNavMesh)
            {
                var obs = root.AddComponent<NavMeshObstacle>();
                obs.shape = NavMeshObstacleShape.Box;
                obs.size = colliderSize;
                obs.center = col.center;
                obs.carving = true;
            }

            if (!string.IsNullOrEmpty(optionalLabel))
                CreateWorldLabel(root.transform, "WorldLabel", new Vector3(0f, colliderSize.y + 0.8f, 0f), optionalLabel, 2.8f);

            string path = $"Assets/_Project/Prefabs/Buildings/{prefabName}.prefab";
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return saved;
        }

        private static GameObject BuildBarnPrefab(string prefabName, string fbxName)
        {
            var root = new GameObject(prefabName);
            AttachModel(root.transform, fbxName);

            var col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(4.6f, 3.6f, 4.0f);
            col.center = new Vector3(0f, 1.8f, 0f);

            var obs = root.AddComponent<NavMeshObstacle>();
            obs.shape = NavMeshObstacleShape.Box;
            obs.size = col.size;
            obs.center = col.center;
            obs.carving = true;

            TMP_Text label = CreateWorldLabel(root.transform, "WorldLabel", new Vector3(0f, 4.9f, 0f), "Ambar Sv.1\n0/40", 3.2f);
            var barn = root.AddComponent<BarnStorage>();
            var so = new SerializedObject(barn);
            so.FindProperty("worldStatusLabel").objectReferenceValue = label;
            so.FindProperty("dropRadius").floatValue = 4.2f;
            so.ApplyModifiedPropertiesWithoutUndo();

            string path = $"Assets/_Project/Prefabs/Buildings/{prefabName}.prefab";
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return saved;
        }

        private static GameObject BuildCropPlotPrefab(string prefabName, string plotFbx, string s1Fbx, string s2Fbx, string s3Fbx, ProductSO prod, Material windMat)
        {
            var root = new GameObject(prefabName);
            AttachModel(root.transform, plotFbx);

            var swayRoot = new GameObject("SwayRoot");
            swayRoot.transform.SetParent(root.transform, false);
            swayRoot.transform.localPosition = new Vector3(0f, 0.16f, 0f);

            GameObject s1 = AttachModel(swayRoot.transform, s1Fbx, "Stage1");
            GameObject s2 = AttachModel(swayRoot.transform, s2Fbx, "Stage2");
            GameObject s3 = AttachModel(swayRoot.transform, s3Fbx, "Stage3");

            foreach (var go in new[] { s1, s2, s3 })
            {
                if (go == null) continue;
                foreach (var mr in go.GetComponentsInChildren<MeshRenderer>(true))
                    mr.sharedMaterial = windMat;
            }

            if (s1 != null) s1.SetActive(false);
            if (s2 != null) s2.SetActive(false);
            if (s3 != null) s3.SetActive(true);

            float labelY = plotFbx.Contains("Greenhouse") ? 3.8f : 1.75f;
            TMP_Text label = CreateWorldLabel(root.transform, "WorldLabel", new Vector3(0f, labelY, 0f), prod.displayNameTr, 2.7f);

            var plot = root.AddComponent<CropPlot>();
            var so = new SerializedObject(plot);
            so.FindProperty("cropProduct").objectReferenceValue = prod;
            so.FindProperty("stage1Visual").objectReferenceValue = s1;
            so.FindProperty("stage2Visual").objectReferenceValue = s2;
            so.FindProperty("stage3Visual").objectReferenceValue = s3;
            so.FindProperty("swayRoot").objectReferenceValue = swayRoot.transform;
            so.FindProperty("worldStatusLabel").objectReferenceValue = label;
            so.FindProperty("harvestRadius").floatValue = plotFbx.Contains("Greenhouse") ? 3.8f : 2.6f;
            so.ApplyModifiedPropertiesWithoutUndo();

            string path = $"Assets/_Project/Prefabs/Buildings/{prefabName}.prefab";
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return saved;
        }

        private static GameObject BuildProcessingPrefab(string prefabName, string fbxName, string instanceId, BuildingSO bldSO, bool findBlades)
        {
            var root = new GameObject(prefabName);
            GameObject model = AttachModel(root.transform, fbxName);

            var col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(3.8f, 3.6f, 3.6f);
            col.center = new Vector3(0f, 1.8f, 0f);

            var obs = root.AddComponent<NavMeshObstacle>();
            obs.shape = NavMeshObstacleShape.Box;
            obs.size = col.size;
            obs.center = col.center;
            obs.carving = true;

            Transform blades = null;
            if (findBlades && model != null)
                blades = model.transform.Find("Blades");

            TMP_Text label = CreateWorldLabel(root.transform, "WorldLabel", new Vector3(0f, findBlades ? 5.6f : 4.1f, 0f), bldSO.displayNameTr, 3.0f);

            var proc = root.AddComponent<ProcessingBuilding>();
            var so = new SerializedObject(proc);
            so.FindProperty("buildingData").objectReferenceValue = bldSO;
            so.FindProperty("rotatingPart").objectReferenceValue = blades;
            so.FindProperty("rotateAxis").vector3Value = new Vector3(0f, 0f, 95f);
            so.FindProperty("worldStatusLabel").objectReferenceValue = label;
            so.FindProperty("interactRadius").floatValue = 4.0f;
            so.ApplyModifiedPropertiesWithoutUndo();

            string path = $"Assets/_Project/Prefabs/Buildings/{prefabName}.prefab";
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return saved;
        }

        private static GameObject BuildMarketPrefab(string prefabName, string fbxName)
        {
            var root = new GameObject(prefabName);
            AttachModel(root.transform, fbxName);

            var col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(4.5f, 2.8f, 2.8f);
            col.center = new Vector3(0f, 1.4f, 0f);

            var obs = root.AddComponent<NavMeshObstacle>();
            obs.shape = NavMeshObstacleShape.Box;
            obs.size = col.size;
            obs.center = col.center;
            obs.carving = true;

            TMP_Text label = CreateWorldLabel(root.transform, "WorldLabel", new Vector3(0f, 3.6f, 0f), "Pazar Sv.1 (1.25x)", 3.0f);

            var market = root.AddComponent<MarketStallManager>();
            var so = new SerializedObject(market);
            so.FindProperty("baseSaleDurationSeconds").floatValue = 4.5f;
            so.FindProperty("cashBoxCollectRadius").floatValue = 3.8f;
            so.FindProperty("worldStatusLabel").objectReferenceValue = label;
            so.ApplyModifiedPropertiesWithoutUndo();

            string path = $"Assets/_Project/Prefabs/Buildings/{prefabName}.prefab";
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return saved;
        }

        private static GameObject BuildStoneQuarryPrefab(string prefabName, string fbxName)
        {
            var root = new GameObject(prefabName);
            AttachModel(root.transform, fbxName);

            var col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(4.6f, 2.8f, 4.2f);
            col.center = new Vector3(0f, 1.4f, 0.2f);

            var obs = root.AddComponent<NavMeshObstacle>();
            obs.shape = NavMeshObstacleShape.Box;
            obs.size = col.size;
            obs.center = col.center;
            obs.carving = true;

            TMP_Text label = CreateWorldLabel(root.transform, "WorldLabel", new Vector3(0f, 3.6f, 0f), "Taş Ocağı Sv.1", 3.1f);

            var quarry = root.AddComponent<StoneQuarry>();
            var so = new SerializedObject(quarry);
            so.FindProperty("baseCycleSeconds").floatValue = 14f;
            so.FindProperty("stonePerCycle").intValue = 1;
            so.FindProperty("baseMaxStoredStone").intValue = 5;
            so.FindProperty("collectRadius").floatValue = 4.0f;
            so.FindProperty("worldStatusLabel").objectReferenceValue = label;
            so.ApplyModifiedPropertiesWithoutUndo();

            string path = $"Assets/_Project/Prefabs/Buildings/{prefabName}.prefab";
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return saved;
        }

        private static GameObject BuildObstaclePrefab(string prefabName, string fbxName, int defaultStone, Vector3 bounds)
        {
            var root = new GameObject(prefabName);
            AttachModel(root.transform, fbxName);

            var col = root.AddComponent<BoxCollider>();
            col.size = bounds;
            col.center = new Vector3(0f, bounds.y * 0.5f, 0f);

            var navObs = root.AddComponent<NavMeshObstacle>();
            navObs.shape = NavMeshObstacleShape.Box;
            navObs.size = bounds;
            navObs.center = col.center;
            navObs.carving = true;

            TMP_Text label = CreateWorldLabel(root.transform, "WorldLabel", new Vector3(0f, bounds.y + 0.55f, 0f), defaultStone > 0 ? $"+{defaultStone} Taş" : "Temizle", 2.4f);

            var clearable = root.AddComponent<ClearableObstacle>();
            var so = new SerializedObject(clearable);
            so.FindProperty("stoneReward").intValue = defaultStone;
            so.FindProperty("clearDuration").floatValue = 0.7f;
            so.FindProperty("clearRadius").floatValue = 2.6f;
            so.FindProperty("worldLabel").objectReferenceValue = label;
            so.ApplyModifiedPropertiesWithoutUndo();

            string path = $"Assets/_Project/Prefabs/World/{prefabName}.prefab";
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return saved;
        }

        private static GameObject BuildPlayerFarmerPrefab()
        {
            var root = new GameObject("PlayerFarmer");
            var cc = root.AddComponent<CharacterController>();
            cc.height = 1.75f;
            cc.radius = 0.36f;
            cc.center = new Vector3(0f, 0.88f, 0f);
            cc.stepOffset = 0.35f;

            var visualRoot = new GameObject("VisualRoot");
            visualRoot.transform.SetParent(root.transform, false);
            AttachModel(visualRoot.transform, "CHR_Farmer");

            var stackAnchor = new GameObject("CarryStackAnchor");
            stackAnchor.transform.SetParent(visualRoot.transform, false);
            stackAnchor.transform.localPosition = new Vector3(0f, 0.95f, -0.34f);

            var stack = root.AddComponent<CarryStackController>();
            var soStack = new SerializedObject(stack);
            soStack.FindProperty("stackAnchor").objectReferenceValue = stackAnchor.transform;
            soStack.FindProperty("baseCapacity").intValue = 7;
            soStack.FindProperty("verticalStep").floatValue = 0.22f;
            soStack.ApplyModifiedPropertiesWithoutUndo();

            var farmer = root.AddComponent<FarmerController>();
            var soFarmer = new SerializedObject(farmer);
            soFarmer.FindProperty("carryStack").objectReferenceValue = stack;
            soFarmer.FindProperty("visualRoot").objectReferenceValue = visualRoot.transform;
            soFarmer.FindProperty("moveSpeed").floatValue = 5.6f;
            soFarmer.ApplyModifiedPropertiesWithoutUndo();

            string path = "Assets/_Project/Prefabs/Actors/PlayerFarmer.prefab";
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return saved;
        }

        private static GameObject BuildUiMasterPrefab(Sprite roundedSprite, Sprite circleSprite, ProductSO[] products, SlotSpec[] allSlots)
        {
            var canvasGo = new GameObject("UI_MasterRoot");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            var scaler = canvasGo.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            var hud = canvasGo.AddComponent<HudView>();

            var safeRoot = CreateUiRect("SafeAreaRoot", canvasGo.transform);
            StretchFull(safeRoot);
            safeRoot.gameObject.AddComponent<SafeAreaFitter>();

            // 1. Floating Joystick Touch Zone
            var joyZone = CreateUiRect("JoystickTouchZone", safeRoot);
            joyZone.anchorMin = new Vector2(0f, 0f);
            joyZone.anchorMax = new Vector2(1f, 1f);
            joyZone.offsetMin = new Vector2(0f, 190f);
            joyZone.offsetMax = new Vector2(0f, -230f);
            var joyZoneImg = joyZone.gameObject.AddComponent<UnityEngine.UI.Image>();
            joyZoneImg.color = new Color(0f, 0f, 0f, 0f);
            joyZoneImg.raycastTarget = true;

            var joyRing = CreateUiRect("JoystickRing", joyZone);
            joyRing.anchorMin = new Vector2(0.5f, 0.5f);
            joyRing.anchorMax = new Vector2(0.5f, 0.5f);
            joyRing.sizeDelta = new Vector2(210f, 210f);
            var ringImg = joyRing.gameObject.AddComponent<UnityEngine.UI.Image>();
            ringImg.sprite = circleSprite;
            ringImg.color = new Color(1f, 0.97f, 0.90f, 0.38f);
            ringImg.raycastTarget = false;

            var joyKnob = CreateUiRect("JoystickKnob", joyRing);
            joyKnob.anchorMin = new Vector2(0.5f, 0.5f);
            joyKnob.anchorMax = new Vector2(0.5f, 0.5f);
            joyKnob.sizeDelta = new Vector2(92f, 92f);
            var knobImg = joyKnob.gameObject.AddComponent<UnityEngine.UI.Image>();
            knobImg.sprite = circleSprite;
            knobImg.color = Hex("#E8B931", 0.92f);
            knobImg.raycastTarget = false;

            var floatingJoystick = joyZone.gameObject.AddComponent<FloatingJoystick>();
            var soJoy = new SerializedObject(floatingJoystick);
            soJoy.FindProperty("joystickRing").objectReferenceValue = joyRing;
            soJoy.FindProperty("joystickKnob").objectReferenceValue = joyKnob;
            soJoy.FindProperty("maxRadius").floatValue = 82f;
            soJoy.ApplyModifiedPropertiesWithoutUndo();

            // 2. TopHudBar
            var topBar = CreateSlicedPanel("TopHudBar", safeRoot, roundedSprite, Hex("#3B2618", 0.94f));
            topBar.anchorMin = new Vector2(0f, 1f);
            topBar.anchorMax = new Vector2(1f, 1f);
            topBar.pivot = new Vector2(0.5f, 1f);
            topBar.anchoredPosition = new Vector2(0f, -12f);
            topBar.sizeDelta = new Vector2(-32f, 212f);

            var topRow = CreateUiRect("TopCurrencyRow", topBar);
            topRow.anchorMin = new Vector2(0f, 1f);
            topRow.anchorMax = new Vector2(1f, 1f);
            topRow.pivot = new Vector2(0.5f, 1f);
            topRow.anchoredPosition = new Vector2(0f, -14f);
            topRow.sizeDelta = new Vector2(-28f, 84f);
            var topHlg = topRow.gameObject.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>();
            topHlg.spacing = 12f;
            topHlg.childControlWidth = true;
            topHlg.childControlHeight = true;
            topHlg.childForceExpandWidth = true;
            topHlg.childForceExpandHeight = true;

            var lvlBadge = CreateSlicedPanel("LevelBadge", topRow, roundedSprite, Hex("#5C3D28"));
            TMP_Text levelText = CreateTmpLabel("LevelText", lvlBadge, "Sv.1", 28f, FontStyles.Bold, Hex("#FFF8EC"), TextAlignmentOptions.Center);
            levelText.rectTransform.offsetMin = new Vector2(8f, 24f);
            levelText.rectTransform.offsetMax = new Vector2(-8f, -4f);

            var xpBg = CreateSlicedPanel("XpBarBg", lvlBadge, roundedSprite, Hex("#26170E"));
            xpBg.anchorMin = new Vector2(0.08f, 0.12f);
            xpBg.anchorMax = new Vector2(0.92f, 0.30f);
            xpBg.offsetMin = Vector2.zero;
            xpBg.offsetMax = Vector2.zero;

            var xpFillRect = CreateUiRect("XpBarFill", xpBg);
            StretchFull(xpFillRect);
            var xpFillImg = xpFillRect.gameObject.AddComponent<UnityEngine.UI.Image>();
            xpFillImg.sprite = roundedSprite;
            xpFillImg.type = UnityEngine.UI.Image.Type.Filled;
            xpFillImg.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
            xpFillImg.fillAmount = 0f;
            xpFillImg.color = Hex("#75D465");
            xpFillImg.raycastTarget = false;

            TMP_Text cashText = CreateCurrencyPill("CashBadge", topRow, roundedSprite, Hex("#5C3D28"), "Para: 0", Hex("#FFD966"));
            TMP_Text emeraldsText = CreateCurrencyPill("EmeraldBadge", topRow, roundedSprite, Hex("#204B3A"), "Zümrüt: 10", Hex("#7FFFD4"));
            TMP_Text stoneText = CreateCurrencyPill("StoneBadge", topRow, roundedSprite, Hex("#475259"), "Taş: 0", Hex("#E2E8F0"));

            TMP_Text carryBarnText = CreateTmpLabel("CarryAndBarnText", topBar, "Sırt: 0/7   |   Ambar: Kilitli (35 Para)", 24f, FontStyles.Bold, Hex("#FFE7A3"), TextAlignmentOptions.Center);
            carryBarnText.rectTransform.anchorMin = new Vector2(0f, 0f);
            carryBarnText.rectTransform.anchorMax = new Vector2(1f, 0f);
            carryBarnText.rectTransform.pivot = new Vector2(0.5f, 0f);
            carryBarnText.rectTransform.anchoredPosition = new Vector2(0f, 64f);
            carryBarnText.rectTransform.sizeDelta = new Vector2(-32f, 40f);

            var objStrip = CreateSlicedPanel("ObjectiveBanner", topBar, roundedSprite, Hex("#2A1A10", 0.9f));
            objStrip.anchorMin = new Vector2(0f, 0f);
            objStrip.anchorMax = new Vector2(1f, 0f);
            objStrip.pivot = new Vector2(0.5f, 0f);
            objStrip.anchoredPosition = new Vector2(0f, 10f);
            objStrip.sizeDelta = new Vector2(-28f, 50f);
            TMP_Text objectiveText = CreateTmpLabel("ObjectiveText", objStrip, "Adım 1: Tarla #1'den Buğday biç -> Köy Kutusu'na sat -> Pazar Alanı'nı (20 Para) al!", 20f, FontStyles.Normal, Hex("#FFF8EC"), TextAlignmentOptions.Center);
            StretchFull(objectiveText.rectTransform, 14f, 4f);

            var toastPanel = CreateSlicedPanel("ToastBanner", safeRoot, roundedSprite, Hex("#2EA86F", 0.96f));
            toastPanel.anchorMin = new Vector2(0.5f, 1f);
            toastPanel.anchorMax = new Vector2(0.5f, 1f);
            toastPanel.pivot = new Vector2(0.5f, 1f);
            toastPanel.anchoredPosition = new Vector2(0f, -238f);
            toastPanel.sizeDelta = new Vector2(820f, 64f);
            TMP_Text toastText = CreateTmpLabel("ToastText", toastPanel, "", 25f, FontStyles.Bold, Color.white, TextAlignmentOptions.Center);
            StretchFull(toastText.rectTransform, 16f, 6f);

            var (mapBtn, mapBtnLabel) = CreateStyledButton("MapToggleButton", safeRoot, roundedSprite, Hex("#3B2618", 0.92f), "Harita", 26f, Hex("#FFF8EC"));
            var mapRect = mapBtn.GetComponent<RectTransform>();
            mapRect.anchorMin = new Vector2(0f, 0.5f);
            mapRect.anchorMax = new Vector2(0f, 0.5f);
            mapRect.pivot = new Vector2(0f, 0.5f);
            mapRect.anchoredPosition = new Vector2(24f, 220f);
            mapRect.sizeDelta = new Vector2(176f, 78f);

            // 3. BottomSheetContainer (responsive anchors so TopHudBar & BottomNavBar stay clean on any aspect ratio!)
            var sheetRect = CreateSlicedPanel("BottomSheetContainer", safeRoot, roundedSprite, Hex("#FFF8EC", 0.98f));
            sheetRect.anchorMin = new Vector2(0f, 0f);
            sheetRect.anchorMax = new Vector2(1f, 0.74f);
            sheetRect.offsetMin = new Vector2(16f, 182f);
            sheetRect.offsetMax = new Vector2(-16f, 0f);
            sheetRect.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;

            var sheetHeader = CreateSlicedPanel("SheetHeader", sheetRect, roundedSprite, Hex("#5C3D28"));
            sheetHeader.anchorMin = new Vector2(0f, 1f);
            sheetHeader.anchorMax = new Vector2(1f, 1f);
            sheetHeader.pivot = new Vector2(0.5f, 1f);
            sheetHeader.anchoredPosition = new Vector2(0f, -12f);
            sheetHeader.sizeDelta = new Vector2(-24f, 88f);

            TMP_Text sheetTitle = CreateTmpLabel("SheetTitle", sheetHeader, "İnşa Et & Geliştir", 30f, FontStyles.Bold, Hex("#FFF8EC"), TextAlignmentOptions.MidlineLeft);
            sheetTitle.rectTransform.offsetMin = new Vector2(26f, 8f);
            sheetTitle.rectTransform.offsetMax = new Vector2(-130f, -8f);

            var (closeBtn, _) = CreateStyledButton("CloseSheetButton", sheetHeader, roundedSprite, Hex("#C8553D"), "Kapat", 24f, Color.white);
            var closeRect = closeBtn.GetComponent<RectTransform>();
            closeRect.anchorMin = new Vector2(1f, 0.5f);
            closeRect.anchorMax = new Vector2(1f, 0.5f);
            closeRect.pivot = new Vector2(1f, 0.5f);
            closeRect.anchoredPosition = new Vector2(-14f, 0f);
            closeRect.sizeDelta = new Vector2(120f, 62f);

            GameObject tabMarket = BuildMarketTabContent(sheetRect, roundedSprite, products);
            GameObject tabPc = BuildInfoTabContent(sheetRect, roundedSprite, "Çiftlik PC Sipariş Terminali", "Önce 70 Para ile Çiftlik PC Köşesini inşa et! Faz 2'de müşteri paket siparişleri ve 3D Nakliye Kamyonu ile +%40-60 bonus Para & XP kazanacaksın.");
            GameObject tabUpgrade = BuildScrollableUpgradeTabContent(sheetRect, roundedSprite, allSlots);
            GameObject tabStone = BuildInfoTabContent(sheetRect, roundedSprite, "Özel Taş Mağazası", "Parsel 3'teki Taş Ocağı'ndan ve kaya engellerinden topladığın Taşlar şimdiden kaydoluyor! 8 kalıcı yükseltme Faz 2'de açılır.");
            GameObject tabShop = BuildInfoTabContent(sheetRect, roundedSprite, "Zümrüt Mağazası & Boostlar", "Seviye atladıkça kazandığın Zümrütler şimdiden birikiyor! 5/10/30 dk 2x Hız & 2x Kazanç paketleri Faz 2'de açılır.");

            var sheetCtrl = canvasGo.AddComponent<BottomSheetController>();
            var soSheet = new SerializedObject(sheetCtrl);
            soSheet.FindProperty("sheetContainer").objectReferenceValue = sheetRect;
            soSheet.FindProperty("sheetTitleText").objectReferenceValue = sheetTitle;
            soSheet.FindProperty("closeButton").objectReferenceValue = closeBtn;
            var tabsProp = soSheet.FindProperty("tabContents");
            tabsProp.arraySize = 5;
            tabsProp.GetArrayElementAtIndex(0).objectReferenceValue = tabMarket;
            tabsProp.GetArrayElementAtIndex(1).objectReferenceValue = tabPc;
            tabsProp.GetArrayElementAtIndex(2).objectReferenceValue = tabUpgrade;
            tabsProp.GetArrayElementAtIndex(3).objectReferenceValue = tabStone;
            tabsProp.GetArrayElementAtIndex(4).objectReferenceValue = tabShop;
            soSheet.ApplyModifiedPropertiesWithoutUndo();

            sheetRect.gameObject.SetActive(false);

            // 4. BottomNavBar
            var bottomBar = CreateSlicedPanel("BottomNavBar", safeRoot, roundedSprite, Hex("#3B2618", 0.96f));
            bottomBar.anchorMin = new Vector2(0f, 0f);
            bottomBar.anchorMax = new Vector2(1f, 0f);
            bottomBar.pivot = new Vector2(0.5f, 0f);
            bottomBar.anchoredPosition = new Vector2(0f, 10f);
            bottomBar.sizeDelta = new Vector2(-24f, 162f);

            var navHlg = bottomBar.gameObject.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>();
            navHlg.padding = new RectOffset(14, 14, 14, 14);
            navHlg.spacing = 12f;
            navHlg.childControlWidth = true;
            navHlg.childControlHeight = true;
            navHlg.childForceExpandWidth = true;
            navHlg.childForceExpandHeight = true;

            string[] navNames = { "Pazar", "Çiftlik PC", "İnşa & Geliştir", "Taş Ocağı", "Mağaza" };
            string[] navColors = { "#2EA86F", "#3B6EA5", "#D1863E", "#6C7A86", "#8E5EA2" };
            var navBtns = new UnityEngine.UI.Button[5];
            for (int i = 0; i < 5; i++)
            {
                var (btn, _) = CreateStyledButton($"NavTab_{i}_{navNames[i]}", bottomBar, roundedSprite, Hex(navColors[i]), navNames[i], 23f, Color.white);
                navBtns[i] = btn;
            }

            var soHud = new SerializedObject(hud);
            soHud.FindProperty("levelText").objectReferenceValue = levelText;
            soHud.FindProperty("xpFillImage").objectReferenceValue = xpFillImg;
            soHud.FindProperty("cashText").objectReferenceValue = cashText;
            soHud.FindProperty("emeraldsText").objectReferenceValue = emeraldsText;
            soHud.FindProperty("stoneText").objectReferenceValue = stoneText;
            soHud.FindProperty("carryAndBarnText").objectReferenceValue = carryBarnText;
            soHud.FindProperty("objectiveBannerText").objectReferenceValue = objectiveText;
            soHud.FindProperty("toastText").objectReferenceValue = toastText;
            soHud.FindProperty("mapToggleButton").objectReferenceValue = mapBtn;
            soHud.FindProperty("mapToggleLabel").objectReferenceValue = mapBtnLabel;
            soHud.FindProperty("bottomSheet").objectReferenceValue = sheetCtrl;
            var navArr = soHud.FindProperty("bottomTabButtons");
            navArr.arraySize = 5;
            for (int i = 0; i < 5; i++)
                navArr.GetArrayElementAtIndex(i).objectReferenceValue = navBtns[i];
            soHud.ApplyModifiedPropertiesWithoutUndo();

            string path = "Assets/_Project/Prefabs/UI/UI_MasterRoot.prefab";
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(canvasGo, path);
            UnityEngine.Object.DestroyImmediate(canvasGo);
            return saved;
        }

        private static GameObject BuildMarketTabContent(RectTransform parent, Sprite roundedSprite, ProductSO[] products)
        {
            var root = CreateUiRect("TabContent_Market", parent);
            root.anchorMin = new Vector2(0f, 0f);
            root.anchorMax = new Vector2(1f, 1f);
            root.offsetMin = new Vector2(20f, 20f);
            root.offsetMax = new Vector2(-20f, -112f);

            // Locked Market state
            var lockedNotice = CreateSlicedPanel("LockedMarketNotice", root, roundedSprite, Hex("#F3E5CE"));
            StretchFull(lockedNotice);
            TMP_Text lockedTxt = CreateTmpLabel("LockedNoticeText", lockedNotice, "Pazar Alanı Henüz Kurulmadı (20 Para)", 27f, FontStyles.Normal, Hex("#3B2618"), TextAlignmentOptions.Center);
            lockedTxt.rectTransform.anchorMin = new Vector2(0.06f, 0.30f);
            lockedTxt.rectTransform.anchorMax = new Vector2(0.94f, 0.92f);
            lockedTxt.rectTransform.offsetMin = Vector2.zero;
            lockedTxt.rectTransform.offsetMax = Vector2.zero;

            var (buildNowBtn, buildNowTxt) = CreateStyledButton("BuildMarketNowBtn", lockedNotice, roundedSprite, Hex("#D1863E"), "Pazar Alanı'nı İnşa Et (20 Para)", 28f, Color.white);
            var bRect = buildNowBtn.GetComponent<RectTransform>();
            bRect.anchorMin = new Vector2(0.08f, 0.10f);
            bRect.anchorMax = new Vector2(0.92f, 0.24f);
            bRect.offsetMin = Vector2.zero;
            bRect.offsetMax = Vector2.zero;

            // Unlocked Market state
            var unlockedRoot = CreateUiRect("UnlockedMarketRoot", root);
            StretchFull(unlockedRoot);

            var rowsContainer = CreateUiRect("ProductRows", unlockedRoot);
            rowsContainer.anchorMin = new Vector2(0f, 0.24f);
            rowsContainer.anchorMax = new Vector2(1f, 1f);
            rowsContainer.offsetMin = Vector2.zero;
            rowsContainer.offsetMax = Vector2.zero;
            var vlg = rowsContainer.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = true;

            var rowComps = new MarketProductRowUI[products.Length];
            for (int i = 0; i < products.Length; i++)
            {
                var p = products[i];
                var card = CreateSlicedPanel($"Row_{p.id}", rowsContainer, roundedSprite, Hex("#F3E5CE"));

                TMP_Text nameStock = CreateTmpLabel("NameAndStock", card, $"{p.displayNameTr}  Stok: 0", 26f, FontStyles.Bold, Hex("#3B2618"), TextAlignmentOptions.MidlineLeft);
                nameStock.rectTransform.anchorMin = new Vector2(0f, 0.45f);
                nameStock.rectTransform.anchorMax = new Vector2(0.58f, 1f);
                nameStock.rectTransform.offsetMin = new Vector2(20f, 4f);
                nameStock.rectTransform.offsetMax = new Vector2(-8f, -6f);

                TMP_Text price = CreateTmpLabel("PriceText", card, $"{p.baseMarketPrice} Para/ad", 22f, FontStyles.Normal, Hex("#6E472B"), TextAlignmentOptions.MidlineLeft);
                price.rectTransform.anchorMin = new Vector2(0f, 0f);
                price.rectTransform.anchorMax = new Vector2(0.58f, 0.48f);
                price.rectTransform.offsetMin = new Vector2(20f, 6f);
                price.rectTransform.offsetMax = new Vector2(-8f, -2f);

                var (sellOneBtn, _) = CreateStyledButton("SellOneBtn", card, roundedSprite, Hex("#D1863E"), "1 Sat", 23f, Color.white);
                var r1 = sellOneBtn.GetComponent<RectTransform>();
                r1.anchorMin = new Vector2(0.60f, 0.16f);
                r1.anchorMax = new Vector2(0.78f, 0.84f);
                r1.offsetMin = Vector2.zero;
                r1.offsetMax = Vector2.zero;

                var (sellAllBtn, _) = CreateStyledButton("SellAllBtn", card, roundedSprite, Hex("#2EA86F"), "Tümü Sat", 23f, Color.white);
                var r2 = sellAllBtn.GetComponent<RectTransform>();
                r2.anchorMin = new Vector2(0.80f, 0.16f);
                r2.anchorMax = new Vector2(0.98f, 0.84f);
                r2.offsetMin = Vector2.zero;
                r2.offsetMax = Vector2.zero;

                var rowUi = card.gameObject.AddComponent<MarketProductRowUI>();
                var soRow = new SerializedObject(rowUi);
                soRow.FindProperty("product").objectReferenceValue = p;
                soRow.FindProperty("nameAndStockText").objectReferenceValue = nameStock;
                soRow.FindProperty("priceText").objectReferenceValue = price;
                soRow.FindProperty("sellOneButton").objectReferenceValue = sellOneBtn;
                soRow.FindProperty("sellAllButton").objectReferenceValue = sellAllBtn;
                soRow.ApplyModifiedPropertiesWithoutUndo();
                rowComps[i] = rowUi;
            }

            var footer = CreateSlicedPanel("MarketFooter", unlockedRoot, roundedSprite, Hex("#EAD6B8"));
            footer.anchorMin = new Vector2(0f, 0f);
            footer.anchorMax = new Vector2(1f, 0.22f);
            footer.offsetMin = Vector2.zero;
            footer.offsetMax = Vector2.zero;

            TMP_Text statusTxt = CreateTmpLabel("SaleStatusText", footer, "Pazar Sv.1 (1.25x Bonus)", 21f, FontStyles.Bold, Hex("#3B2618"), TextAlignmentOptions.Center);
            statusTxt.rectTransform.anchorMin = new Vector2(0f, 0.66f);
            statusTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            statusTxt.rectTransform.offsetMin = new Vector2(16f, 0f);
            statusTxt.rectTransform.offsetMax = new Vector2(-16f, -6f);

            var progBg = CreateSlicedPanel("SaleProgressBg", footer, roundedSprite, Hex("#5C3D28"));
            progBg.anchorMin = new Vector2(0.04f, 0.48f);
            progBg.anchorMax = new Vector2(0.96f, 0.64f);
            progBg.offsetMin = Vector2.zero;
            progBg.offsetMax = Vector2.zero;

            var progFillRect = CreateUiRect("SaleProgressFill", progBg);
            StretchFull(progFillRect);
            var progFillImg = progFillRect.gameObject.AddComponent<UnityEngine.UI.Image>();
            progFillImg.sprite = roundedSprite;
            progFillImg.type = UnityEngine.UI.Image.Type.Filled;
            progFillImg.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
            progFillImg.fillAmount = 0f;
            progFillImg.color = Hex("#E8B931");
            progFillImg.raycastTarget = false;

            var (collectBtn, collectTxt) = CreateStyledButton("CollectCashButton", footer, roundedSprite, Hex("#2EA86F"), "Kasa Boş (0 Para)", 27f, Color.white);
            var cRect = collectBtn.GetComponent<RectTransform>();
            cRect.anchorMin = new Vector2(0.04f, 0.08f);
            cRect.anchorMax = new Vector2(0.96f, 0.42f);
            cRect.offsetMin = Vector2.zero;
            cRect.offsetMax = Vector2.zero;

            var view = root.gameObject.AddComponent<MarketSheetView>();
            var soView = new SerializedObject(view);
            soView.FindProperty("lockedNoticeRoot").objectReferenceValue = lockedNotice.gameObject;
            soView.FindProperty("lockedNoticeText").objectReferenceValue = lockedTxt;
            soView.FindProperty("buildMarketNowButton").objectReferenceValue = buildNowBtn;
            soView.FindProperty("buildMarketNowButtonText").objectReferenceValue = buildNowTxt;
            soView.FindProperty("unlockedMarketRoot").objectReferenceValue = unlockedRoot.gameObject;
            var rowsProp = soView.FindProperty("rows");
            rowsProp.arraySize = rowComps.Length;
            for (int i = 0; i < rowComps.Length; i++)
                rowsProp.GetArrayElementAtIndex(i).objectReferenceValue = rowComps[i];
            soView.FindProperty("saleStatusText").objectReferenceValue = statusTxt;
            soView.FindProperty("saleProgressBarFill").objectReferenceValue = progFillImg;
            soView.FindProperty("collectCashButton").objectReferenceValue = collectBtn;
            soView.FindProperty("collectCashButtonText").objectReferenceValue = collectTxt;
            soView.ApplyModifiedPropertiesWithoutUndo();

            return root.gameObject;
        }

        private static GameObject BuildScrollableUpgradeTabContent(RectTransform parent, Sprite roundedSprite, SlotSpec[] allSlots)
        {
            // Follows ugui-scrollview-setup.md: ScrollRect -> Viewport (Image + RectMask2D) -> Content (VLG + ContentSizeFitter)
            var scrollRoot = CreateUiRect("TabContent_Upgrade", parent);
            scrollRoot.anchorMin = new Vector2(0f, 0f);
            scrollRoot.anchorMax = new Vector2(1f, 1f);
            scrollRoot.offsetMin = new Vector2(20f, 20f);
            scrollRoot.offsetMax = new Vector2(-20f, -112f);

            var scrollRect = scrollRoot.gameObject.AddComponent<UnityEngine.UI.ScrollRect>();
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.movementType = UnityEngine.UI.ScrollRect.MovementType.Elastic;
            scrollRect.elasticity = 0.08f;
            scrollRect.inertia = true;
            scrollRect.decelerationRate = 0.12f;
            scrollRect.scrollSensitivity = 32f;

            var viewport = CreateUiRect("Viewport", scrollRoot);
            StretchFull(viewport);
            var vpImg = viewport.gameObject.AddComponent<UnityEngine.UI.Image>();
            vpImg.color = new Color(0f, 0f, 0f, 0f);
            vpImg.raycastTarget = true;
            viewport.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();

            var content = CreateUiRect("Content", viewport);
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = new Vector2(0f, 0f);

            var vlg = content.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vlg.padding = new RectOffset(4, 4, 6, 18);
            vlg.spacing = 12f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = content.gameObject.AddComponent<UnityEngine.UI.ContentSizeFitter>();
            csf.horizontalFit = UnityEngine.UI.ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = UnityEngine.UI.ContentSizeFitter.FitMode.PreferredSize;

            scrollRect.viewport = viewport;
            scrollRect.content = content;

            // Section 1: All BuildableSlots (auto-filtered in runtime to show slots in unlocked parcels!)
            var slotRowComps = new List<BuildableSlotRowUI>(allSlots.Length);
            var parcelRowComps = new List<ParcelRowUI>(7);

            int currentParcelSection = 1;
            for (int i = 0; i < allSlots.Length; i++)
            {
                var spec = allSlots[i];
                // Insert parcel unlock row right before that parcel's slots so the progression reads as one seamless timeline!
                while (currentParcelSection < spec.parcelIndex && currentParcelSection < 8)
                {
                    currentParcelSection++;
                    parcelRowComps.Add(CreateParcelRowCard(content, roundedSprite, currentParcelSection));
                }

                slotRowComps.Add(CreateBuildableSlotCard(content, roundedSprite, spec));
            }

            while (currentParcelSection < 8)
            {
                currentParcelSection++;
                parcelRowComps.Add(CreateParcelRowCard(content, roundedSprite, currentParcelSection));
            }

            var sheetView = scrollRoot.gameObject.AddComponent<ParcelUpgradeSheetView>();
            var soSheet = new SerializedObject(sheetView);
            var sArr = soSheet.FindProperty("slotRows");
            sArr.arraySize = slotRowComps.Count;
            for (int i = 0; i < slotRowComps.Count; i++)
                sArr.GetArrayElementAtIndex(i).objectReferenceValue = slotRowComps[i];

            var pArr = soSheet.FindProperty("parcelRows");
            pArr.arraySize = parcelRowComps.Count;
            for (int i = 0; i < parcelRowComps.Count; i++)
                pArr.GetArrayElementAtIndex(i).objectReferenceValue = parcelRowComps[i];
            soSheet.ApplyModifiedPropertiesWithoutUndo();

            return scrollRoot.gameObject;
        }

        private static BuildableSlotRowUI CreateBuildableSlotCard(RectTransform parent, Sprite roundedSprite, SlotSpec spec)
        {
            var card = CreateSlicedPanel($"SlotRow_{spec.slotId}", parent, roundedSprite, Hex("#F3E5CE"));
            var le = card.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            le.preferredHeight = 116f;

            TMP_Text title = CreateTmpLabel("TitleText", card, spec.nameTr, 25f, FontStyles.Bold, Hex("#3B2618"), TextAlignmentOptions.MidlineLeft);
            title.rectTransform.anchorMin = new Vector2(0f, 0.48f);
            title.rectTransform.anchorMax = new Vector2(0.67f, 1f);
            title.rectTransform.offsetMin = new Vector2(20f, 4f);
            title.rectTransform.offsetMax = new Vector2(-8f, -8f);

            TMP_Text sub = CreateTmpLabel("SubtitleText", card, spec.perkTr, 20f, FontStyles.Normal, Hex("#6E472B"), TextAlignmentOptions.MidlineLeft);
            sub.rectTransform.anchorMin = new Vector2(0f, 0f);
            sub.rectTransform.anchorMax = new Vector2(0.67f, 0.50f);
            sub.rectTransform.offsetMin = new Vector2(20f, 8f);
            sub.rectTransform.offsetMax = new Vector2(-8f, -2f);

            var (actBtn, actTxt) = CreateStyledButton("ActionBtn", card, roundedSprite, Hex("#D1863E"), "Satın Al", 22f, Color.white);
            var bRect = actBtn.GetComponent<RectTransform>();
            bRect.anchorMin = new Vector2(0.69f, 0.14f);
            bRect.anchorMax = new Vector2(0.98f, 0.86f);
            bRect.offsetMin = Vector2.zero;
            bRect.offsetMax = Vector2.zero;

            var rowComp = card.gameObject.AddComponent<BuildableSlotRowUI>();
            var so = new SerializedObject(rowComp);
            so.FindProperty("targetSlotId").stringValue = spec.slotId;
            so.FindProperty("titleText").objectReferenceValue = title;
            so.FindProperty("subtitleText").objectReferenceValue = sub;
            so.FindProperty("actionButton").objectReferenceValue = actBtn;
            so.FindProperty("actionButtonBg").objectReferenceValue = actBtn.GetComponent<UnityEngine.UI.Image>();
            so.FindProperty("actionButtonText").objectReferenceValue = actTxt;
            so.ApplyModifiedPropertiesWithoutUndo();
            return rowComp;
        }

        private static ParcelRowUI CreateParcelRowCard(RectTransform parent, Sprite roundedSprite, int parcelIdx)
        {
            var pCard = CreateSlicedPanel($"ParcelRow_{parcelIdx}", parent, roundedSprite, Hex("#EAD6B8"));
            var le = pCard.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            le.preferredHeight = 104f;

            TMP_Text pTitle = CreateTmpLabel("TitleText", pCard, $"Yeni Arsa — Parsel {parcelIdx}", 25f, FontStyles.Bold, Hex("#3B2618"), TextAlignmentOptions.MidlineLeft);
            pTitle.rectTransform.anchorMin = new Vector2(0f, 0f);
            pTitle.rectTransform.anchorMax = new Vector2(0.67f, 1f);
            pTitle.rectTransform.offsetMin = new Vector2(20f, 8f);
            pTitle.rectTransform.offsetMax = new Vector2(-8f, -8f);

            var (uBtn, uTxt) = CreateStyledButton("UnlockBtn", pCard, roundedSprite, Hex("#3B6EA5"), "Arsayı Aç", 23f, Color.white);
            var uRect = uBtn.GetComponent<RectTransform>();
            uRect.anchorMin = new Vector2(0.69f, 0.14f);
            uRect.anchorMax = new Vector2(0.98f, 0.86f);
            uRect.offsetMin = Vector2.zero;
            uRect.offsetMax = Vector2.zero;

            var rowComp = pCard.gameObject.AddComponent<ParcelRowUI>();
            var soRow = new SerializedObject(rowComp);
            soRow.FindProperty("targetParcelIndex").intValue = parcelIdx;
            soRow.FindProperty("titleText").objectReferenceValue = pTitle;
            soRow.FindProperty("unlockButton").objectReferenceValue = uBtn;
            soRow.FindProperty("unlockButtonText").objectReferenceValue = uTxt;
            soRow.ApplyModifiedPropertiesWithoutUndo();
            return rowComp;
        }

        private static GameObject BuildInfoTabContent(RectTransform parent, Sprite roundedSprite, string heading, string desc)
        {
            var root = CreateSlicedPanel($"TabContent_{heading.Substring(0, Math.Min(8, heading.Length))}", parent, roundedSprite, Hex("#F3E5CE"));
            root.anchorMin = new Vector2(0f, 0f);
            root.anchorMax = new Vector2(1f, 1f);
            root.offsetMin = new Vector2(24f, 24f);
            root.offsetMax = new Vector2(-24f, -116f);

            TMP_Text txt = CreateTmpLabel("InfoText", root, $"<b>{heading}</b>\n\n{desc}", 28f, FontStyles.Normal, Hex("#3B2618"), TextAlignmentOptions.Center);
            StretchFull(txt.rectTransform, 40f, 40f);
            return root.gameObject;
        }

        private static void BuildBootScene(GameDatabaseSO db)
        {
            Scene bootScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("BootCamera");
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Hex("#3B2618");
            var camData = camGo.AddComponent<UniversalAdditionalCameraData>();
            camData.renderPostProcessing = false;

            var bootGo = new GameObject("AppBootstrap");
            var boot = bootGo.AddComponent<AppBootstrap>();
            var so = new SerializedObject(boot);
            so.FindProperty("database").objectReferenceValue = db;
            so.FindProperty("autoLoadFarmMainOnStart").boolValue = true;
            so.FindProperty("mainSceneName").stringValue = "FarmMain";
            so.FindProperty("bootSplashSeconds").floatValue = 0.25f;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(bootScene, "Assets/_Project/Scenes/Boot.unity");
        }

        private static void BuildDevSandboxScenes(VolumeProfile warmProfile, GameObject pfPlayer, GameObject pfUi, GameObject pfWheatPlot, GameObject pfMill, GameObject pfBarn)
        {
            Scene art = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SetupLightingAndCamera(null, warmProfile);
            EditorSceneManager.SaveScene(art, "Assets/_Project/Scenes/Dev/Dev_ArtSandbox.unity");

            Scene uiScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SetupLightingAndCamera(null, warmProfile);
            PrefabUtility.InstantiatePrefab(pfUi);
            CreateEventSystem(null);
            EditorSceneManager.SaveScene(uiScene, "Assets/_Project/Scenes/Dev/Dev_UISandbox.unity");

            Scene gp = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "SandboxGround";
            ground.transform.position = new Vector3(0f, -0.25f, 0f);
            ground.transform.localScale = new Vector3(36f, 0.5f, 36f);
            var playerInst = (GameObject)PrefabUtility.InstantiatePrefab(pfPlayer);
            playerInst.transform.position = Vector3.zero;
            SetupLightingAndCamera(playerInst.transform, warmProfile);
            var plotInst = (GameObject)PrefabUtility.InstantiatePrefab(pfWheatPlot);
            plotInst.transform.position = new Vector3(-4f, 0f, 2f);
            var millInst = (GameObject)PrefabUtility.InstantiatePrefab(pfMill);
            millInst.transform.position = new Vector3(4f, 0f, 2f);
            var barnInst = (GameObject)PrefabUtility.InstantiatePrefab(pfBarn);
            barnInst.transform.position = new Vector3(0f, 0f, 6f);
            PrefabUtility.InstantiatePrefab(pfUi);
            CreateEventSystem(null);
            EditorSceneManager.SaveScene(gp, "Assets/_Project/Scenes/Dev/Dev_GameplaySandbox.unity");
        }

        private static void BuildFarmMainScene(
            GameDatabaseSO db,
            VolumeProfile warmProfile,
            Material matPalette,
            GameObject pfPlayer,
            GameObject pfUiMaster,
            GameObject pfFarmhouse,
            GameObject pfStarterBox,
            GameObject pfDock,
            GameObject pfObsBush,
            GameObject pfObsTree,
            GameObject pfObsRock,
            GameObject pfPropFence,
            GameObject pfPropBarrels,
            GameObject pfPropSacks,
            GameObject pfPropFlowers,
            GameObject pfPropCobble,
            ParcelSO[] parcelSOs,
            SlotSpec[] allSlots)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var grpSystems = new GameObject("--- SYSTEMS ---");
            var grpLightCam = new GameObject("--- LIGHTING & CAMERA ---");
            var grpWorld = new GameObject("--- WORLD ---");
            var grpActors = new GameObject("--- ACTORS ---");
            var grpPools = new GameObject("--- POOLS ---");
            var grpUi = new GameObject("--- UI ---");

            new GameObject("VfxPool").transform.SetParent(grpPools.transform, false);
            new GameObject("FloatingTextPool").transform.SetParent(grpPools.transform, false);
            new GameObject("ProductVisualPool").transform.SetParent(grpPools.transform, false);

            var playerInst = (GameObject)PrefabUtility.InstantiatePrefab(pfPlayer, grpActors.transform);
            playerInst.transform.position = new Vector3(0.6f, 0.05f, -2.6f);
            new GameObject("WorkersContainer").transform.SetParent(grpActors.transform, false);

            SetupLightingAndCamera(playerInst.transform, warmProfile, grpLightCam.transform);

            var navRoot = new GameObject("NavMeshSurfaceRoot");
            navRoot.transform.SetParent(grpWorld.transform, false);

            CreateColoredGroundTile("MeadowGround_Main", navRoot.transform, new Vector3(0f, -0.25f, 4f), new Vector3(64f, 0.5f, 64f), matPalette, 12, 0);
            CreateColoredGroundTile("DirtRoad_Main", navRoot.transform, new Vector3(0f, -0.22f, -8.8f), new Vector3(48f, 0.5f, 3.2f), matPalette, 4, 0);

            var roadDockRoot = new GameObject("RoadAndDock");
            roadDockRoot.transform.SetParent(grpWorld.transform, false);
            SpawnPrefab(pfDock, roadDockRoot.transform, new Vector3(7.4f, 0f, -6.2f));
            // Roadside Starter Sell Crate (always open from t=0 so player can sell their very first Wheat!)
            SpawnPrefab(pfStarterBox, roadDockRoot.transform, new Vector3(-0.6f, 0f, -6.4f));

            // High-detail scenic props & farmyard dressing (3D ground kept clean and identical!)
            var decorRoot = new GameObject("EnvironmentDecor");
            decorRoot.transform.SetParent(grpWorld.transform, false);

            // Rustic wooden fences along the roadside (leaving open central entrance around Starter Box & Market)
            float[] fenceXs = { -16f, -13f, -10f, -7f, -4.2f, 11.2f, 14.2f, 17.2f };
            for (int f = 0; f < fenceXs.Length; f++)
                SpawnPrefab(pfPropFence, decorRoot.transform, new Vector3(fenceXs[f], 0f, -7.05f));
            SpawnDecorRotated(pfPropFence, decorRoot.transform, new Vector3(-6.2f, 0f, 3.8f), 90f);
            SpawnDecorRotated(pfPropFence, decorRoot.transform, new Vector3(-6.2f, 0f, 0.8f), 90f);

            // Cobblestone stepping paths connecting Farmhouse -> Yard -> Starter Box & Market
            SpawnDecorRotated(pfPropCobble, decorRoot.transform, new Vector3(-3.6f, 0.01f, 1.3f), 12f);
            SpawnDecorRotated(pfPropCobble, decorRoot.transform, new Vector3(-2.1f, 0.01f, -0.8f), -28f);
            SpawnDecorRotated(pfPropCobble, decorRoot.transform, new Vector3(-0.8f, 0.01f, -4.4f), 6f);
            SpawnDecorRotated(pfPropCobble, decorRoot.transform, new Vector3(1.5f, 0.01f, -2.6f), 42f);
            SpawnDecorRotated(pfPropCobble, decorRoot.transform, new Vector3(2.4f, 0.01f, 0.9f), -18f);

            // Coopered oak barrels & plump grain sack piles
            SpawnDecorRotated(pfPropBarrels, decorRoot.transform, new Vector3(-1.3f, 0f, 3.1f), 25f);
            SpawnDecorRotated(pfPropSacks, decorRoot.transform, new Vector3(-2.1f, 0f, -6.3f), -15f);
            SpawnDecorRotated(pfPropSacks, decorRoot.transform, new Vector3(5.2f, 0f, -6.1f), 20f);
            SpawnDecorRotated(pfPropBarrels, decorRoot.transform, new Vector3(9.6f, 0f, -5.8f), -35f);

            // Wildflower tufts & scenic perimeter pines
            Vector3[] flowerSpots =
            {
                new Vector3(-5.3f, 0f, 2.2f), new Vector3(-5.1f, 0f, -3.2f),
                new Vector3(0.8f, 0f, 2.2f),  new Vector3(5.4f, 0f, 1.4f),
                new Vector3(-2.6f, 0f, -6.7f), new Vector3(4.1f, 0f, -6.7f),
                new Vector3(-8.2f, 0f, -5.8f), new Vector3(12.2f, 0f, -5.8f),
                new Vector3(8.2f, 0f, 5.2f),   new Vector3(-7.6f, 0f, 5.6f)
            };
            for (int fl = 0; fl < flowerSpots.Length; fl++)
                SpawnDecorRotated(pfPropFlowers, decorRoot.transform, flowerSpots[fl], fl * 47f);

            Vector3[] parcelCenters =
            {
                new Vector3(0f, 0f, 0f),
                new Vector3(13f, 0f, 0f),
                new Vector3(-13f, 0f, 0f),
                new Vector3(0f, 0f, 13f),
                new Vector3(13f, 0f, 13f),
                new Vector3(-13f, 0f, 13f),
                new Vector3(-13f, 0f, 25f),
                new Vector3(6f, 0f, 25f)
            };

            string[] parcelHierarchyNames =
            {
                "Parcel_01_Start",
                "Parcel_02_Mill",
                "Parcel_03_Quarry",
                "Parcel_04_Bakery",
                "Parcel_05_Greenhouse",
                "Parcel_06_Greenhouse2",
                "Parcel_07_StoneVein2",
                "Parcel_08_EcoPeak"
            };

            var parcelControllers = new List<ParcelController>(8);
            for (int i = 0; i < 8; i++)
            {
                int pIndex = i + 1;
                var pRoot = new GameObject(parcelHierarchyNames[i]);
                pRoot.transform.SetParent(grpWorld.transform, false);
                pRoot.transform.position = parcelCenters[i];

                CreateColoredGroundTile($"ParcelPad_{pIndex:00}", navRoot.transform, parcelCenters[i] + new Vector3(0f, -0.23f, 0f), new Vector3(11.4f, 0.5f, 11.4f), matPalette, pIndex % 2 == 1 ? 12 : 13, 0);

                var lockedRoot = new GameObject("LockedVisualRoot");
                lockedRoot.transform.SetParent(pRoot.transform, false);
                var padVisual = CreateColoredGroundTile($"UnlockParcelPad_{pIndex:00}", lockedRoot.transform, new Vector3(0f, 0.06f, -3.8f), new Vector3(2.8f, 0.12f, 2.0f), matPalette, 14, 0);
                UnityEngine.Object.DestroyImmediate(padVisual.GetComponent<BoxCollider>());
                TMP_Text lockLabel = CreateWorldLabel(lockedRoot.transform, "UnlockPriceLabel", new Vector3(0f, 1.45f, -3.8f),
                    $"Parsel {pIndex}: {parcelSOs[i].parcelNameTr}\nArsayı Aç: {parcelSOs[i].unlockCostCash} Para", 3.0f);

                var unlockedRoot = new GameObject("UnlockedContentRoot");
                unlockedRoot.transform.SetParent(pRoot.transform, false);

                if (pIndex == 1)
                    SpawnPrefab(pfFarmhouse, unlockedRoot.transform, new Vector3(-3.8f, 0f, 3.8f));

                // Spawn all BuildableSlots belonging to this parcel
                for (int s = 0; s < allSlots.Length; s++)
                {
                    if (allSlots[s].parcelIndex == pIndex)
                        SpawnBuildableSlot(unlockedRoot.transform, allSlots[s], matPalette);
                }

                // Spawn clearable obstacles inside the parcel
                PopulateParcelObstacles(pIndex, unlockedRoot.transform, pfObsBush, pfObsTree, pfObsRock);

                // Per-parcel extra barrels/sacks/flowers so unlocked parcels also feel richly dressed!
                if (pIndex == 2)
                {
                    SpawnDecorRotated(pfPropSacks, unlockedRoot.transform, new Vector3(0.1f, 0f, 2.0f), 18f);
                    SpawnDecorRotated(pfPropBarrels, unlockedRoot.transform, new Vector3(3.6f, 0f, 2.4f), -22f);
                    SpawnDecorRotated(pfPropFlowers, unlockedRoot.transform, new Vector3(-0.4f, 0f, -3.4f), 35f);
                }
                else if (pIndex == 4)
                {
                    SpawnDecorRotated(pfPropSacks, unlockedRoot.transform, new Vector3(-0.1f, 0f, 2.0f), -16f);
                    SpawnDecorRotated(pfPropBarrels, unlockedRoot.transform, new Vector3(-3.9f, 0f, 2.1f), 28f);
                }

                var pCtrl = pRoot.AddComponent<ParcelController>();
                var soP = new SerializedObject(pCtrl);
                soP.FindProperty("parcelIndexId").intValue = pIndex;
                soP.FindProperty("parcelData").objectReferenceValue = parcelSOs[i];
                soP.FindProperty("lockedVisualRoot").objectReferenceValue = lockedRoot;
                soP.FindProperty("unlockedContentRoot").objectReferenceValue = unlockedRoot;
                soP.FindProperty("unlockPad").objectReferenceValue = padVisual.transform;
                soP.FindProperty("unlockPriceLabel").objectReferenceValue = lockLabel;
                soP.FindProperty("padUnlockRadius").floatValue = 2.6f;
                soP.ApplyModifiedPropertiesWithoutUndo();

                lockedRoot.SetActive(pIndex != 1);
                unlockedRoot.SetActive(pIndex == 1);
                parcelControllers.Add(pCtrl);
            }

            var navSurface = navRoot.AddComponent<NavMeshSurface>();
            navSurface.collectObjects = CollectObjects.Children;
            navSurface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            navSurface.BuildNavMesh();

            var bootGo = new GameObject("AppBootstrap");
            bootGo.transform.SetParent(grpSystems.transform, false);
            var boot = bootGo.AddComponent<AppBootstrap>();
            var soBoot = new SerializedObject(boot);
            soBoot.FindProperty("database").objectReferenceValue = db;
            soBoot.FindProperty("autoLoadFarmMainOnStart").boolValue = false;
            soBoot.ApplyModifiedPropertiesWithoutUndo();

            var pmGo = new GameObject("ParcelManager");
            pmGo.transform.SetParent(grpSystems.transform, false);
            var pm = pmGo.AddComponent<ParcelManager>();
            var soPm = new SerializedObject(pm);
            var pList = soPm.FindProperty("parcels");
            pList.arraySize = parcelControllers.Count;
            for (int i = 0; i < parcelControllers.Count; i++)
                pList.GetArrayElementAtIndex(i).objectReferenceValue = parcelControllers[i];
            soPm.FindProperty("navMeshSurface").objectReferenceValue = navSurface;
            soPm.ApplyModifiedPropertiesWithoutUndo();

            var uiInst = (GameObject)PrefabUtility.InstantiatePrefab(pfUiMaster, grpUi.transform);
            var joy = uiInst.GetComponentInChildren<FloatingJoystick>(true);
            var farmerComp = playerInst.GetComponent<FarmerController>();
            if (farmerComp != null && joy != null)
            {
                var soF = new SerializedObject(farmerComp);
                soF.FindProperty("joystick").objectReferenceValue = joy;
                soF.ApplyModifiedPropertiesWithoutUndo();
            }
            CreateEventSystem(grpUi.transform);

            EditorSceneManager.SaveScene(scene, FarmMainScenePath);
        }

        private static BuildableSlot SpawnBuildableSlot(Transform parcelUnlockedParent, SlotSpec spec, Material matPalette)
        {
            var slotGo = new GameObject($"Slot_{spec.slotId}");
            slotGo.transform.SetParent(parcelUnlockedParent, false);
            slotGo.transform.localPosition = spec.localPos;

            var lockedPad = new GameObject("LockedPadRoot");
            lockedPad.transform.SetParent(slotGo.transform, false);

            var padMesh = CreateColoredGroundTile($"BuyPad_{spec.slotId}", lockedPad.transform, new Vector3(0f, 0.05f, 0f), new Vector3(2.8f, 0.10f, 2.4f), matPalette, 2, 0);
            UnityEngine.Object.DestroyImmediate(padMesh.GetComponent<BoxCollider>());

            TMP_Text priceLabel = CreateWorldLabel(lockedPad.transform, "BuyPriceLabel", new Vector3(0f, 1.35f, 0f),
                $"{spec.nameTr}\nİnşa Et: {spec.unlockCost} Para", 2.7f);

            var builtRoot = new GameObject("BuiltContentRoot");
            builtRoot.transform.SetParent(slotGo.transform, false);
            SpawnPrefab(spec.buildingPrefab, builtRoot.transform, Vector3.zero);

            lockedPad.SetActive(!spec.startsUnlocked);
            builtRoot.SetActive(spec.startsUnlocked);

            var slotComp = slotGo.AddComponent<BuildableSlot>();
            var so = new SerializedObject(slotComp);
            so.FindProperty("slotId").stringValue = spec.slotId;
            so.FindProperty("displayNameTr").stringValue = spec.nameTr;
            so.FindProperty("perkSummaryTr").stringValue = spec.perkTr;
            so.FindProperty("parentParcelIndex").intValue = spec.parcelIndex;
            so.FindProperty("sortOrder").intValue = spec.sortOrder;
            so.FindProperty("startsUnlocked").boolValue = spec.startsUnlocked;
            so.FindProperty("unlockCostCash").doubleValue = spec.unlockCost;
            so.FindProperty("baseUpgradeCost").doubleValue = spec.baseUpgradeCost;
            so.FindProperty("upgradeCostGrowth").floatValue = 1.22f;
            so.FindProperty("maxLevel").intValue = 15;
            so.FindProperty("lockedPadRoot").objectReferenceValue = lockedPad;
            so.FindProperty("buyPadPoint").objectReferenceValue = padMesh.transform;
            so.FindProperty("lockedPriceLabel").objectReferenceValue = priceLabel;
            so.FindProperty("builtContentRoot").objectReferenceValue = builtRoot;
            so.FindProperty("padBuyRadius").floatValue = 2.4f;
            so.ApplyModifiedPropertiesWithoutUndo();

            return slotComp;
        }

        private static void PopulateParcelObstacles(int parcelIndex, Transform parent, GameObject pfObsBush, GameObject pfObsTree, GameObject pfObsRock)
        {
            switch (parcelIndex)
            {
                case 1:
                    SpawnObstacle(pfObsBush, parent, new Vector3(-0.6f, 0f, 4.4f), "p1_bush_01", 0);
                    SpawnObstacle(pfObsBush, parent, new Vector3(0.9f, 0f, 4.6f), "p1_bush_02", 0);
                    break;
                case 2:
                    SpawnObstacle(pfObsTree, parent, new Vector3(-3.4f, 0f, 3.2f), "p2_tree_01", 1);
                    SpawnObstacle(pfObsTree, parent, new Vector3(4.2f, 0f, 3.4f), "p2_tree_02", 1);
                    SpawnObstacle(pfObsTree, parent, new Vector3(4.2f, 0f, -0.2f), "p2_tree_03", 2);
                    SpawnObstacle(pfObsBush, parent, new Vector3(-3.8f, 0f, 0.8f), "p2_bush_01", 0);
                    break;
                case 3:
                    SpawnObstacle(pfObsRock, parent, new Vector3(2.6f, 0f, 1.4f), "p3_rock_01", 3);
                    SpawnObstacle(pfObsRock, parent, new Vector3(-3.4f, 0f, -1.6f), "p3_rock_02", 3);
                    SpawnObstacle(pfObsRock, parent, new Vector3(1.8f, 0f, -2.4f), "p3_rock_03", 3);
                    SpawnObstacle(pfObsRock, parent, new Vector3(-0.8f, 0f, -2.8f), "p3_rock_04", 3);
                    SpawnObstacle(pfObsTree, parent, new Vector3(-4.2f, 0f, 3.2f), "p3_tree_01", 0);
                    break;
                case 4:
                    SpawnObstacle(pfObsRock, parent, new Vector3(-3.6f, 0f, -1.8f), "p4_rock_01", 4);
                    SpawnObstacle(pfObsRock, parent, new Vector3(-1.2f, 0f, -2.4f), "p4_rock_02", 3);
                    SpawnObstacle(pfObsRock, parent, new Vector3(0.4f, 0f, 4.2f), "p4_rock_03", 3);
                    SpawnObstacle(pfObsTree, parent, new Vector3(-4.2f, 0f, 3.8f), "p4_tree_01", 0);
                    break;
                default:
                    SpawnObstacle(pfObsRock, parent, new Vector3(-3.4f, 0f, -2.0f), $"p{parcelIndex}_rock_01", 5);
                    SpawnObstacle(pfObsRock, parent, new Vector3(3.4f, 0f, -2.0f), $"p{parcelIndex}_rock_02", 5);
                    SpawnObstacle(pfObsTree, parent, new Vector3(-3.8f, 0f, 3.4f), $"p{parcelIndex}_tree_01", 2);
                    break;
            }
        }

        private static void SetupLightingAndCamera(Transform followTarget, VolumeProfile warmProfile, Transform parent = null)
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Hex("#8FD3FF");
            RenderSettings.ambientEquatorColor = Hex("#FCE8C5");
            RenderSettings.ambientGroundColor = Hex("#7A9A58");

            var sunGo = new GameObject("Directional Light");
            if (parent != null) sunGo.transform.SetParent(parent, false);
            sunGo.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
            var light = sunGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = Hex("#FFF4DC");
            light.intensity = 1.25f;
            light.shadows = LightShadows.Soft;
            sunGo.AddComponent<UniversalAdditionalLightData>();

            var volGo = new GameObject("Global Volume");
            if (parent != null) volGo.transform.SetParent(parent, false);
            var vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = warmProfile;

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            if (parent != null) camGo.transform.SetParent(parent, false);
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = false;
            cam.fieldOfView = 25f;
            cam.nearClipPlane = 0.5f;
            cam.farClipPlane = 140f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Hex("#8FD3FF");
            camGo.AddComponent<AudioListener>();

            var camData = camGo.AddComponent<UniversalAdditionalCameraData>();
            camData.renderPostProcessing = true;

            var isoCtrl = camGo.AddComponent<IsometricCameraController>();
            var soCam = new SerializedObject(isoCtrl);
            soCam.FindProperty("followTarget").objectReferenceValue = followTarget;
            soCam.FindProperty("isometricEuler").vector3Value = new Vector3(42f, 45f, 0f);
            soCam.FindProperty("defaultDistance").floatValue = 28f;
            soCam.FindProperty("minDistance").floatValue = 18f;
            soCam.FindProperty("maxDistance").floatValue = 48f;
            soCam.ApplyModifiedPropertiesWithoutUndo();

            Vector3 focus = followTarget != null ? followTarget.position : Vector3.zero;
            Quaternion rot = Quaternion.Euler(42f, 45f, 0f);
            camGo.transform.rotation = rot;
            camGo.transform.position = focus - (rot * Vector3.forward) * 28f;
        }

        private static void CreateEventSystem(Transform parent)
        {
            var esGo = new GameObject("EventSystem");
            if (parent != null) esGo.transform.SetParent(parent, false);
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();
        }

        private static GameObject CreateColoredGroundTile(string name, Transform parent, Vector3 pos, Vector3 scale, Material matPalette, int cellX, int cellY)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;

            var meshFilter = go.GetComponent<MeshFilter>();
            if (meshFilter != null && meshFilter.sharedMesh != null)
            {
                string meshPath = $"Assets/_Project/Prefabs/World/Mesh_{name}.asset";
                Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
                if (existing != null)
                    AssetDatabase.DeleteAsset(meshPath);

                Mesh copy = UnityEngine.Object.Instantiate(meshFilter.sharedMesh);
                float u = (cellX + 0.38f) / 16f;
                float v = 1f - ((cellY + 0.38f) / 16f);
                var uvs = new Vector2[copy.vertexCount];
                for (int i = 0; i < uvs.Length; i++)
                    uvs[i] = new Vector2(u, v);
                copy.uv = uvs;
                AssetDatabase.CreateAsset(copy, meshPath);
                meshFilter.sharedMesh = copy;
            }

            var mr = go.GetComponent<MeshRenderer>();
            if (mr != null)
                mr.sharedMaterial = matPalette;

            return go;
        }

        private static GameObject SpawnPrefab(GameObject prefab, Transform parent, Vector3 localPos)
        {
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            inst.transform.localPosition = localPos;
            inst.transform.localRotation = Quaternion.identity;
            return inst;
        }

        private static GameObject SpawnDecorRotated(GameObject prefab, Transform parent, Vector3 localPos, float yawDegrees)
        {
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            inst.transform.localPosition = localPos;
            inst.transform.localRotation = Quaternion.Euler(0f, yawDegrees, 0f);
            return inst;
        }

        private static void SpawnObstacle(GameObject prefab, Transform parent, Vector3 localPos, string obsId, int stone)
        {
            var inst = SpawnPrefab(prefab, parent, localPos);
            inst.name = obsId;
            var comp = inst.GetComponent<ClearableObstacle>();
            if (comp != null)
            {
                var so = new SerializedObject(comp);
                so.FindProperty("obstacleId").stringValue = obsId;
                so.FindProperty("stoneReward").intValue = stone;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static GameObject AttachModel(Transform parent, string fbxName, string customName = null)
        {
            GameObject modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>($"{ModelsDir}/{fbxName}.fbx");
            if (modelAsset == null) return null;
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset, parent);
            if (!string.IsNullOrEmpty(customName))
                inst.name = customName;
            inst.transform.localPosition = Vector3.zero;
            inst.transform.localRotation = Quaternion.identity;
            return inst;
        }

        private static TMP_Text CreateWorldLabel(Transform parent, string name, Vector3 localPos, string text, float fontSize)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.Euler(42f, 45f, 0f);

            var tmp = go.AddComponent<TextMeshPro>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = Hex("#FFFDF7");
            Material outlineMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
            if (outlineMat != null)
                tmp.fontSharedMaterial = outlineMat;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.sortingOrder = 20;
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(8f, 2.2f);
            return tmp;
        }

        private static T CreateOrLoadSO<T>(string path) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }
            return asset;
        }

        private static ProductSO CreateProduct(string fileName, string id, string nameTr, ProductCategory cat, double price, float cycle, int xp, ProductSO input, int inputAmt, GameObject carryPrefab)
        {
            var so = CreateOrLoadSO<ProductSO>($"Assets/_Project/Data/Products/{fileName}.asset");
            so.id = id;
            so.displayNameTr = nameTr;
            so.category = cat;
            so.baseMarketPrice = price;
            so.baseCycleSeconds = cycle;
            so.xpOnDeliver = xp;
            so.inputProduct = input;
            so.inputAmount = inputAmt;
            so.carriedPropPrefab = carryPrefab;
            EditorUtility.SetDirty(so);
            return so;
        }

        private static BuildingSO CreateBuildingSO(string fileName, string id, string nameTr, BuildingType type, ProductSO produced, double baseCost)
        {
            var so = CreateOrLoadSO<BuildingSO>($"Assets/_Project/Data/Buildings/{fileName}.asset");
            so.id = id;
            so.displayNameTr = nameTr;
            so.type = type;
            so.producedProduct = produced;
            so.baseUpgradeCost = baseCost;
            so.costGrowthRate = 1.22f;
            so.outputPerLevelBonus = 0.20f;
            so.maxLevel = 25;
            EditorUtility.SetDirty(so);
            return so;
        }

        private static ParcelSO CreateParcelSO(int index, string nameTr, double cost, int reqEra, int obsCount, int totalStone, bool unlocksQuarry, BuildingSO[] unlockedBlds)
        {
            var so = CreateOrLoadSO<ParcelSO>($"Assets/_Project/Data/Parcels/SO_Parcel_{index:00}.asset");
            so.parcelIndex = index;
            so.parcelNameTr = nameTr;
            so.unlockCostCash = cost;
            so.requiredEra = reqEra;
            so.obstacleCount = obsCount;
            so.totalStoneFromObstacles = totalStone;
            so.unlocksStoneQuarry = unlocksQuarry;
            so.unlockedBuildings = unlockedBlds;
            EditorUtility.SetDirty(so);
            return so;
        }

        private static StoneShopItemSO CreateStoneSO(string fileName, string id, string title, string desc, int cost, StonePerkType perk, float bonus, int era)
        {
            var so = CreateOrLoadSO<StoneShopItemSO>($"Assets/_Project/Data/StoneShop/{fileName}.asset");
            so.id = id;
            so.titleTr = title;
            so.descriptionTr = desc;
            so.stoneCost = cost;
            so.perkType = perk;
            so.bonusValue = bonus;
            so.requiredEra = era;
            EditorUtility.SetDirty(so);
            return so;
        }

        private static BoostPackageSO CreateBoostSO(string fileName, string id, BoostType type, int emeralds, int mins, bool adEligible)
        {
            var so = CreateOrLoadSO<BoostPackageSO>($"Assets/_Project/Data/Boosts/{fileName}.asset");
            so.id = id;
            so.boostType = type;
            so.emeraldCost = emeralds;
            so.durationMinutes = mins;
            so.eligibleForRewardedAd = adEligible;
            EditorUtility.SetDirty(so);
            return so;
        }

        private static RectTransform CreateUiRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        private static RectTransform CreateSlicedPanel(string name, Transform parent, Sprite sprite, Color color)
        {
            var rt = CreateUiRect(name, parent);
            var img = rt.gameObject.AddComponent<UnityEngine.UI.Image>();
            img.sprite = sprite;
            img.type = UnityEngine.UI.Image.Type.Sliced;
            img.color = color;
            img.raycastTarget = false;
            return rt;
        }

        private static TMP_Text CreateTmpLabel(string name, Transform parent, string text, float fontSize, FontStyles style, Color color, TextAlignmentOptions align)
        {
            var rt = CreateUiRect(name, parent);
            StretchFull(rt);
            var tmp = rt.gameObject.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.fontStyle = style;
            tmp.color = color;
            tmp.alignment = align;
            tmp.raycastTarget = false;
            return tmp;
        }

        private static TMP_Text CreateCurrencyPill(string name, Transform parent, Sprite sprite, Color bgColor, string text, Color textColor)
        {
            var pill = CreateSlicedPanel(name, parent, sprite, bgColor);
            var lbl = CreateTmpLabel("ValueText", pill, text, 25f, FontStyles.Bold, textColor, TextAlignmentOptions.Center);
            StretchFull(lbl.rectTransform, 10f, 6f);
            return lbl;
        }

        private static (UnityEngine.UI.Button, TMP_Text) CreateStyledButton(string name, Transform parent, Sprite sprite, Color bgColor, string label, float fontSize, Color textColor)
        {
            var rt = CreateUiRect(name, parent);
            var img = rt.gameObject.AddComponent<UnityEngine.UI.Image>();
            img.sprite = sprite;
            img.type = UnityEngine.UI.Image.Type.Sliced;
            img.color = bgColor;
            img.raycastTarget = true;

            var btn = rt.gameObject.AddComponent<UnityEngine.UI.Button>();
            btn.targetGraphic = img;
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.06f, 1.06f, 1.06f, 1f);
            colors.pressedColor = new Color(0.84f, 0.84f, 0.84f, 1f);
            colors.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.72f);
            btn.colors = colors;

            TMP_Text txt = CreateTmpLabel("Label", rt, label, fontSize, FontStyles.Bold, textColor, TextAlignmentOptions.Center);
            StretchFull(txt.rectTransform, 8f, 4f);
            return (btn, txt);
        }

        private static void StretchFull(RectTransform rt, float padX = 0f, float padY = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(padX, padY);
            rt.offsetMax = new Vector2(-padX, -padY);
        }

        private static Color Hex(string hex, float alpha = 1f)
        {
            if (ColorUtility.TryParseHtmlString(hex, out Color c))
            {
                c.a = alpha;
                return c;
            }
            return new Color(1f, 1f, 1f, alpha);
        }

        private static void SetPropBool(SerializedObject so, string name, bool val)
        {
            var p = so.FindProperty(name);
            if (p != null) p.boolValue = val;
        }

        private static void SetPropInt(SerializedObject so, string name, int val)
        {
            var p = so.FindProperty(name);
            if (p != null) p.intValue = val;
        }

        private static void SetPropFloat(SerializedObject so, string name, float val)
        {
            var p = so.FindProperty(name);
            if (p != null) p.floatValue = val;
        }
    }
}
