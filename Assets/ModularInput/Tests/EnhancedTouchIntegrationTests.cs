using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace ModularInput.Tests
{
    public sealed class EnhancedTouchIntegrationTests
    {
        [Test]
        public void EnhancedTouchSource_ReceivesRealInputSystemTouchscreenTapAndPinch()
        {
            var touchscreen = InputSystem.AddDevice<Touchscreen>();
            var config = TouchInputConfig.CreateRuntimeDefault(TouchGestureType.Tap | TouchGestureType.Pinch);
            config.EnableTouchSimulationInEditor = false;
            config.FallbackDpi = 160f;

            var source = new EnhancedTouchSource(enableTouchSimulationInEditor: false);
            var pipeline = new TouchInputPipeline(config, source);

            try
            {
                pipeline.Enable();

                TapGestureData? tap = null;
                PinchGestureData? pinch = null;
                pipeline.Dispatcher.OnTap += d => tap = d;
                pipeline.Dispatcher.OnPinch += d => pinch = d;

                // 1. Single tap via Unity InputSystem Touchscreen
                double t = 1.0;
                InputSystem.QueueStateEvent(touchscreen, new TouchState
                {
                    touchId = 10,
                    phase = TouchPhase.Began,
                    position = new Vector2(300f, 400f),
                    startTime = t,
                    startPosition = new Vector2(300f, 400f)
                }, t);
                InputSystem.Update();
                pipeline.Tick(t, 0.016f, 1080f, 1920f, 160f);

                t += 0.05;
                InputSystem.QueueStateEvent(touchscreen, new TouchState
                {
                    touchId = 10,
                    phase = TouchPhase.Ended,
                    position = new Vector2(300f, 400f),
                    startTime = 1.0,
                    startPosition = new Vector2(300f, 400f)
                }, t);
                InputSystem.Update();
                pipeline.Tick(t, 0.05f, 1080f, 1920f, 160f);

                Assert.IsTrue(tap.HasValue, "Expected Tap from EnhancedTouchSource");
                Assert.AreEqual(new Vector2(300f, 400f), tap.Value.Position);

                // Clear ended touch from previous frame
                t += 0.05;
                InputSystem.Update();
                pipeline.Tick(t, 0.05f, 1080f, 1920f, 160f);

                // 2. Two-finger pinch via Touchscreen.touches[0] and touches[1]
                t += 0.02;
                QueueTouchOnControl(touchscreen, 0, 20, TouchPhase.Began, new Vector2(400f, 500f), t);
                QueueTouchOnControl(touchscreen, 1, 21, TouchPhase.Began, new Vector2(500f, 500f), t);
                InputSystem.Update();
                pipeline.Tick(t, 0.02f, 1080f, 1920f, 160f);

                t += 0.02;
                QueueTouchOnControl(touchscreen, 0, 20, TouchPhase.Moved, new Vector2(340f, 500f), t);
                QueueTouchOnControl(touchscreen, 1, 21, TouchPhase.Moved, new Vector2(560f, 500f), t);
                InputSystem.Update();
                pipeline.Tick(t, 0.02f, 1080f, 1920f, 160f);

                Assert.IsTrue(pinch.HasValue, "Expected Pinch from EnhancedTouchSource");
                Assert.Greater(pinch.Value.TotalScale, 1.5f);
            }
            finally
            {
                pipeline.Dispose();
                Object.DestroyImmediate(config);
                if (touchscreen.added)
                    InputSystem.RemoveDevice(touchscreen);
            }
        }

        private static void QueueTouchOnControl(
            Touchscreen screen,
            int fingerIndex,
            int touchId,
            TouchPhase phase,
            Vector2 position,
            double time)
        {
            var state = new TouchState
            {
                touchId = touchId,
                phase = phase,
                position = position,
                startPosition = position,
                startTime = time
            };
            InputSystem.QueueStateEvent(screen, state, time);
        }
    }
}
