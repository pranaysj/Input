using System;

namespace ModularInput
{
    /// <summary>
    /// Central strongly-typed event bus for all touch primitives and gestures.
    /// Consumers subscribe only to the specific events they care about.
    /// </summary>
    public sealed class TouchGestureDispatcher
    {
        // Raw touch events
        public event Action<TouchPointData> OnTouchDown;
        public event Action<TouchPointData> OnTouchMove;
        public event Action<TouchPointData> OnTouchUp;
        public event Action<TouchPointData> OnTouchCancel;

        // Single-finger gestures
        public event Action<TapGestureData> OnTap;
        public event Action<TapGestureData> OnDoubleTap;
        public event Action<TapGestureData> OnMultiTap;

        public event Action<HoldGestureData> OnHoldStarted;
        public event Action<HoldGestureData> OnHoldProgress;
        public event Action<HoldGestureData> OnHoldPerformed;
        public event Action<HoldGestureData> OnHoldCanceled;

        public event Action<TapAndDragGestureData> OnTapAndDrag;
        public event Action<DragGestureData> OnDrag;
        public event Action<SwipeGestureData> OnSwipe;
        public event Action<EdgeSwipeGestureData> OnEdgeSwipe;
        public event Action<StrokeGestureData> OnStroke;

        // Multi-finger gestures
        public event Action<PinchGestureData> OnPinch;
        public event Action<RotateGestureData> OnRotate;
        public event Action<TwoFingerPanGestureData> OnTwoFingerPan;
        public event Action<MultiFingerTapGestureData> OnTwoFingerTap;
        public event Action<MultiFingerTapGestureData> OnMultiFingerTap;
        public event Action<MultiFingerSwipeGestureData> OnMultiFingerSwipe;
        public event Action<MultiFingerHoldGestureData> OnMultiFingerHold;

        internal void DispatchTouchDown(in TouchPointData data) => OnTouchDown?.Invoke(data);
        internal void DispatchTouchMove(in TouchPointData data) => OnTouchMove?.Invoke(data);
        internal void DispatchTouchUp(in TouchPointData data) => OnTouchUp?.Invoke(data);
        internal void DispatchTouchCancel(in TouchPointData data) => OnTouchCancel?.Invoke(data);

        internal void DispatchTap(in TapGestureData data) => OnTap?.Invoke(data);
        internal void DispatchDoubleTap(in TapGestureData data) => OnDoubleTap?.Invoke(data);
        internal void DispatchMultiTap(in TapGestureData data) => OnMultiTap?.Invoke(data);

        internal void DispatchHoldStarted(in HoldGestureData data) => OnHoldStarted?.Invoke(data);
        internal void DispatchHoldProgress(in HoldGestureData data) => OnHoldProgress?.Invoke(data);
        internal void DispatchHoldPerformed(in HoldGestureData data) => OnHoldPerformed?.Invoke(data);
        internal void DispatchHoldCanceled(in HoldGestureData data) => OnHoldCanceled?.Invoke(data);

        internal void DispatchTapAndDrag(in TapAndDragGestureData data) => OnTapAndDrag?.Invoke(data);
        internal void DispatchDrag(in DragGestureData data) => OnDrag?.Invoke(data);
        internal void DispatchSwipe(in SwipeGestureData data) => OnSwipe?.Invoke(data);
        internal void DispatchEdgeSwipe(in EdgeSwipeGestureData data) => OnEdgeSwipe?.Invoke(data);
        internal void DispatchStroke(in StrokeGestureData data) => OnStroke?.Invoke(data);

        internal void DispatchPinch(in PinchGestureData data) => OnPinch?.Invoke(data);
        internal void DispatchRotate(in RotateGestureData data) => OnRotate?.Invoke(data);
        internal void DispatchTwoFingerPan(in TwoFingerPanGestureData data) => OnTwoFingerPan?.Invoke(data);
        internal void DispatchTwoFingerTap(in MultiFingerTapGestureData data) => OnTwoFingerTap?.Invoke(data);
        internal void DispatchMultiFingerTap(in MultiFingerTapGestureData data) => OnMultiFingerTap?.Invoke(data);
        internal void DispatchMultiFingerSwipe(in MultiFingerSwipeGestureData data) => OnMultiFingerSwipe?.Invoke(data);
        internal void DispatchMultiFingerHold(in MultiFingerHoldGestureData data) => OnMultiFingerHold?.Invoke(data);
    }
}

