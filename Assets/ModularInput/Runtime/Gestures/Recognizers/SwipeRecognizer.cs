using TouchPhase = UnityEngine.InputSystem.TouchPhase;
using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Recognizes fast directional Swipe / Flick gestures and Screen Edge Swipes.
    /// </summary>
    public sealed class SwipeRecognizer : IGestureRecognizer
    {
        public TouchGestureType GestureType => TouchGestureType.Swipe | TouchGestureType.EdgeSwipe;
        public int Priority => 75;
        public bool IsEnabled { get; set; } = true;

        private TouchGestureType m_ActiveMask = TouchGestureType.Swipe | TouchGestureType.EdgeSwipe;

        public void SetActiveMask(TouchGestureType mask)
        {
            m_ActiveMask = mask & GestureType;
        }

        public void Reset() { }

        public void ProcessFrame(in TouchFrameContext context, TouchGestureDispatcher dispatcher)
        {
            var cfg = context.Config;
            if (cfg.SuppressSingleTouchDuringMultiTouch && context.UnclaimedInProgressCount > 1)
                return;

            float minSwipePx = context.InchesToPixels(cfg.SwipeMinDistanceInches);
            float minVelocityPx = context.InchesToPixels(cfg.SwipeMinVelocityInchesPerSec);
            float edgeMarginPx = context.InchesToPixels(cfg.EdgeMarginInches);
            float edgeSwipeMinPx = context.InchesToPixels(cfg.EdgeSwipeMinDistanceInches);

            var contacts = context.UnclaimedContacts;
            for (int i = 0; i < contacts.Count; i++)
            {
                var contact = contacts[i];
                if (contact.Phase != TouchPhase.Ended)
                    continue;

                float duration = Mathf.Max(contact.Duration, 0.001f);
                if (duration > cfg.SwipeMaxDuration)
                    continue;

                Vector2 delta = contact.Position - contact.StartPosition;
                float distancePx = delta.magnitude;
                if (distancePx < Mathf.Min(minSwipePx, edgeSwipeMinPx))
                    continue;

                float velocityPx = distancePx / duration;
                if (velocityPx < minVelocityPx)
                    continue;

                Vector2 dir = delta / distancePx;
                var cardinal = DirectionUtility.ToCardinalDirection(dir);
                var eightWay = DirectionUtility.ToEightWayDirection(dir);
                float angle = DirectionUtility.ToAngleDegrees(dir);
                float distanceInches = context.PixelsToInches(distancePx);

                var swipeData = new SwipeGestureData(
                    contact.TouchId,
                    contact.StartPosition,
                    contact.Position,
                    dir,
                    cardinal,
                    eightWay,
                    angle,
                    distancePx,
                    distanceInches,
                    velocityPx,
                    duration);

                if ((m_ActiveMask & TouchGestureType.Swipe) != 0 &&
                    distancePx >= minSwipePx &&
                    context.IsGestureAllowedForContact(contact, TouchGestureType.Swipe))
                {
                    dispatcher.DispatchSwipe(swipeData);
                }

                if ((m_ActiveMask & TouchGestureType.EdgeSwipe) != 0 &&
                    distancePx >= edgeSwipeMinPx &&
                    context.IsGestureAllowedForContact(contact, TouchGestureType.EdgeSwipe))
                {
                    var edge = DirectionUtility.DetectEdge(
                        contact.StartPosition,
                        context.ScreenWidth,
                        context.ScreenHeight,
                        edgeMarginPx);

                    if (edge != ScreenEdge.None && IsSwipingInwardFromEdge(edge, dir))
                        dispatcher.DispatchEdgeSwipe(new EdgeSwipeGestureData(edge, swipeData));
                }
            }
        }

        private static bool IsSwipingInwardFromEdge(ScreenEdge edge, Vector2 normalizedDir)
        {
            return edge switch
            {
                ScreenEdge.Left => normalizedDir.x > 0.35f,
                ScreenEdge.Right => normalizedDir.x < -0.35f,
                ScreenEdge.Bottom => normalizedDir.y > 0.35f,
                ScreenEdge.Top => normalizedDir.y < -0.35f,
                _ => false
            };
        }
    }
}

