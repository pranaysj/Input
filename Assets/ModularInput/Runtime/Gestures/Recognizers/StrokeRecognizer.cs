using System.Collections.Generic;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;
using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Samples polyline strokes for drawing, slicing, or custom shape recognition games.
    /// </summary>
    public sealed class StrokeRecognizer : IGestureRecognizer
    {
        private sealed class StrokeSession
        {
            public readonly List<Vector2> Points = new List<Vector2>(64);
            public float TotalLength;
            public float MinX, MaxX, MinY, MaxY;

            public void Reset(Vector2 start)
            {
                Points.Clear();
                Points.Add(start);
                TotalLength = 0f;
                MinX = MaxX = start.x;
                MinY = MaxY = start.y;
            }

            public void Append(Vector2 point, float segmentLen)
            {
                Points.Add(point);
                TotalLength += segmentLen;
                if (point.x < MinX) MinX = point.x;
                if (point.x > MaxX) MaxX = point.x;
                if (point.y < MinY) MinY = point.y;
                if (point.y > MaxY) MaxY = point.y;
            }

            public Rect ToBounds() => Rect.MinMaxRect(MinX, MinY, MaxX, MaxY);
        }

        public TouchGestureType GestureType => TouchGestureType.Stroke;
        public int Priority => 70;
        public bool IsEnabled { get; set; } = true;

        private readonly Dictionary<int, StrokeSession> m_Sessions = new Dictionary<int, StrokeSession>(4);
        private readonly Stack<StrokeSession> m_SessionPool = new Stack<StrokeSession>(4);
        private readonly List<int> m_CleanupIds = new List<int>(4);

        public void Reset()
        {
            foreach (var kvp in m_Sessions)
                m_SessionPool.Push(kvp.Value);
            m_Sessions.Clear();
        }

        public void ProcessFrame(in TouchFrameContext context, TouchGestureDispatcher dispatcher)
        {
            var cfg = context.Config;
            float sampleStepPx = context.InchesToPixels(cfg.StrokeMinSampleDistanceInches);
            var contacts = context.UnclaimedContacts;

            for (int i = 0; i < contacts.Count; i++)
            {
                var contact = contacts[i];
                if (!context.IsGestureAllowedForContact(contact, TouchGestureType.Stroke))
                    continue;

                if (contact.Phase == TouchPhase.Began)
                {
                    var session = m_SessionPool.Count > 0 ? m_SessionPool.Pop() : new StrokeSession();
                    session.Reset(contact.Position);
                    m_Sessions[contact.TouchId] = session;

                    dispatcher.DispatchStroke(new StrokeGestureData(
                        contact.TouchId,
                        GestureState.Began,
                        session.Points,
                        0f,
                        session.ToBounds(),
                        0f));
                    continue;
                }

                if (!m_Sessions.TryGetValue(contact.TouchId, out var active))
                    continue;

                Vector2 last = active.Points[active.Points.Count - 1];
                float dist = Vector2.Distance(last, contact.Position);

                if (contact.IsEnded)
                {
                    if (dist > 1f && active.Points.Count < cfg.StrokeMaxPoints)
                        active.Append(contact.Position, dist);

                    var endState = contact.Phase == TouchPhase.Canceled ? GestureState.Canceled : GestureState.Ended;
                    dispatcher.DispatchStroke(new StrokeGestureData(
                        contact.TouchId,
                        endState,
                        active.Points,
                        active.TotalLength,
                        active.ToBounds(),
                        contact.Duration));

                    m_Sessions.Remove(contact.TouchId);
                    m_SessionPool.Push(active);
                }
                else if (dist >= sampleStepPx && active.Points.Count < cfg.StrokeMaxPoints)
                {
                    active.Append(contact.Position, dist);
                    dispatcher.DispatchStroke(new StrokeGestureData(
                        contact.TouchId,
                        GestureState.Changed,
                        active.Points,
                        active.TotalLength,
                        active.ToBounds(),
                        contact.Duration));
                }
            }

            m_CleanupIds.Clear();
            foreach (var kvp in m_Sessions)
            {
                bool found = false;
                for (int i = 0; i < contacts.Count; i++)
                {
                    if (contacts[i].TouchId == kvp.Key)
                    {
                        found = true;
                        break;
                    }
                }

                if (!found)
                    m_CleanupIds.Add(kvp.Key);
            }

            for (int i = 0; i < m_CleanupIds.Count; i++)
            {
                int id = m_CleanupIds[i];
                m_SessionPool.Push(m_Sessions[id]);
                m_Sessions.Remove(id);
            }
        }
    }
}

