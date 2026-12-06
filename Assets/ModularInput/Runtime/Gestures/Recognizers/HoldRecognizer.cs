using System.Collections.Generic;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;
using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Recognizes Long Press / Hold per contact with Started, Progress (0..1), Performed (and optional Repeat), and Canceled events.
    /// </summary>
    public sealed class HoldRecognizer : IGestureRecognizer
    {
        private enum HoldPhase
        {
            Possible = 0,
            Charging = 1,
            Performed = 2,
            Failed = 3
        }

        private struct HoldTracker
        {
            public HoldPhase Phase;
            public double LastRepeatTime;
        }

        public TouchGestureType GestureType => TouchGestureType.Hold;
        public int Priority => 90;
        public bool IsEnabled { get; set; } = true;

        private readonly Dictionary<int, HoldTracker> m_States = new Dictionary<int, HoldTracker>(8);
        private readonly List<int> m_CleanupIds = new List<int>(8);

        public void Reset()
        {
            m_States.Clear();
        }

        public void ProcessFrame(in TouchFrameContext context, TouchGestureDispatcher dispatcher)
        {
            var cfg = context.Config;
            float maxMovePx = context.InchesToPixels(cfg.HoldMaxMovementInches);
            float chargeStartDelay = Mathf.Min(0.12f, cfg.HoldMinDuration * 0.25f);
            bool multiTouchSuppressed = cfg.SuppressSingleTouchDuringMultiTouch && context.UnclaimedInProgressCount > 1;

            var contacts = context.UnclaimedContacts;
            for (int i = 0; i < contacts.Count; i++)
            {
                var contact = contacts[i];
                if (!context.IsGestureAllowedForContact(contact, TouchGestureType.Hold))
                    continue;

                if (contact.Phase == TouchPhase.Began)
                {
                    m_States[contact.TouchId] = new HoldTracker { Phase = HoldPhase.Possible };
                    continue;
                }

                if (!m_States.TryGetValue(contact.TouchId, out var state))
                    continue;

                if (state.Phase == HoldPhase.Failed)
                    continue;

                if (contact.IsEnded || multiTouchSuppressed || contact.MaxDisplacementFromStart > maxMovePx)
                {
                    if (state.Phase == HoldPhase.Charging)
                    {
                        dispatcher.DispatchHoldCanceled(new HoldGestureData(
                            contact.TouchId,
                            GestureState.Canceled,
                            contact.Position,
                            contact.NormalizedPosition,
                            contact.Duration,
                            Mathf.Clamp01(contact.Duration / cfg.HoldMinDuration)));
                    }

                    state.Phase = HoldPhase.Failed;
                    m_States[contact.TouchId] = state;
                    continue;
                }

                float elapsed = contact.Duration;
                float progress = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, cfg.HoldMinDuration));

                if (state.Phase == HoldPhase.Possible && elapsed >= chargeStartDelay)
                {
                    state.Phase = HoldPhase.Charging;
                    m_States[contact.TouchId] = state;

                    dispatcher.DispatchHoldStarted(new HoldGestureData(
                        contact.TouchId,
                        GestureState.Began,
                        contact.Position,
                        contact.NormalizedPosition,
                        elapsed,
                        progress));
                }

                if (state.Phase == HoldPhase.Charging)
                {
                    if (elapsed >= cfg.HoldMinDuration)
                    {
                        state.Phase = HoldPhase.Performed;
                        state.LastRepeatTime = context.CurrentTime;
                        m_States[contact.TouchId] = state;
                        contact.HasTriggeredHold = true;

                        dispatcher.DispatchHoldPerformed(new HoldGestureData(
                            contact.TouchId,
                            GestureState.Ended,
                            contact.Position,
                            contact.NormalizedPosition,
                            elapsed,
                            1f));
                    }
                    else
                    {
                        dispatcher.DispatchHoldProgress(new HoldGestureData(
                            contact.TouchId,
                            GestureState.Changed,
                            contact.Position,
                            contact.NormalizedPosition,
                            elapsed,
                            progress));
                    }
                }
                else if (state.Phase == HoldPhase.Performed && cfg.HoldRepeatInterval > 0f)
                {
                    if ((context.CurrentTime - state.LastRepeatTime) >= cfg.HoldRepeatInterval)
                    {
                        state.LastRepeatTime = context.CurrentTime;
                        m_States[contact.TouchId] = state;

                        dispatcher.DispatchHoldPerformed(new HoldGestureData(
                            contact.TouchId,
                            GestureState.Changed,
                            contact.Position,
                            contact.NormalizedPosition,
                            elapsed,
                            1f));
                    }
                }
            }

            // Clean up states for contacts no longer in UnclaimedContacts.
            m_CleanupIds.Clear();
            foreach (var kvp in m_States)
            {
                bool found = false;
                for (int i = 0; i < contacts.Count; i++)
                {
                    if (contacts[i].TouchId == kvp.Key && !contacts[i].IsEnded)
                    {
                        found = true;
                        break;
                    }
                }

                if (!found)
                    m_CleanupIds.Add(kvp.Key);
            }

            for (int i = 0; i < m_CleanupIds.Count; i++)
                m_States.Remove(m_CleanupIds[i]);
        }
    }
}

