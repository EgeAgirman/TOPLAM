using System;

namespace EcoFarm
{
    public static class GameEvents
    {
        public static event Action<double> OnCashChanged;
        public static event Action<int> OnEmeraldsChanged;
        public static event Action<int> OnStoneChanged;
        public static event Action<int, int, int> OnLevelProgressChanged;
        public static event Action<int> OnLevelUp;
        public static event Action<int> OnEraChanged;
        public static event Action OnBarnInventoryChanged;
        public static event Action<int> OnParcelUnlocked;
        public static event Action<string> OnBuildingSlotChanged; // slotId unlocked or upgraded
        public static event Action<string, int> OnObstacleCleared;
        public static event Action<double> OnMarketCashReadyChanged;
        public static event Action<string, int> OnProductHarvested;
        public static event Action<string, int> OnProductProcessed;
        public static event Action<int, int> OnPlayerCarryChanged;
        public static event Action<string> OnToastMessage;

        public static void RaiseCashChanged(double cash) => OnCashChanged?.Invoke(cash);
        public static void RaiseEmeraldsChanged(int emeralds) => OnEmeraldsChanged?.Invoke(emeralds);
        public static void RaiseStoneChanged(int stone) => OnStoneChanged?.Invoke(stone);
        public static void RaiseLevelProgressChanged(int level, int currentXp, int xpNeeded) => OnLevelProgressChanged?.Invoke(level, currentXp, xpNeeded);
        public static void RaiseLevelUp(int newLevel) => OnLevelUp?.Invoke(newLevel);
        public static void RaiseEraChanged(int era) => OnEraChanged?.Invoke(era);
        public static void RaiseBarnInventoryChanged() => OnBarnInventoryChanged?.Invoke();
        public static void RaiseParcelUnlocked(int parcelIndex) => OnParcelUnlocked?.Invoke(parcelIndex);
        public static void RaiseBuildingSlotChanged(string slotId) => OnBuildingSlotChanged?.Invoke(slotId);
        public static void RaiseObstacleCleared(string obstacleId, int stoneReward) => OnObstacleCleared?.Invoke(obstacleId, stoneReward);
        public static void RaiseMarketCashReadyChanged(double readyCash) => OnMarketCashReadyChanged?.Invoke(readyCash);
        public static void RaiseProductHarvested(string productId, int amount) => OnProductHarvested?.Invoke(productId, amount);
        public static void RaiseProductProcessed(string productId, int amount) => OnProductProcessed?.Invoke(productId, amount);
        public static void RaisePlayerCarryChanged(int currentCount, int capacity) => OnPlayerCarryChanged?.Invoke(currentCount, capacity);
        public static void RaiseToastMessage(string message) => OnToastMessage?.Invoke(message);

        public static void ResetAllListeners()
        {
            OnCashChanged = null;
            OnEmeraldsChanged = null;
            OnStoneChanged = null;
            OnLevelProgressChanged = null;
            OnLevelUp = null;
            OnEraChanged = null;
            OnBarnInventoryChanged = null;
            OnParcelUnlocked = null;
            OnBuildingSlotChanged = null;
            OnObstacleCleared = null;
            OnMarketCashReadyChanged = null;
            OnProductHarvested = null;
            OnProductProcessed = null;
            OnPlayerCarryChanged = null;
            OnToastMessage = null;
        }
    }
}
