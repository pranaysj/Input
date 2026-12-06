using System.Collections.Generic;
using NUnit.Framework;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;
using UnityEngine;

namespace ModularInput.Tests
{
    public sealed class SingleFingerGestureTests
    {
        [Test]
        public void Tap_FiresOnQuickPressAndRelease()
        {
            var h = new TouchTestHarness(TouchGestureType.Tap);
            TapGestureData? received = null;
            h.Pipeline.Dispatcher.OnTap += d => received = d;

            h.Step(0.016f, TouchTestHarness.Sample(1, TouchPhase.Began, new Vector2(400, 500), h.CurrentTime + 0.016f));
            h.Step(0.08f, TouchTestHarness.Sample(1, TouchPhase.Ended, new Vector2(405, 502), h.CurrentTime + 0.08f));

            Assert.IsTrue(received.HasValue);
            Assert.AreEqual(1, received.Value.TapCount);
            Assert.AreEqual(new Vector2(405, 502), received.Value.Position);
        }

        [Test]
        public void DoubleTap_WithDelayedSingleTap_SuppressesSingleAndFiresDouble()
        {
            var h = new TouchTestHarness(TouchGestureType.Tap | TouchGestureType.DoubleTap);
            h.Config.DelaySingleTapForDoubleTap = true;

            int singleTaps = 0;
            int doubleTaps = 0;
            h.Pipeline.Dispatcher.OnTap += _ => singleTaps++;
            h.Pipeline.Dispatcher.OnDoubleTap += _ => doubleTaps++;

            // Tap 1
            h.Step(0.016f, TouchTestHarness.Sample(1, TouchPhase.Began, new Vector2(300, 300), 0.016));
            h.Step(0.05f, TouchTestHarness.Sample(1, TouchPhase.Ended, new Vector2(300, 300), 0.066));
            Assert.AreEqual(0, singleTaps);

            // Tap 2 within MultiTapMaxInterval (0.3s)
            h.Step(0.10f, TouchTestHarness.Sample(2, TouchPhase.Began, new Vector2(305, 302), 0.166));
            h.Step(0.05f, TouchTestHarness.Sample(2, TouchPhase.Ended, new Vector2(305, 302), 0.216));

            Assert.AreEqual(0, singleTaps);
            Assert.AreEqual(1, doubleTaps);

            // Advance past window to verify no extra single tap fires
            h.Step(0.50f);
            Assert.AreEqual(0, singleTaps);
        }

        [Test]
        public void MultiTap_TripleTap_FiresAtTapCountThree()
        {
            var h = new TouchTestHarness(TouchGestureType.MultiTap);
            int maxTapCount = 0;
            h.Pipeline.Dispatcher.OnMultiTap += d => maxTapCount = d.TapCount;

            for (int t = 1; t <= 3; t++)
            {
                h.Step(0.08f, TouchTestHarness.Sample(t, TouchPhase.Began, new Vector2(200, 200), h.CurrentTime + 0.08));
                h.Step(0.05f, TouchTestHarness.Sample(t, TouchPhase.Ended, new Vector2(200, 200), h.CurrentTime + 0.05));
            }

            Assert.AreEqual(3, maxTapCount);
        }

        [Test]
        public void Hold_FiresStartedProgressAndPerformed()
        {
            var h = new TouchTestHarness(TouchGestureType.Hold);
            h.Config.HoldMinDuration = 0.40f;

            bool started = false;
            bool progressSeen = false;
            bool performed = false;
            h.Pipeline.Dispatcher.OnHoldStarted += _ => started = true;
            h.Pipeline.Dispatcher.OnHoldProgress += _ => progressSeen = true;
            h.Pipeline.Dispatcher.OnHoldPerformed += _ => performed = true;

            h.Step(0.016f, TouchTestHarness.Sample(1, TouchPhase.Began, new Vector2(500, 500), 0.016));
            h.Step(0.15f, TouchTestHarness.Sample(1, TouchPhase.Stationary, new Vector2(500, 500), 0.166));
            Assert.IsTrue(started);

            h.Step(0.15f, TouchTestHarness.Sample(1, TouchPhase.Stationary, new Vector2(500, 500), 0.316));
            Assert.IsTrue(progressSeen);
            Assert.IsFalse(performed);

            h.Step(0.15f, TouchTestHarness.Sample(1, TouchPhase.Stationary, new Vector2(500, 500), 0.466));
            Assert.IsTrue(performed);
        }

        [Test]
        public void Drag_FiresBeganChangedAndEnded()
        {
            var h = new TouchTestHarness(TouchGestureType.Drag);
            var states = new List<GestureState>();
            h.Pipeline.Dispatcher.OnDrag += d => states.Add(d.State);

            h.Step(0.016f, TouchTestHarness.Sample(1, TouchPhase.Began, new Vector2(100, 100), 0.016));
            // 0.08in at 160dpi = 12.8px; move 40px to exceed threshold
            h.Step(0.016f, TouchTestHarness.Sample(1, TouchPhase.Moved, new Vector2(140, 100), 0.032));
            h.Step(0.016f, TouchTestHarness.Sample(1, TouchPhase.Moved, new Vector2(180, 110), 0.048));
            h.Step(0.016f, TouchTestHarness.Sample(1, TouchPhase.Ended, new Vector2(180, 110), 0.064));

            CollectionAssert.AreEqual(new[] { GestureState.Began, GestureState.Changed, GestureState.Ended }, states);
        }

        [Test]
        public void Swipe_RecognizesCardinalAndEightWayDirections()
        {
            var h = new TouchTestHarness(TouchGestureType.Swipe);
            SwipeGestureData? swipe = null;
            h.Pipeline.Dispatcher.OnSwipe += d => swipe = d;

            h.Step(0.016f, TouchTestHarness.Sample(1, TouchPhase.Began, new Vector2(500, 500), 0.016));
            // Move up-right 200px in 0.15s (> 0.35in = 56px, > 1.5in/s = 240px/s)
            h.Step(0.15f, TouchTestHarness.Sample(1, TouchPhase.Ended, new Vector2(680, 680), 0.166));

            Assert.IsTrue(swipe.HasValue);
            Assert.AreEqual(EightWayDirection.UpRight, swipe.Value.EightWayDirection);
        }

        [Test]
        public void EdgeSwipe_DetectsLeftEdgeInwardSwipe()
        {
            var h = new TouchTestHarness(TouchGestureType.EdgeSwipe);
            EdgeSwipeGestureData? edgeSwipe = null;
            h.Pipeline.Dispatcher.OnEdgeSwipe += d => edgeSwipe = d;

            // Within 0.25in * 160 = 40px of left edge
            h.Step(0.016f, TouchTestHarness.Sample(1, TouchPhase.Began, new Vector2(12, 800), 0.016));
            h.Step(0.12f, TouchTestHarness.Sample(1, TouchPhase.Ended, new Vector2(220, 810), 0.136));

            Assert.IsTrue(edgeSwipe.HasValue);
            Assert.AreEqual(ScreenEdge.Left, edgeSwipe.Value.Edge);
            Assert.AreEqual(CardinalDirection.Right, edgeSwipe.Value.Swipe.CardinalDirection);
        }

        [Test]
        public void TapAndDrag_DetectsTapFollowedByDrag()
        {
            var h = new TouchTestHarness(TouchGestureType.TapAndDrag);
            var states = new List<GestureState>();
            h.Pipeline.Dispatcher.OnTapAndDrag += d => states.Add(d.State);

            // Quick tap
            h.Step(0.02f, TouchTestHarness.Sample(1, TouchPhase.Began, new Vector2(300, 300), 0.02));
            h.Step(0.05f, TouchTestHarness.Sample(1, TouchPhase.Ended, new Vector2(300, 300), 0.07));
            // Immediate second press & drag
            h.Step(0.08f, TouchTestHarness.Sample(2, TouchPhase.Began, new Vector2(304, 300), 0.15));
            h.Step(0.05f, TouchTestHarness.Sample(2, TouchPhase.Moved, new Vector2(304, 380), 0.20));
            h.Step(0.05f, TouchTestHarness.Sample(2, TouchPhase.Ended, new Vector2(304, 380), 0.25));

            CollectionAssert.AreEqual(new[] { GestureState.Began, GestureState.Ended }, states);
        }

        [Test]
        public void Stroke_SamplesPolylineAndBounds()
        {
            var h = new TouchTestHarness(TouchGestureType.Stroke);
            StrokeGestureData? lastStroke = null;
            h.Pipeline.Dispatcher.OnStroke += d => lastStroke = d;

            h.Step(0.016f, TouchTestHarness.Sample(1, TouchPhase.Began, new Vector2(100, 100), 0.016));
            h.Step(0.016f, TouchTestHarness.Sample(1, TouchPhase.Moved, new Vector2(150, 100), 0.032));
            h.Step(0.016f, TouchTestHarness.Sample(1, TouchPhase.Moved, new Vector2(150, 160), 0.048));
            h.Step(0.016f, TouchTestHarness.Sample(1, TouchPhase.Ended, new Vector2(150, 160), 0.064));

            Assert.IsTrue(lastStroke.HasValue);
            Assert.AreEqual(GestureState.Ended, lastStroke.Value.State);
            Assert.AreEqual(3, lastStroke.Value.Points.Count);
            Assert.AreEqual(110f, lastStroke.Value.TotalLengthPixels, 0.1f);
        }
    }
}

