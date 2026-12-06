using System.Collections.Generic;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;
using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Low-level touch event payload emitted for TouchDown / TouchMove / TouchUp.
    /// </summary>
    public readonly struct TouchPointData
    {
        public readonly int TouchId;
        public readonly int FingerIndex;
        public readonly TouchPhase Phase;
        public readonly Vector2 Position;
        public readonly Vector2 NormalizedPosition;
        public readonly Vector2 Delta;
        public readonly Vector2 Velocity;
        public readonly float Pressure;
        public readonly Vector2 Radius;
        public readonly double Timestamp;
        public readonly bool StartedOverUI;

        public TouchPointData(
            int touchId,
            int fingerIndex,
            TouchPhase phase,
            Vector2 position,
            Vector2 normalizedPosition,
            Vector2 delta,
            Vector2 velocity,
            float pressure,
            Vector2 radius,
            double timestamp,
            bool startedOverUI)
        {
            TouchId = touchId;
            FingerIndex = fingerIndex;
            Phase = phase;
            Position = position;
            NormalizedPosition = normalizedPosition;
            Delta = delta;
            Velocity = velocity;
            Pressure = pressure;
            Radius = radius;
            Timestamp = timestamp;
            StartedOverUI = startedOverUI;
        }
    }

    public readonly struct TapGestureData
    {
        public readonly int TouchId;
        public readonly Vector2 Position;
        public readonly Vector2 NormalizedPosition;
        public readonly int TapCount;
        public readonly float Duration;

        public TapGestureData(int touchId, Vector2 position, Vector2 normalizedPosition, int tapCount, float duration)
        {
            TouchId = touchId;
            Position = position;
            NormalizedPosition = normalizedPosition;
            TapCount = tapCount;
            Duration = duration;
        }
    }

    public readonly struct HoldGestureData
    {
        public readonly int TouchId;
        public readonly GestureState State;
        public readonly Vector2 Position;
        public readonly Vector2 NormalizedPosition;
        public readonly float ElapsedTime;
        public readonly float Progress01;

        public HoldGestureData(int touchId, GestureState state, Vector2 position, Vector2 normalizedPosition, float elapsedTime, float progress01)
        {
            TouchId = touchId;
            State = state;
            Position = position;
            NormalizedPosition = normalizedPosition;
            ElapsedTime = elapsedTime;
            Progress01 = progress01;
        }
    }

    public readonly struct TapAndDragGestureData
    {
        public readonly int TouchId;
        public readonly GestureState State;
        public readonly Vector2 Position;
        public readonly Vector2 Origin;
        public readonly Vector2 Delta;
        public readonly Vector2 TotalDelta;

        public TapAndDragGestureData(int touchId, GestureState state, Vector2 position, Vector2 origin, Vector2 delta, Vector2 totalDelta)
        {
            TouchId = touchId;
            State = state;
            Position = position;
            Origin = origin;
            Delta = delta;
            TotalDelta = totalDelta;
        }
    }

    public readonly struct DragGestureData
    {
        public readonly int TouchId;
        public readonly GestureState State;
        public readonly Vector2 Position;
        public readonly Vector2 NormalizedPosition;
        public readonly Vector2 StartPosition;
        public readonly Vector2 Delta;
        public readonly Vector2 TotalDelta;
        public readonly Vector2 Velocity;
        public readonly float Duration;

        public DragGestureData(
            int touchId,
            GestureState state,
            Vector2 position,
            Vector2 normalizedPosition,
            Vector2 startPosition,
            Vector2 delta,
            Vector2 totalDelta,
            Vector2 velocity,
            float duration)
        {
            TouchId = touchId;
            State = state;
            Position = position;
            NormalizedPosition = normalizedPosition;
            StartPosition = startPosition;
            Delta = delta;
            TotalDelta = totalDelta;
            Velocity = velocity;
            Duration = duration;
        }
    }

    public readonly struct SwipeGestureData
    {
        public readonly int TouchId;
        public readonly Vector2 StartPosition;
        public readonly Vector2 EndPosition;
        public readonly Vector2 Direction;
        public readonly CardinalDirection CardinalDirection;
        public readonly EightWayDirection EightWayDirection;
        public readonly float AngleDegrees;
        public readonly float DistancePixels;
        public readonly float DistanceInches;
        public readonly float VelocityPixelsPerSec;
        public readonly float Duration;

        public SwipeGestureData(
            int touchId,
            Vector2 startPosition,
            Vector2 endPosition,
            Vector2 direction,
            CardinalDirection cardinalDirection,
            EightWayDirection eightWayDirection,
            float angleDegrees,
            float distancePixels,
            float distanceInches,
            float velocityPixelsPerSec,
            float duration)
        {
            TouchId = touchId;
            StartPosition = startPosition;
            EndPosition = endPosition;
            Direction = direction;
            CardinalDirection = cardinalDirection;
            EightWayDirection = eightWayDirection;
            AngleDegrees = angleDegrees;
            DistancePixels = distancePixels;
            DistanceInches = distanceInches;
            VelocityPixelsPerSec = velocityPixelsPerSec;
            Duration = duration;
        }
    }

    public readonly struct EdgeSwipeGestureData
    {
        public readonly ScreenEdge Edge;
        public readonly SwipeGestureData Swipe;

        public EdgeSwipeGestureData(ScreenEdge edge, SwipeGestureData swipe)
        {
            Edge = edge;
            Swipe = swipe;
        }
    }

    public readonly struct StrokeGestureData
    {
        public readonly int TouchId;
        public readonly GestureState State;
        public readonly IReadOnlyList<Vector2> Points;
        public readonly float TotalLengthPixels;
        public readonly Rect BoundingBox;
        public readonly float Duration;

        public StrokeGestureData(
            int touchId,
            GestureState state,
            IReadOnlyList<Vector2> points,
            float totalLengthPixels,
            Rect boundingBox,
            float duration)
        {
            TouchId = touchId;
            State = state;
            Points = points;
            TotalLengthPixels = totalLengthPixels;
            BoundingBox = boundingBox;
            Duration = duration;
        }
    }

    public readonly struct PinchGestureData
    {
        public readonly GestureState State;
        public readonly int TouchIdA;
        public readonly int TouchIdB;
        public readonly Vector2 CenterPosition;
        public readonly Vector2 CenterDelta;
        public readonly float CurrentDistancePixels;
        public readonly float PreviousDistancePixels;
        public readonly float InitialDistancePixels;
        public readonly float DeltaDistancePixels;
        public readonly float ScaleFactor;
        public readonly float TotalScale;

        public PinchGestureData(
            GestureState state,
            int touchIdA,
            int touchIdB,
            Vector2 centerPosition,
            Vector2 centerDelta,
            float currentDistancePixels,
            float previousDistancePixels,
            float initialDistancePixels,
            float deltaDistancePixels,
            float scaleFactor,
            float totalScale)
        {
            State = state;
            TouchIdA = touchIdA;
            TouchIdB = touchIdB;
            CenterPosition = centerPosition;
            CenterDelta = centerDelta;
            CurrentDistancePixels = currentDistancePixels;
            PreviousDistancePixels = previousDistancePixels;
            InitialDistancePixels = initialDistancePixels;
            DeltaDistancePixels = deltaDistancePixels;
            ScaleFactor = scaleFactor;
            TotalScale = totalScale;
        }
    }

    public readonly struct RotateGestureData
    {
        public readonly GestureState State;
        public readonly int TouchIdA;
        public readonly int TouchIdB;
        public readonly Vector2 PivotPosition;
        public readonly float DeltaAngleDegrees;
        public readonly float TotalAngleDegrees;
        public readonly float InitialAngleDegrees;
        public readonly float CurrentAngleDegrees;

        public RotateGestureData(
            GestureState state,
            int touchIdA,
            int touchIdB,
            Vector2 pivotPosition,
            float deltaAngleDegrees,
            float totalAngleDegrees,
            float initialAngleDegrees,
            float currentAngleDegrees)
        {
            State = state;
            TouchIdA = touchIdA;
            TouchIdB = touchIdB;
            PivotPosition = pivotPosition;
            DeltaAngleDegrees = deltaAngleDegrees;
            TotalAngleDegrees = totalAngleDegrees;
            InitialAngleDegrees = initialAngleDegrees;
            CurrentAngleDegrees = currentAngleDegrees;
        }
    }

    public readonly struct TwoFingerPanGestureData
    {
        public readonly GestureState State;
        public readonly int TouchIdA;
        public readonly int TouchIdB;
        public readonly Vector2 Centroid;
        public readonly Vector2 Delta;
        public readonly Vector2 TotalDelta;
        public readonly Vector2 Velocity;

        public TwoFingerPanGestureData(
            GestureState state,
            int touchIdA,
            int touchIdB,
            Vector2 centroid,
            Vector2 delta,
            Vector2 totalDelta,
            Vector2 velocity)
        {
            State = state;
            TouchIdA = touchIdA;
            TouchIdB = touchIdB;
            Centroid = centroid;
            Delta = delta;
            TotalDelta = totalDelta;
            Velocity = velocity;
        }
    }

    public readonly struct MultiFingerTapGestureData
    {
        public readonly int FingerCount;
        public readonly Vector2 Centroid;
        public readonly Vector2 NormalizedCentroid;
        public readonly int TapCount;
        public readonly float AverageDuration;

        public MultiFingerTapGestureData(
            int fingerCount,
            Vector2 centroid,
            Vector2 normalizedCentroid,
            int tapCount,
            float averageDuration)
        {
            FingerCount = fingerCount;
            Centroid = centroid;
            NormalizedCentroid = normalizedCentroid;
            TapCount = tapCount;
            AverageDuration = averageDuration;
        }
    }

    public readonly struct MultiFingerSwipeGestureData
    {
        public readonly int FingerCount;
        public readonly Vector2 CentroidStart;
        public readonly Vector2 CentroidEnd;
        public readonly Vector2 Direction;
        public readonly CardinalDirection CardinalDirection;
        public readonly EightWayDirection EightWayDirection;
        public readonly float DistancePixels;
        public readonly float VelocityPixelsPerSec;
        public readonly float Duration;

        public MultiFingerSwipeGestureData(
            int fingerCount,
            Vector2 centroidStart,
            Vector2 centroidEnd,
            Vector2 direction,
            CardinalDirection cardinalDirection,
            EightWayDirection eightWayDirection,
            float distancePixels,
            float velocityPixelsPerSec,
            float duration)
        {
            FingerCount = fingerCount;
            CentroidStart = centroidStart;
            CentroidEnd = centroidEnd;
            Direction = direction;
            CardinalDirection = cardinalDirection;
            EightWayDirection = eightWayDirection;
            DistancePixels = distancePixels;
            VelocityPixelsPerSec = velocityPixelsPerSec;
            Duration = duration;
        }
    }

    public readonly struct MultiFingerHoldGestureData
    {
        public readonly GestureState State;
        public readonly int FingerCount;
        public readonly Vector2 Centroid;
        public readonly float ElapsedTime;
        public readonly float Progress01;

        public MultiFingerHoldGestureData(
            GestureState state,
            int fingerCount,
            Vector2 centroid,
            float elapsedTime,
            float progress01)
        {
            State = state;
            FingerCount = fingerCount;
            Centroid = centroid;
            ElapsedTime = elapsedTime;
            Progress01 = progress01;
        }
    }
}

