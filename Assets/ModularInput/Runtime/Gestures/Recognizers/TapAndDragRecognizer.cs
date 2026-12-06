using TouchPhase = UnityEngine.InputSystem.TouchPhase;
using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Recognizes classic mobile Tap-then-Hold/Drag (e.g. one-handed map zoom or precision drag).
    /// </summary>
    public sealed class TapAndDragRecognizer : IGestureRecognizer
    {
        public TouchGestureType GestureType => TouchGestureType.TapAndDrag;
        public int Priority => 85;
        public bool IsEnabled { get; set; } = true;

        private bool m_HasFirstTap;
        private double m_FirstTapEndTime;
        private Vector2 m_FirstTapPos;

        private int m_ActiveTouchId = -1;
        private Vector2 m_DragOrigin;
        private bool m_DragStarted;

        public void Reset()
        {
            m_HasFirstTap = false;
            m_ActiveTouchId = -1;
            m_DragStarted = false;
        }

        public void ProcessFrame(in TouchFrameContext context, TouchGestureDispatcher dispatcher)
        {
            var cfg = context.Config;
            if (cfg.SuppressSingleTouchDuringMultiTouch && context.UnclaimedInProgressCount > 1)
            {
                if (m_DragStarted)
                {
                    dispatcher.DispatchTapAndDrag(new TapAndDragGestureData(
                        m_ActiveTouchId, GestureState.Canceled, m_DragOrigin, m_DragOrigin, Vector2.zero, Vector2.zero));
                }
                Reset();
                return;
            }

            if (m_HasFirstTap && m_ActiveTouchId == -1 && (context.CurrentTime - m_FirstTapEndTime) > cfg.TapAndDragMaxGap)
                m_HasFirstTap = false;

            float tapSlopPx = context.InchesToPixels(cfg.TapMaxMovementInches);
            float maxGapDistPx = context.InchesToPixels(cfg.TapAndDragMaxTapDistanceInches);
            float dragThreshPx = context.InchesToPixels(cfg.DragMinDistanceInches);

            var contacts = context.UnclaimedContacts;
            for (int i = 0; i < contacts.Count; i++)
            {
                var contact = contacts[i];
                if (!context.IsGestureAllowedForContact(contact, TouchGestureType.TapAndDrag))
                    continue;

                if (m_ActiveTouchId == -1)
                {
                    if (m_HasFirstTap && contact.Phase == TouchPhase.Began)
                    {
                        if ((context.CurrentTime - m_FirstTapEndTime) <= cfg.TapAndDragMaxGap &&
                            Vector2.Distance(contact.Position, m_FirstTapPos) <= maxGapDistPx)
                        {
                            m_ActiveTouchId = contact.TouchId;
                            m_DragOrigin = contact.Position;
                            m_DragStarted = false;
                            m_HasFirstTap = false;
                            continue;
                        }
                    }

                    if (contact.Phase == TouchPhase.Ended &&
                        contact.Duration <= cfg.TapMaxDuration &&
                        contact.MaxDisplacementFromStart <= tapSlopPx)
                    {
                        m_HasFirstTap = true;
                        m_FirstTapEndTime = context.CurrentTime;
                        m_FirstTapPos = contact.Position;
                    }
                }
                else if (contact.TouchId == m_ActiveTouchId)
                {
                    if (!m_DragStarted)
                    {
                        if (contact.IsEnded)
                        {
                            m_ActiveTouchId = -1;
                        }
                        else if (contact.MaxDisplacementFromStart >= dragThreshPx)
                        {
                            m_DragStarted = true;
                            contact.HasTriggeredDrag = true;
                            dispatcher.DispatchTapAndDrag(new TapAndDragGestureData(
                                contact.TouchId,
                                GestureState.Began,
                                contact.Position,
                                m_DragOrigin,
                                contact.Delta,
                                contact.Position - m_DragOrigin));
                        }
                    }
                    else
                    {
                        var state = contact.Phase == TouchPhase.Ended
                            ? GestureState.Ended
                            : (contact.Phase == TouchPhase.Canceled ? GestureState.Canceled : GestureState.Changed);

                        if (state != GestureState.Changed || contact.Delta.sqrMagnitude > Mathf.Epsilon)
                        {
                            dispatcher.DispatchTapAndDrag(new TapAndDragGestureData(
                                contact.TouchId,
                                state,
                                contact.Position,
                                m_DragOrigin,
                                contact.Delta,
                                contact.Position - m_DragOrigin));
                        }

                        if (contact.IsEnded)
                        {
                            m_ActiveTouchId = -1;
                            m_DragStarted = false;
                        }
                    }
                }
            }
        }
    }
}

