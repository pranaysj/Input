using System;
using System.Collections.Generic;
using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Device-agnostic gameplay input contract (Phase 2 readiness).
    /// Touch gestures/virtual controls feed this now; Keyboard/Mouse and Gamepad adapters
    /// will feed the exact same interface in the next phase without modifying game code.
    /// </summary>
    public interface IGameplayInputReader
    {
        Vector2 Move { get; }
        Vector2 Look { get; }
        float ZoomDelta { get; }
        float RotateDeltaDegrees { get; }
        InputDeviceKind ActiveDeviceKind { get; }

        event Action PrimaryActionTriggered;
        event Action SecondaryActionTriggered;
        event Action<InputDeviceKind> OnActiveDeviceChanged;
    }

    /// <summary>
    /// Central multi-device hub ready to host Touch now and Keyboard/Mouse/Gamepad sources next.
    /// </summary>
    public sealed class UnifiedInputHub : IGameplayInputReader
    {
        private readonly List<IInputDeviceSource> m_DeviceSources = new List<IInputDeviceSource>(4);

        public Vector2 Move { get; private set; }
        public Vector2 Look { get; private set; }
        public float ZoomDelta { get; private set; }
        public float RotateDeltaDegrees { get; private set; }
        public InputDeviceKind ActiveDeviceKind { get; private set; } = InputDeviceKind.Touch;

        public event Action PrimaryActionTriggered;
        public event Action SecondaryActionTriggered;
        public event Action<InputDeviceKind> OnActiveDeviceChanged;

        public void RegisterDeviceSource(IInputDeviceSource source)
        {
            if (source == null || m_DeviceSources.Contains(source))
                return;

            m_DeviceSources.Add(source);
        }

        public void UnregisterDeviceSource(IInputDeviceSource source)
        {
            if (source != null)
                m_DeviceSources.Remove(source);
        }

        public void EnableAll()
        {
            for (int i = 0; i < m_DeviceSources.Count; i++)
                m_DeviceSources[i].Enable();
        }

        public void DisableAll()
        {
            for (int i = 0; i < m_DeviceSources.Count; i++)
                m_DeviceSources[i].Disable();
        }

        public void PollAll(double currentTime, float deltaTime)
        {
            ZoomDelta = 0f;
            RotateDeltaDegrees = 0f;

            for (int i = 0; i < m_DeviceSources.Count; i++)
            {
                if (m_DeviceSources[i].IsActive)
                    m_DeviceSources[i].Poll(currentTime, deltaTime);
            }
        }

        public void SetMove(Vector2 move, InputDeviceKind sourceDevice)
        {
            Move = move;
            NotifyDeviceUsed(sourceDevice);
        }

        public void SetLook(Vector2 look, InputDeviceKind sourceDevice)
        {
            Look = look;
            NotifyDeviceUsed(sourceDevice);
        }

        public void AddZoom(float delta, InputDeviceKind sourceDevice)
        {
            ZoomDelta += delta;
            NotifyDeviceUsed(sourceDevice);
        }

        public void AddRotate(float deltaDegrees, InputDeviceKind sourceDevice)
        {
            RotateDeltaDegrees += deltaDegrees;
            NotifyDeviceUsed(sourceDevice);
        }

        public void TriggerPrimaryAction(InputDeviceKind sourceDevice)
        {
            NotifyDeviceUsed(sourceDevice);
            PrimaryActionTriggered?.Invoke();
        }

        public void TriggerSecondaryAction(InputDeviceKind sourceDevice)
        {
            NotifyDeviceUsed(sourceDevice);
            SecondaryActionTriggered?.Invoke();
        }

        private void NotifyDeviceUsed(InputDeviceKind device)
        {
            if (ActiveDeviceKind == device)
                return;

            ActiveDeviceKind = device;
            OnActiveDeviceChanged?.Invoke(device);
        }
    }
}

