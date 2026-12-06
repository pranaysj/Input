using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.OnScreen;

namespace ModularInput
{
    /// <summary>
    /// Twin-stick / MOBA skill-shot Aim-and-Release Stick:
    /// Drag to aim, release to fire, or drag back inside cancel threshold (or cancel zone) to abort.
    /// </summary>
    [AddComponentMenu("Modular Input/Virtual Controls/Virtual Aim Stick")]
    public sealed class VirtualAimStick : OnScreenControl, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [Header("New Input System Binding (Optional)")]
        [InputControl(layout = "Vector2")]
        [SerializeField] private string m_ControlPath = "";

        [Header("Output Channel (Optional)")]
        [SerializeField] private Vector2InputChannelSO m_AimChannel;

        [Header("Settings")]
        [SerializeField, Min(10f)] private float m_MaxRadius = 90f;
        [SerializeField, Range(0.05f, 0.5f)] private float m_CancelRadiusNormalized = 0.18f;
        [SerializeField] private RectTransform m_Handle;

        public Vector2 AimVector { get; private set; }
        public bool IsAiming { get; private set; }
        public bool IsInCancelZone { get; private set; }

        public event Action OnAimStarted;
        public event Action<Vector2> OnAimChanged;
        public event Action<bool> OnCancelStateChanged;
        public event Action<Vector2> OnAimReleased;
        public event Action OnAimCanceled;

        private RectTransform m_Rect;
        private int m_ActivePointerId = int.MinValue;
        private Vector2 m_OriginLocal;

        protected override string controlPathInternal
        {
            get => m_ControlPath;
            set => m_ControlPath = value;
        }

        private void Awake()
        {
            m_Rect = transform as RectTransform;
        }

        protected override void OnDisable()
        {
            CancelAim();
            base.OnDisable();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData == null || m_ActivePointerId != int.MinValue)
                return;

            m_ActivePointerId = eventData.pointerId;
            IsAiming = true;
            IsInCancelZone = true;

            if (m_Rect != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    m_Rect, eventData.position, eventData.pressEventCamera, out var local))
            {
                m_OriginLocal = local;
            }
            else
            {
                m_OriginLocal = Vector2.zero;
            }

            OnAimStarted?.Invoke();
            OnCancelStateChanged?.Invoke(true);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData == null || eventData.pointerId != m_ActivePointerId)
                return;

            if (m_Rect == null || !RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    m_Rect, eventData.position, eventData.pressEventCamera, out var local))
            {
                return;
            }

            Vector2 offset = Vector2.ClampMagnitude(local - m_OriginLocal, m_MaxRadius);
            if (m_Handle != null)
                m_Handle.anchoredPosition = offset;

            Vector2 norm = offset / Mathf.Max(1f, m_MaxRadius);
            bool cancelNow = norm.magnitude < m_CancelRadiusNormalized;
            if (cancelNow != IsInCancelZone)
            {
                IsInCancelZone = cancelNow;
                OnCancelStateChanged?.Invoke(cancelNow);
            }

            AimVector = cancelNow ? Vector2.zero : norm;
            SendValueToControl(AimVector);
            m_AimChannel?.Raise(AimVector);
            OnAimChanged?.Invoke(AimVector);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData == null || eventData.pointerId != m_ActivePointerId)
                return;

            Vector2 finalAim = AimVector;
            bool shouldCancel = IsInCancelZone || finalAim.sqrMagnitude <= Mathf.Epsilon;
            ResetVisualsAndState();

            if (shouldCancel)
                OnAimCanceled?.Invoke();
            else
                OnAimReleased?.Invoke(finalAim);
        }

        private void CancelAim()
        {
            if (!IsAiming)
                return;

            ResetVisualsAndState();
            OnAimCanceled?.Invoke();
        }

        private void ResetVisualsAndState()
        {
            m_ActivePointerId = int.MinValue;
            IsAiming = false;
            IsInCancelZone = false;
            AimVector = Vector2.zero;
            if (m_Handle != null)
                m_Handle.anchoredPosition = Vector2.zero;
            SendValueToControl(Vector2.zero);
            m_AimChannel?.Raise(Vector2.zero);
        }
    }
}

