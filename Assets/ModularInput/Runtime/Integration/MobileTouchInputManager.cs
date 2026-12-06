using System.Collections.Generic;
using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Scene/app-level MonoBehaviour Facade for the Modular Mobile Touch Input System.
    /// Games can subscribe via <see cref="Dispatcher"/>, assign a <see cref="TouchInputChannelSetSO"/>,
    /// or enable only the specific <see cref="TouchGestureType"/> flags required.
    /// </summary>
    [AddComponentMenu("Modular Input/Mobile Touch Input Manager")]
    [DefaultExecutionOrder(-500)]
    public sealed class MobileTouchInputManager : MonoBehaviour
    {
        public static MobileTouchInputManager Instance { get; private set; }

        [Header("Configuration")]
        [SerializeField] private TouchInputConfig m_Config;
        [SerializeField] private TouchInputChannelSetSO m_ChannelSet;
        [Tooltip("When enabled and a ChannelSet is assigned, only gestures wired in the ChannelSet are activated.")]
        [SerializeField] private bool m_DeriveMaskFromChannelSet = false;
        [SerializeField] private bool m_DontDestroyOnLoad = false;

        [Header("Screen Zones")]
        [SerializeField] private List<TouchZone> m_Zones = new List<TouchZone>();

        public TouchInputPipeline Pipeline { get; private set; }
        public TouchGestureDispatcher Dispatcher => Pipeline?.Dispatcher;
        public TouchInputConfig Config => Pipeline?.Config;

        private bool m_OwnsRuntimeConfig;

        private void Awake()
        {
            if (m_DontDestroyOnLoad)
            {
                if (Instance != null && Instance != this)
                {
                    Destroy(gameObject);
                    return;
                }
                DontDestroyOnLoad(gameObject);
            }

            Instance = this;
            InitializePipeline();
        }

        private void OnEnable()
        {
            if (Pipeline == null)
                InitializePipeline();

            Pipeline.Enable();
            if (m_ChannelSet != null)
                m_ChannelSet.Bind(Pipeline.Dispatcher);
        }

        private void Update()
        {
            if (Pipeline == null || !Pipeline.IsEnabled)
                return;

            Pipeline.Tick(
                Time.realtimeSinceStartupAsDouble,
                Time.unscaledDeltaTime,
                Screen.width,
                Screen.height,
                Screen.dpi);
        }

        private void OnDisable()
        {
            if (Pipeline != null)
            {
                if (m_ChannelSet != null)
                    m_ChannelSet.Unbind(Pipeline.Dispatcher);
                Pipeline.Disable();
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;

            Pipeline?.Dispose();
            Pipeline = null;

            if (m_OwnsRuntimeConfig && m_Config != null)
            {
                Destroy(m_Config);
                m_Config = null;
            }
        }

        public void SetEnabledGestures(TouchGestureType gestures) => Pipeline?.SetEnabledGestures(gestures);
        public void EnableGestures(TouchGestureType gestures) => Pipeline?.EnableGestures(gestures);
        public void DisableGestures(TouchGestureType gestures) => Pipeline?.DisableGestures(gestures);
        public void RegisterZone(TouchZone zone) => Pipeline?.RegisterZone(zone);
        public void UnregisterZone(TouchZone zone) => Pipeline?.UnregisterZone(zone);
        public void RegisterRecognizer(IGestureRecognizer recognizer) => Pipeline?.RegisterRecognizer(recognizer);

        private void InitializePipeline()
        {
            if (m_Config == null)
            {
                m_Config = TouchInputConfig.CreateRuntimeDefault();
                m_OwnsRuntimeConfig = true;
            }

            var source = new EnhancedTouchSource(m_Config.EnableTouchSimulationInEditor);
            var occlusionFilter = new EventSystemOcclusionFilter();
            Pipeline = new TouchInputPipeline(m_Config, source, occlusionFilter);

            if (m_DeriveMaskFromChannelSet && m_ChannelSet != null)
                Pipeline.SetEnabledGestures(m_ChannelSet.GetRequiredGestureMask());

            for (int i = 0; i < m_Zones.Count; i++)
                Pipeline.RegisterZone(m_Zones[i]);
        }
    }
}

