using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Bridges <see cref="TouchInputPipeline"/> into <see cref="UnifiedInputHub"/> as an <see cref="IInputDeviceSource"/>.
    /// Demonstrates how Touch plugs into the device-agnostic hub alongside future Keyboard/Mouse and Gamepad adapters.
    /// </summary>
    public sealed class TouchInputDeviceAdapter : IInputDeviceSource
    {
        private readonly TouchInputPipeline m_Pipeline;
        private readonly UnifiedInputHub m_Hub;
        private readonly float m_DragLookSensitivity;
        private readonly float m_PinchZoomSensitivity;

        public InputDeviceKind DeviceKind => InputDeviceKind.Touch;
        public bool IsActive => m_Pipeline.IsEnabled;

        public TouchInputDeviceAdapter(
            TouchInputPipeline pipeline,
            UnifiedInputHub hub,
            float dragLookSensitivity = 0.05f,
            float pinchZoomSensitivity = 0.01f)
        {
            m_Pipeline = pipeline;
            m_Hub = hub;
            m_DragLookSensitivity = dragLookSensitivity;
            m_PinchZoomSensitivity = pinchZoomSensitivity;
        }

        public void Enable()
        {
            m_Pipeline.Enable();
            m_Pipeline.Dispatcher.OnTap += HandleTap;
            m_Pipeline.Dispatcher.OnDoubleTap += HandleDoubleTap;
            m_Pipeline.Dispatcher.OnDrag += HandleDrag;
            m_Pipeline.Dispatcher.OnPinch += HandlePinch;
            m_Pipeline.Dispatcher.OnRotate += HandleRotate;
        }

        public void Disable()
        {
            m_Pipeline.Dispatcher.OnTap -= HandleTap;
            m_Pipeline.Dispatcher.OnDoubleTap -= HandleDoubleTap;
            m_Pipeline.Dispatcher.OnDrag -= HandleDrag;
            m_Pipeline.Dispatcher.OnPinch -= HandlePinch;
            m_Pipeline.Dispatcher.OnRotate -= HandleRotate;
            m_Pipeline.Disable();
        }

        public void Poll(double currentTime, float deltaTime)
        {
            m_Pipeline.Tick(currentTime, deltaTime, Screen.width, Screen.height, Screen.dpi);
        }

        private void HandleTap(TapGestureData data) => m_Hub.TriggerPrimaryAction(InputDeviceKind.Touch);
        private void HandleDoubleTap(TapGestureData data) => m_Hub.TriggerSecondaryAction(InputDeviceKind.Touch);

        private void HandleDrag(DragGestureData data)
        {
            if (data.State == GestureState.Changed)
                m_Hub.SetLook(data.Delta * m_DragLookSensitivity, InputDeviceKind.Touch);
            else if (data.State == GestureState.Ended || data.State == GestureState.Canceled)
                m_Hub.SetLook(Vector2.zero, InputDeviceKind.Touch);
        }

        private void HandlePinch(PinchGestureData data)
        {
            if (data.State == GestureState.Began || data.State == GestureState.Changed)
                m_Hub.AddZoom(data.DeltaDistancePixels * m_PinchZoomSensitivity, InputDeviceKind.Touch);
        }

        private void HandleRotate(RotateGestureData data)
        {
            if (data.State == GestureState.Began || data.State == GestureState.Changed)
                m_Hub.AddRotate(data.DeltaAngleDegrees, InputDeviceKind.Touch);
        }
    }
}

