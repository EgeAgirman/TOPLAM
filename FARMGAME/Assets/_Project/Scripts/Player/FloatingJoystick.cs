using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace EcoFarm
{
    public class FloatingJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform joystickRing;
        [SerializeField] private RectTransform joystickKnob;
        [SerializeField] private float maxRadius = 90f;

        private RectTransform _touchZoneRect;
        private Canvas _parentCanvas;
        private Vector2 _pointerDownLocalPos;
        private Vector2 _touchDirection;
        private bool _isDragging;

        public Vector2 Direction
        {
            get
            {
                if (_isDragging && _touchDirection.sqrMagnitude > 0.001f)
                    return _touchDirection;

                Vector2 kb = ReadKeyboardFallback();
                return kb;
            }
        }

        private void Awake()
        {
            _touchZoneRect = GetComponent<RectTransform>();
            _parentCanvas = GetComponentInParent<Canvas>();
            SetVisualActive(false);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_touchZoneRect == null) return;
            Camera cam = (_parentCanvas != null && _parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
                ? _parentCanvas.worldCamera
                : null;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_touchZoneRect, eventData.position, cam, out _pointerDownLocalPos))
            {
                _isDragging = true;
                _touchDirection = Vector2.zero;
                if (joystickRing != null)
                    joystickRing.anchoredPosition = _pointerDownLocalPos;
                if (joystickKnob != null)
                    joystickKnob.anchoredPosition = Vector2.zero;
                SetVisualActive(true);
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!_isDragging || _touchZoneRect == null) return;
            Camera cam = (_parentCanvas != null && _parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
                ? _parentCanvas.worldCamera
                : null;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_touchZoneRect, eventData.position, cam, out Vector2 currentLocal))
            {
                Vector2 offset = currentLocal - _pointerDownLocalPos;
                Vector2 clamped = Vector2.ClampMagnitude(offset, maxRadius);
                _touchDirection = clamped / Mathf.Max(1f, maxRadius);
                if (joystickKnob != null)
                    joystickKnob.anchoredPosition = clamped;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _isDragging = false;
            _touchDirection = Vector2.zero;
            if (joystickKnob != null)
                joystickKnob.anchoredPosition = Vector2.zero;
            SetVisualActive(false);
        }

        private void SetVisualActive(bool visible)
        {
            if (joystickRing != null && joystickRing.gameObject.activeSelf != visible)
                joystickRing.gameObject.SetActive(visible);
        }

        private static Vector2 ReadKeyboardFallback()
        {
            var kb = Keyboard.current;
            if (kb == null) return Vector2.zero;

            float x = 0f;
            float y = 0f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) y -= 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) y += 1f;

            Vector2 v = new Vector2(x, y);
            return v.sqrMagnitude > 1f ? v.normalized : v;
        }
    }
}
