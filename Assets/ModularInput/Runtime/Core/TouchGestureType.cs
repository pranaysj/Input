using System;

namespace ModularInput
{
    /// <summary>
    /// Bitmask of all supported mobile touch inputs and gestures.
    /// Games enable only the specific flags they require so unused recognizers incur zero runtime overhead.
    /// </summary>
    [Flags]
    public enum TouchGestureType
    {
        None = 0,

        // Raw touch lifecycle
        TouchDownUp = 1 << 0,

        // Single-finger gestures
        Tap = 1 << 1,
        DoubleTap = 1 << 2,
        MultiTap = 1 << 3,
        Hold = 1 << 4,
        TapAndDrag = 1 << 5,
        Drag = 1 << 6,
        Swipe = 1 << 7,
        EdgeSwipe = 1 << 8,
        Stroke = 1 << 9,

        // Multi-finger gestures
        Pinch = 1 << 10,
        Rotate = 1 << 11,
        TwoFingerPan = 1 << 12,
        TwoFingerTap = 1 << 13,
        MultiFingerTap = 1 << 14,
        MultiFingerSwipe = 1 << 15,
        MultiFingerHold = 1 << 16,

        AllSingleFinger = TouchDownUp | Tap | DoubleTap | MultiTap | Hold | TapAndDrag | Drag | Swipe | EdgeSwipe | Stroke,
        AllMultiFinger = Pinch | Rotate | TwoFingerPan | TwoFingerTap | MultiFingerTap | MultiFingerSwipe | MultiFingerHold,
        All = AllSingleFinger | AllMultiFinger
    }
}

