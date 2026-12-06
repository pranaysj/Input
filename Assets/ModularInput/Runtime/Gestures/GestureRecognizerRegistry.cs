using System.Collections.Generic;

namespace ModularInput
{
    /// <summary>
    /// Factory/Registry managing built-in and custom <see cref="IGestureRecognizer"/> instances.
    /// Synchronizes recognizer activation against the game's selected <see cref="TouchGestureType"/> mask.
    /// </summary>
    public sealed class GestureRecognizerRegistry
    {
        private readonly List<IGestureRecognizer> m_Recognizers = new List<IGestureRecognizer>(16);
        private TapAndMultiTapRecognizer m_TapRecognizer;
        private SwipeRecognizer m_SwipeRecognizer;
        private MultiFingerTapRecognizer m_MultiFingerTapRecognizer;

        public IReadOnlyList<IGestureRecognizer> Recognizers => m_Recognizers;

        public static GestureRecognizerRegistry CreateDefault(TouchGestureType enabledMask)
        {
            var registry = new GestureRecognizerRegistry();
            registry.RegisterBuiltInRecognizers();
            registry.ApplyGestureMask(enabledMask);
            return registry;
        }

        public void RegisterBuiltInRecognizers()
        {
            m_TapRecognizer = new TapAndMultiTapRecognizer();
            m_SwipeRecognizer = new SwipeRecognizer();
            m_MultiFingerTapRecognizer = new MultiFingerTapRecognizer();

            Register(new TouchDownUpRecognizer());
            Register(m_TapRecognizer);
            Register(new HoldRecognizer());
            Register(new TapAndDragRecognizer());
            Register(new DragRecognizer());
            Register(m_SwipeRecognizer);
            Register(new StrokeRecognizer());
            Register(new PinchRecognizer());
            Register(new RotateRecognizer());
            Register(new TwoFingerPanRecognizer());
            Register(m_MultiFingerTapRecognizer);
            Register(new MultiFingerSwipeRecognizer());
            Register(new MultiFingerHoldRecognizer());
        }

        public void Register(IGestureRecognizer recognizer)
        {
            if (recognizer == null || m_Recognizers.Contains(recognizer))
                return;

            m_Recognizers.Add(recognizer);
            m_Recognizers.Sort((a, b) => b.Priority.CompareTo(a.Priority));
        }

        public void Unregister(IGestureRecognizer recognizer)
        {
            if (recognizer != null)
                m_Recognizers.Remove(recognizer);
        }

        public void ApplyGestureMask(TouchGestureType enabledMask)
        {
            m_TapRecognizer?.SetActiveMask(enabledMask);
            m_SwipeRecognizer?.SetActiveMask(enabledMask);
            m_MultiFingerTapRecognizer?.SetActiveMask(enabledMask);

            for (int i = 0; i < m_Recognizers.Count; i++)
            {
                var r = m_Recognizers[i];
                bool shouldEnable = (r.GestureType & enabledMask) != 0;
                if (r.IsEnabled && !shouldEnable)
                    r.Reset();
                r.IsEnabled = shouldEnable;
            }
        }

        public void ResetAll()
        {
            for (int i = 0; i < m_Recognizers.Count; i++)
                m_Recognizers[i].Reset();
        }

        public void ProcessFrame(in TouchFrameContext context, TouchGestureDispatcher dispatcher)
        {
            for (int i = 0; i < m_Recognizers.Count; i++)
            {
                var r = m_Recognizers[i];
                if (r.IsEnabled)
                    r.ProcessFrame(in context, dispatcher);
            }
        }
    }
}

