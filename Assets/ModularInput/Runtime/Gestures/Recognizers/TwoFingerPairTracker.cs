using System.Collections.Generic;
using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Shared helper for 2-finger recognizers (Pinch, Rotate, TwoFingerPan) to select and track
    /// an active pair of eligible unclaimed contacts without duplicating pair-tracking code.
    /// </summary>
    internal struct TwoFingerPairTracker
    {
        public bool HasPair { get; private set; }
        public int TouchIdA { get; private set; }
        public int TouchIdB { get; private set; }
        public TouchContact ContactA { get; private set; }
        public TouchContact ContactB { get; private set; }

        public void Reset()
        {
            HasPair = false;
            TouchIdA = -1;
            TouchIdB = -1;
            ContactA = null;
            ContactB = null;
        }

        /// <summary>
        /// Updates the tracked pair from unclaimed contacts. Returns true if both fingers are currently in progress.
        /// If an existing pair lost a finger, <paramref name="pairJustEnded"/> is set true for clean Ended/Canceled emission.
        /// </summary>
        public bool UpdatePair(
            in TouchFrameContext context,
            TouchGestureType requiredGesture,
            out bool pairJustBegan,
            out bool pairJustEnded)
        {
            pairJustBegan = false;
            pairJustEnded = false;

            var contacts = context.UnclaimedContacts;

            if (HasPair)
            {
                ContactA = FindContactById(contacts, TouchIdA);
                ContactB = FindContactById(contacts, TouchIdB);

                bool aValid = ContactA != null && ContactA.IsInProgress && context.IsGestureAllowedForContact(ContactA, requiredGesture);
                bool bValid = ContactB != null && ContactB.IsInProgress && context.IsGestureAllowedForContact(ContactB, requiredGesture);

                if (aValid && bValid)
                    return true;

                pairJustEnded = true;
                HasPair = false;
                return false;
            }

            // Acquire two eligible in-progress contacts.
            TouchContact first = null;
            TouchContact second = null;
            for (int i = 0; i < contacts.Count; i++)
            {
                var c = contacts[i];
                if (!c.IsInProgress || !context.IsGestureAllowedForContact(c, requiredGesture))
                    continue;

                if (first == null)
                    first = c;
                else
                {
                    second = c;
                    break;
                }
            }

            if (first != null && second != null)
            {
                HasPair = true;
                TouchIdA = first.TouchId;
                TouchIdB = second.TouchId;
                ContactA = first;
                ContactB = second;
                pairJustBegan = true;
                return true;
            }

            return false;
        }

        private static TouchContact FindContactById(IReadOnlyList<TouchContact> contacts, int touchId)
        {
            for (int i = 0; i < contacts.Count; i++)
            {
                if (contacts[i].TouchId == touchId)
                    return contacts[i];
            }
            return null;
        }
    }
}

