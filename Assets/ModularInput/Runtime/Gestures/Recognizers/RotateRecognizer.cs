using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Recognizes 2-finger Rotate / Twist gestures with wrap-safe delta and total angle in degrees.
    /// </summary>
    public sealed class RotateRecognizer : IGestureRecognizer
    {
        public TouchGestureType GestureType => TouchGestureType.Rotate;
        public int Priority => 55;
        public bool IsEnabled { get; set; } = true;

        private TwoFingerPairTracker m_Pair;
        private bool m_IsRotating;
        private float m_InitialAngle;
        private float m_PreviousAngle;
        private float m_TotalAngle;
        private Vector2 m_LastPivot;
        private int m_LastIdA = -1;
        private int m_LastIdB = -1;

        public void Reset()
        {
            m_Pair.Reset();
            m_IsRotating = false;
            m_InitialAngle = 0f;
            m_PreviousAngle = 0f;
            m_TotalAngle = 0f;
        }

        public void ProcessFrame(in TouchFrameContext context, TouchGestureDispatcher dispatcher)
        {
            bool active = m_Pair.UpdatePair(context, TouchGestureType.Rotate, out bool began, out bool ended);

            if (ended)
            {
                if (m_IsRotating)
                {
                    dispatcher.DispatchRotate(new RotateGestureData(
                        GestureState.Ended,
                        m_LastIdA,
                        m_LastIdB,
                        m_LastPivot,
                        0f,
                        m_TotalAngle,
                        m_InitialAngle,
                        m_PreviousAngle));
                }
                m_IsRotating = false;
                return;
            }

            if (!active)
                return;

            var a = m_Pair.ContactA;
            var b = m_Pair.ContactB;
            m_LastIdA = a.TouchId;
            m_LastIdB = b.TouchId;

            Vector2 diff = b.Position - a.Position;
            if (diff.sqrMagnitude < 4f)
                return;

            float currentAngle = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;
            Vector2 pivot = (a.Position + b.Position) * 0.5f;
            m_LastPivot = pivot;

            if (began)
            {
                m_InitialAngle = currentAngle;
                m_PreviousAngle = currentAngle;
                m_TotalAngle = 0f;
                m_IsRotating = false;
                return;
            }

            float deltaAngle = Mathf.DeltaAngle(m_PreviousAngle, currentAngle);
            m_TotalAngle += deltaAngle;
            m_PreviousAngle = currentAngle;

            var cfg = context.Config;
            if (!m_IsRotating)
            {
                if (Mathf.Abs(m_TotalAngle) >= cfg.RotateActivationThresholdDegrees)
                {
                    m_IsRotating = true;
                    dispatcher.DispatchRotate(new RotateGestureData(
                        GestureState.Began,
                        a.TouchId,
                        b.TouchId,
                        pivot,
                        m_TotalAngle,
                        m_TotalAngle,
                        m_InitialAngle,
                        currentAngle));
                }
                return;
            }

            if (Mathf.Abs(deltaAngle) >= cfg.RotateMinDeltaDegrees)
            {
                dispatcher.DispatchRotate(new RotateGestureData(
                    GestureState.Changed,
                    a.TouchId,
                    b.TouchId,
                    pivot,
                    deltaAngle,
                    m_TotalAngle,
                    m_InitialAngle,
                    currentAngle));
            }
        }
    }
}

