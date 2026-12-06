using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Recognizes 2-finger Pinch / Spread zoom gestures with scale factor, delta distance, and center point.
    /// </summary>
    public sealed class PinchRecognizer : IGestureRecognizer
    {
        public TouchGestureType GestureType => TouchGestureType.Pinch;
        public int Priority => 60;
        public bool IsEnabled { get; set; } = true;

        private TwoFingerPairTracker m_Pair;
        private bool m_IsPinching;
        private float m_InitialDistance;
        private float m_PreviousDistance;
        private Vector2 m_PreviousCenter;
        private int m_LastIdA = -1;
        private int m_LastIdB = -1;

        public void Reset()
        {
            m_Pair.Reset();
            m_IsPinching = false;
            m_InitialDistance = 0f;
            m_PreviousDistance = 0f;
            m_PreviousCenter = Vector2.zero;
        }

        public void ProcessFrame(in TouchFrameContext context, TouchGestureDispatcher dispatcher)
        {
            bool active = m_Pair.UpdatePair(context, TouchGestureType.Pinch, out bool began, out bool ended);

            if (ended)
            {
                if (m_IsPinching)
                {
                    float totalScale = m_InitialDistance > 1f ? m_PreviousDistance / m_InitialDistance : 1f;
                    dispatcher.DispatchPinch(new PinchGestureData(
                        GestureState.Ended,
                        m_LastIdA,
                        m_LastIdB,
                        m_PreviousCenter,
                        Vector2.zero,
                        m_PreviousDistance,
                        m_PreviousDistance,
                        m_InitialDistance,
                        0f,
                        1f,
                        totalScale));
                }
                m_IsPinching = false;
                return;
            }

            if (!active)
                return;

            var a = m_Pair.ContactA;
            var b = m_Pair.ContactB;
            m_LastIdA = a.TouchId;
            m_LastIdB = b.TouchId;

            float currentDist = Vector2.Distance(a.Position, b.Position);
            Vector2 center = (a.Position + b.Position) * 0.5f;

            if (began)
            {
                m_InitialDistance = currentDist;
                m_PreviousDistance = currentDist;
                m_PreviousCenter = center;
                m_IsPinching = false;
                return;
            }

            var cfg = context.Config;
            float activationPx = context.InchesToPixels(cfg.PinchActivationThresholdInches);
            float minDeltaPx = context.InchesToPixels(cfg.PinchMinDistanceDeltaInches);

            if (!m_IsPinching)
            {
                if (Mathf.Abs(currentDist - m_InitialDistance) >= activationPx)
                {
                    m_IsPinching = true;
                    float scaleFactor = m_PreviousDistance > 1f ? currentDist / m_PreviousDistance : 1f;
                    float totalScale = m_InitialDistance > 1f ? currentDist / m_InitialDistance : 1f;
                    dispatcher.DispatchPinch(new PinchGestureData(
                        GestureState.Began,
                        a.TouchId,
                        b.TouchId,
                        center,
                        center - m_PreviousCenter,
                        currentDist,
                        m_PreviousDistance,
                        m_InitialDistance,
                        currentDist - m_PreviousDistance,
                        scaleFactor,
                        totalScale));

                    m_PreviousDistance = currentDist;
                    m_PreviousCenter = center;
                }
                return;
            }

            float deltaDist = currentDist - m_PreviousDistance;
            Vector2 centerDelta = center - m_PreviousCenter;

            if (Mathf.Abs(deltaDist) >= minDeltaPx || centerDelta.sqrMagnitude > 0.25f)
            {
                float scaleFactor = m_PreviousDistance > 1f ? currentDist / m_PreviousDistance : 1f;
                float totalScale = m_InitialDistance > 1f ? currentDist / m_InitialDistance : 1f;

                dispatcher.DispatchPinch(new PinchGestureData(
                    GestureState.Changed,
                    a.TouchId,
                    b.TouchId,
                    center,
                    centerDelta,
                    currentDist,
                    m_PreviousDistance,
                    m_InitialDistance,
                    deltaDist,
                    scaleFactor,
                    totalScale));

                m_PreviousDistance = currentDist;
                m_PreviousCenter = center;
            }
        }
    }
}

