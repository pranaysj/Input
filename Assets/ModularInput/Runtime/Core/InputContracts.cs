using System.Collections.Generic;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;
using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Raw immutable snapshot of one touch contact emitted by an <see cref="ITouchSource"/>.
    /// </summary>
    public readonly struct RawTouchSample
    {
        public readonly int TouchId;
        public readonly int FingerIndex;
        public readonly TouchPhase Phase;
        public readonly Vector2 ScreenPosition;
        public readonly Vector2 Delta;
        public readonly float Pressure;
        public readonly Vector2 Radius;
        public readonly double Time;
        public readonly int TapCount;

        public RawTouchSample(
            int touchId,
            int fingerIndex,
            TouchPhase phase,
            Vector2 screenPosition,
            Vector2 delta,
            float pressure,
            Vector2 radius,
            double time,
            int tapCount)
        {
            TouchId = touchId;
            FingerIndex = fingerIndex;
            Phase = phase;
            ScreenPosition = screenPosition;
            Delta = delta;
            Pressure = pressure;
            Radius = radius;
            Time = time;
            TapCount = tapCount;
        }
    }

    /// <summary>
    /// Abstraction over Unity's New Input System EnhancedTouch (or a deterministic test source).
    /// </summary>
    public interface ITouchSource
    {
        bool IsEnabled { get; }
        void Enable();
        void Disable();
        void CollectTouches(List<RawTouchSample> outputBuffer);
    }

    /// <summary>
    /// Filters whether a touch at a screen position is occluded by UI elements (e.g. uGUI EventSystem).
    /// </summary>
    public interface IPointerOcclusionFilter
    {
        bool IsPointOverUI(int touchId, Vector2 screenPosition);
    }

    /// <summary>
    /// Implemented by any recognizer participating in the gesture pipeline (Strategy pattern).
    /// </summary>
    public interface IGestureRecognizer
    {
        TouchGestureType GestureType { get; }
        int Priority { get; }
        bool IsEnabled { get; set; }
        void Reset();
        void ProcessFrame(in TouchFrameContext context, TouchGestureDispatcher dispatcher);
    }

    /// <summary>
    /// Phase-2 readiness contract: any device adapter (Touch, Keyboard/Mouse, Gamepad) implements this
    /// so higher-level gameplay routers remain completely device-agnostic.
    /// </summary>
    public interface IInputDeviceSource
    {
        InputDeviceKind DeviceKind { get; }
        bool IsActive { get; }
        void Enable();
        void Disable();
        void Poll(double currentTime, float deltaTime);
    }
}

