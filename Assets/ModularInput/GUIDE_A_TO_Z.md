# Complete A-to-Z Guide: Modular Mobile Touch Input System

Welcome! This guide explains **everything** about this project in plain, everyday English—no advanced programming background required. Whether you are designing a game, tweaking feel in the Unity Inspector, or hooking up gameplay scripts, this document walks you through how the entire system works from start to finish.

> **Looking for click-by-click instructions?** See the companion [Complete Step-by-Step Setup Guide](SETUP_STEP_BY_STEP.md) for detailed instructions on every single setup (Manager, Config, C# scripts, SO Channels, every Virtual Control, Touch Zones, Editor Simulator, Android, iOS, and Test Runner).

---

## Table of Contents

1. [The Big Picture (Why This Project Exists)](#1-the-big-picture-why-this-project-exists)
2. [How Touch Works From Finger to Game (Step-by-Step Flow)](#2-how-touch-works-from-finger-to-game-step-by-step-flow)
3. [Project Folder & File Map](#3-project-folder--file-map)
4. [Complete A-to-Z Catalog of Every Touch Input & Gesture](#4-complete-a-to-z-catalog-of-every-touch-input--gesture)
5. [Virtual On-Screen Controls (Joysticks, Buttons, Look Pads)](#5-virtual-on-screen-controls-joysticks-buttons-look-pads)
6. [The Built-In "Smart Rules" (Why Everything Feels Smooth)](#6-the-built-in-smart-rules-why-everything-feels-smooth)
7. [How to Pick ONLY the Inputs Your Game Needs](#7-how-to-pick-only-the-inputs-your-game-needs)
8. [Every Setting in `TouchInputConfig` Explained](#8-every-setting-in-touchinputconfig-explained)
9. [How to Set Up & Test on Mobile (Editor, Android, iOS)](#9-how-to-set-up--test-on-mobile-editor-android-ios)
10. [How the Automated Tests Work](#10-how-the-automated-tests-work)
11. [Future Phase 2: Adding Keyboard, Mouse & Game Controller](#11-future-phase-2-adding-keyboard-mouse--game-controller)
12. [Plain-English Glossary of Terms & Design Patterns](#12-plain-english-glossary-of-terms--design-patterns)

---

## 1. The Big Picture (Why This Project Exists)

Normally, when people build a mobile game, they write messy touch code inside their Player script or Camera script. Then on the next game, they copy-paste it, things break, UI buttons trigger accidental jumps, and different phone screen sizes behave inconsistently.

**This project solves that once and for all.**

Think of this system like a **modular power strip**:
- All possible mobile touch gestures and virtual controls are already built, tested, and neatly organized inside `Assets/ModularInput/`.
- When you make a new game—whether it's an endless runner, puzzle game, RTS strategy game, drawing game, or twin-stick shooter—you **plug in only the specific inputs that game needs**.
- Any gesture you don't turn on uses **zero CPU work** during gameplay.
- It is built on **Unity's New Input System** (`com.unity.inputsystem` `1.18.0`, running on Unity `6000.3.6f1` with `activeInputHandler` set to the New Input System).

---

## 2. How Touch Works From Finger to Game (Step-by-Step Flow)

Every single frame while your game runs, a finger touch goes through 6 clean steps:

```mermaid
flowchart LR
    A["1. Finger Touches Screen"] --> B["2. EnhancedTouchSource\n(Reads New Input System)"]
    B --> C["3. EventSystemOcclusionFilter\n(Did finger hit a UI button?)"]
    C --> D["4. TouchTracker\n(Tracks finger IDs & TouchZones)"]
    D --> E["5. GestureRecognizerRegistry\n(Runs ONLY enabled gestures)"]
    E --> F["6. Dispatcher / Channels\n(Notifies your game)"]
```

1. **Step 1 — Physical Touch**: A player puts 1, 2, 3, or more fingers on the phone glass (or clicks with a mouse in the Unity Editor).
2. **Step 2 — Reading the Hardware (`EnhancedTouchSource`)**: Unity's New Input System (`EnhancedTouch`) captures the raw touch events—where the finger is, its unique `TouchId`, pressure, and exact timestamp—so even ultra-fast taps are never missed.
3. **Step 3 — UI Protection (`EventSystemOcclusionFilter`)**: The system checks if the finger landed on a UI element (like a Pause button or Menu). If it did, gameplay gestures ignore that finger so you don't accidentally shoot when trying to pause!
4. **Step 4 — Finger Tracking & Zones (`TouchTracker` & `TouchZone`)**: Each finger gets a recycled `TouchContact` tracker that remembers where it started, how far it moved, how fast it's moving, and which screen zone (e.g., Left Half vs. Right Half) it belongs to.
5. **Step 5 — Gesture Recognition (`GestureRecognizerRegistry`)**: Only the gesture recognizers you enabled in your config look at the active fingers and decide: *"Is this a Tap? A Swipe? A 2-finger Pinch?"*
6. **Step 6 — Delivery (`TouchGestureDispatcher` & Channels)**: When a gesture happens, an event fires. Your player, camera, or UI scripts react immediately.

---

## 3. Project Folder & File Map

Everything lives inside `Assets/ModularInput/` and is split into clear folders so nothing gets tangled:

| Folder | What It Does (Plain English) | Key Files |
| :--- | :--- | :--- |
| **`Runtime/Core/`** | The shared rules, math helpers, measurements, and data cards (structs) that every other part uses. | `TouchGestureType.cs`, `GestureState.cs`, `GesturePayloads.cs`, `TouchMetrics.cs`, `SwipeDirection.cs`, `InputContracts.cs` |
| **`Runtime/Touch/`** | Reads raw touches from Unity, filters out UI taps, tracks each finger cleanly, and handles screen zones. | `EnhancedTouchSource.cs`, `TouchContact.cs`, `TouchTracker.cs`, `TouchFrameContext.cs`, `EventSystemOcclusionFilter.cs`, `TouchZone.cs` |
| **`Runtime/Gestures/`** | The "brains" that detect each gesture, plus your settings asset (`TouchInputConfig`). | `TouchInputConfig.cs`, `TouchInputPipeline.cs`, `TouchGestureDispatcher.cs`, `GestureRecognizerRegistry.cs`, and `Recognizers/*.cs` |
| **`Runtime/VirtualControls/`** | Ready-made on-screen UI controls (joysticks, buttons, look pads) for action/shooter games. | `VirtualJoystick.cs`, `VirtualDPad.cs`, `VirtualButton.cs`, `VirtualTouchpad.cs`, `VirtualAimStick.cs` |
| **`Runtime/Channels/`** | Drag-and-drop `ScriptableObject` "radio stations" so scripts can listen to inputs without referencing scene objects. | `InputChannelBaseSO.cs`, `GestureInputChannels.cs`, `TouchInputChannelSetSO.cs` |
| **`Runtime/Integration/`** | The main component you drop in a scene, plus debug tools, 2D/3D raycast helpers, and the Phase-2 multi-device hub. | `MobileTouchInputManager.cs`, `TouchDebugOverlay.cs`, `TouchRaycastUtility.cs`, `UnifiedInputHub.cs`, `TouchInputDeviceAdapter.cs` |
| **`Editor/`** | Adds handy shortcuts to Unity's top menu bar (**Tools > Modular Input > ...**). | `ModularInputEditorMenu.cs` |
| **`Tests/`** | 21 automated tests that verify every gesture works properly without needing a phone every time. | `TouchTestHarness.cs`, `SingleFingerGestureTests.cs`, `MultiFingerGestureTests.cs`, `IsolationAndConflictTests.cs`, `EnhancedTouchIntegrationTests.cs` |

---

## 4. Complete A-to-Z Catalog of Every Touch Input & Gesture

Here is every single touch input and gesture included in the system, what it gives your game, and examples of where it's used:

### A. Raw Touch Events (`TouchGestureType.TouchDownUp`)
*For games that need instant, raw finger contact—like rhythm games, piano tiles, or holding down a laser.*
- **`OnTouchDown` / `OnTouchMove` / `OnTouchUp` / `OnTouchCancel`**: Fires the exact frame a finger touches, moves, lifts, or is interrupted (e.g., by an incoming phone call).
- **Data you get (`TouchPointData`)**: `TouchId`, `FingerIndex`, `Position` (pixels), `NormalizedPosition` (`0..1` screen percentage), `Delta`, `Velocity`, `Pressure`, `Radius`, `Timestamp`, `StartedOverUI`.

### B. Single-Finger Gestures

| Gesture | What It Detects | Data Provided | Common Game Examples |
| :--- | :--- | :--- | :--- |
| **`Tap`** | Quick press & release without moving much. | Position, Normalized Position, TapCount, Duration | Select unit, shoot, jump, tap-to-flap |
| **`DoubleTap`** | Two quick taps in the same spot. | Same as `Tap` (`TapCount = 2`) | Dash/dodge, zoom camera in, equip item |
| **`MultiTap`** | 2, 3, or up to 5 quick taps in a row. | `TapCount` (2, 3, etc.), Position | Combo trigger, debug cheat menu, super move |
| **`Hold`** | Finger stays still for a set time. Fires `Started`, `Progress` (`0%` to `100%`), `Performed`, and `Canceled` (plus optional repeat). | `State`, `Progress01`, `ElapsedTime`, Position | Charge attack, radial context menu, mine block |
| **`TapAndDrag`** | Quick tap immediately followed by pressing and dragging. | `State`, Position, `Origin`, `Delta`, `TotalDelta` | One-handed map zoom, precision dragging |
| **`Drag`** | Continuous 1-finger movement across the screen. | `State` (`Began`/`Changed`/`Ended`/`Canceled`), `Position`, `Delta`, `TotalDelta`, `Velocity` | Slingshot pull, camera pan, moving puzzle pieces |
| **`Swipe`** | Fast flick of the finger. | `CardinalDirection` (Up/Down/Left/Right), `EightWayDirection` (includes diagonals), exact `AngleDegrees`, `DistancePixels`, `DistanceInches`, `VelocityPixelsPerSec` | Subway Surfers lane switch, card swipe, dodge roll |
| **`EdgeSwipe`** | A swipe that starts near the Left, Right, Top, or Bottom screen border and moves inward. | `Edge` (`Left`/`Right`/`Top`/`Bottom`) + full `Swipe` data | Slide-out inventory drawer, quick pause menu |
| **`Stroke`** | Records the drawn path/shape of your finger as a list of points. | `State`, `Points` list, `TotalLengthPixels`, `BoundingBox`, `Duration` | Fruit Ninja slicing, spell drawing, line-drawing puzzles |

### C. Multi-Finger Gestures (2 or More Fingers)

| Gesture | What It Detects | Data Provided | Common Game Examples |
| :--- | :--- | :--- | :--- |
| **`Pinch`** | Two fingers moving closer together or farther apart. | `State`, `CenterPosition`, `ScaleFactor` (frame-to-frame), `TotalScale` (since start), `DeltaDistancePixels` | Zooming in/out on a map or 3D character |
| **`Rotate`** | Two fingers twisting clockwise or counter-clockwise (safely handles the 180°/-180° wrap-around!). | `State`, `PivotPosition`, `DeltaAngleDegrees`, `TotalAngleDegrees` | Rotating buildings in a city builder, inspecting 3D objects |
| **`TwoFingerPan`** | Two fingers sliding together in the same direction. | `State`, `Centroid`, `Delta`, `TotalDelta`, `Velocity` | Panning a strategy/RTS camera while 1-finger taps select units |
| **`TwoFingerTap`** | Two fingers tapping at the same time. | `FingerCount` (2), `Centroid`, `AverageDuration` | Undo move, secondary attack, toggle tactical view |
| **`MultiFingerTap`** | 2, 3, or more fingers tapping at the same time. | `FingerCount` (2, 3, 4...), `Centroid`, `AverageDuration` | Special 3-finger ability, screenshot/pause shortcut |
| **`MultiFingerSwipe`** | 2+ fingers swiping together in the same direction. | `FingerCount`, `CardinalDirection`, `EightWayDirection`, `DistancePixels`, `VelocityPixelsPerSec` | 2-finger swipe down for menu, squad command |
| **`MultiFingerHold`** | 2+ fingers holding still together. | `State`, `FingerCount`, `Centroid`, `ElapsedTime`, `Progress01` | Co-op confirm, special two-finger charge |

---

## 5. Virtual On-Screen Controls (Joysticks, Buttons, Look Pads)

Many mobile games (shooters, platformers, RPGs) need visible buttons and thumbsticks on screen. All 5 virtual controls live in `Runtime/VirtualControls/` and share two super useful features:
1. **Multi-touch safe**: Each control locks onto its own `pointerId`. Your left thumb can move the joystick while your right thumb aims and a third finger taps Jump—they never steal input from each other.
2. **Three ways to output**:
   - **New Input System `OnScreenControl`**: Set `Control Path` (e.g., `<Gamepad>/leftStick`) and your existing `InputSystem_Actions` work automatically!
   - **ScriptableObject Channel**: Assign a `Vector2InputChannelSO` or `ButtonInputChannelSO`.
   - **C# Events**: Subscribe directly in code (`OnValueChanged`, `OnPressed`, etc.).

The 5 Virtual Controls:
1. **`VirtualJoystick`**:
   - **Fixed**: Stays in one spot.
   - **Floating**: Appears wherever your thumb touches inside its zone.
   - **DynamicFollow**: Floating, plus slides along if you drag your thumb past the outer ring.
   - Includes deadzone rescaling and optional `Hide When Released`.
2. **`VirtualDPad`**:
   - Snaps thumb position to clean **4-way** (Up/Down/Left/Right) or **8-way** (includes diagonals) directions.
3. **`VirtualButton`**:
   - Fires `OnPressed` and `OnReleased`. Includes optional **Cancel On Pointer Exit** (if you slide your finger off the button before lifting, it cancels instead of firing!).
4. **`VirtualTouchpad`**:
   - Invisible or semi-transparent panel (usually on the right half of the screen) for **FPS/TPS camera look**. Outputs smooth frame deltas with X/Y sensitivity, Invert Y, and smoothing.
5. **`VirtualAimStick`**:
   - Built for twin-stick shooters and MOBA skill-shots: drag to aim (`OnAimChanged`), drag back to the center cancel circle (`OnCancelStateChanged(true)`) to abort (`OnAimCanceled`), or release outside the center to fire (`OnAimReleased(direction)`).

---

## 6. The Built-In "Smart Rules" (Why Everything Feels Smooth)

### 1. DPI-Independent Measurements (`TouchMetrics`)
A 100-pixel swipe looks huge on an old low-resolution phone and tiny on a modern flagship phone. So this system measures distances in **physical inches** (converted using `Screen.dpi`, with a safe fallback of `160` DPI when testing in the Unity Editor). That means a `0.35 inch` swipe feels the same on **every** phone and tablet!

### 2. UI Occlusion (`EventSystemOcclusionFilter`)
When `IgnoreTouchesStartingOverUI` is enabled (on by default), any finger that starts on top of a Unity UI element (button, slider, joystick) is skipped by gameplay gestures. You never accidentally trigger a world tap or camera drag through a menu button.

### 3. Screen Zones (`TouchZone`)
You can split the screen into normalized areas (from `0.0` to `1.0`), each with its own priority and allowed gestures.
*Example*: Left half (`x: 0 to 0.5`) only allows `Drag`, while Right half (`x: 0.5 to 1.0`) only allows `Tap` and `Swipe`.

### 4. Conflict Arbitration
- **Multi-touch beats single-touch**: When 2 fingers touch the screen (e.g., to Pinch), `SuppressSingleTouchDuringMultiTouch` pauses single-finger Drag/Hold/Tap so the camera doesn't jump wildly.
- **Drag/Hold suppresses Tap**: If you start dragging or holding and then lift your finger, `SuppressTapAfterDragOrHold` makes sure it doesn't falsely fire a `Tap` at the end.
- **Optional Double-Tap Wait**: If `DelaySingleTapForDoubleTap` is turned on, a single `Tap` waits briefly (`MultiTapMaxInterval`) to see if a second tap is coming—if it does, only `DoubleTap` fires, never `Tap` + `DoubleTap`.

### 5. Zero-Garbage Pooling
`TouchTracker` recycles `TouchContact` objects and reuses internal lists every frame instead of creating new memory garbage. That prevents micro-stutters on mobile devices.

---

## 7. How to Pick ONLY the Inputs Your Game Needs

You have **three clean ways** to take only what you want:

### Option 1: C# Events + Gesture Mask (Fastest for Programmers)
Tell `MobileTouchInputManager` which gestures to turn on, and subscribe only to those events:

```csharp
using ModularInput;
using UnityEngine;

public class EndlessRunnerInput : MonoBehaviour
{
    [SerializeField] private MobileTouchInputManager touchManager;

    private void OnEnable()
    {
        // Only Tap and Swipe run; all other 15+ recognizers sleep at zero cost!
        touchManager.SetEnabledGestures(TouchGestureType.Tap | TouchGestureType.Swipe);

        touchManager.Dispatcher.OnTap += HandleTap;
        touchManager.Dispatcher.OnSwipe += HandleSwipe;
    }

    private void OnDisable()
    {
        if (touchManager == null || touchManager.Dispatcher == null) return;
        touchManager.Dispatcher.OnTap -= HandleTap;
        touchManager.Dispatcher.OnSwipe -= HandleSwipe;
    }

    private void HandleTap(TapGestureData tap)
    {
        Debug.Log("Jump!");
    }

    private void HandleSwipe(SwipeGestureData swipe)
    {
        if (swipe.CardinalDirection == CardinalDirection.Left)
            Debug.Log("Move Left!");
        else if (swipe.CardinalDirection == CardinalDirection.Right)
            Debug.Log("Move Right!");
    }
}
```

### Option 2: ScriptableObject Channels (Best for Designers & Decoupled Prefabs)
1. Right-click in the Project window > **Create > Modular Input > Channels > ...** and create ONLY the channels your game needs (e.g., `SwipeChannel` and `PinchChannel`).
2. Create a **Touch Input Channel Set** (**Create > Modular Input > Touch Input Channel Set**), drag those channel assets into the matching slots, and assign the Channel Set to `MobileTouchInputManager`.
3. Check **Derive Mask From Channel Set** on `MobileTouchInputManager`—it automatically disables every gesture you didn't plug in!
4. Any prefab or script just holds a reference to `SwipeInputChannelSO` and listens to `OnRaised`.

### Option 3: Virtual Controls + New Input System Actions
Drop `VirtualJoystick`, `VirtualTouchpad`, or `VirtualButton` onto a Canvas. If your player script already reads Unity's `InputSystem_Actions`, the virtual controls feed `<Gamepad>/leftStick`, `<Gamepad>/rightStick`, and `<Gamepad>/buttonSouth` out of the box.

### Quick Cheat Sheet by Game Genre

| Game Genre | Recommended Inputs to Enable |
| :--- | :--- |
| **Endless Runner** (Subway Surfers) | `Tap` + `Swipe` |
| **Match-3 / Card Game** | `Tap` + `Drag` + `Swipe` |
| **RTS / City Builder / Map** | `Tap` + `DoubleTap` + `Drag` + `Pinch` + `Rotate` + `TwoFingerPan` |
| **Action RPG / Twin-Stick Shooter** | `VirtualJoystick` + `VirtualAimStick` + `VirtualButton` |
| **FPS / 3rd-Person Shooter** | `VirtualJoystick` (left) + `VirtualTouchpad` (right) + `VirtualButton` (fire/jump) |
| **Drawing / Slicing Game** | `Stroke` (or `Drag`) |
| **Rhythm / Fighting Game** | `TouchDownUp` + `Hold` + `Swipe` |

---

## 8. Every Setting in `TouchInputConfig` Explained

Create one via **Tools > Modular Input > Create Touch Input Config**. All distances are in **inches** and times are in **seconds**:

| Group | Setting | Default | What It Controls (Plain English) |
| :--- | :--- | :--- | :--- |
| **Selection** | `EnabledGestures` | `All` | Checkboxes for which gestures are active. |
| **Platform & UI** | `EnableTouchSimulationInEditor` | `true` | Lets your mouse act like 1 finger inside the Unity Editor. |
| | `IgnoreTouchesStartingOverUI` | `true` | Stops gestures when touching a UI button/slider. |
| | `FallbackDpi` | `160` | Assumed DPI if the Editor/device doesn't report one. |
| **Conflicts** | `SuppressSingleTouchDuringMultiTouch` | `true` | Pauses 1-finger gestures when 2+ fingers are on screen. |
| | `SuppressTapAfterDragOrHold` | `true` | Prevents accidental Tap after dragging or holding. |
| **Tap & Multi-Tap** | `TapMaxDuration` | `0.25s` | Max time a finger can be down and still count as a Tap. |
| | `TapMaxMovementInches` | `0.12"` | How far a finger can wiggle during a Tap before failing. |
| | `MultiTapMaxInterval` | `0.30s` | Max gap between taps to count as Double/Triple Tap. |
| | `MultiTapMaxDistanceInches` | `0.25"` | How close the 2nd tap must be to the 1st tap. |
| | `DelaySingleTapForDoubleTap` | `false` | If `true`, single Tap waits `0.30s` to confirm no Double Tap follows. |
| | `MaxMultiTapCount` | `3` | Highest N-tap count tracked before resetting. |
| **Hold** | `HoldMinDuration` | `0.45s` | How long to hold still before `OnHoldPerformed` fires. |
| | `HoldMaxMovementInches` | `0.12"` | Allowed finger wiggle while holding. |
| | `HoldRepeatInterval` | `0s` | `0` = fire once; `> 0` = keep firing every X seconds while held. |
| **Tap & Drag** | `TapAndDragMaxGap` | `0.30s` | Max pause between the first tap and pressing down to drag. |
| | `TapAndDragMaxTapDistanceInches` | `0.25"` | How close the second press must be to the tap. |
| **Drag** | `DragMinDistanceInches` | `0.08"` | Minimum finger movement before Drag begins. |
| | `CancelDragOnMultiTouch` | `true` | Cancels active 1-finger Drag if a 2nd finger touches down. |
| **Swipe** | `SwipeMinDistanceInches` | `0.35"` | Minimum distance for a flick to count as a Swipe. |
| | `SwipeMaxDuration` | `0.45s` | Must finish within this time (otherwise it's just a slow Drag). |
| | `SwipeMinVelocityInchesPerSec` | `1.5"/s` | Minimum finger speed required. |
| **Edge Swipe** | `EdgeMarginInches` | `0.25"` | How close to the screen border the touch must start. |
| | `EdgeSwipeMinDistanceInches` | `0.35"` | Minimum inward distance to trigger `EdgeSwipe`. |
| **Stroke** | `StrokeMinSampleDistanceInches` | `0.05"` | Spacing between saved drawing points. |
| | `StrokeMaxPoints` | `256` | Max points recorded per stroke. |
| **Pinch** | `PinchActivationThresholdInches` | `0.08"` | How much the distance between 2 fingers must change to start Pinch. |
| | `PinchMinDistanceDeltaInches` | `0.01"` | Minimum change per frame to fire `Changed` updates. |
| **Rotate** | `RotateActivationThresholdDegrees` | `5°` | How many degrees 2 fingers must twist to start Rotate. |
| | `RotateMinDeltaDegrees` | `0.2°` | Minimum angle change per frame to fire updates. |
| **2-Finger Pan** | `TwoFingerPanMinDistanceInches` | `0.08"` | Minimum parallel movement to start Two-Finger Pan. |
| | `TwoFingerPanMaxDivergenceAngle` | `60°` | Max angle difference between the two fingers' directions. |
| **Multi-Tap** | `MultiFingerTapMaxSyncSkew` | `0.12s` | Max time gap allowed between fingers touching down together. |
| | `MultiFingerTapMaxDuration` | `0.30s` | Max hold time for a multi-finger tap. |
| | `MultiFingerTapMaxMovementInches` | `0.15"` | Max wiggle allowed per finger. |
| **Multi-Swipe** | `MultiFingerSwipeMaxSyncSkew` | `0.15s` | Max time gap between fingers starting the swipe. |
| | `MultiFingerSwipeMinDistanceInches` | `0.35"` | Minimum distance of the group's center point. |
| | `MultiFingerSwipeMaxDuration` | `0.50s` | Max time for the multi-finger swipe. |
| | `MultiFingerSwipeMaxAngleSpread` | `55°` | Fingers must swipe in roughly the same direction. |
| **Multi-Hold** | `MultiFingerHoldMinDuration` | `0.45s` | How long 2+ fingers must hold still together. |
| | `MultiFingerHoldMaxMovementInches` | `0.15"` | Max wiggle allowed per finger. |
| | `MultiFingerHoldMaxSyncSkew` | `0.15s` | Max time gap between fingers landing together. |

---

## 9. How to Set Up & Test on Mobile (Editor, Android, iOS)

### Quick Scene Setup
1. Open `Assets/Scenes/Mobile Inputs.unity`.
2. In Unity's top menu, click **Tools > Modular Input > Add Mobile Touch Input Manager to Scene**.
3. For live on-screen feedback, add **Touch Debug Overlay** (`ModularInput/Debug/Touch Debug Overlay`) onto the manager GameObject.
4. *(If using Virtual Controls)* Create a **UI > Canvas**, ensure its `EventSystem` uses **`InputSystemUIInputModule`** (not `StandaloneInputModule`), and attach `VirtualJoystick`, `VirtualButton`, or `VirtualTouchpad` to UI Images.

### Testing in the Editor (1 Finger)
- Switch the Game window's top-left dropdown from **Game** to **Simulator** to preview phone resolutions and DPI.
- Press **Play** and click/drag with your mouse—`TouchSimulation` lets you test all single-finger gestures immediately.

### Testing Multi-Touch on Android
1. On your Android phone, enable **Developer Options** and **USB Debugging**, then plug it into your PC and accept the USB debugging prompt.
2. In Unity, open **File > Build Profiles**, select **Android**, and click **Switch Platform**.
3. Make sure `Assets/Scenes/Mobile Inputs.unity` is checked in **Scene List**.
4. Check **Development Build**, choose your phone in **Run Device**, and click **Build And Run**.
5. On the phone, watch the top-left `TouchDebugOverlay` verify 1-finger, 2-finger, and 3-finger gestures in real time!

### Testing on iOS
- On a Mac with Xcode installed: switch Build Profile to **iOS**, set your Bundle Identifier in **Project Settings > Player > iOS**, click **Build**, then open the generated `.xcodeproj` in Xcode to deploy to your iPhone/iPad.

---

## 10. How the Automated Tests Work

Even without a phone plugged in, you can verify the entire gesture engine in less than a second using Unity's **Test Runner** (**Window > General > Test Runner > EditMode**):

- **`SingleFingerGestureTests.cs` (9 tests)**: Simulates exact finger timings and coordinates to verify `Tap`, `DoubleTap` (with delayed single-tap suppression), `MultiTap` (3-tap), `Hold` (Started/Progress/Performed), `Drag`, `Swipe` (8-way), `EdgeSwipe`, `TapAndDrag`, and `Stroke`.
- **`MultiFingerGestureTests.cs` (6 tests)**: Simulates 2 and 3 fingers to verify `Pinch`, `Rotate` (including crossing 180°/-180°), `TwoFingerPan`, `MultiFingerTap` (3-finger), `MultiFingerSwipe`, and `MultiFingerHold`.
- **`IsolationAndConflictTests.cs` (5 tests)**: Verifies selective gesture masks, UI occlusion blocking, `TouchZone` screen-half filtering, Drag suppressing Tap, and `TouchInputChannelSetSO` routing.
- **`EnhancedTouchIntegrationTests.cs` (1 test)**: Creates a real New Input System `Touchscreen` device in memory and drives `EnhancedTouchSource` -> `TouchInputPipeline` end-to-end for Tap and Pinch.

**All 21 tests pass cleanly** with zero console errors.

---

## 11. Future Phase 2: Adding Keyboard, Mouse & Game Controller

When you are ready to add **Keyboard, Mouse, and Gamepad**, you will **not** need to rewrite this touch system:
- `IInputDeviceSource` (`Runtime/Core/InputContracts.cs`) defines a standard plug-in contract for any input device (`Touch`, `KeyboardMouse`, `Gamepad`).
- `UnifiedInputHub` (`Runtime/Integration/UnifiedInputHub.cs`) implements `IGameplayInputReader` (`Move`, `Look`, `ZoomDelta`, `RotateDeltaDegrees`, `PrimaryActionTriggered`, `SecondaryActionTriggered`) and tracks `ActiveDeviceKind` automatically.
- `TouchInputDeviceAdapter` already plugs Touch into `UnifiedInputHub`.
- In Phase 2, we simply add `KeyboardMouseDeviceAdapter` and `GamepadDeviceAdapter` reading from `Assets/InputSystem_Actions.inputactions` and plug them into `UnifiedInputHub`!

---

## 12. Plain-English Glossary of Terms & Design Patterns

- **New Input System (`UnityEngine.InputSystem`)**: Unity's modern, event-driven input library that supports touchscreens, mice, keyboards, and controllers cleanly (replacing the old `UnityEngine.Input` class).
- **EnhancedTouch**: A part of Unity's New Input System that keeps reliable history for every finger on screen so fast taps are never dropped between frames.
- **Strategy Pattern (`IGestureRecognizer`)**: Instead of one giant `if/else` script for every gesture, each gesture is its own small, independent "specialist" file. Easy to add, remove, or fix one without breaking others.
- **Adapter Pattern (`ITouchSource` / `EnhancedTouchSource`)**: A "plug converter" between Unity's hardware API and our gesture math. This lets us plug in fake test fingers during automated testing without changing any gesture code.
- **Facade Pattern (`MobileTouchInputManager` / `TouchInputPipeline`)**: A clean front desk. Instead of dealing with 15 separate classes, your game just talks to one manager.
- **Observer / Event Channel (`TouchGestureDispatcher` & `InputChannelSO<T>`)**: Like subscribing to a YouTube channel—your game scripts only get notified when the specific gesture they subscribed to happens.
- **State Machine**: Each gesture moves cleanly through clear stages (`Idle` -> `Possible` -> `Began` -> `Changed` -> `Ended` or `Canceled`), preventing half-finished or stuck gestures.
- **Object Pooling**: Reusing existing `TouchContact` and `StrokeSession` objects instead of creating and throwing away memory every frame, keeping mobile framerates smooth.
- **DPI (Dots Per Inch)**: How densely packed pixels are on a screen. Using physical inches instead of raw pixels ensures a swipe feels identical on small phones, large phones, and tablets.
- **UI Occlusion**: Blocking world/gameplay touch inputs when a finger starts on top of a UI button or joystick.

