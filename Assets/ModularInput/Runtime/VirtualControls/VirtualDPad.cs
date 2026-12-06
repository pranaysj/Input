using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.OnScreen;

namespace ModularInput
{
    /// <summary>
    /// Multi-touch-safe 4-way or 8-way on-screen D-Pad feeding New Input System or Vector2 channels.
    /// </summary>
    [AddComponentMenu("Modular Input/Virtual Controls/Virtual D-Pad")]
    public sealed class VirtualDPad : OnScreenControl, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [Header("New Input System Binding (Optional)")]
        [InputControl(layout = "Dpad")]
        [SerializeField] private string m_ControlPath = "<Gamepad>/dpad";

        [Header("Output Channel (Optional)")]
        [SerializeField] private Vector2InputChannelSO m_OutputChannel;

        [Header("Settings")]
        [SerializeField] private bool m_AllowDiagonals = true;
        [SerializeField, Range(0.05f, 0.8f)] private float m_DeadzoneNormalized = 0.2f;

        public Vector2 Direction { get; private set; }
        public EightWayDirection EightWay => DirectionUtility.ToEightWayDirection(Direction);
        public CardinalDirection Cardinal => DirectionUtility.ToCardinalDirection(Direction);

        public event Action<Vector2> OnDirectionChanged;

        private RectTransform m_Rect;
        private int m_ActivePointerId = int.MinValue;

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
            ResetPad();
            base.OnDisable();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData == null || m_ActivePointerId != int.MinValue)
                return;

            m_ActivePointerId = eventData.pointerId;
            EvaluatePointer(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData == null || eventData.pointerId != m_ActivePointerId)
                return;

            EvaluatePointer(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData == null || eventData.pointerId != m_ActivePointerId)
                return;

            ResetPad();
        }

        private void EvaluatePointer(PointerEventData eventData)
        {
            if (m_Rect == null || !RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    m_Rect, eventData.position, eventData.pressEventCamera, out var localPoint))
            {
                return;
            }

            Vector2 halfSize = m_Rect.rect.size * 0.5f;
            if (halfSize.x <= 1f || halfSize.y <= 1f)
                return;

            Vector2 norm = new Vector2(localPoint.x / halfSize.x, localPoint.y / halfSize.y);
            if (norm.magnitude < m_DeadzoneNormalized)
            {
                SetDirection(Vector2.zero);
                return;
            }

            Vector2 snapped;
            if (m_AllowDiagonals)
            {
                var eight = DirectionUtility.ToEightWayDirection(norm);
                snapped = EightWayToVector(eight);
            }
            else
            {
                var cardinal = DirectionUtility.ToCardinalDirection(norm);
                snapped = CardinalToVector(cardinal);
            }

            SetDirection(snapped);
        }

        private void ResetPad()
        {
            m_ActivePointerId = int.MinValue;
            SetDirection(Vector2.zero);
        }

        private void SetDirection(Vector2 dir)
        {
            if (Direction == dir)
                return;

            Direction = dir;
            SendValueToControl(dir);
            m_OutputChannel?.Raise(dir);
            OnDirectionChanged?.Invoke(dir);
        }

        private static Vector2 CardinalToVector(CardinalDirection dir) => dir switch
        {
            CardinalDirection.Up => Vector2.up,
            CardinalDirection.Down => Vector2.down,
            CardinalDirection.Left => Vector2.left,
            CardinalDirection.Right => Vector2.right,
            _ => Vector2.zero
        };

        private static Vector2 EightWayToVector(EightWayDirection dir) => dir switch
        {
            EightWayDirection.Up => Vector2.up,
            EightWayDirection.UpRight => new Vector2(0.70710677f, 0.70710677f),
            EightWayDirection.Right => Vector2.right,
            EightWayDirection.DownRight => new Vector2(0.70710677f, -0.70710677f),
            EightWayDirection.Down => Vector2.down,
            EightWayDirection.DownLeft => new Vector2(-0.70710677f, -0.70710677f),
            EightWayDirection.Left => Vector2.left,
            EightWayDirection.UpLeft => new Vector2(-0.70710677f, 0.70710677f),
            _ => Vector2.zero
        };
    }
}

