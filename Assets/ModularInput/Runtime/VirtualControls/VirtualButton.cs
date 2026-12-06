using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.OnScreen;

namespace ModularInput
{
    /// <summary>
    /// Multi-touch-safe virtual button supporting press, hold, release, and optional drag-off cancel.
    /// </summary>
    [AddComponentMenu("Modular Input/Virtual Controls/Virtual Button")]
    public sealed class VirtualButton : OnScreenControl, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [Header("New Input System Binding (Optional)")]
        [InputControl(layout = "Button")]
        [SerializeField] private string m_ControlPath = "<Gamepad>/buttonSouth";

        [Header("Output Channel (Optional)")]
        [SerializeField] private ButtonInputChannelSO m_OutputChannel;

        [Header("Behavior")]
        [Tooltip("If true, sliding the finger outside the button rect cancels the press without firing OnReleased.")]
        [SerializeField] private bool m_CancelOnPointerExit = false;

        public bool IsPressed { get; private set; }

        public event Action OnPressed;
        public event Action OnReleased;
        public event Action OnCanceled;

        private int m_ActivePointerId = int.MinValue;

        protected override string controlPathInternal
        {
            get => m_ControlPath;
            set => m_ControlPath = value;
        }

        protected override void OnDisable()
        {
            if (IsPressed)
            {
                ReleaseInternal(canceled: true);
            }
            base.OnDisable();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData == null || m_ActivePointerId != int.MinValue)
                return;

            m_ActivePointerId = eventData.pointerId;
            IsPressed = true;
            SendValueToControl(1f);
            m_OutputChannel?.Raise(true);
            OnPressed?.Invoke();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData == null || eventData.pointerId != m_ActivePointerId)
                return;

            ReleaseInternal(canceled: false);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!m_CancelOnPointerExit || eventData == null || eventData.pointerId != m_ActivePointerId)
                return;

            ReleaseInternal(canceled: true);
        }

        private void ReleaseInternal(bool canceled)
        {
            m_ActivePointerId = int.MinValue;
            if (!IsPressed)
                return;

            IsPressed = false;
            SendValueToControl(0f);
            m_OutputChannel?.Raise(false);

            if (canceled)
                OnCanceled?.Invoke();
            else
                OnReleased?.Invoke();
        }
    }
}

