using UnityEngine;

namespace EcoFarm
{
    public static class DomainReloadGuard
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetAllStaticsOnPlayModeStart()
        {
            GameEvents.ResetAllListeners();
            AppBootstrap.ResetStatic();
            SaveManager.ResetStatic();
            CurrencyManager.ResetStatic();
            TweenHelper.ResetStatic();
            FarmerController.ResetStatic();
            BarnStorage.ResetStatic();
            MarketStallManager.ResetStatic();
            ParcelManager.ResetStatic();
            BuildableSlot.ResetStatic();
        }
    }
}
