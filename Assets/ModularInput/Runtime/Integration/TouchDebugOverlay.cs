using System.Collections.Generic;
using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Optional runtime diagnostic HUD displaying active touches and recent recognized gestures.
    /// Useful while tuning <see cref="TouchInputConfig"/> thresholds on device or in Simulator.
    /// </summary>
    [AddComponentMenu("Modular Input/Debug/Touch Debug Overlay")]
    public sealed class TouchDebugOverlay : MonoBehaviour
    {
        [SerializeField] private MobileTouchInputManager m_Manager;
        [SerializeField] private bool m_ShowOverlay = true;
        [SerializeField, Range(3, 20)] private int m_MaxLogEntries = 10;

        private readonly Queue<string> m_Log = new Queue<string>(16);
        private TouchGestureDispatcher m_BoundDispatcher;

        private void OnEnable()
        {
            TryBind();
        }

        private void Update()
        {
            if (m_BoundDispatcher == null)
                TryBind();
        }

        private void OnDisable()
        {
            Unbind();
        }

        private void TryBind()
        {
            if (m_Manager == null)
                m_Manager = MobileTouchInputManager.Instance ?? FindAnyObjectByType<MobileTouchInputManager>();

            if (m_Manager == null || m_Manager.Dispatcher == null)
                return;

            m_BoundDispatcher = m_Manager.Dispatcher;
            m_BoundDispatcher.OnTap += HandleTap;
            m_BoundDispatcher.OnDoubleTap += HandleDoubleTap;
            m_BoundDispatcher.OnMultiTap += HandleMultiTap;
            m_BoundDispatcher.OnHoldStarted += HandleHold;
            m_BoundDispatcher.OnHoldPerformed += HandleHold;
            m_BoundDispatcher.OnHoldCanceled += HandleHold;
            m_BoundDispatcher.OnDrag += HandleDrag;
            m_BoundDispatcher.OnTapAndDrag += HandleTapAndDrag;
            m_BoundDispatcher.OnSwipe += HandleSwipe;
            m_BoundDispatcher.OnEdgeSwipe += HandleEdgeSwipe;
            m_BoundDispatcher.OnStroke += HandleStroke;
            m_BoundDispatcher.OnPinch += HandlePinch;
            m_BoundDispatcher.OnRotate += HandleRotate;
            m_BoundDispatcher.OnTwoFingerPan += HandleTwoFingerPan;
            m_BoundDispatcher.OnTwoFingerTap += HandleTwoFingerTap;
            m_BoundDispatcher.OnMultiFingerTap += HandleMultiFingerTap;
            m_BoundDispatcher.OnMultiFingerSwipe += HandleMultiFingerSwipe;
            m_BoundDispatcher.OnMultiFingerHold += HandleMultiFingerHold;
        }

        private void Unbind()
        {
            if (m_BoundDispatcher == null)
                return;

            m_BoundDispatcher.OnTap -= HandleTap;
            m_BoundDispatcher.OnDoubleTap -= HandleDoubleTap;
            m_BoundDispatcher.OnMultiTap -= HandleMultiTap;
            m_BoundDispatcher.OnHoldStarted -= HandleHold;
            m_BoundDispatcher.OnHoldPerformed -= HandleHold;
            m_BoundDispatcher.OnHoldCanceled -= HandleHold;
            m_BoundDispatcher.OnDrag -= HandleDrag;
            m_BoundDispatcher.OnTapAndDrag -= HandleTapAndDrag;
            m_BoundDispatcher.OnSwipe -= HandleSwipe;
            m_BoundDispatcher.OnEdgeSwipe -= HandleEdgeSwipe;
            m_BoundDispatcher.OnStroke -= HandleStroke;
            m_BoundDispatcher.OnPinch -= HandlePinch;
            m_BoundDispatcher.OnRotate -= HandleRotate;
            m_BoundDispatcher.OnTwoFingerPan -= HandleTwoFingerPan;
            m_BoundDispatcher.OnTwoFingerTap -= HandleTwoFingerTap;
            m_BoundDispatcher.OnMultiFingerTap -= HandleMultiFingerTap;
            m_BoundDispatcher.OnMultiFingerSwipe -= HandleMultiFingerSwipe;
            m_BoundDispatcher.OnMultiFingerHold -= HandleMultiFingerHold;
            m_BoundDispatcher = null;
        }

        private void PushLog(string message)
        {
            while (m_Log.Count >= m_MaxLogEntries)
                m_Log.Dequeue();
            m_Log.Enqueue($"[{Time.frameCount}] {message}");
        }

        private void HandleTap(TapGestureData d) => PushLog($"Tap x{d.TapCount} @ {d.Position:F0}");
        private void HandleDoubleTap(TapGestureData d) => PushLog($"DoubleTap @ {d.Position:F0}");
        private void HandleMultiTap(TapGestureData d) => PushLog($"MultiTap x{d.TapCount} @ {d.Position:F0}");
        private void HandleHold(HoldGestureData d) => PushLog($"Hold ({d.State}) {d.Progress01:P0}");
        private void HandleDrag(DragGestureData d)
        {
            if (d.State != GestureState.Changed)
                PushLog($"Drag ({d.State}) delta={d.TotalDelta:F0}");
        }
        private void HandleTapAndDrag(TapAndDragGestureData d)
        {
            if (d.State != GestureState.Changed)
                PushLog($"TapAndDrag ({d.State}) delta={d.TotalDelta:F0}");
        }
        private void HandleSwipe(SwipeGestureData d) => PushLog($"Swipe {d.EightWayDirection} dist={d.DistanceInches:F2}in vel={d.VelocityPixelsPerSec:F0}");
        private void HandleEdgeSwipe(EdgeSwipeGestureData d) => PushLog($"EdgeSwipe [{d.Edge}] {d.Swipe.CardinalDirection}");
        private void HandleStroke(StrokeGestureData d)
        {
            if (d.State != GestureState.Changed)
                PushLog($"Stroke ({d.State}) pts={d.Points.Count} len={d.TotalLengthPixels:F0}");
        }
        private void HandlePinch(PinchGestureData d)
        {
            if (d.State != GestureState.Changed)
                PushLog($"Pinch ({d.State}) scale={d.TotalScale:F2}x");
        }
        private void HandleRotate(RotateGestureData d)
        {
            if (d.State != GestureState.Changed)
                PushLog($"Rotate ({d.State}) total={d.TotalAngleDegrees:F1}deg");
        }
        private void HandleTwoFingerPan(TwoFingerPanGestureData d)
        {
            if (d.State != GestureState.Changed)
                PushLog($"TwoFingerPan ({d.State}) total={d.TotalDelta:F0}");
        }
        private void HandleTwoFingerTap(MultiFingerTapGestureData d) => PushLog($"TwoFingerTap @ {d.Centroid:F0}");
        private void HandleMultiFingerTap(MultiFingerTapGestureData d) => PushLog($"MultiFingerTap ({d.FingerCount}f) @ {d.Centroid:F0}");
        private void HandleMultiFingerSwipe(MultiFingerSwipeGestureData d) => PushLog($"MultiFingerSwipe ({d.FingerCount}f) {d.EightWayDirection}");
        private void HandleMultiFingerHold(MultiFingerHoldGestureData d)
        {
            if (d.State != GestureState.Changed)
                PushLog($"MultiFingerHold ({d.FingerCount}f, {d.State})");
        }

        private GUIStyle m_LabelStyle;
        //private void OnGUI()
        //{
        //    if (!m_ShowOverlay || m_Manager == null || m_Manager.Pipeline == null)
        //        return;

        //    if (m_LabelStyle == null)
        //    {
        //        m_LabelStyle = new GUIStyle(GUI.skin.label)
        //        {
        //            fontSize = 88, // Adjust this value to make text bigger or smaller
        //            richText = true
        //        };
        //    }

        //    GUILayout.BeginArea(new Rect(30, 30, 850, 750), GUI.skin.box);
        //    GUILayout.Label($"<b>Modular Touch Input</b> | Contacts: {m_Manager.Pipeline.Tracker.Contacts.Count}");

        //    foreach (var c in m_Manager.Pipeline.Tracker.Contacts)
        //    {
        //        GUILayout.Label($"  ID:{c.TouchId} Phase:{c.Phase} Pos:{c.Position:F0} UI:{c.StartedOverUI} Claimed:{c.IsClaimed}");
        //    }

        //    GUILayout.Space(6);
        //    GUILayout.Label("<b>Recent Gestures:</b>");
        //    foreach (string entry in m_Log)
        //        GUILayout.Label(entry);

        //    GUILayout.EndArea();
        //}

        private void OnGUI()
        {
            if (!m_ShowOverlay || m_Manager == null || m_Manager.Pipeline == null)
                return;

            float scale = Screen.height / 800f;
            Matrix4x4 prevMatrix = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));

            GUIStyle labelStyle = new GUIStyle(GUI.skin.label) { richText = true };

            GUILayout.BeginArea(new Rect(15, 15, 420, 660), GUI.skin.box);
            GUILayout.Label($"<b>Modular Touch Input</b> | Contacts: {m_Manager.Pipeline.Tracker.Contacts.Count}", labelStyle);

            foreach (var c in m_Manager.Pipeline.Tracker.Contacts)
            {
                string phaseColored = ColorizePhase(c.Phase.ToString());
                GUILayout.Label($"  ID:{c.TouchId} Phase:{phaseColored} Pos:{c.Position:F0} UI:{c.StartedOverUI} Claimed:{c.IsClaimed}", labelStyle);
            }

            GUILayout.Space(6);
            GUILayout.Label("<b>Recent Gestures:</b>", labelStyle);
            foreach (string entry in m_Log)
                GUILayout.Label(ColorizeLogEntry(entry), labelStyle);

            GUILayout.EndArea();

            GUI.matrix = prevMatrix;
        }

        private string ColorizePhase(string phase)
        {
            return phase switch
            {
                "Began" => "<color=#4ADE80><b>Began</b></color>",      // Green
                "Moved" => "<color=#38BDF8><b>Moved</b></color>",      // Cyan/Blue
                "Stationary" => "<color=#FACC15><b>Stationary</b></color>", // Yellow
                "Ended" => "<color=#FB923C><b>Ended</b></color>",      // Orange
                "Canceled" => "<color=#F87171><b>Canceled</b></color>",   // Red
                _ => phase
            };
        }

        private string ColorizeLogEntry(string entry)
        {
            return entry
                .Replace("(Began)", "(<color=#4ADE80><b>Began</b></color>)")
                .Replace("(Moved)", "(<color=#38BDF8><b>Moved</b></color>)")
                .Replace("(Ended)", "(<color=#FB923C><b>Ended</b></color>)")
                .Replace("(Canceled)", "(<color=#F87171><b>Canceled</b></color>)");
        }
    }
}

