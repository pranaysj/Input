using TouchPhase = UnityEngine.InputSystem.TouchPhase;
using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Stateful, pooled representation of a single physical touch contact across its lifetime.
    /// </summary>
    public sealed class TouchContact
    {
        public int TouchId { get; private set; }
        public int FingerIndex { get; private set; }
        public TouchPhase Phase { get; private set; }
        public Vector2 Position { get; private set; }
        public Vector2 PreviousPosition { get; private set; }
        public Vector2 StartPosition { get; private set; }
        public Vector2 NormalizedPosition { get; private set; }
        public Vector2 Delta { get; private set; }
        public Vector2 TotalDelta => Position - StartPosition;
        public float MaxDisplacementFromStart { get; private set; }
        public float TotalPathLength { get; private set; }
        public Vector2 InstantVelocity { get; private set; }
        public Vector2 SmoothedVelocity { get; private set; }
        public float Pressure { get; private set; }
        public Vector2 Radius { get; private set; }
        public double StartTime { get; private set; }
        public double LastUpdateTime { get; private set; }
        public float Duration => (float)(LastUpdateTime - StartTime);
        public int TapCount { get; private set; }
        public bool StartedOverUI { get; private set; }

        public bool IsClaimed => ClaimOwner != null;
        public object ClaimOwner { get; private set; }

        /// <summary>
        /// Marked when this contact has triggered Drag or Hold so Tap/Swipe can obey conflict policies.
        /// </summary>
        public bool HasMovedPastTapSlop { get; internal set; }
        public bool HasTriggeredHold { get; internal set; }
        public bool HasTriggeredDrag { get; internal set; }

        public TouchZone ActiveZone { get; internal set; }

        public bool IsInProgress =>
            Phase == TouchPhase.Began || Phase == TouchPhase.Moved || Phase == TouchPhase.Stationary;

        public bool IsEnded =>
            Phase == TouchPhase.Ended || Phase == TouchPhase.Canceled;

        internal void Begin(in RawTouchSample sample, bool startedOverUI, float screenWidth, float screenHeight)
        {
            TouchId = sample.TouchId;
            FingerIndex = sample.FingerIndex;
            Phase = TouchPhase.Began;
            Position = sample.ScreenPosition;
            PreviousPosition = sample.ScreenPosition;
            StartPosition = sample.ScreenPosition;
            NormalizedPosition = TouchMetrics.NormalizeScreenPosition(sample.ScreenPosition, screenWidth, screenHeight);
            Delta = Vector2.zero;
            MaxDisplacementFromStart = 0f;
            TotalPathLength = 0f;
            InstantVelocity = Vector2.zero;
            SmoothedVelocity = Vector2.zero;
            Pressure = sample.Pressure;
            Radius = sample.Radius;
            StartTime = sample.Time;
            LastUpdateTime = sample.Time;
            TapCount = sample.TapCount;
            StartedOverUI = startedOverUI;
            ClaimOwner = null;
            ActiveZone = null;
            HasMovedPastTapSlop = false;
            HasTriggeredHold = false;
            HasTriggeredDrag = false;
        }

        internal void Update(in RawTouchSample sample, float deltaTime, float screenWidth, float screenHeight)
        {
            PreviousPosition = Position;
            Position = sample.ScreenPosition;
            NormalizedPosition = TouchMetrics.NormalizeScreenPosition(sample.ScreenPosition, screenWidth, screenHeight);

            Vector2 frameDelta = Position - PreviousPosition;
            // Fallback to source delta if this is the first frame with delta reported on stationary/end.
            if (frameDelta.sqrMagnitude <= Mathf.Epsilon && sample.Delta.sqrMagnitude > Mathf.Epsilon)
                frameDelta = sample.Delta;

            Delta = frameDelta;
            Phase = sample.Phase;
            Pressure = sample.Pressure;
            Radius = sample.Radius;
            TapCount = sample.TapCount;

            double dt = sample.Time - LastUpdateTime;
            float effectiveDt = dt > 0.0001 ? (float)dt : Mathf.Max(deltaTime, 0.0001f);
            LastUpdateTime = sample.Time > LastUpdateTime ? sample.Time : LastUpdateTime + effectiveDt;

            float frameDist = frameDelta.magnitude;
            TotalPathLength += frameDist;
            float distFromStart = Vector2.Distance(Position, StartPosition);
            if (distFromStart > MaxDisplacementFromStart)
                MaxDisplacementFromStart = distFromStart;

            if (effectiveDt > 0.0001f)
            {
                InstantVelocity = frameDelta / effectiveDt;
                SmoothedVelocity = Vector2.Lerp(SmoothedVelocity, InstantVelocity, 0.45f);
            }
        }

        /// <summary>
        /// Marks a contact that was active last frame but received no state event this frame as Stationary.
        /// </summary>
        internal void MarkStationary(double currentTime)
        {
            if (IsEnded)
                return;

            PreviousPosition = Position;
            Delta = Vector2.zero;
            Phase = TouchPhase.Stationary;
            InstantVelocity = Vector2.zero;
            SmoothedVelocity *= 0.5f;
            if (currentTime > LastUpdateTime)
                LastUpdateTime = currentTime;
        }

        public bool TryClaim(object owner)
        {
            if (owner == null || (ClaimOwner != null && !ReferenceEquals(ClaimOwner, owner)))
                return false;

            ClaimOwner = owner;
            return true;
        }

        public void ReleaseClaim(object owner)
        {
            if (ReferenceEquals(ClaimOwner, owner))
                ClaimOwner = null;
        }

        public TouchPointData ToTouchPointData()
        {
            return new TouchPointData(
                TouchId,
                FingerIndex,
                Phase,
                Position,
                NormalizedPosition,
                Delta,
                SmoothedVelocity,
                Pressure,
                Radius,
                LastUpdateTime,
                StartedOverUI);
        }
    }
}

