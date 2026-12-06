using System.Collections.Generic;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;
using UnityEngine;

namespace ModularInput.Tests
{
    internal sealed class MockTouchSource : ITouchSource
    {
        private readonly List<RawTouchSample> m_NextFrameSamples = new List<RawTouchSample>(8);
        public bool IsEnabled { get; private set; }

        public void Enable() => IsEnabled = true;
        public void Disable() => IsEnabled = false;

        public void SetFrameSamples(params RawTouchSample[] samples)
        {
            m_NextFrameSamples.Clear();
            if (samples != null)
                m_NextFrameSamples.AddRange(samples);
        }

        public void ClearSamples() => m_NextFrameSamples.Clear();

        public void CollectTouches(List<RawTouchSample> outputBuffer)
        {
            outputBuffer.Clear();
            outputBuffer.AddRange(m_NextFrameSamples);
        }
    }

    internal sealed class MockOcclusionFilter : IPointerOcclusionFilter
    {
        public bool BlockNext { get; set; }
        public Rect BlockedRect { get; set; }

        public bool IsPointOverUI(int touchId, Vector2 screenPosition)
        {
            if (BlockNext)
                return true;
            return BlockedRect.width > 0f && BlockedRect.Contains(screenPosition);
        }
    }

    internal sealed class TouchTestHarness
    {
        public const float ScreenWidth = 1080f;
        public const float ScreenHeight = 1920f;
        public const float Dpi = 160f; // 1 inch == 160 pixels

        public readonly MockTouchSource Source;
        public readonly MockOcclusionFilter Occlusion;
        public readonly TouchInputConfig Config;
        public readonly TouchInputPipeline Pipeline;

        public double CurrentTime { get; private set; }

        public TouchTestHarness(TouchGestureType gestures = TouchGestureType.All)
        {
            Source = new MockTouchSource();
            Occlusion = new MockOcclusionFilter();
            Config = TouchInputConfig.CreateRuntimeDefault(gestures);
            Config.FallbackDpi = Dpi;
            Pipeline = new TouchInputPipeline(Config, Source, Occlusion);
            Pipeline.Enable();
        }

        public void Step(float dt, params RawTouchSample[] samples)
        {
            CurrentTime += dt;
            Source.SetFrameSamples(samples);
            Pipeline.Tick(CurrentTime, dt, ScreenWidth, ScreenHeight, Dpi);
        }

        public static RawTouchSample Sample(
            int touchId,
            TouchPhase phase,
            Vector2 pos,
            double time,
            Vector2 delta = default,
            int fingerIndex = 0)
        {
            return new RawTouchSample(touchId, fingerIndex, phase, pos, delta, 1f, Vector2.one, time, 1);
        }
    }
}

