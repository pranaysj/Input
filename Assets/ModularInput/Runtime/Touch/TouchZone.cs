using System;
using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Defines a normalized screen region (e.g., left half = Virtual Joystick, right half = Camera Look)
    /// that restricts or routes gestures for touches originating inside it.
    /// </summary>
    [Serializable]
    public sealed class TouchZone
    {
        [SerializeField] private string m_ZoneId = "Zone";
        [SerializeField] private Rect m_NormalizedRect = new Rect(0f, 0f, 1f, 1f);
        [SerializeField] private int m_Priority = 0;
        [SerializeField] private TouchGestureType m_AllowedGestures = TouchGestureType.All;
        [SerializeField] private bool m_IsEnabled = true;

        public string ZoneId => m_ZoneId;
        public Rect NormalizedRect => m_NormalizedRect;
        public int Priority => m_Priority;
        public TouchGestureType AllowedGestures
        {
            get => m_AllowedGestures;
            set => m_AllowedGestures = value;
        }
        public bool IsEnabled
        {
            get => m_IsEnabled;
            set => m_IsEnabled = value;
        }

        public TouchZone() { }

        public TouchZone(string zoneId, Rect normalizedRect, TouchGestureType allowedGestures = TouchGestureType.All, int priority = 0)
        {
            m_ZoneId = zoneId;
            m_NormalizedRect = normalizedRect;
            m_AllowedGestures = allowedGestures;
            m_Priority = priority;
            m_IsEnabled = true;
        }

        public bool ContainsNormalized(Vector2 normalizedPosition)
        {
            return m_IsEnabled && m_NormalizedRect.Contains(normalizedPosition);
        }

        public bool AllowsGesture(TouchGestureType gestureType)
        {
            return (m_AllowedGestures & gestureType) != 0;
        }
    }
}

