namespace ModularInput
{
    /// <summary>
    /// Standard lifecycle states for continuous and discrete gesture recognizers.
    /// </summary>
    public enum GestureState
    {
        Idle = 0,
        Possible = 1,
        Began = 2,
        Changed = 3,
        Ended = 4,
        Canceled = 5,
        Failed = 6
    }

    /// <summary>
    /// Device family classification used to support touch now and keyboard/mouse/gamepad in future phases.
    /// </summary>
    public enum InputDeviceKind
    {
        Touch = 0,
        KeyboardMouse = 1,
        Gamepad = 2
    }
}

