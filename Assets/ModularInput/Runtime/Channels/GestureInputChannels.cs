using UnityEngine;

namespace ModularInput
{
    [CreateAssetMenu(fileName = "TapChannel", menuName = "Modular Input/Channels/Tap Channel")]
    public sealed class TapInputChannelSO : InputChannelSO<TapGestureData> { }

    [CreateAssetMenu(fileName = "DoubleTapChannel", menuName = "Modular Input/Channels/Double Tap Channel")]
    public sealed class DoubleTapInputChannelSO : InputChannelSO<TapGestureData> { }

    [CreateAssetMenu(fileName = "HoldChannel", menuName = "Modular Input/Channels/Hold Channel")]
    public sealed class HoldInputChannelSO : InputChannelSO<HoldGestureData> { }

    [CreateAssetMenu(fileName = "DragChannel", menuName = "Modular Input/Channels/Drag Channel")]
    public sealed class DragInputChannelSO : InputChannelSO<DragGestureData> { }

    [CreateAssetMenu(fileName = "SwipeChannel", menuName = "Modular Input/Channels/Swipe Channel")]
    public sealed class SwipeInputChannelSO : InputChannelSO<SwipeGestureData> { }

    [CreateAssetMenu(fileName = "EdgeSwipeChannel", menuName = "Modular Input/Channels/Edge Swipe Channel")]
    public sealed class EdgeSwipeInputChannelSO : InputChannelSO<EdgeSwipeGestureData> { }

    [CreateAssetMenu(fileName = "StrokeChannel", menuName = "Modular Input/Channels/Stroke Channel")]
    public sealed class StrokeInputChannelSO : InputChannelSO<StrokeGestureData> { }

    [CreateAssetMenu(fileName = "PinchChannel", menuName = "Modular Input/Channels/Pinch Channel")]
    public sealed class PinchInputChannelSO : InputChannelSO<PinchGestureData> { }

    [CreateAssetMenu(fileName = "RotateChannel", menuName = "Modular Input/Channels/Rotate Channel")]
    public sealed class RotateInputChannelSO : InputChannelSO<RotateGestureData> { }

    [CreateAssetMenu(fileName = "TwoFingerPanChannel", menuName = "Modular Input/Channels/Two-Finger Pan Channel")]
    public sealed class TwoFingerPanInputChannelSO : InputChannelSO<TwoFingerPanGestureData> { }

    [CreateAssetMenu(fileName = "MultiFingerTapChannel", menuName = "Modular Input/Channels/Multi-Finger Tap Channel")]
    public sealed class MultiFingerTapInputChannelSO : InputChannelSO<MultiFingerTapGestureData> { }

    [CreateAssetMenu(fileName = "MultiFingerSwipeChannel", menuName = "Modular Input/Channels/Multi-Finger Swipe Channel")]
    public sealed class MultiFingerSwipeInputChannelSO : InputChannelSO<MultiFingerSwipeGestureData> { }

    [CreateAssetMenu(fileName = "MultiFingerHoldChannel", menuName = "Modular Input/Channels/Multi-Finger Hold Channel")]
    public sealed class MultiFingerHoldInputChannelSO : InputChannelSO<MultiFingerHoldGestureData> { }

    [CreateAssetMenu(fileName = "Vector2Channel", menuName = "Modular Input/Channels/Vector2 Channel")]
    public sealed class Vector2InputChannelSO : InputChannelSO<Vector2> { }

    [CreateAssetMenu(fileName = "ButtonChannel", menuName = "Modular Input/Channels/Button Channel")]
    public sealed class ButtonInputChannelSO : InputChannelSO<bool> { }
}

