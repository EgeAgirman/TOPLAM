using TMPro;
using UnityEngine;

namespace EcoFarm
{
    public class ProcessingBuilding : MonoBehaviour
    {
        [SerializeField] private BuildingSO buildingData;
        [SerializeField] private Transform rotatingPart;
        [SerializeField] private Vector3 rotateAxis = new Vector3(0f, 0f, 90f);
        [SerializeField] private TMP_Text worldStatusLabel;
        [SerializeField] private float interactRadius = 3.6f;
        [SerializeField] private int baseMaxBuffer = 8;

        private BuildableSlot _parentSlot;
        private int _inputBuffer;
        private int _readyOutput;
        private float _processTimer;
        private float _transferCooldown;

        public ProductSO OutputProduct => buildingData != null ? buildingData.producedProduct : null;
        public ProductSO InputProduct => OutputProduct != null ? OutputProduct.inputProduct : null;
        public int InputRequired => OutputProduct != null ? Mathf.Max(1, OutputProduct.inputAmount) : 2;
        public int BuildingLevel => _parentSlot != null ? Mathf.Max(1, _parentSlot.Level) : 1;
        public int MaxBuffer => baseMaxBuffer + (BuildingLevel - 1) * 2;
        public int ReadyOutputCount => _readyOutput;
        public int InputBufferCount => _inputBuffer;

        private void Awake()
        {
            _parentSlot = GetComponentInParent<BuildableSlot>();
        }

        private void OnEnable()
        {
            if (_parentSlot == null)
                _parentSlot = GetComponentInParent<BuildableSlot>();
            GameEvents.OnBuildingSlotChanged += HandleSlotChanged;
            RefreshLabel();
        }

        private void OnDisable()
        {
            GameEvents.OnBuildingSlotChanged -= HandleSlotChanged;
        }

        private void Start()
        {
            AppBootstrap.EnsureInitialized();
            RefreshLabel();
        }

        private void HandleSlotChanged(string changedId)
        {
            if (_parentSlot != null && _parentSlot.SlotId == changedId)
                RefreshLabel();
        }

        private void Update()
        {
            var outProd = OutputProduct;
            if (outProd == null) return;

            bool isWorking = _inputBuffer >= InputRequired && _readyOutput < MaxBuffer;
            if (isWorking)
            {
                float speedMult = EconomyCalculator.CalculateOutputSpeedMultiplier(BuildingLevel, buildingData.outputPerLevelBonus);
                float cycle = Mathf.Max(0.5f, outProd.baseCycleSeconds / speedMult);
                _processTimer += Time.deltaTime;

                if (rotatingPart != null)
                    rotatingPart.Rotate(rotateAxis * Time.deltaTime, Space.Self);

                if (_processTimer >= cycle)
                {
                    _processTimer -= cycle;
                    _inputBuffer -= InputRequired;
                    _readyOutput++;
                    TweenHelper.PunchScale(transform, transform.localScale, 0.08f, 0.20f);
                    if (CurrencyManager.Instance != null)
                        CurrencyManager.Instance.AddXp(3);
                    GameEvents.RaiseProductProcessed(outProd.id, 1);
                    RefreshLabel();
                }
            }
            else
            {
                _processTimer = 0f;
                if (rotatingPart != null)
                    rotatingPart.Rotate(rotateAxis * 0.2f * Time.deltaTime, Space.Self);
            }

            _transferCooldown -= Time.deltaTime;
            if (_transferCooldown <= 0f)
                HandleFarmerProximity();
        }

        private void HandleFarmerProximity()
        {
            var farmer = FarmerController.Active;
            if (farmer == null || farmer.CarryStack == null) return;

            float distSq = (farmer.transform.position - transform.position).sqrMagnitude;
            if (distSq > interactRadius * interactRadius) return;

            var outProd = OutputProduct;
            var inProd = InputProduct;

            if (_readyOutput > 0 && farmer.CarryStack.CanAccept(outProd))
            {
                if (farmer.CarryStack.TryPush(outProd))
                {
                    _readyOutput--;
                    _transferCooldown = 0.16f;
                    TweenHelper.PunchScale(transform, transform.localScale, 0.06f, 0.15f);
                    RefreshLabel();
                    return;
                }
            }

            if (inProd != null && _inputBuffer < MaxBuffer && farmer.CarryStack.TryPopSpecific(inProd))
            {
                _inputBuffer++;
                _transferCooldown = 0.14f;
                TweenHelper.PunchScale(transform, transform.localScale, 0.06f, 0.15f);
                RefreshLabel();
                return;
            }

            if (inProd != null && _inputBuffer < InputRequired && BarnStorage.Instance != null)
            {
                if (BarnStorage.Instance.TryRemoveProduct(inProd.id, 1, false))
                {
                    _inputBuffer++;
                    _transferCooldown = 0.24f;
                    RefreshLabel();
                }
            }
        }

        private void RefreshLabel()
        {
            if (worldStatusLabel == null || buildingData == null || OutputProduct == null)
                return;

            string inName = InputProduct != null ? InputProduct.displayNameTr : "";
            worldStatusLabel.text = $"{buildingData.displayNameTr} Sv.{BuildingLevel}\nGirdi: {_inputBuffer}/{InputRequired} {inName} | Hazır: {_readyOutput}";
        }
    }
}
