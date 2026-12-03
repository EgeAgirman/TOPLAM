using System;
using UnityEngine;

namespace EcoFarm
{
    public class CurrencyManager : MonoBehaviour
    {
        public static CurrencyManager Instance { get; private set; }
        public static void ResetStatic() => Instance = null;

        public double Cash => Save != null ? Save.cash : 0.0;
        public double LifetimeCash => Save != null ? Save.lifetimeCash : 0.0;
        public int Emeralds => Save != null ? Save.emeralds : 0;
        public int Stone => Save != null ? Save.stone : 0;
        public int Level => Save != null ? Save.level : 1;
        public int CurrentXp => Save != null ? Save.currentXp : 0;
        public int CurrentEra => Save != null ? Save.currentEra : 1;
        public int RebirthCount => Save != null ? Save.rebirthCount : 0;

        private SaveData Save => SaveManager.Instance != null ? SaveManager.Instance.Data : null;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void BroadcastAll()
        {
            if (Save == null) return;
            GameEvents.RaiseCashChanged(Save.cash);
            GameEvents.RaiseEmeraldsChanged(Save.emeralds);
            GameEvents.RaiseStoneChanged(Save.stone);
            GameEvents.RaiseLevelProgressChanged(Save.level, Save.currentXp, EconomyCalculator.CalculateXpNeeded(Save.level));
            GameEvents.RaiseEraChanged(Save.currentEra);
        }

        public void AddCash(double amount, bool saveImmediately = false)
        {
            if (Save == null || amount <= 0.0) return;
            Save.cash += amount;
            Save.lifetimeCash += amount;
            GameEvents.RaiseCashChanged(Save.cash);
            Persist(saveImmediately);
        }

        public bool TrySpendCash(double cost, bool saveImmediately = true)
        {
            if (Save == null || cost < 0.0) return false;
            if (Save.cash + 1e-6 < cost) return false;

            Save.cash = Math.Max(0.0, Save.cash - cost);
            GameEvents.RaiseCashChanged(Save.cash);
            Persist(saveImmediately);
            return true;
        }

        public void AddStone(int amount, bool saveImmediately = true)
        {
            if (Save == null || amount <= 0) return;
            Save.stone += amount;
            GameEvents.RaiseStoneChanged(Save.stone);
            Persist(saveImmediately);
        }

        public bool TrySpendStone(int cost, bool saveImmediately = true)
        {
            if (Save == null || cost < 0 || Save.stone < cost) return false;
            Save.stone -= cost;
            GameEvents.RaiseStoneChanged(Save.stone);
            Persist(saveImmediately);
            return true;
        }

        public void AddEmeralds(int amount, bool saveImmediately = true)
        {
            if (Save == null || amount <= 0) return;
            Save.emeralds += amount;
            GameEvents.RaiseEmeraldsChanged(Save.emeralds);
            Persist(saveImmediately);
        }

        public bool TrySpendEmeralds(int cost, bool saveImmediately = true)
        {
            if (Save == null || cost < 0 || Save.emeralds < cost) return false;
            Save.emeralds -= cost;
            GameEvents.RaiseEmeraldsChanged(Save.emeralds);
            Persist(saveImmediately);
            return true;
        }

        public void AddXp(int amount)
        {
            if (Save == null || amount <= 0) return;
            Save.currentXp += amount;

            int needed = EconomyCalculator.CalculateXpNeeded(Save.level);
            while (Save.currentXp >= needed)
            {
                Save.currentXp -= needed;
                Save.level++;
                int emeraldReward = (Save.level % 5 == 0) ? 15 : 4;
                Save.emeralds += emeraldReward;
                Save.cash += 100.0;
                Save.lifetimeCash += 100.0;

                GameEvents.RaiseEmeraldsChanged(Save.emeralds);
                GameEvents.RaiseCashChanged(Save.cash);
                GameEvents.RaiseLevelUp(Save.level);
                GameEvents.RaiseToastMessage($"Seviye {Save.level}! +100 Para, +{emeraldReward} Zümrüt");
                needed = EconomyCalculator.CalculateXpNeeded(Save.level);
            }

            GameEvents.RaiseLevelProgressChanged(Save.level, Save.currentXp, needed);
            Persist(false);
        }

        private static void Persist(bool immediate)
        {
            if (SaveManager.Instance == null) return;
            if (immediate)
                SaveManager.Instance.SaveNow();
            else
                SaveManager.Instance.MarkDirty();
        }
    }
}
