using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace ModularInput
{
    /// <summary>
    /// Emits low-level TouchDown, TouchMove, TouchUp, and TouchCancel events for eligible contacts.
    /// </summary>
    public sealed class TouchDownUpRecognizer : IGestureRecognizer
    {
        public TouchGestureType GestureType => TouchGestureType.TouchDownUp;
        public int Priority => 1000;
        public bool IsEnabled { get; set; } = true;

        public void Reset() { }

        public void ProcessFrame(in TouchFrameContext context, TouchGestureDispatcher dispatcher)
        {
            var contacts = context.UnclaimedContacts;
            int count = contacts.Count;
            for (int i = 0; i < count; i++)
            {
                var contact = contacts[i];
                if (!context.IsGestureAllowedForContact(contact, TouchGestureType.TouchDownUp))
                    continue;

                switch (contact.Phase)
                {
                    case TouchPhase.Began:
                        dispatcher.DispatchTouchDown(contact.ToTouchPointData());
                        break;
                    case TouchPhase.Moved:
                        dispatcher.DispatchTouchMove(contact.ToTouchPointData());
                        break;
                    case TouchPhase.Ended:
                        dispatcher.DispatchTouchUp(contact.ToTouchPointData());
                        break;
                    case TouchPhase.Canceled:
                        dispatcher.DispatchTouchCancel(contact.ToTouchPointData());
                        break;
                }
            }
        }
    }
}

