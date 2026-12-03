using System.Collections.Generic;
using UnityEngine;

namespace EcoFarm
{
    public class CarryStackController : MonoBehaviour
    {
        [SerializeField] private Transform stackAnchor;
        [SerializeField] private int baseCapacity = 7; // Worker base 3 + Main Farmer +4 active bonus
        [SerializeField] private float verticalStep = 0.22f;

        private readonly List<ProductSO> _items = new List<ProductSO>(16);
        private readonly List<GameObject> _visuals = new List<GameObject>(16);

        public int CurrentCount => _items.Count;
        public int MaxCapacity => baseCapacity;
        public bool IsFull => _items.Count >= baseCapacity;
        public bool IsEmpty => _items.Count == 0;

        private void Start()
        {
            GameEvents.RaisePlayerCarryChanged(_items.Count, baseCapacity);
        }

        public bool CanAccept(ProductSO product)
        {
            return product != null && _items.Count < baseCapacity;
        }

        public bool TryPush(ProductSO product)
        {
            if (!CanAccept(product)) return false;

            int index = _items.Count;
            _items.Add(product);

            GameObject vis = null;
            Transform parent = stackAnchor != null ? stackAnchor : transform;
            if (product.carriedPropPrefab != null)
            {
                vis = Instantiate(product.carriedPropPrefab, parent);
                vis.transform.localPosition = new Vector3(0f, index * verticalStep, 0f);
                vis.transform.localRotation = Quaternion.identity;
                TweenHelper.PunchScale(vis.transform, Vector3.one, 0.25f, 0.20f);
            }

            _visuals.Add(vis);
            GameEvents.RaisePlayerCarryChanged(_items.Count, baseCapacity);
            return true;
        }

        public bool HasProduct(ProductSO product)
        {
            if (product == null) return false;
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                if (_items[i] == product)
                    return true;
            }
            return false;
        }

        public bool TryPopSpecific(ProductSO product)
        {
            if (product == null) return false;
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                if (_items[i] == product)
                {
                    RemoveAt(i);
                    return true;
                }
            }
            return false;
        }

        public bool TryPopAny(out ProductSO popped)
        {
            if (_items.Count == 0)
            {
                popped = null;
                return false;
            }

            int last = _items.Count - 1;
            popped = _items[last];
            RemoveAt(last);
            return true;
        }

        private void RemoveAt(int index)
        {
            _items.RemoveAt(index);
            if (index < _visuals.Count)
            {
                if (_visuals[index] != null)
                    Destroy(_visuals[index]);
                _visuals.RemoveAt(index);
            }

            for (int i = 0; i < _visuals.Count; i++)
            {
                if (_visuals[i] != null)
                    _visuals[i].transform.localPosition = new Vector3(0f, i * verticalStep, 0f);
            }

            GameEvents.RaisePlayerCarryChanged(_items.Count, baseCapacity);
        }
    }
}
