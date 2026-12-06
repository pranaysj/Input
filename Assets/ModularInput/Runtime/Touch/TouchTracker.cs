using System;
using System.Collections.Generic;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;
using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Tracks active touch contacts across frames using a pooled contact cache (zero per-frame GC),
    /// resolves UI occlusion, assigns <see cref="TouchZone"/> ownership, and exposes a clean <see cref="TouchFrameContext"/>.
    /// </summary>
    public sealed class TouchTracker
    {
        private readonly Dictionary<int, TouchContact> m_ContactLookup = new Dictionary<int, TouchContact>(16);
        private readonly List<TouchContact> m_AllContacts = new List<TouchContact>(16);
        private readonly List<TouchContact> m_UnclaimedContacts = new List<TouchContact>(16);
        private readonly Stack<TouchContact> m_Pool = new Stack<TouchContact>(16);
        private readonly List<RawTouchSample> m_RawSamples = new List<RawTouchSample>(16);
        private readonly HashSet<int> m_SeenIdsThisFrame = new HashSet<int>();
        private readonly List<int> m_ToRemoveIds = new List<int>(8);
        private readonly List<TouchZone> m_Zones = new List<TouchZone>(8);

        public IReadOnlyList<TouchContact> Contacts => m_AllContacts;

        public void RegisterZone(TouchZone zone)
        {
            if (zone == null || m_Zones.Contains(zone))
                return;

            m_Zones.Add(zone);
            m_Zones.Sort((a, b) => b.Priority.CompareTo(a.Priority));
        }

        public void UnregisterZone(TouchZone zone)
        {
            if (zone != null)
                m_Zones.Remove(zone);
        }

        public void Clear()
        {
            for (int i = 0; i < m_AllContacts.Count; i++)
                m_Pool.Push(m_AllContacts[i]);

            m_AllContacts.Clear();
            m_UnclaimedContacts.Clear();
            m_ContactLookup.Clear();
        }

        public TouchFrameContext UpdateFrame(
            ITouchSource source,
            IPointerOcclusionFilter occlusionFilter,
            TouchInputConfig config,
            double currentTime,
            float deltaTime,
            float screenWidth,
            float screenHeight,
            float dpi)
        {
            // Purge contacts that already finished on the previous frame.
            m_ToRemoveIds.Clear();
            for (int i = 0; i < m_AllContacts.Count; i++)
            {
                if (m_AllContacts[i].IsEnded)
                    m_ToRemoveIds.Add(m_AllContacts[i].TouchId);
            }

            for (int i = 0; i < m_ToRemoveIds.Count; i++)
            {
                int id = m_ToRemoveIds[i];
                if (m_ContactLookup.TryGetValue(id, out var contact))
                {
                    m_ContactLookup.Remove(id);
                    m_AllContacts.Remove(contact);
                    m_Pool.Push(contact);
                }
            }

            m_RawSamples.Clear();
            source.CollectTouches(m_RawSamples);
            m_SeenIdsThisFrame.Clear();

            for (int i = 0; i < m_RawSamples.Count; i++)
            {
                var sample = m_RawSamples[i];
                if (sample.TouchId == 0 && sample.Phase == TouchPhase.None)
                    continue;

                m_SeenIdsThisFrame.Add(sample.TouchId);

                if (m_ContactLookup.TryGetValue(sample.TouchId, out var existing))
                {
                    // Guard against duplicate samples for same touchId in one frame.
                    if (sample.Phase == TouchPhase.Began && existing.IsInProgress)
                        continue;

                    existing.Update(sample, deltaTime, screenWidth, screenHeight);
                }
                else
                {
                    // Skip stale Ended/Canceled if we never saw Began, unless it began & ended in same sample.
                    bool overUI = occlusionFilter != null && occlusionFilter.IsPointOverUI(sample.TouchId, sample.ScreenPosition);
                    var contact = m_Pool.Count > 0 ? m_Pool.Pop() : new TouchContact();
                    contact.Begin(sample, overUI, screenWidth, screenHeight);
                    contact.ActiveZone = FindHighestPriorityZone(contact.NormalizedPosition);

                    // If sample already jumped to Moved/Ended on creation frame, reflect its phase after Begin.
                    if (sample.Phase != TouchPhase.Began)
                        contact.Update(sample, deltaTime, screenWidth, screenHeight);

                    m_ContactLookup[sample.TouchId] = contact;
                    m_AllContacts.Add(contact);
                }
            }

            // Any active contact not emitted in this frame's samples is stationary.
            for (int i = 0; i < m_AllContacts.Count; i++)
            {
                var contact = m_AllContacts[i];
                if (!m_SeenIdsThisFrame.Contains(contact.TouchId))
                    contact.MarkStationary(currentTime);
            }

            // Build unclaimed eligible contact list for gesture recognizers.
            m_UnclaimedContacts.Clear();
            int unclaimedInProgress = 0;
            bool ignoreUi = config != null && config.IgnoreTouchesStartingOverUI;

            for (int i = 0; i < m_AllContacts.Count; i++)
            {
                var contact = m_AllContacts[i];
                if (contact.IsClaimed)
                    continue;
                if (ignoreUi && contact.StartedOverUI)
                    continue;

                m_UnclaimedContacts.Add(contact);
                if (contact.IsInProgress)
                    unclaimedInProgress++;
            }

            return new TouchFrameContext(
                currentTime,
                deltaTime,
                screenWidth,
                screenHeight,
                dpi,
                config,
                m_AllContacts,
                m_UnclaimedContacts,
                unclaimedInProgress);
        }

        private TouchZone FindHighestPriorityZone(Vector2 normalizedPos)
        {
            for (int i = 0; i < m_Zones.Count; i++)
            {
                if (m_Zones[i].ContainsNormalized(normalizedPos))
                    return m_Zones[i];
            }

            return null;
        }
    }
}

