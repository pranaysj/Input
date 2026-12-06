using System.Collections.Generic;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;
using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Recognizes simultaneous 2-finger, 3-finger, and N-finger Taps.
    /// </summary>
    public sealed class MultiFingerTapRecognizer : IGestureRecognizer
    {
        public TouchGestureType GestureType => TouchGestureType.TwoFingerTap | TouchGestureType.MultiFingerTap;
        public int Priority => 65;
        public bool IsEnabled { get; set; } = true;

        private TouchGestureType m_ActiveMask = TouchGestureType.TwoFingerTap | TouchGestureType.MultiFingerTap;

        private bool m_Tracking;
        private bool m_Invalidated;
        private double m_FirstDownTime;
        private int m_PeakFingerCount;
        private int m_EndedCount;
        private float m_DurationSum;
        private Vector2 m_CentroidAccumulator;
        private readonly HashSet<int> m_TrackedIds = new HashSet<int>(8);

        public void SetActiveMask(TouchGestureType mask)
        {
            m_ActiveMask = mask & GestureType;
        }

        public void Reset()
        {
            m_Tracking = false;
            m_Invalidated = false;
            m_PeakFingerCount = 0;
            m_EndedCount = 0;
            m_DurationSum = 0f;
            m_CentroidAccumulator = Vector2.zero;
            m_TrackedIds.Clear();
        }

        public void ProcessFrame(in TouchFrameContext context, TouchGestureDispatcher dispatcher)
        {
            var cfg = context.Config;
            float maxMovePx = context.InchesToPixels(cfg.MultiFingerTapMaxMovementInches);
            var contacts = context.UnclaimedContacts;

            if (contacts.Count == 0)
            {
                if (m_Tracking)
                    Reset();
                return;
            }

            if (!m_Tracking)
            {
                int inProgress = context.UnclaimedInProgressCount;
                if (inProgress >= 2)
                {
                    double minStart = double.MaxValue;
                    double maxStart = double.MinValue;
                    m_TrackedIds.Clear();

                    for (int i = 0; i < contacts.Count; i++)
                    {
                        var c = contacts[i];
                        if (!c.IsInProgress)
                            continue;

                        if (c.StartTime < minStart) minStart = c.StartTime;
                        if (c.StartTime > maxStart) maxStart = c.StartTime;
                        m_TrackedIds.Add(c.TouchId);
                    }

                    if (m_TrackedIds.Count >= 2 && (maxStart - minStart) <= cfg.MultiFingerTapMaxSyncSkew)
                    {
                        m_Tracking = true;
                        m_Invalidated = false;
                        m_FirstDownTime = minStart;
                        m_PeakFingerCount = m_TrackedIds.Count;
                        m_EndedCount = 0;
                        m_DurationSum = 0f;
                        m_CentroidAccumulator = Vector2.zero;
                    }
                }
                return;
            }

            if (m_Invalidated)
            {
                if (context.UnclaimedInProgressCount == 0)
                    Reset();
                return;
            }

            // Include late-arriving fingers still within sync skew.
            for (int i = 0; i < contacts.Count; i++)
            {
                var c = contacts[i];
                if (c.Phase == TouchPhase.Began && !m_TrackedIds.Contains(c.TouchId))
                {
                    if ((c.StartTime - m_FirstDownTime) <= cfg.MultiFingerTapMaxSyncSkew)
                    {
                        m_TrackedIds.Add(c.TouchId);
                        if (m_TrackedIds.Count > m_PeakFingerCount)
                            m_PeakFingerCount = m_TrackedIds.Count;
                    }
                    else
                    {
                        m_Invalidated = true;
                        return;
                    }
                }
            }

            for (int i = 0; i < contacts.Count; i++)
            {
                var c = contacts[i];
                if (!m_TrackedIds.Contains(c.TouchId))
                    continue;

                if (c.MaxDisplacementFromStart > maxMovePx || c.Duration > cfg.MultiFingerTapMaxDuration)
                {
                    m_Invalidated = true;
                    return;
                }

                if (c.Phase == TouchPhase.Canceled)
                {
                    m_Invalidated = true;
                    return;
                }

                if (c.Phase == TouchPhase.Ended)
                {
                    m_EndedCount++;
                    m_DurationSum += c.Duration;
                    m_CentroidAccumulator += c.Position;
                }
            }

            if (m_EndedCount >= m_PeakFingerCount && m_PeakFingerCount >= 2)
            {
                Vector2 centroid = m_CentroidAccumulator / m_EndedCount;
                Vector2 normCentroid = TouchMetrics.NormalizeScreenPosition(centroid, context.ScreenWidth, context.ScreenHeight);
                float avgDur = m_DurationSum / m_EndedCount;

                var data = new MultiFingerTapGestureData(
                    m_PeakFingerCount,
                    centroid,
                    normCentroid,
                    1,
                    avgDur);

                if (m_PeakFingerCount == 2 && (m_ActiveMask & TouchGestureType.TwoFingerTap) != 0)
                    dispatcher.DispatchTwoFingerTap(data);

                if ((m_ActiveMask & TouchGestureType.MultiFingerTap) != 0)
                    dispatcher.DispatchMultiFingerTap(data);

                Reset();
            }
        }
    }
}

