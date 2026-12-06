using System.Collections.Generic;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;
using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Recognizes simultaneous 2-finger, 3-finger, or N-finger directional Swipes.
    /// </summary>
    public sealed class MultiFingerSwipeRecognizer : IGestureRecognizer
    {
        public TouchGestureType GestureType => TouchGestureType.MultiFingerSwipe;
        public int Priority => 62;
        public bool IsEnabled { get; set; } = true;

        private bool m_Tracking;
        private bool m_Invalidated;
        private double m_FirstDownTime;
        private int m_PeakFingerCount;
        private int m_EndedCount;
        private Vector2 m_StartCentroidSum;
        private Vector2 m_EndCentroidSum;
        private float m_DurationMax;
        private readonly List<Vector2> m_EndDeltas = new List<Vector2>(8);
        private readonly HashSet<int> m_TrackedIds = new HashSet<int>(8);

        public void Reset()
        {
            m_Tracking = false;
            m_Invalidated = false;
            m_PeakFingerCount = 0;
            m_EndedCount = 0;
            m_StartCentroidSum = Vector2.zero;
            m_EndCentroidSum = Vector2.zero;
            m_DurationMax = 0f;
            m_EndDeltas.Clear();
            m_TrackedIds.Clear();
        }

        public void ProcessFrame(in TouchFrameContext context, TouchGestureDispatcher dispatcher)
        {
            var cfg = context.Config;
            var contacts = context.UnclaimedContacts;

            if (contacts.Count == 0)
            {
                if (m_Tracking)
                    Reset();
                return;
            }

            if (!m_Tracking)
            {
                if (context.UnclaimedInProgressCount >= 2)
                {
                    double minStart = double.MaxValue;
                    double maxStart = double.MinValue;
                    m_TrackedIds.Clear();

                    for (int i = 0; i < contacts.Count; i++)
                    {
                        var c = contacts[i];
                        if (!c.IsInProgress || !context.IsGestureAllowedForContact(c, TouchGestureType.MultiFingerSwipe))
                            continue;

                        if (c.StartTime < minStart) minStart = c.StartTime;
                        if (c.StartTime > maxStart) maxStart = c.StartTime;
                        m_TrackedIds.Add(c.TouchId);
                    }

                    if (m_TrackedIds.Count >= 2 && (maxStart - minStart) <= cfg.MultiFingerSwipeMaxSyncSkew)
                    {
                        m_Tracking = true;
                        m_Invalidated = false;
                        m_FirstDownTime = minStart;
                        m_PeakFingerCount = m_TrackedIds.Count;
                        m_EndedCount = 0;
                        m_StartCentroidSum = Vector2.zero;
                        m_EndCentroidSum = Vector2.zero;
                        m_DurationMax = 0f;
                        m_EndDeltas.Clear();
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

            for (int i = 0; i < contacts.Count; i++)
            {
                var c = contacts[i];
                if (c.Phase == TouchPhase.Began && !m_TrackedIds.Contains(c.TouchId))
                {
                    if ((c.StartTime - m_FirstDownTime) <= cfg.MultiFingerSwipeMaxSyncSkew)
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

                if (c.Phase == TouchPhase.Canceled || c.Duration > cfg.MultiFingerSwipeMaxDuration)
                {
                    m_Invalidated = true;
                    return;
                }

                if (c.Phase == TouchPhase.Ended)
                {
                    m_EndedCount++;
                    m_StartCentroidSum += c.StartPosition;
                    m_EndCentroidSum += c.Position;
                    if (c.Duration > m_DurationMax)
                        m_DurationMax = c.Duration;
                    m_EndDeltas.Add(c.TotalDelta);
                }
            }

            if (m_EndedCount >= m_PeakFingerCount && m_PeakFingerCount >= 2)
            {
                float minDistPx = context.InchesToPixels(cfg.MultiFingerSwipeMinDistanceInches);
                float minVelPx = context.InchesToPixels(cfg.SwipeMinVelocityInchesPerSec);

                Vector2 startCentroid = m_StartCentroidSum / m_EndedCount;
                Vector2 endCentroid = m_EndCentroidSum / m_EndedCount;
                Vector2 totalDelta = endCentroid - startCentroid;
                float distPx = totalDelta.magnitude;
                float duration = Mathf.Max(m_DurationMax, 0.001f);
                float velocity = distPx / duration;

                if (distPx >= minDistPx && velocity >= minVelPx && AreDeltasAligned(m_EndDeltas, cfg.MultiFingerSwipeMaxAngleSpread))
                {
                    Vector2 dir = totalDelta / distPx;
                    dispatcher.DispatchMultiFingerSwipe(new MultiFingerSwipeGestureData(
                        m_PeakFingerCount,
                        startCentroid,
                        endCentroid,
                        dir,
                        DirectionUtility.ToCardinalDirection(dir),
                        DirectionUtility.ToEightWayDirection(dir),
                        distPx,
                        velocity,
                        duration));
                }

                Reset();
            }
        }

        private static bool AreDeltasAligned(List<Vector2> deltas, float maxAngleSpread)
        {
            if (deltas.Count < 2)
                return false;

            Vector2 reference = deltas[0];
            if (reference.sqrMagnitude < 1f)
                return false;

            for (int i = 1; i < deltas.Count; i++)
            {
                if (deltas[i].sqrMagnitude < 1f)
                    return false;
                if (Vector2.Angle(reference, deltas[i]) > maxAngleSpread)
                    return false;
            }

            return true;
        }
    }
}

