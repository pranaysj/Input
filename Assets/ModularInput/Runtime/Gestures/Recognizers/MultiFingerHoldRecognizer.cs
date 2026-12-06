using System.Collections.Generic;
using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Recognizes 2+ fingers held stationary together for <see cref="TouchInputConfig.MultiFingerHoldMinDuration"/>.
    /// </summary>
    public sealed class MultiFingerHoldRecognizer : IGestureRecognizer
    {
        public TouchGestureType GestureType => TouchGestureType.MultiFingerHold;
        public int Priority => 58;
        public bool IsEnabled { get; set; } = true;

        private bool m_Tracking;
        private bool m_ChargingEmitted;
        private bool m_Performed;
        private bool m_Invalidated;
        private double m_StartTime;
        private int m_FingerCount;
        private Vector2 m_LastCentroid;
        private readonly HashSet<int> m_TrackedIds = new HashSet<int>(8);

        public void Reset()
        {
            m_Tracking = false;
            m_ChargingEmitted = false;
            m_Performed = false;
            m_Invalidated = false;
            m_StartTime = 0.0;
            m_FingerCount = 0;
            m_TrackedIds.Clear();
        }

        public void ProcessFrame(in TouchFrameContext context, TouchGestureDispatcher dispatcher)
        {
            var cfg = context.Config;
            var contacts = context.UnclaimedContacts;
            float maxMovePx = context.InchesToPixels(cfg.MultiFingerHoldMaxMovementInches);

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
                        if (!c.IsInProgress || !context.IsGestureAllowedForContact(c, TouchGestureType.MultiFingerHold))
                            continue;

                        if (c.StartTime < minStart) minStart = c.StartTime;
                        if (c.StartTime > maxStart) maxStart = c.StartTime;
                        m_TrackedIds.Add(c.TouchId);
                    }

                    if (m_TrackedIds.Count >= 2 && (maxStart - minStart) <= cfg.MultiFingerHoldMaxSyncSkew)
                    {
                        m_Tracking = true;
                        m_StartTime = maxStart;
                        m_FingerCount = m_TrackedIds.Count;
                        m_ChargingEmitted = false;
                        m_Performed = false;
                        m_Invalidated = false;
                    }
                }
                return;
            }

            if (m_Invalidated || m_Performed)
            {
                if (context.UnclaimedInProgressCount == 0)
                    Reset();
                return;
            }

            int activeMatched = 0;
            Vector2 centroidSum = Vector2.zero;
            for (int i = 0; i < contacts.Count; i++)
            {
                var c = contacts[i];
                if (!m_TrackedIds.Contains(c.TouchId))
                    continue;

                if (!c.IsInProgress || c.MaxDisplacementFromStart > maxMovePx)
                {
                    if (m_ChargingEmitted)
                    {
                        float failElapsed = (float)(context.CurrentTime - m_StartTime);
                        dispatcher.DispatchMultiFingerHold(new MultiFingerHoldGestureData(
                            GestureState.Canceled,
                            m_FingerCount,
                            m_LastCentroid,
                            failElapsed,
                            Mathf.Clamp01(failElapsed / cfg.MultiFingerHoldMinDuration)));
                    }
                    m_Invalidated = true;
                    return;
                }

                activeMatched++;
                centroidSum += c.Position;
            }

            if (activeMatched < m_FingerCount)
            {
                if (m_ChargingEmitted)
                {
                    float failElapsed = (float)(context.CurrentTime - m_StartTime);
                    dispatcher.DispatchMultiFingerHold(new MultiFingerHoldGestureData(
                        GestureState.Canceled,
                        m_FingerCount,
                        m_LastCentroid,
                        failElapsed,
                        Mathf.Clamp01(failElapsed / cfg.MultiFingerHoldMinDuration)));
                }
                m_Invalidated = true;
                return;
            }

            m_LastCentroid = centroidSum / activeMatched;
            float elapsed = (float)(context.CurrentTime - m_StartTime);
            float progress = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, cfg.MultiFingerHoldMinDuration));
            float chargeDelay = Mathf.Min(0.12f, cfg.MultiFingerHoldMinDuration * 0.25f);

            if (!m_ChargingEmitted && elapsed >= chargeDelay)
            {
                m_ChargingEmitted = true;
                dispatcher.DispatchMultiFingerHold(new MultiFingerHoldGestureData(
                    GestureState.Began,
                    m_FingerCount,
                    m_LastCentroid,
                    elapsed,
                    progress));
            }
            else if (m_ChargingEmitted && elapsed < cfg.MultiFingerHoldMinDuration)
            {
                dispatcher.DispatchMultiFingerHold(new MultiFingerHoldGestureData(
                    GestureState.Changed,
                    m_FingerCount,
                    m_LastCentroid,
                    elapsed,
                    progress));
            }

            if (elapsed >= cfg.MultiFingerHoldMinDuration)
            {
                m_Performed = true;
                dispatcher.DispatchMultiFingerHold(new MultiFingerHoldGestureData(
                    GestureState.Ended,
                    m_FingerCount,
                    m_LastCentroid,
                    elapsed,
                    1f));
            }
        }
    }
}

