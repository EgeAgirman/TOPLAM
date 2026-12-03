using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;

namespace EcoFarm
{
    public class ParcelManager : MonoBehaviour
    {
        public static ParcelManager Instance { get; private set; }
        public static void ResetStatic() => Instance = null;

        [SerializeField] private List<ParcelController> parcels = new List<ParcelController>();
        [SerializeField] private NavMeshSurface navMeshSurface;

        public IReadOnlyList<ParcelController> Parcels => parcels;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            AppBootstrap.EnsureInitialized();
            if (parcels.Count == 0)
            {
                var found = FindObjectsByType<ParcelController>();
                parcels.AddRange(found);
                parcels.Sort((a, b) => a.ParcelIndex.CompareTo(b.ParcelIndex));
            }

            GameEvents.OnParcelUnlocked += HandleParcelUnlocked;
        }

        private void OnDestroy()
        {
            GameEvents.OnParcelUnlocked -= HandleParcelUnlocked;
        }

        public ParcelController GetParcel(int parcelIndex)
        {
            for (int i = 0; i < parcels.Count; i++)
            {
                if (parcels[i] != null && parcels[i].ParcelIndex == parcelIndex)
                    return parcels[i];
            }
            return null;
        }

        public bool TryUnlockParcel(int parcelIndex)
        {
            var parcel = GetParcel(parcelIndex);
            return parcel != null && parcel.TryUnlock();
        }

        private void HandleParcelUnlocked(int _)
        {
            if (navMeshSurface != null)
                navMeshSurface.BuildNavMesh();
        }
    }
}
