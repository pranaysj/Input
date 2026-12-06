using System.Collections.Generic;

namespace ModularInput
{
    /// <summary>
    /// Read-only per-frame snapshot passed to every enabled <see cref="IGestureRecognizer"/>.
    /// </summary>
    public readonly struct TouchFrameContext
    {
        public readonly double CurrentTime;
        public readonly float DeltaTime;
        public readonly float ScreenWidth;
        public readonly float ScreenHeight;
        public readonly float Dpi;
        public readonly TouchInputConfig Config;

        /// <summary>
        /// All contacts currently tracked this frame (Began, Moved, Stationary, Ended, Canceled).
        /// </summary>
        public readonly IReadOnlyList<TouchContact> Contacts;

        /// <summary>
        /// Unclaimed contacts not blocked by UI that are eligible for general gesture recognition.
        /// </summary>
        public readonly IReadOnlyList<TouchContact> UnclaimedContacts;

        /// <summary>
        /// Count of unclaimed, in-progress contacts (excludes contacts that ended/canceled this frame).
        /// </summary>
        public readonly int UnclaimedInProgressCount;

        public TouchFrameContext(
            double currentTime,
            float deltaTime,
            float screenWidth,
            float screenHeight,
            float dpi,
            TouchInputConfig config,
            IReadOnlyList<TouchContact> contacts,
            IReadOnlyList<TouchContact> unclaimedContacts,
            int unclaimedInProgressCount)
        {
            CurrentTime = currentTime;
            DeltaTime = deltaTime;
            ScreenWidth = screenWidth;
            ScreenHeight = screenHeight;
            Dpi = dpi;
            Config = config;
            Contacts = contacts;
            UnclaimedContacts = unclaimedContacts;
            UnclaimedInProgressCount = unclaimedInProgressCount;
        }

        public float InchesToPixels(float inches) => TouchMetrics.InchesToPixels(inches, Dpi);
        public float PixelsToInches(float pixels) => TouchMetrics.PixelsToInches(pixels, Dpi);

        public bool IsGestureAllowedForContact(TouchContact contact, TouchGestureType gestureType)
        {
            if (contact == null)
                return false;

            if (contact.ActiveZone != null && !contact.ActiveZone.AllowsGesture(gestureType))
                return false;

            return true;
        }
    }
}

