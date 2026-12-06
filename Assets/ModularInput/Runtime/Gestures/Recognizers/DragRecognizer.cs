using System.Collections.Generic;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;
using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Recognizes continuous 1-finger Drag / Pan gestures once movement exceeds the DPI-aware drag threshold.
    /// </summary>
    public sealed class DragRecognizer : IGestureRecognizer
    {
        private struct DragState
        {
            public bool IsActive;
            public Vector2 OriginPosition;
        }

        public TouchGestureType GestureType => TouchGestureType.Drag;
        public int Priority => 80;
        public bool IsEnabled { get; set; } = true;

        private readonly Dictionary<int, DragState> m_ActiveDrags = new Dictionary<int, DragState>(8);
        private readonly List<int> m_CleanupIds = new List<int>(8);

        public void Reset()
        {
            m_ActiveDrags.Clear();
        }

        public void ProcessFrame(in TouchFrameContext context, TouchGestureDispatcher dispatcher)
        {
            var cfg = context.Config;
            float dragThresholdPx = context.InchesToPixels(cfg.DragMinDistanceInches);
            bool multiTouchSuppressed = cfg.SuppressSingleTouchDuringMultiTouch && context.UnclaimedInProgressCount > 1;
            var contacts = context.UnclaimedContacts;

            for (int i = 0; i < contacts.Count; i++)
            {
                var contact = contacts[i];
                if (!context.IsGestureAllowedForContact(contact, TouchGestureType.Drag))
                    continue;

                bool hasState = m_ActiveDrags.TryGetValue(contact.TouchId, out var state);

                if (multiTouchSuppressed && cfg.CancelDragOnMultiTouch)
                {
                    if (hasState && state.IsActive)
                    {
                        dispatcher.DispatchDrag(CreatePayload(contact, GestureState.Canceled, state.OriginPosition));
                        m_ActiveDrags.Remove(contact.TouchId);
                    }
                    continue;
                }

                if (contact.Phase == TouchPhase.Began)
                {
                    m_ActiveDrags[contact.TouchId] = new DragState
                    {
                        IsActive = false,
                        OriginPosition = contact.Position
                    };
                    continue;
                }

                if (!hasState)
                    continue;

                if (!state.IsActive)
                {
                    if (contact.IsEnded)
                    {
                        m_ActiveDrags.Remove(contact.TouchId);
                        continue;
                    }

                    if (!multiTouchSuppressed && contact.MaxDisplacementFromStart >= dragThresholdPx)
                    {
                        state.IsActive = true;
                        m_ActiveDrags[contact.TouchId] = state;
                        contact.HasTriggeredDrag = true;
                        dispatcher.DispatchDrag(CreatePayload(contact, GestureState.Began, state.OriginPosition));
                    }
                }
                else
                {
                    if (contact.Phase == TouchPhase.Ended)
                    {
                        dispatcher.DispatchDrag(CreatePayload(contact, GestureState.Ended, state.OriginPosition));
                        m_ActiveDrags.Remove(contact.TouchId);
                    }
                    else if (contact.Phase == TouchPhase.Canceled)
                    {
                        dispatcher.DispatchDrag(CreatePayload(contact, GestureState.Canceled, state.OriginPosition));
                        m_ActiveDrags.Remove(contact.TouchId);
                    }
                    else if (contact.Delta.sqrMagnitude > Mathf.Epsilon)
                    {
                        dispatcher.DispatchDrag(CreatePayload(contact, GestureState.Changed, state.OriginPosition));
                    }
                }
            }

            // Cleanup stale drags whose contacts got claimed or removed.
            m_CleanupIds.Clear();
            foreach (var kvp in m_ActiveDrags)
            {
                bool found = false;
                for (int i = 0; i < contacts.Count; i++)
                {
                    if (contacts[i].TouchId == kvp.Key)
                    {
                        found = true;
                        break;
                    }
                }

                if (!found)
                    m_CleanupIds.Add(kvp.Key);
            }

            for (int i = 0; i < m_CleanupIds.Count; i++)
                m_ActiveDrags.Remove(m_CleanupIds[i]);
        }

        private static DragGestureData CreatePayload(TouchContact contact, GestureState state, Vector2 origin)
        {
            return new DragGestureData(
                contact.TouchId,
                state,
                contact.Position,
                contact.NormalizedPosition,
                origin,
                contact.Delta,
                contact.Position - origin,
                contact.SmoothedVelocity,
                contact.Duration);
        }
    }
}

