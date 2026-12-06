using NUnit.Framework;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;
using UnityEngine;

namespace ModularInput.Tests
{
    public sealed class MultiFingerGestureTests
    {
        [Test]
        public void Pinch_SpreadingFingersIncreasesScaleAboveOne()
        {
            var h = new TouchTestHarness(TouchGestureType.Pinch);
            PinchGestureData? latest = null;
            h.Pipeline.Dispatcher.OnPinch += d => latest = d;

            h.Step(0.016f,
                TouchTestHarness.Sample(1, TouchPhase.Began, new Vector2(400, 500), 0.016, fingerIndex: 0),
                TouchTestHarness.Sample(2, TouchPhase.Began, new Vector2(500, 500), 0.016, fingerIndex: 1));

            // Initial span = 100px. Move apart to 200px.
            h.Step(0.016f,
                TouchTestHarness.Sample(1, TouchPhase.Moved, new Vector2(350, 500), 0.032, fingerIndex: 0),
                TouchTestHarness.Sample(2, TouchPhase.Moved, new Vector2(550, 500), 0.032, fingerIndex: 1));

            Assert.IsTrue(latest.HasValue);
            Assert.AreEqual(GestureState.Began, latest.Value.State);
            Assert.AreEqual(2f, latest.Value.TotalScale, 0.01f);

            h.Step(0.016f,
                TouchTestHarness.Sample(1, TouchPhase.Ended, new Vector2(350, 500), 0.048, fingerIndex: 0),
                TouchTestHarness.Sample(2, TouchPhase.Ended, new Vector2(550, 500), 0.048, fingerIndex: 1));

            Assert.AreEqual(GestureState.Ended, latest.Value.State);
        }

        [Test]
        public void Rotate_HandlesWrapAroundCleanly()
        {
            var h = new TouchTestHarness(TouchGestureType.Rotate);
            float totalAngle = 0f;
            h.Pipeline.Dispatcher.OnRotate += d => totalAngle = d.TotalAngleDegrees;

            // Start with vector (-100, 5) ~ +177 deg
            h.Step(0.016f,
                TouchTestHarness.Sample(1, TouchPhase.Began, new Vector2(500, 500), 0.016, fingerIndex: 0),
                TouchTestHarness.Sample(2, TouchPhase.Began, new Vector2(400, 505), 0.016, fingerIndex: 1));

            // Rotate CCW past 180 to (-100, -15) ~ -171 deg (delta ~ +11 deg)
            h.Step(0.016f,
                TouchTestHarness.Sample(1, TouchPhase.Moved, new Vector2(500, 500), 0.032, fingerIndex: 0),
                TouchTestHarness.Sample(2, TouchPhase.Moved, new Vector2(400, 485), 0.032, fingerIndex: 1));

            Assert.Greater(totalAngle, 5f);
            Assert.Less(totalAngle, 25f);
        }

        [Test]
        public void TwoFingerPan_ParallelMovementRecognized()
        {
            var h = new TouchTestHarness(TouchGestureType.TwoFingerPan);
            TwoFingerPanGestureData? pan = null;
            h.Pipeline.Dispatcher.OnTwoFingerPan += d => pan = d;

            h.Step(0.016f,
                TouchTestHarness.Sample(1, TouchPhase.Began, new Vector2(400, 400), 0.016, fingerIndex: 0),
                TouchTestHarness.Sample(2, TouchPhase.Began, new Vector2(500, 400), 0.016, fingerIndex: 1));

            h.Step(0.016f,
                TouchTestHarness.Sample(1, TouchPhase.Moved, new Vector2(400, 460), 0.032, fingerIndex: 0),
                TouchTestHarness.Sample(2, TouchPhase.Moved, new Vector2(500, 460), 0.032, fingerIndex: 1));

            Assert.IsTrue(pan.HasValue);
            Assert.AreEqual(GestureState.Began, pan.Value.State);
            Assert.AreEqual(60f, pan.Value.TotalDelta.y, 0.1f);
        }

        [Test]
        public void MultiFingerTap_ThreeFingersSimultaneousTap()
        {
            var h = new TouchTestHarness(TouchGestureType.TwoFingerTap | TouchGestureType.MultiFingerTap);
            int twoFingerTaps = 0;
            MultiFingerTapGestureData? multiTap = null;
            h.Pipeline.Dispatcher.OnTwoFingerTap += _ => twoFingerTaps++;
            h.Pipeline.Dispatcher.OnMultiFingerTap += d => multiTap = d;

            h.Step(0.016f,
                TouchTestHarness.Sample(1, TouchPhase.Began, new Vector2(300, 500), 0.016, fingerIndex: 0),
                TouchTestHarness.Sample(2, TouchPhase.Began, new Vector2(450, 500), 0.016, fingerIndex: 1),
                TouchTestHarness.Sample(3, TouchPhase.Began, new Vector2(600, 500), 0.016, fingerIndex: 2));

            h.Step(0.06f,
                TouchTestHarness.Sample(1, TouchPhase.Ended, new Vector2(300, 500), 0.076, fingerIndex: 0),
                TouchTestHarness.Sample(2, TouchPhase.Ended, new Vector2(450, 500), 0.076, fingerIndex: 1),
                TouchTestHarness.Sample(3, TouchPhase.Ended, new Vector2(600, 500), 0.076, fingerIndex: 2));

            Assert.AreEqual(0, twoFingerTaps);
            Assert.IsTrue(multiTap.HasValue);
            Assert.AreEqual(3, multiTap.Value.FingerCount);
        }

        [Test]
        public void MultiFingerSwipe_TwoFingerAlignedSwipeUp()
        {
            var h = new TouchTestHarness(TouchGestureType.MultiFingerSwipe);
            MultiFingerSwipeGestureData? swipe = null;
            h.Pipeline.Dispatcher.OnMultiFingerSwipe += d => swipe = d;

            h.Step(0.016f,
                TouchTestHarness.Sample(1, TouchPhase.Began, new Vector2(400, 400), 0.016, fingerIndex: 0),
                TouchTestHarness.Sample(2, TouchPhase.Began, new Vector2(520, 400), 0.016, fingerIndex: 1));

            h.Step(0.14f,
                TouchTestHarness.Sample(1, TouchPhase.Ended, new Vector2(400, 620), 0.156, fingerIndex: 0),
                TouchTestHarness.Sample(2, TouchPhase.Ended, new Vector2(520, 620), 0.156, fingerIndex: 1));

            Assert.IsTrue(swipe.HasValue);
            Assert.AreEqual(2, swipe.Value.FingerCount);
            Assert.AreEqual(CardinalDirection.Up, swipe.Value.CardinalDirection);
        }

        [Test]
        public void MultiFingerHold_TwoFingersHeldStationary()
        {
            var h = new TouchTestHarness(TouchGestureType.MultiFingerHold);
            h.Config.MultiFingerHoldMinDuration = 0.40f;

            bool performed = false;
            h.Pipeline.Dispatcher.OnMultiFingerHold += d =>
            {
                if (d.State == GestureState.Ended)
                    performed = true;
            };

            h.Step(0.016f,
                TouchTestHarness.Sample(1, TouchPhase.Began, new Vector2(400, 400), 0.016, fingerIndex: 0),
                TouchTestHarness.Sample(2, TouchPhase.Began, new Vector2(520, 400), 0.016, fingerIndex: 1));

            h.Step(0.25f,
                TouchTestHarness.Sample(1, TouchPhase.Stationary, new Vector2(400, 400), 0.266, fingerIndex: 0),
                TouchTestHarness.Sample(2, TouchPhase.Stationary, new Vector2(520, 400), 0.266, fingerIndex: 1));
            Assert.IsFalse(performed);

            h.Step(0.20f,
                TouchTestHarness.Sample(1, TouchPhase.Stationary, new Vector2(400, 400), 0.466, fingerIndex: 0),
                TouchTestHarness.Sample(2, TouchPhase.Stationary, new Vector2(520, 400), 0.466, fingerIndex: 1));
            Assert.IsTrue(performed);
        }
    }
}

