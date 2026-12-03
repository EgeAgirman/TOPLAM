using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace EcoFarm
{
    public class IsometricCameraController : MonoBehaviour
    {
        [SerializeField] private Transform followTarget;
        [SerializeField] private Vector3 isometricEuler = new Vector3(42f, 45f, 0f);
        [SerializeField] private float defaultDistance = 28f;
        [SerializeField] private float minDistance = 18f;
        [SerializeField] private float maxDistance = 48f;
        [SerializeField] private float followSmoothTime = 0.18f;
        [SerializeField] private float panSpeed = 0.035f;
        [SerializeField] private Vector2 mapBoundsX = new Vector2(-28f, 28f);
        [SerializeField] private Vector2 mapBoundsZ = new Vector2(-28f, 28f);

        private bool _isFreeMapMode;
        private float _currentDistance;
        private Vector3 _focusPoint;
        private Vector3 _followVelocity;
        private bool _isDraggingMap;
        private Vector2 _lastPointerPos;

        public bool IsFreeMapMode => _isFreeMapMode;

        private void Awake()
        {
            _currentDistance = defaultDistance;
            transform.rotation = Quaternion.Euler(isometricEuler);
            if (followTarget != null)
                _focusPoint = followTarget.position;
        }

        public void SetFollowTarget(Transform target)
        {
            followTarget = target;
            if (target != null && !_isFreeMapMode)
                _focusPoint = target.position;
        }

        public void ToggleMapMode()
        {
            SetMapMode(!_isFreeMapMode);
        }

        public void SetMapMode(bool freeMap)
        {
            _isFreeMapMode = freeMap;
            _isDraggingMap = false;
            if (_isFreeMapMode)
            {
                _currentDistance = Mathf.Clamp(defaultDistance * 1.28f, minDistance, maxDistance);
            }
            else
            {
                _currentDistance = defaultDistance;
                if (followTarget != null)
                    _focusPoint = followTarget.position;
            }
        }

        private void LateUpdate()
        {
            transform.rotation = Quaternion.Euler(isometricEuler);
            HandleZoomInput();

            if (!_isFreeMapMode)
            {
                if (followTarget != null)
                    _focusPoint = Vector3.SmoothDamp(_focusPoint, followTarget.position, ref _followVelocity, followSmoothTime);
            }
            else
            {
                HandleFreeMapPan();
            }

            _focusPoint.x = Mathf.Clamp(_focusPoint.x, mapBoundsX.x, mapBoundsX.y);
            _focusPoint.z = Mathf.Clamp(_focusPoint.z, mapBoundsZ.x, mapBoundsZ.y);
            _focusPoint.y = 0f;

            Vector3 backward = -(transform.rotation * Vector3.forward);
            transform.position = _focusPoint + backward * _currentDistance;
        }

        private void HandleZoomInput()
        {
            if (Mouse.current != null)
            {
                float scroll = Mouse.current.scroll.ReadValue().y;
                if (Mathf.Abs(scroll) > 0.01f)
                    _currentDistance = Mathf.Clamp(_currentDistance - scroll * 0.02f, minDistance, maxDistance);
            }

            if (Touchscreen.current != null && Touchscreen.current.touches.Count >= 2)
            {
                var t0 = Touchscreen.current.touches[0];
                var t1 = Touchscreen.current.touches[1];
                if (t0.press.isPressed && t1.press.isPressed)
                {
                    Vector2 p0 = t0.position.ReadValue();
                    Vector2 p1 = t1.position.ReadValue();
                    Vector2 d0 = p0 - t0.delta.ReadValue();
                    Vector2 d1 = p1 - t1.delta.ReadValue();
                    float prevDist = Vector2.Distance(d0, d1);
                    float currDist = Vector2.Distance(p0, p1);
                    float pinchDelta = currDist - prevDist;
                    _currentDistance = Mathf.Clamp(_currentDistance - pinchDelta * 0.03f, minDistance, maxDistance);
                }
            }
        }

        private void HandleFreeMapPan()
        {
            if (Pointer.current == null) return;

            bool pressed = Pointer.current.press.isPressed;
            Vector2 pos = Pointer.current.position.ReadValue();

            if (pressed && !_isDraggingMap)
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                    return;
                _isDraggingMap = true;
                _lastPointerPos = pos;
                return;
            }

            if (!pressed)
            {
                _isDraggingMap = false;
                return;
            }

            Vector2 delta = pos - _lastPointerPos;
            _lastPointerPos = pos;

            Vector3 right = Vector3.ProjectOnPlane(transform.right, Vector3.up).normalized;
            Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            _focusPoint -= (right * delta.x + forward * delta.y) * panSpeed;
        }
    }
}
