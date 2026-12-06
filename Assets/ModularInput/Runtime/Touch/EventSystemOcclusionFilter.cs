using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ModularInput
{
    /// <summary>
    /// Zero-allocation EventSystem UI raycast filter so gameplay gestures do not fire
    /// when touches begin on uGUI controls.
    /// </summary>
    public sealed class EventSystemOcclusionFilter : IPointerOcclusionFilter
    {
        private readonly List<RaycastResult> m_RaycastResults = new List<RaycastResult>(16);
        private PointerEventData m_PointerEventData;
        private EventSystem m_CachedEventSystem;

        public bool IsPointOverUI(int touchId, Vector2 screenPosition)
        {
            var eventSystem = EventSystem.current;
            if (eventSystem == null)
                return false;

            if (!ReferenceEquals(m_CachedEventSystem, eventSystem) || m_PointerEventData == null)
            {
                m_CachedEventSystem = eventSystem;
                m_PointerEventData = new PointerEventData(eventSystem);
            }

            m_PointerEventData.Reset();
            m_PointerEventData.pointerId = touchId;
            m_PointerEventData.position = screenPosition;

            m_RaycastResults.Clear();
            eventSystem.RaycastAll(m_PointerEventData, m_RaycastResults);
            return m_RaycastResults.Count > 0;
        }
    }
}

