using System;
using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Pure C# coordinator (Facade) tying together <see cref="ITouchSource"/>, <see cref="IPointerOcclusionFilter"/>,
    /// <see cref="TouchTracker"/>, <see cref="GestureRecognizerRegistry"/>, and <see cref="TouchGestureDispatcher"/>.
    /// Completely decoupled from MonoBehaviour so it can be unit-tested deterministically.
    /// </summary>
    public sealed class TouchInputPipeline : IDisposable
    {
        public TouchInputConfig Config { get; }
        public TouchTracker Tracker { get; }
        public GestureRecognizerRegistry Registry { get; }
        public TouchGestureDispatcher Dispatcher { get; }
        public TouchFrameContext LastFrameContext { get; private set; }

        private readonly ITouchSource m_TouchSource;
        private readonly IPointerOcclusionFilter m_OcclusionFilter;
        private TouchGestureType m_EnabledGestures;
        private bool m_IsEnabled;

        public bool IsEnabled => m_IsEnabled;
        public TouchGestureType EnabledGestures => m_EnabledGestures;

        public TouchInputPipeline(
            TouchInputConfig config,
            ITouchSource touchSource = null,
            IPointerOcclusionFilter occlusionFilter = null)
        {
            Config = config != null ? config : TouchInputConfig.CreateRuntimeDefault();
            m_TouchSource = touchSource ?? new EnhancedTouchSource(Config.EnableTouchSimulationInEditor);
            m_OcclusionFilter = occlusionFilter;
            Tracker = new TouchTracker();
            Dispatcher = new TouchGestureDispatcher();
            m_EnabledGestures = Config.EnabledGestures;
            Registry = GestureRecognizerRegistry.CreateDefault(m_EnabledGestures);
        }

        public void Enable()
        {
            if (m_IsEnabled)
                return;

            m_TouchSource.Enable();
            m_IsEnabled = true;
        }

        public void Disable()
        {
            if (!m_IsEnabled)
                return;

            m_TouchSource.Disable();
            Tracker.Clear();
            Registry.ResetAll();
            m_IsEnabled = false;
        }

        public void Dispose()
        {
            Disable();
        }

        public void SetEnabledGestures(TouchGestureType gestures)
        {
            m_EnabledGestures = gestures;
            Registry.ApplyGestureMask(gestures);
        }

        public void EnableGestures(TouchGestureType gestures)
        {
            SetEnabledGestures(m_EnabledGestures | gestures);
        }

        public void DisableGestures(TouchGestureType gestures)
        {
            SetEnabledGestures(m_EnabledGestures & ~gestures);
        }

        public void RegisterZone(TouchZone zone) => Tracker.RegisterZone(zone);
        public void UnregisterZone(TouchZone zone) => Tracker.UnregisterZone(zone);
        public void RegisterRecognizer(IGestureRecognizer recognizer)
        {
            Registry.Register(recognizer);
            Registry.ApplyGestureMask(m_EnabledGestures);
        }

        public void Tick(double currentTime, float deltaTime, float screenWidth, float screenHeight, float dpi)
        {
            if (!m_IsEnabled)
                return;

            float effectiveDpi = dpi > 1f ? dpi : Config.FallbackDpi;
            var context = Tracker.UpdateFrame(
                m_TouchSource,
                m_OcclusionFilter,
                Config,
                currentTime,
                deltaTime,
                screenWidth,
                screenHeight,
                effectiveDpi);

            LastFrameContext = context;
            Registry.ProcessFrame(in context, Dispatcher);
        }
    }
}

