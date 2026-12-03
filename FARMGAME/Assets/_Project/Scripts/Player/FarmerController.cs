using UnityEngine;

namespace EcoFarm
{
    [RequireComponent(typeof(CharacterController))]
    public class FarmerController : MonoBehaviour
    {
        public static FarmerController Active { get; private set; }
        public static void ResetStatic() => Active = null;

        [SerializeField] private FloatingJoystick joystick;
        [SerializeField] private CarryStackController carryStack;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private float moveSpeed = 5.2f;
        [SerializeField] private float rotationSpeed = 14f;
        [SerializeField] private float cameraYawDegrees = 45f;

        private CharacterController _characterController;
        private float _walkBobPhase;

        public CarryStackController CarryStack => carryStack;

        private void Awake()
        {
            Active = this;
            _characterController = GetComponent<CharacterController>();
            if (carryStack == null)
                carryStack = GetComponent<CarryStackController>();
        }

        private void Start()
        {
            AppBootstrap.EnsureInitialized();
            if (joystick == null)
                joystick = FindAnyObjectByType<FloatingJoystick>();
        }

        public void SetJoystick(FloatingJoystick targetJoystick)
        {
            joystick = targetJoystick;
        }

        public void MoveInWorldDirection(Vector3 worldDir, float deltaTime)
        {
            worldDir.y = 0f;
            if (worldDir.sqrMagnitude > 1f)
                worldDir.Normalize();

            Vector3 velocity = worldDir * moveSpeed;
            if (!_characterController.isGrounded)
                velocity.y = -9.81f;

            _characterController.Move(velocity * deltaTime);

            if (worldDir.sqrMagnitude > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(worldDir, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * deltaTime);

                if (visualRoot != null)
                {
                    _walkBobPhase += deltaTime * 14f;
                    float bobY = Mathf.Abs(Mathf.Sin(_walkBobPhase)) * 0.07f;
                    visualRoot.localPosition = new Vector3(0f, bobY, 0f);
                }
            }
            else if (visualRoot != null)
            {
                visualRoot.localPosition = Vector3.Lerp(visualRoot.localPosition, Vector3.zero, 10f * deltaTime);
            }
        }

        private void Update()
        {
            Vector2 input = joystick != null ? joystick.Direction : Vector2.zero;
            Quaternion isoRot = Quaternion.Euler(0f, cameraYawDegrees, 0f);
            Vector3 worldDir = isoRot * new Vector3(input.x, 0f, input.y);
            MoveInWorldDirection(worldDir, Time.deltaTime);
        }
    }
}
