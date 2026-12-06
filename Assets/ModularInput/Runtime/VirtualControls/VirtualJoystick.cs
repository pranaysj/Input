using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.OnScreen;

namespace ModularInput
{
    /// <summary>
    /// Multi-touch-safe on-screen joystick supporting Fixed, Floating, and Dynamic-Follow modes.
    /// Integrates directly with Unity's New Input System via <see cref="OnScreenControl"/> (optional)
    /// as well as C# events and <see cref="Vector2InputChannelSO"/>.
    /// </summary>
    [AddComponentMenu("Modular Input/Virtual Controls/Virtual Joystick")]
    public sealed class VirtualJoystick : OnScreenControl, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public enum JoystickMode
        {
            Fixed = 0,
            Floating = 1,
            DynamicFollow = 2
        }

        [Header("New Input System Binding (Optional)")]
        [InputControl(layout = "Vector2")]
        [SerializeField] private string m_ControlPath = "<Gamepad>/leftStick";

        [Header("Output Channel (Optional)")]
        [SerializeField] private Vector2InputChannelSO m_OutputChannel;

        [Header("Behavior")]
        [SerializeField] private JoystickMode m_Mode = JoystickMode.Floating;
        [SerializeField, Min(10f)] private float m_MovementRange = 75f;
        [SerializeField, Range(0f, 0.9f)] private float m_Deadzone = 0.1f;
        [SerializeField] private bool m_HideWhenReleased = false;

        [Header("Visual References (Optional)")]
        [SerializeField] private RectTransform m_Background;
        [SerializeField] private RectTransform m_Handle;

        public Vector2 Value { get; private set; }
        public bool IsPressed => m_ActivePointerId != int.MinValue;

        public event Action<Vector2> OnValueChanged;
        public event Action OnStickPressed;
        public event Action OnStickReleased;

        private RectTransform m_ZoneRect;
        private Vector2 m_InitialBackgroundPos;
        private Vector2 m_CurrentOriginLocal;
        private int m_ActivePointerId = int.MinValue;

        protected override string controlPathInternal
        {
            get => m_ControlPath;
            set => m_ControlPath = value;
        }

        private void Awake()
        {
            m_ZoneRect = transform as RectTransform;
            if (m_Background != null)
                m_InitialBackgroundPos = m_Background.anchoredPosition;

            if (m_HideWhenReleased && m_Background != null)
                m_Background.gameObject.SetActive(false);
        }

        protected override void OnDisable()
        {
            ResetStick();
            base.OnDisable();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData == null || m_ActivePointerId != int.MinValue)
                return;

            m_ActivePointerId = eventData.pointerId;
            if (!TryScreenToZoneLocal(eventData.position, eventData.pressEventCamera, out var localPoint))
                localPoint = Vector2.zero;

            if (m_Mode == JoystickMode.Fixed && m_Background != null)
            {
                m_CurrentOriginLocal = m_InitialBackgroundPos;
            }
            else
            {
                m_CurrentOriginLocal = localPoint;
                if (m_Background != null)
                    m_Background.anchoredPosition = m_CurrentOriginLocal;
            }

            if (m_Background != null)
                m_Background.gameObject.SetActive(true);

            UpdateStick(localPoint);
            OnStickPressed?.Invoke();
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData == null || eventData.pointerId != m_ActivePointerId)
                return;

            if (TryScreenToZoneLocal(eventData.position, eventData.pressEventCamera, out var localPoint))
                UpdateStick(localPoint);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData == null || eventData.pointerId != m_ActivePointerId)
                return;

            ResetStick();
            OnStickReleased?.Invoke();
        }

        private void UpdateStick(Vector2 localPoint)
        {
            Vector2 offset = localPoint - m_CurrentOriginLocal;
            float dist = offset.magnitude;

            if (m_Mode == JoystickMode.DynamicFollow && dist > m_MovementRange)
            {
                Vector2 excess = offset.normalized * (dist - m_MovementRange);
                m_CurrentOriginLocal += excess;
                if (m_Background != null)
                    m_Background.anchoredPosition = m_CurrentOriginLocal;
                offset = localPoint - m_CurrentOriginLocal;
                dist = offset.magnitude;
            }

            Vector2 clampedOffset = Vector2.ClampMagnitude(offset, m_MovementRange);
            if (m_Handle != null)
                m_Handle.anchoredPosition = clampedOffset;

            Vector2 normalized = clampedOffset / Mathf.Max(1f, m_MovementRange);
            float mag = normalized.magnitude;
            if (mag < m_Deadzone)
            {
                normalized = Vector2.zero;
            }
            else if (m_Deadzone > 0f)
            {
                float rescaled = Mathf.Clamp01((mag - m_Deadzone) / (1f - m_Deadzone));
                normalized = normalized.normalized * rescaled;
            }

            SetValue(normalized);
        }

        private void ResetStick()
        {
            m_ActivePointerId = int.MinValue;

            if (m_Handle != null)
                m_Handle.anchoredPosition = Vector2.zero;

            if (m_Background != null)
            {
                if (m_Mode != JoystickMode.Fixed)
                    m_Background.anchoredPosition = m_InitialBackgroundPos;
                if (m_HideWhenReleased)
                    m_Background.gameObject.SetActive(false);
            }

            SetValue(Vector2.zero);
        }

        private void SetValue(Vector2 newValue)
        {
            Value = newValue;
            SendValueToControl(newValue);
            m_OutputChannel?.Raise(newValue);
            OnValueChanged?.Invoke(newValue);
        }

        private bool TryScreenToZoneLocal(Vector2 screenPos, Camera eventCamera, out Vector2 localPoint)
        {
            if (m_ZoneRect == null)
            {
                localPoint = Vector2.zero;
                return false;
            }

            return RectTransformUtility.ScreenPointToLocalPointInRectangle(m_ZoneRect, screenPos, eventCamera, out localPoint);
        }
    }
}

