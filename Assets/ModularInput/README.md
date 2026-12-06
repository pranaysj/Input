# Modular Mobile Touch Input System

Built on **Unity's New Input System** (`com.unity.inputsystem` / `EnhancedTouch` / `OnScreenControl`), following SOLID principles, Strategy (`IGestureRecognizer`), Observer / ScriptableObject Event Channels, State Machines, Pooled Zero-GC Tracking, and DPI-independent metrics.

## Folder Structure

- `Runtime/Core/` — Device-agnostic contracts (`IGestureRecognizer`, `ITouchSource`, `IPointerOcclusionFilter`, `IInputDeviceSource`), `TouchGestureType` bitmask, `TouchMetrics` (DPI-independent inches <-> pixels), `DirectionUtility`, and immutable struct payloads.
- `Runtime/Touch/` — Pooled `TouchContact`, `TouchTracker`, `EnhancedTouchSource` (with Editor `TouchSimulation`), `EventSystemOcclusionFilter`, and normalized `TouchZone` routing.
- `Runtime/Gestures/` — `TouchInputConfig` (`ScriptableObject`), `TouchGestureDispatcher`, `GestureRecognizerRegistry`, `TouchInputPipeline`, and all `Recognizers/`:
  - **Raw**: `TouchDownUpRecognizer` (`OnTouchDown`, `OnTouchMove`, `OnTouchUp`, `OnTouchCancel`)
  - **Single-Finger**: `Tap`, `DoubleTap`, `MultiTap`, `Hold` (`Started`/`Progress`/`Performed`/`Canceled`), `TapAndDrag`, `Drag`, `Swipe` (4-way, 8-way, angle, velocity), `EdgeSwipe` (`Left`/`Right`/`Top`/`Bottom`), `Stroke` (polyline points + bounds)
  - **Multi-Finger**: `Pinch`, `Rotate` (wrap-safe), `TwoFingerPan`, `TwoFingerTap`, `MultiFingerTap` (2+), `MultiFingerSwipe` (2+), `MultiFingerHold` (2+)
- `Runtime/VirtualControls/` — Multi-touch-safe on-screen UI controls deriving from `OnScreenControl` (optional New Input System control paths + optional SO channels + C# events):
  - `VirtualJoystick` (Fixed, Floating, DynamicFollow)
  - `VirtualDPad` (4-way / 8-way)
  - `VirtualButton` (Press / Release / Drag-off Cancel)
  - `VirtualTouchpad` (FPS/TPS camera look pad)
  - `VirtualAimStick` (Twin-stick / MOBA skill-shot aim + cancel radius)
- `Runtime/Channels/` — Granular `ScriptableObject` event channels (`TapInputChannelSO`, `SwipeInputChannelSO`, `PinchInputChannelSO`, `Vector2InputChannelSO`, `ButtonInputChannelSO`, etc.) and `TouchInputChannelSetSO`.
- `Runtime/Integration/` — `MobileTouchInputManager` (scene facade), `TouchRaycastUtility`, `TouchDebugOverlay`, `UnifiedInputHub` (`IGameplayInputReader` for Phase 2 Keyboard/Mouse/Gamepad), and `TouchInputDeviceAdapter`.

## "Take Only What You Need" Usage

### Option 1: Direct C# Event Subscription + Bitmask Filtering
```csharp
// Enable only Tap and Swipe so unused recognizers do zero work:
touchManager.SetEnabledGestures(TouchGestureType.Tap | TouchGestureType.Swipe);
touchManager.Dispatcher.OnTap += tap => Debug.Log($"Tap at {tap.Position}");
touchManager.Dispatcher.OnSwipe += swipe => Debug.Log($"Swiped {swipe.CardinalDirection}");
```

### Option 2: ScriptableObject Event Channels (Zero Scene Coupling)
1. Create only the channel asset(s) your game uses (`Assets > Create > Modular Input > Channels > ...`).
2. Assign them to a `TouchInputChannelSet` asset on `MobileTouchInputManager` and check **Derive Mask From Channel Set**.
3. In your gameplay script, serialize only the needed channel (e.g., `SwipeInputChannelSO`) and subscribe to `OnRaised`.

### Option 3: Virtual Controls + New Input System Actions
Add `VirtualJoystick` (`<Gamepad>/leftStick`), `VirtualTouchpad` (`<Gamepad>/rightStick`), or `VirtualButton` (`<Gamepad>/buttonSouth`) under a Canvas; your existing `InputSystem_Actions` will work across Touch, Keyboard/Mouse, and Gamepad.

