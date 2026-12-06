using System;
using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Base ScriptableObject Event Channel allowing scenes and prefabs to subscribe ONLY
    /// to the specific input events they need without tight coupling.
    /// </summary>
    public abstract class InputChannelSO<T> : ScriptableObject
    {
        private event Action<T> m_Listeners;
        public int ListenerCount { get; private set; }

        public event Action<T> OnRaised
        {
            add
            {
                if (value == null) return;
                m_Listeners += value;
                ListenerCount++;
            }
            remove
            {
                if (value == null) return;
                m_Listeners -= value;
                if (ListenerCount > 0) ListenerCount--;
            }
        }

        public void Raise(T value)
        {
            m_Listeners?.Invoke(value);
        }
    }

    /// <summary>
    /// Zero-argument trigger channel for discrete button/action events.
    /// </summary>
    public abstract class VoidInputChannelSO : ScriptableObject
    {
        private event Action m_Listeners;
        public int ListenerCount { get; private set; }

        public event Action OnRaised
        {
            add
            {
                if (value == null) return;
                m_Listeners += value;
                ListenerCount++;
            }
            remove
            {
                if (value == null) return;
                m_Listeners -= value;
                if (ListenerCount > 0) ListenerCount--;
            }
        }

        public void Raise()
        {
            m_Listeners?.Invoke();
        }
    }
}

