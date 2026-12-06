using NUnit.Framework;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;
using UnityEngine;

namespace ModularInput.Tests
{
    public sealed class IsolationAndConflictTests
    {
        [Test]
        public void SelectiveMask_OnlyEnabledGesturesFire()
        {
            var h = new TouchTestHarness(TouchGestureType.Swipe); // Tap deliberately disabled
            int taps = 0;
            h.Pipeline.Dispatcher.OnTap += _ => taps++;

            h.Step(0.016f, TouchTestHarness.Sample(1, TouchPhase.Began, new Vector2(300, 300), 0.016));
            h.Step(0.05f, TouchTestHarness.Sample(1, TouchPhase.Ended, new Vector2(300, 300), 0.066));

            Assert.AreEqual(0, taps);

            h.Pipeline.EnableGestures(TouchGestureType.Tap);
            h.Step(0.05f, TouchTestHarness.Sample(2, TouchPhase.Began, new Vector2(300, 300), 0.116));
            h.Step(0.05f, TouchTestHarness.Sample(2, TouchPhase.Ended, new Vector2(300, 300), 0.166));

            Assert.AreEqual(1, taps);
        }

        [Test]
        public void UIOcclusion_IgnoresTouchesStartingOverUI()
        {
            var h = new TouchTestHarness(TouchGestureType.Tap);
            h.Occlusion.BlockedRect = new Rect(0, 0, 200, 200);

            int taps = 0;
            h.Pipeline.Dispatcher.OnTap += _ => taps++;

            h.Step(0.016f, TouchTestHarness.Sample(1, TouchPhase.Began, new Vector2(100, 100), 0.016));
            h.Step(0.05f, TouchTestHarness.Sample(1, TouchPhase.Ended, new Vector2(100, 100), 0.066));

            Assert.AreEqual(0, taps);
        }

        [Test]
        public void TouchZone_RestrictsGesturesByScreenRegion()
        {
            var h = new TouchTestHarness(TouchGestureType.Tap | TouchGestureType.Swipe);
            // Left half only allows Swipe; Right half only allows Tap
            h.Pipeline.RegisterZone(new TouchZone("Left", new Rect(0f, 0f, 0.5f, 1f), TouchGestureType.Swipe, priority: 1));
            h.Pipeline.RegisterZone(new TouchZone("Right", new Rect(0.5f, 0f, 0.5f, 1f), TouchGestureType.Tap, priority: 1));

            int taps = 0;
            h.Pipeline.Dispatcher.OnTap += _ => taps++;

            // Tap on left half -> blocked by zone mask
            h.Step(0.016f, TouchTestHarness.Sample(1, TouchPhase.Began, new Vector2(200, 500), 0.016));
            h.Step(0.05f, TouchTestHarness.Sample(1, TouchPhase.Ended, new Vector2(200, 500), 0.066));
            Assert.AreEqual(0, taps);

            // Tap on right half -> allowed
            h.Step(0.05f, TouchTestHarness.Sample(2, TouchPhase.Began, new Vector2(800, 500), 0.116));
            h.Step(0.05f, TouchTestHarness.Sample(2, TouchPhase.Ended, new Vector2(800, 500), 0.166));
            Assert.AreEqual(1, taps);
        }

        [Test]
        public void ConflictPolicy_DragSuppressesTapOnRelease()
        {
            var h = new TouchTestHarness(TouchGestureType.Tap | TouchGestureType.Drag);
            int taps = 0;
            int drags = 0;
            h.Pipeline.Dispatcher.OnTap += _ => taps++;
            h.Pipeline.Dispatcher.OnDrag += d =>
            {
                if (d.State == GestureState.Began) drags++;
            };

            h.Step(0.016f, TouchTestHarness.Sample(1, TouchPhase.Began, new Vector2(400, 400), 0.016));
            h.Step(0.04f, TouchTestHarness.Sample(1, TouchPhase.Moved, new Vector2(450, 400), 0.056));
            // Drag back to start and release quickly
            h.Step(0.04f, TouchTestHarness.Sample(1, TouchPhase.Ended, new Vector2(402, 400), 0.096));

            Assert.AreEqual(1, drags);
            Assert.AreEqual(0, taps);
        }

        [Test]
        public void ScriptableObjectChannel_RoutesOnlyAssignedChannels()
        {
            var h = new TouchTestHarness(TouchGestureType.All);
            var channelSet = ScriptableObject.CreateInstance<TouchInputChannelSetSO>();
            var tapChannel = ScriptableObject.CreateInstance<TapInputChannelSO>();
            channelSet.Tap = tapChannel;

            int channelTaps = 0;
            tapChannel.OnRaised += _ => channelTaps++;
            channelSet.Bind(h.Pipeline.Dispatcher);

            Assert.AreEqual(TouchGestureType.Tap, channelSet.GetRequiredGestureMask());

            h.Step(0.016f, TouchTestHarness.Sample(1, TouchPhase.Began, new Vector2(500, 500), 0.016));
            h.Step(0.05f, TouchTestHarness.Sample(1, TouchPhase.Ended, new Vector2(500, 500), 0.066));

            Assert.AreEqual(1, channelTaps);

            channelSet.Unbind(h.Pipeline.Dispatcher);
            Object.DestroyImmediate(tapChannel);
            Object.DestroyImmediate(channelSet);
        }
    }
}

