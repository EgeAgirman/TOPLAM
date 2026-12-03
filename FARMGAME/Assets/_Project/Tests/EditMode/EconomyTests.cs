using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace EcoFarm.Tests
{
    public class EconomyTests
    {
        [Test]
        public void EraAndRebirthMultipliers_MatchDesignSpec()
        {
            var balance = ScriptableObject.CreateInstance<EconomyBalanceSO>();

            Assert.AreEqual(1.0, EconomyCalculator.GetEraMultiplier(1, balance), 0.001);
            Assert.AreEqual(2.2, EconomyCalculator.GetEraMultiplier(2, balance), 0.001);
            Assert.AreEqual(5.0, EconomyCalculator.GetEraMultiplier(3, balance), 0.001);

            Assert.AreEqual(1.0, EconomyCalculator.GetRebirthMultiplier(0), 0.001);
            Assert.AreEqual(2.0, EconomyCalculator.GetRebirthMultiplier(1), 0.001);
            Assert.AreEqual(3.14, EconomyCalculator.GetRebirthMultiplier(2), 0.02);
            Assert.AreEqual(4.35, EconomyCalculator.GetRebirthMultiplier(3), 0.02);

            Object.DestroyImmediate(balance);
        }

        [Test]
        public void FinalSaleValue_CombinesAllMultipliersCorrectly()
        {
            var balance = ScriptableObject.CreateInstance<EconomyBalanceSO>();
            // Bread basePrice=52, Era 2 (2.2x), Rebirth 1 (2.0x), OrganicCert (1.25x), CashBoost (2.0x), Market (1.0x)
            double val = EconomyCalculator.CalculateFinalSaleValue(52.0, 2, 1, true, true, 1.0, balance);
            Assert.AreEqual(52.0 * 2.2 * 2.0 * 1.25 * 2.0, val, 0.01);

            Object.DestroyImmediate(balance);
        }

        [Test]
        public void BarnWorkerXpAndRebirthCurves_MatchFormulas()
        {
            var balance = ScriptableObject.CreateInstance<EconomyBalanceSO>();

            Assert.AreEqual(40, EconomyCalculator.CalculateBarnCapacity(1, false));
            Assert.AreEqual(65, EconomyCalculator.CalculateBarnCapacity(2, false));
            Assert.AreEqual(54, EconomyCalculator.CalculateBarnCapacity(1, true));

            Assert.AreEqual(120.0, EconomyCalculator.CalculateWorkerHireCost(1, balance), 0.5);
            Assert.AreEqual(198.0, EconomyCalculator.CalculateWorkerHireCost(2, balance), 0.5);
            Assert.AreEqual(327.0, EconomyCalculator.CalculateWorkerHireCost(3, balance), 0.5);

            Assert.AreEqual(100, EconomyCalculator.CalculateXpNeeded(1));
            Assert.AreEqual(128, EconomyCalculator.CalculateXpNeeded(2));

            Assert.AreEqual(250000.0, EconomyCalculator.CalculateRebirthThreshold(0, balance), 0.1);
            Assert.AreEqual(1500000.0, EconomyCalculator.CalculateRebirthThreshold(1, balance), 0.1);

            Object.DestroyImmediate(balance);
        }

        [Test]
        public void OfflineEarnings_FillsBarnThenConvertsOverflowAtWholesaleRate()
        {
            var balance = ScriptableObject.CreateInstance<EconomyBalanceSO>();

            // Less than 2 minutes -> 0
            var shortRun = OfflineEarningsCalculator.Calculate(90f, 10f, 20, 18.0, false, balance);
            Assert.AreEqual(0, shortRun.itemsStoredInBarn);
            Assert.AreEqual(0.0, shortRun.passiveOverflowCash);

            // 10 hours clamped to 8 hours (480 min) * 1 item/min = 480 items.
            // Barn space = 30 -> 30 stored, 450 overflow * 10 cash * 0.40 = 1800 cash
            var fullRun = OfflineEarningsCalculator.Calculate(10f * 3600f, 1f, 30, 10.0, false, balance);
            Assert.AreEqual(8f * 3600f, fullRun.clampedOfflineSeconds, 0.01f);
            Assert.AreEqual(30, fullRun.itemsStoredInBarn);
            Assert.AreEqual(450, fullRun.overflowItemsConverted);
            Assert.AreEqual(1800.0, fullRun.passiveOverflowCash, 0.01);

            // With Smart Eco Management (#8 Stone Perk: 65%) -> 450 * 10 * 0.65 = 2925
            var perkRun = OfflineEarningsCalculator.Calculate(10f * 3600f, 1f, 30, 10.0, true, balance);
            Assert.AreEqual(2925.0, perkRun.passiveOverflowCash, 0.01);

            Object.DestroyImmediate(balance);
        }

        [Test]
        public void SaveDataChecksumAndAtomicRecovery_DetectsTamperingAndLoadsValidJson()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "EcoFarmTests_" + System.Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);
            string filePath = Path.Combine(tempDir, "test_save.json");

            try
            {
                var data = new SaveData
                {
                    cash = 1450.0,
                    stone = 16,
                    unlockedParcels = new System.Collections.Generic.List<int> { 1, 2, 3 }
                };
                data.payloadChecksum = SaveManager.ComputeChecksum(data);
                File.WriteAllText(filePath, JsonUtility.ToJson(data, true));

                Assert.IsTrue(SaveManager.TryReadValidSave(filePath, out var loaded));
                Assert.AreEqual(1450.0, loaded.cash, 0.01);
                Assert.AreEqual(16, loaded.stone);
                Assert.AreEqual(3, loaded.unlockedParcels.Count);

                // Tamper with cash without updating checksum
                string tampered = File.ReadAllText(filePath).Replace("1450", "999999");
                File.WriteAllText(filePath, tampered);
                Assert.IsFalse(SaveManager.TryReadValidSave(filePath, out _));
            }
            finally
            {
                if (Directory.Exists(tempDir))
                    Directory.Delete(tempDir, true);
            }
        }
    }
}
