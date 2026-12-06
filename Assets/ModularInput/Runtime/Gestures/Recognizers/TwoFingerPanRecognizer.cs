using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Recognizes parallel 2-finger Pan / Drag (ideal for RTS/map camera panning while 1-finger selects).
    /// </summary>
    public sealed class TwoFingerPanRecognizer : IGestureRecognizer
    {
        public TouchGestureType GestureType => TouchGestureType.TwoFingerPan;
        public int Priority => 50;
        public bool IsEnabled { get; set; } = true;

        private TwoFingerPairTracker m_Pair;
        private bool m_IsPanning;
        private Vector2 m_InitialCentroid;
        private Vector2 m_PreviousCentroid;
        private Vector2 m_LastVelocity;
        private int m_LastIdA = -1;
        private int m_LastIdB = -1;

        public void Reset()
        {
            m_Pair.Reset();
            m_IsPanning = false;
            m_InitialCentroid = Vector2.zero;
            m_PreviousCentroid = Vector2.zero;
            m_LastVelocity = Vector2.zero;
        }

        public void ProcessFrame(in TouchFrameContext context, TouchGestureDispatcher dispatcher)
        {
            bool active = m_Pair.UpdatePair(context, TouchGestureType.TwoFingerPan, out bool began, out bool ended);

            if (ended)
            {
                if (m_IsPanning)
                {
                    dispatcher.DispatchTwoFingerPan(new TwoFingerPanGestureData(
                        GestureState.Ended,
                        m_LastIdA,
                        m_LastIdB,
                        m_PreviousCentroid,
                        Vector2.zero,
                        m_PreviousCentroid - m_InitialCentroid,
                        m_LastVelocity));
                }
                m_IsPanning = false;
                return;
            }

            if (!active)
                return;

            var a = m_Pair.ContactA;
            var b = m_Pair.ContactB;
            m_LastIdA = a.TouchId;
            m_LastIdB = b.TouchId;

            Vector2 centroid = (a.Position + b.Position) * 0.5f;

            if (began)
            {
                m_InitialCentroid = centroid;
                m_PreviousCentroid = centroid;
                m_LastVelocity = Vector2.zero;
                m_IsPanning = false;
                return;
            }

            Vector2 centroidDelta = centroid - m_PreviousCentroid;
            float distFromStart = Vector2.Distance(centroid, m_InitialCentroid);
            var cfg = context.Config;
            float minDistPx = context.InchesToPixels(cfg.TwoFingerPanMinDistanceInches);

            // Ensure both fingers are moving roughly in the same direction (not pinching apart).
            bool parallelMovement = true;
            if (a.Delta.sqrMagnitude > 1f && b.Delta.sqrMagnitude > 1f)
            {
                float angle = Vector2.Angle(a.Delta, b.Delta);
                parallelMovement = angle <= cfg.TwoFingerPanMaxDivergenceAngle;
            }

            if (!m_IsPanning)
            {
                if (parallelMovement && distFromStart >= minDistPx)
                {
                    m_IsPanning = true;
                    Vector2 vel = (a.SmoothedVelocity + b.SmoothedVelocity) * 0.5f;
                    m_LastVelocity = vel;
                    dispatcher.DispatchTwoFingerPan(new TwoFingerPanGestureData(
                        GestureState.Began,
                        a.TouchId,
                        b.TouchId,
                        centroid,
                        centroid - m_PreviousCentroid,
                        centroid - m_InitialCentroid,
                        vel));
                    m_PreviousCentroid = centroid;
                }
                return;
            }

            if (centroidDelta.sqrMagnitude > 0.25f)
            {
                Vector2 vel = (a.SmoothedVelocity + b.SmoothedVelocity) * 0.5f;
                m_LastVelocity = vel;
                dispatcher.DispatchTwoFingerPan(new TwoFingerPanGestureData(
                    GestureState.Changed,
                    a.TouchId,
                    b.TouchId,
                    centroid,
                    centroidDelta,
                    centroid - m_InitialCentroid,
                    vel));
                m_PreviousCentroid = centroid;
            }
        }
    }
}

