using TouchPhase = UnityEngine.InputSystem.TouchPhase;
using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Recognizes single Tap, Double Tap, and N-Tap sequences with optional delayed single-tap resolution.
    /// </summary>
    public sealed class TapAndMultiTapRecognizer : IGestureRecognizer
    {
        public TouchGestureType GestureType =>
            TouchGestureType.Tap | TouchGestureType.DoubleTap | TouchGestureType.MultiTap;

        public int Priority => 100;
        public bool IsEnabled { get; set; } = true;

        private TouchGestureType m_ActiveMask = TouchGestureType.Tap | TouchGestureType.DoubleTap | TouchGestureType.MultiTap;
        private int m_ConsecutiveTaps;
        private double m_LastTapEndTime;
        private Vector2 m_LastTapPosition;

        private bool m_HasPendingSingleTap;
        private TapGestureData m_PendingSingleTapData;

        public void SetActiveMask(TouchGestureType mask)
        {
            m_ActiveMask = mask & GestureType;
        }

        public void Reset()
        {
            m_ConsecutiveTaps = 0;
            m_LastTapEndTime = -100.0;
            m_LastTapPosition = Vector2.zero;
            m_HasPendingSingleTap = false;
        }

        public void ProcessFrame(in TouchFrameContext context, TouchGestureDispatcher dispatcher)
        {
            var cfg = context.Config;

            // Flush delayed single tap if the multi-tap window expired without another tap.
            if (m_HasPendingSingleTap && (context.CurrentTime - m_LastTapEndTime) > cfg.MultiTapMaxInterval)
            {
                m_HasPendingSingleTap = false;
                if ((m_ActiveMask & TouchGestureType.Tap) != 0)
                    dispatcher.DispatchTap(m_PendingSingleTapData);
            }

            // Reset sequence if multi-tap timeout elapsed.
            if (m_ConsecutiveTaps > 0 && (context.CurrentTime - m_LastTapEndTime) > cfg.MultiTapMaxInterval)
                m_ConsecutiveTaps = 0;

            var contacts = context.UnclaimedContacts;
            if (cfg.SuppressSingleTouchDuringMultiTouch && context.UnclaimedInProgressCount > 1)
            {
                m_HasPendingSingleTap = false;
                m_ConsecutiveTaps = 0;
                return;
            }

            float tapSlopPx = context.InchesToPixels(cfg.TapMaxMovementInches);
            float multiTapRadiusPx = context.InchesToPixels(cfg.MultiTapMaxDistanceInches);

            for (int i = 0; i < contacts.Count; i++)
            {
                var contact = contacts[i];
                if (contact.Phase != TouchPhase.Ended)
                    continue;

                if (cfg.SuppressTapAfterDragOrHold && (contact.HasTriggeredDrag || contact.HasTriggeredHold))
                    continue;

                if (contact.Duration > cfg.TapMaxDuration)
                    continue;

                if (contact.MaxDisplacementFromStart > tapSlopPx)
                    continue;

                bool canTap = context.IsGestureAllowedForContact(contact, TouchGestureType.Tap);
                bool canDouble = context.IsGestureAllowedForContact(contact, TouchGestureType.DoubleTap);
                bool canMulti = context.IsGestureAllowedForContact(contact, TouchGestureType.MultiTap);
                if (!canTap && !canDouble && !canMulti)
                    continue;

                bool withinMultiWindow = m_ConsecutiveTaps > 0 &&
                                         (context.CurrentTime - m_LastTapEndTime) <= cfg.MultiTapMaxInterval &&
                                         Vector2.Distance(contact.Position, m_LastTapPosition) <= multiTapRadiusPx;

                m_ConsecutiveTaps = withinMultiWindow ? m_ConsecutiveTaps + 1 : 1;
                if (m_ConsecutiveTaps > cfg.MaxMultiTapCount)
                    m_ConsecutiveTaps = 1;

                m_LastTapEndTime = context.CurrentTime;
                m_LastTapPosition = contact.Position;

                var data = new TapGestureData(
                    contact.TouchId,
                    contact.Position,
                    contact.NormalizedPosition,
                    m_ConsecutiveTaps,
                    contact.Duration);

                if (m_ConsecutiveTaps == 1)
                {
                    bool doubleTapEnabled = (m_ActiveMask & TouchGestureType.DoubleTap) != 0 && canDouble;
                    if (cfg.DelaySingleTapForDoubleTap && doubleTapEnabled)
                    {
                        m_PendingSingleTapData = data;
                        m_HasPendingSingleTap = true;
                    }
                    else if ((m_ActiveMask & TouchGestureType.Tap) != 0 && canTap)
                    {
                        dispatcher.DispatchTap(data);
                    }
                }
                else
                {
                    m_HasPendingSingleTap = false;

                    if (m_ConsecutiveTaps == 2 && (m_ActiveMask & TouchGestureType.DoubleTap) != 0 && canDouble)
                        dispatcher.DispatchDoubleTap(data);

                    if ((m_ActiveMask & TouchGestureType.MultiTap) != 0 && canMulti)
                        dispatcher.DispatchMultiTap(data);
                }
            }
        }
    }
}

