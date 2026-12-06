using UnityEngine;

namespace ModularInput
{
    public enum CardinalDirection
    {
        None = 0,
        Up = 1,
        Down = 2,
        Left = 3,
        Right = 4
    }

    public enum EightWayDirection
    {
        None = 0,
        Up = 1,
        UpRight = 2,
        Right = 3,
        DownRight = 4,
        Down = 5,
        DownLeft = 6,
        Left = 7,
        UpLeft = 8
    }

    public enum ScreenEdge
    {
        None = 0,
        Left = 1,
        Right = 2,
        Top = 3,
        Bottom = 4
    }

    /// <summary>
    /// Converts 2D vectors and screen positions into canonical swipe directions and screen edges.
    /// </summary>
    public static class DirectionUtility
    {
        public static CardinalDirection ToCardinalDirection(Vector2 delta)
        {
            if (delta.sqrMagnitude <= Mathf.Epsilon)
                return CardinalDirection.None;

            if (Mathf.Abs(delta.x) >= Mathf.Abs(delta.y))
                return delta.x >= 0f ? CardinalDirection.Right : CardinalDirection.Left;

            return delta.y >= 0f ? CardinalDirection.Up : CardinalDirection.Down;
        }

        public static EightWayDirection ToEightWayDirection(Vector2 delta)
        {
            if (delta.sqrMagnitude <= Mathf.Epsilon)
                return EightWayDirection.None;

            // Angle in degrees where 0 = Up (0, 1), clockwise: 90 = Right, 180 = Down, 270 = Left.
            float angle = Mathf.Atan2(delta.x, delta.y) * Mathf.Rad2Deg;
            if (angle < 0f)
                angle += 360f;

            int octant = Mathf.RoundToInt(angle / 45f) % 8;
            return octant switch
            {
                0 => EightWayDirection.Up,
                1 => EightWayDirection.UpRight,
                2 => EightWayDirection.Right,
                3 => EightWayDirection.DownRight,
                4 => EightWayDirection.Down,
                5 => EightWayDirection.DownLeft,
                6 => EightWayDirection.Left,
                7 => EightWayDirection.UpLeft,
                _ => EightWayDirection.None
            };
        }

        /// <summary>
        /// Returns angle in degrees in [0, 360) where 0 is +X (Right) and 90 is +Y (Up).
        /// </summary>
        public static float ToAngleDegrees(Vector2 delta)
        {
            if (delta.sqrMagnitude <= Mathf.Epsilon)
                return 0f;

            float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
            return angle < 0f ? angle + 360f : angle;
        }

        public static ScreenEdge DetectEdge(Vector2 screenPosition, float screenWidth, float screenHeight, float edgeMarginPixels)
        {
            if (edgeMarginPixels <= 0f)
                return ScreenEdge.None;

            if (screenPosition.x <= edgeMarginPixels)
                return ScreenEdge.Left;
            if (screenPosition.x >= screenWidth - edgeMarginPixels)
                return ScreenEdge.Right;
            if (screenPosition.y <= edgeMarginPixels)
                return ScreenEdge.Bottom;
            if (screenPosition.y >= screenHeight - edgeMarginPixels)
                return ScreenEdge.Top;

            return ScreenEdge.None;
        }
    }
}

