using System;
using System.Collections.Generic;

namespace EcoFarm
{
    [Serializable]
    public struct InventoryEntryData
    {
        public string productId;
        public int amount;
    }

    [Serializable]
    public struct BuildingLevelData
    {
        public string buildingInstanceId;
        public int level;
    }

    [Serializable]
    public class SaveData
    {
        public int version = 2;
        public double cash = 0.0;
        public double lifetimeCash = 0.0;
        public int emeralds = 10;
        public int stone = 0;
        public int level = 1;
        public int currentXp = 0;
        public int currentEra = 1;
        public int rebirthCount = 0;
        public int barnLevel = 1;
        public double pendingMarketCash = 0.0;
        public long lastSaveUnixSeconds = 0;

        public List<int> unlockedParcels = new List<int> { 1 };
        public List<string> unlockedBuildingSlots = new List<string> { "slot_plot_01" };
        public List<string> clearedObstacleIds = new List<string>();
        public List<InventoryEntryData> barnItems = new List<InventoryEntryData>();
        public List<BuildingLevelData> buildingLevels = new List<BuildingLevelData>();
        public List<string> purchasedStoneItems = new List<string>();

        public string payloadChecksum = "";
    }
}
