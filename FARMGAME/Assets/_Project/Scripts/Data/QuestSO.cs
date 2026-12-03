using UnityEngine;

namespace EcoFarm
{
    public enum QuestGoalType
    {
        HarvestProduct,
        ProcessProduct,
        SellAtMarket,
        CompleteTruckOrder,
        UnlockParcel,
        HireWorker,
        UpgradeBuilding,
        MineStone,
        ReachEra
    }

    [CreateAssetMenu(menuName = "EcoFarm/Quest", fileName = "SO_Quest_New")]
    public class QuestSO : ScriptableObject
    {
        public string id;
        public int orderIndex = 1;
        public string titleTr;
        public QuestGoalType goalType;
        public string targetId;
        public int targetAmount = 1;
        public float rewardCashMinutes = 1.0f;
        public int rewardEmeralds = 2;
        public int rewardStone;
        public int rewardXp = 25;
    }
}
