using System.Collections.Generic;
using UnityEngine.InputSystem.EnhancedTouch;
using EnhancedTouchApi = UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace ModularInput
{
    /// <summary>
    /// Adapter over Unity's New Input System <see cref="EnhancedTouchApi"/> and <see cref="TouchSimulation"/>.
    /// </summary>
    public sealed class EnhancedTouchSource : ITouchSource
    {
        private readonly bool m_EnableTouchSimulationInEditor;
        private bool m_EnabledByUs;
        private bool m_SimulationEnabledByUs;

        public bool IsEnabled { get; private set; }

        public EnhancedTouchSource(bool enableTouchSimulationInEditor = true)
        {
            m_EnableTouchSimulationInEditor = enableTouchSimulationInEditor;
        }

        public void Enable()
        {
            if (IsEnabled)
                return;

            if (!EnhancedTouchSupport.enabled)
            {
                EnhancedTouchSupport.Enable();
                m_EnabledByUs = true;
            }

#if UNITY_EDITOR
            if (m_EnableTouchSimulationInEditor && TouchSimulation.instance == null)
            {
                TouchSimulation.Enable();
                m_SimulationEnabledByUs = true;
            }
            else if (m_EnableTouchSimulationInEditor && TouchSimulation.instance != null && !TouchSimulation.instance.enabled)
            {
                TouchSimulation.Enable();
                m_SimulationEnabledByUs = true;
            }
#endif

            IsEnabled = true;
        }

        public void Disable()
        {
            if (!IsEnabled)
                return;

#if UNITY_EDITOR
            if (m_SimulationEnabledByUs)
            {
                TouchSimulation.Disable();
                m_SimulationEnabledByUs = false;
            }
#endif

            if (m_EnabledByUs && EnhancedTouchSupport.enabled)
            {
                EnhancedTouchSupport.Disable();
                m_EnabledByUs = false;
            }

            IsEnabled = false;
        }

        public void CollectTouches(List<RawTouchSample> outputBuffer)
        {
            outputBuffer.Clear();
            if (!IsEnabled || !EnhancedTouchSupport.enabled)
                return;

            var activeTouches = EnhancedTouchApi.activeTouches;
            int count = activeTouches.Count;
            for (int i = 0; i < count; i++)
            {
                var touch = activeTouches[i];
                if (!touch.valid)
                    continue;

                outputBuffer.Add(new RawTouchSample(
                    touch.touchId,
                    touch.finger != null ? touch.finger.index : i,
                    touch.phase,
                    touch.screenPosition,
                    touch.delta,
                    touch.pressure,
                    touch.radius,
                    touch.time,
                    touch.tapCount));
            }
        }
    }
}

