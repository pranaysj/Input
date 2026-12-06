using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// DPI-independent configuration profile for mobile touch input and gesture recognition.
    /// Games select only the gestures they need via <see cref="EnabledGestures"/>.
    /// </summary>
    [CreateAssetMenu(fileName = "TouchInputConfig", menuName = "Modular Input/Touch Input Config")]
    public sealed class TouchInputConfig : ScriptableObject
    {
        [Header("Feature Selection")]
        [Tooltip("Only recognizers matching these flags will run each frame.")]
        public TouchGestureType EnabledGestures = TouchGestureType.All;

        [Header("Platform & UI Filtering")]
        [Tooltip("Enables New Input System TouchSimulation in Editor so mouse clicks act as touches.")]
        public bool EnableTouchSimulationInEditor = true;

        [Tooltip("Ignore new touches that begin on top of uGUI / EventSystem elements.")]
        public bool IgnoreTouchesStartingOverUI = true;

        [Tooltip("Fallback DPI when Screen.dpi reports 0 (common in Editor Game view).")]
        [Min(72f)]
        public float FallbackDpi = 160f;

        [Header("Conflict Policies")]
        [Tooltip("Suppress single-finger gestures (Drag/Hold/Tap) while 2+ unclaimed fingers are active.")]
        public bool SuppressSingleTouchDuringMultiTouch = true;

        [Tooltip("Prevent Tap / DoubleTap from firing if the finger already triggered a Drag or Hold.")]
        public bool SuppressTapAfterDragOrHold = true;

        [Header("Tap & Multi-Tap")]
        [Min(0.05f)] public float TapMaxDuration = 0.25f;
        [Min(0.01f)] public float TapMaxMovementInches = 0.12f;
        [Min(0.05f)] public float MultiTapMaxInterval = 0.30f;
        [Min(0.01f)] public float MultiTapMaxDistanceInches = 0.25f;
        [Tooltip("When true, single Tap waits for MultiTapMaxInterval to verify no second tap arrives.")]
        public bool DelaySingleTapForDoubleTap = false;
        [Range(2, 5)] public int MaxMultiTapCount = 3;

        [Header("Hold / Long Press")]
        [Min(0.1f)] public float HoldMinDuration = 0.45f;
        [Min(0.01f)] public float HoldMaxMovementInches = 0.12f;
        [Tooltip("If > 0, Hold fires repeatedly at this interval while held.")]
        [Min(0f)] public float HoldRepeatInterval = 0f;

        [Header("Tap And Drag")]
        [Min(0.05f)] public float TapAndDragMaxGap = 0.30f;
        [Min(0.01f)] public float TapAndDragMaxTapDistanceInches = 0.25f;

        [Header("Drag (1-Finger)")]
        [Min(0.01f)] public float DragMinDistanceInches = 0.08f;
        public bool CancelDragOnMultiTouch = true;

        [Header("Swipe / Flick")]
        [Min(0.05f)] public float SwipeMinDistanceInches = 0.35f;
        [Min(0.05f)] public float SwipeMaxDuration = 0.45f;
        [Min(0.1f)] public float SwipeMinVelocityInchesPerSec = 1.5f;

        [Header("Edge Swipe")]
        [Min(0.05f)] public float EdgeMarginInches = 0.25f;
        [Min(0.05f)] public float EdgeSwipeMinDistanceInches = 0.35f;

        [Header("Stroke / Draw")]
        [Min(0.01f)] public float StrokeMinSampleDistanceInches = 0.05f;
        [Range(8, 1024)] public int StrokeMaxPoints = 256;

        [Header("Pinch (2-Finger)")]
        [Min(0.01f)] public float PinchActivationThresholdInches = 0.08f;
        [Min(0.001f)] public float PinchMinDistanceDeltaInches = 0.01f;

        [Header("Rotate / Twist (2-Finger)")]
        [Min(0.5f)] public float RotateActivationThresholdDegrees = 5f;
        [Min(0.01f)] public float RotateMinDeltaDegrees = 0.2f;

        [Header("Two-Finger Pan")]
        [Min(0.01f)] public float TwoFingerPanMinDistanceInches = 0.08f;
        [Range(15f, 90f)] public float TwoFingerPanMaxDivergenceAngle = 60f;

        [Header("Multi-Finger Tap (2+ Fingers)")]
        [Min(0.02f)] public float MultiFingerTapMaxSyncSkew = 0.12f;
        [Min(0.05f)] public float MultiFingerTapMaxDuration = 0.30f;
        [Min(0.01f)] public float MultiFingerTapMaxMovementInches = 0.15f;

        [Header("Multi-Finger Swipe (2+ Fingers)")]
        [Min(0.02f)] public float MultiFingerSwipeMaxSyncSkew = 0.15f;
        [Min(0.05f)] public float MultiFingerSwipeMinDistanceInches = 0.35f;
        [Min(0.05f)] public float MultiFingerSwipeMaxDuration = 0.50f;
        [Range(15f, 90f)] public float MultiFingerSwipeMaxAngleSpread = 55f;

        [Header("Multi-Finger Hold (2+ Fingers)")]
        [Min(0.1f)] public float MultiFingerHoldMinDuration = 0.45f;
        [Min(0.01f)] public float MultiFingerHoldMaxMovementInches = 0.15f;
        [Min(0.02f)] public float MultiFingerHoldMaxSyncSkew = 0.15f;

        /// <summary>
        /// Creates an in-memory default config for code-only setups and automated tests.
        /// </summary>
        public static TouchInputConfig CreateRuntimeDefault(TouchGestureType enabledGestures = TouchGestureType.All)
        {
            var config = CreateInstance<TouchInputConfig>();
            config.hideFlags = HideFlags.HideAndDontSave;
            config.EnabledGestures = enabledGestures;
            return config;
        }
    }
}

