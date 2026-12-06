using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.OnScreen;

namespace ModularInput
{
    /// <summary>
    /// Multi-touch-safe Touchpad / Camera Look Zone (e.g. right half of screen in FPS/TPS games).
    /// Outputs scaled look delta each frame and automatically resets to zero when idle.
    /// </summary>
    [AddComponentMenu("Modular Input/Virtual Controls/Virtual Touchpad")]
    public sealed class VirtualTouchpad : OnScreenControl, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [Header("New Input System Binding (Optional)")]
        [InputControl(layout = "Vector2")]
        [SerializeField] private string m_ControlPath = "<Gamepad>/rightStick";

        [Header("Output Channel (Optional)")]
        [SerializeField] private Vector2InputChannelSO m_OutputChannel;

        [Header("Sensitivity")]
        [SerializeField] private Vector2 m_Sensitivity = new Vector2(0.15f, 0.15f);
        [SerializeField] private bool m_InvertY = false;
        [SerializeField, Range(0f, 0.95f)] private float m_Smoothing = 0f;

        public Vector2 CurrentDelta { get; private set; }
        public bool IsActive => m_ActivePointerId != int.MinValue;

        public event Action<Vector2> OnDeltaChanged;

        private int m_ActivePointerId = int.MinValue;
        private Vector2 m_PendingRawDelta;
        private Vector2 m_SmoothedDelta;

        protected override string controlPathInternal
        {
            get => m_ControlPath;
            set => m_ControlPath = value;
        }

        protected override void OnDisable()
        {
            ResetPad();
            base.OnDisable();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData == null || m_ActivePointerId != int.MinValue)
                return;

            m_ActivePointerId = eventData.pointerId;
            m_PendingRawDelta = Vector2.zero;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData == null || eventData.pointerId != m_ActivePointerId)
                return;

            m_PendingRawDelta += eventData.delta;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData == null || eventData.pointerId != m_ActivePointerId)
                return;

            ResetPad();
        }

        private void LateUpdate()
        {
            Vector2 scaled = new Vector2(
                m_PendingRawDelta.x * m_Sensitivity.x,
                m_PendingRawDelta.y * m_Sensitivity.y * (m_InvertY ? -1f : 1f));

            m_PendingRawDelta = Vector2.zero;

            if (m_Smoothing > 0.001f)
                m_SmoothedDelta = Vector2.Lerp(scaled, m_SmoothedDelta, m_Smoothing);
            else
                m_SmoothedDelta = scaled;

            if (CurrentDelta != m_SmoothedDelta || m_SmoothedDelta.sqrMagnitude > Mathf.Epsilon)
            {
                CurrentDelta = m_SmoothedDelta;
                SendValueToControl(CurrentDelta);
                m_OutputChannel?.Raise(CurrentDelta);
                OnDeltaChanged?.Invoke(CurrentDelta);
            }
        }

        private void ResetPad()
        {
            m_ActivePointerId = int.MinValue;
            m_PendingRawDelta = Vector2.zero;
            m_SmoothedDelta = Vector2.zero;
            CurrentDelta = Vector2.zero;
            SendValueToControl(Vector2.zero);
            m_OutputChannel?.Raise(Vector2.zero);
        }
    }
}

