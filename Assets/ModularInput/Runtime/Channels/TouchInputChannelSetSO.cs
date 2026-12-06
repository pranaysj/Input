using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Optional ScriptableObject bundle mapping dispatcher events to modular SO channels.
    /// Assign only the channels your game uses; unassigned fields are ignored.
    /// </summary>
    [CreateAssetMenu(fileName = "TouchInputChannelSet", menuName = "Modular Input/Touch Input Channel Set")]
    public sealed class TouchInputChannelSetSO : ScriptableObject
    {
        [Header("Single-Finger Channels")]
        public TapInputChannelSO Tap;
        public DoubleTapInputChannelSO DoubleTap;
        public HoldInputChannelSO HoldPerformed;
        public DragInputChannelSO Drag;
        public SwipeInputChannelSO Swipe;
        public EdgeSwipeInputChannelSO EdgeSwipe;
        public StrokeInputChannelSO Stroke;

        [Header("Multi-Finger Channels")]
        public PinchInputChannelSO Pinch;
        public RotateInputChannelSO Rotate;
        public TwoFingerPanInputChannelSO TwoFingerPan;
        public MultiFingerTapInputChannelSO MultiFingerTap;
        public MultiFingerSwipeInputChannelSO MultiFingerSwipe;
        public MultiFingerHoldInputChannelSO MultiFingerHold;

        public TouchGestureType GetRequiredGestureMask()
        {
            TouchGestureType mask = TouchGestureType.None;
            if (Tap != null) mask |= TouchGestureType.Tap;
            if (DoubleTap != null) mask |= TouchGestureType.DoubleTap;
            if (HoldPerformed != null) mask |= TouchGestureType.Hold;
            if (Drag != null) mask |= TouchGestureType.Drag;
            if (Swipe != null) mask |= TouchGestureType.Swipe;
            if (EdgeSwipe != null) mask |= TouchGestureType.EdgeSwipe;
            if (Stroke != null) mask |= TouchGestureType.Stroke;
            if (Pinch != null) mask |= TouchGestureType.Pinch;
            if (Rotate != null) mask |= TouchGestureType.Rotate;
            if (TwoFingerPan != null) mask |= TouchGestureType.TwoFingerPan;
            if (MultiFingerTap != null) mask |= TouchGestureType.TwoFingerTap | TouchGestureType.MultiFingerTap;
            if (MultiFingerSwipe != null) mask |= TouchGestureType.MultiFingerSwipe;
            if (MultiFingerHold != null) mask |= TouchGestureType.MultiFingerHold;
            return mask;
        }

        public void Bind(TouchGestureDispatcher dispatcher)
        {
            if (dispatcher == null) return;
            Unbind(dispatcher);

            if (Tap != null) dispatcher.OnTap += RaiseTap;
            if (DoubleTap != null) dispatcher.OnDoubleTap += RaiseDoubleTap;
            if (HoldPerformed != null) dispatcher.OnHoldPerformed += RaiseHold;
            if (Drag != null) dispatcher.OnDrag += RaiseDrag;
            if (Swipe != null) dispatcher.OnSwipe += RaiseSwipe;
            if (EdgeSwipe != null) dispatcher.OnEdgeSwipe += RaiseEdgeSwipe;
            if (Stroke != null) dispatcher.OnStroke += RaiseStroke;
            if (Pinch != null) dispatcher.OnPinch += RaisePinch;
            if (Rotate != null) dispatcher.OnRotate += RaiseRotate;
            if (TwoFingerPan != null) dispatcher.OnTwoFingerPan += RaiseTwoFingerPan;
            if (MultiFingerTap != null) dispatcher.OnMultiFingerTap += RaiseMultiFingerTap;
            if (MultiFingerSwipe != null) dispatcher.OnMultiFingerSwipe += RaiseMultiFingerSwipe;
            if (MultiFingerHold != null) dispatcher.OnMultiFingerHold += RaiseMultiFingerHold;
        }

        public void Unbind(TouchGestureDispatcher dispatcher)
        {
            if (dispatcher == null) return;

            dispatcher.OnTap -= RaiseTap;
            dispatcher.OnDoubleTap -= RaiseDoubleTap;
            dispatcher.OnHoldPerformed -= RaiseHold;
            dispatcher.OnDrag -= RaiseDrag;
            dispatcher.OnSwipe -= RaiseSwipe;
            dispatcher.OnEdgeSwipe -= RaiseEdgeSwipe;
            dispatcher.OnStroke -= RaiseStroke;
            dispatcher.OnPinch -= RaisePinch;
            dispatcher.OnRotate -= RaiseRotate;
            dispatcher.OnTwoFingerPan -= RaiseTwoFingerPan;
            dispatcher.OnMultiFingerTap -= RaiseMultiFingerTap;
            dispatcher.OnMultiFingerSwipe -= RaiseMultiFingerSwipe;
            dispatcher.OnMultiFingerHold -= RaiseMultiFingerHold;
        }

        private void RaiseTap(TapGestureData d) => Tap?.Raise(d);
        private void RaiseDoubleTap(TapGestureData d) => DoubleTap?.Raise(d);
        private void RaiseHold(HoldGestureData d) => HoldPerformed?.Raise(d);
        private void RaiseDrag(DragGestureData d) => Drag?.Raise(d);
        private void RaiseSwipe(SwipeGestureData d) => Swipe?.Raise(d);
        private void RaiseEdgeSwipe(EdgeSwipeGestureData d) => EdgeSwipe?.Raise(d);
        private void RaiseStroke(StrokeGestureData d) => Stroke?.Raise(d);
        private void RaisePinch(PinchGestureData d) => Pinch?.Raise(d);
        private void RaiseRotate(RotateGestureData d) => Rotate?.Raise(d);
        private void RaiseTwoFingerPan(TwoFingerPanGestureData d) => TwoFingerPan?.Raise(d);
        private void RaiseMultiFingerTap(MultiFingerTapGestureData d) => MultiFingerTap?.Raise(d);
        private void RaiseMultiFingerSwipe(MultiFingerSwipeGestureData d) => MultiFingerSwipe?.Raise(d);
        private void RaiseMultiFingerHold(MultiFingerHoldGestureData d) => MultiFingerHold?.Raise(d);
    }
}

