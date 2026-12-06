# Complete Project Overview & Step-by-Step Setup Guide (For Beginners)

This document explains **what this project is, why it exists, how it works, its pros & cons**, and then walks you through **every single setup**—click by click, from scratch—so you can configure gestures, channels, virtual joysticks/buttons, screen zones, Editor simulation, Android/iOS builds, and automated tests without guessing anything.

---

## Table of Contents

- [About the Project](#about-the-project)
  - [What Is This Project?](#what-is-this-project)
  - [What Is the Purpose?](#what-is-the-purpose)
  - [How Does It Work? (Plain-English Walkthrough)](#how-does-it-work-plain-english-walkthrough)
  - [Advantages (Pros)](#advantages-pros)
  - [Disadvantages & Trade-Offs (Cons)](#disadvantages--trade-offs-cons)
- [Setup 1: Verify Unity Project Settings (Do This Once)](#setup-1-verify-unity-project-settings-do-this-once)
- [Setup 2: Core Scene Setup (Manager, Config & Debug Overlay)](#setup-2-core-scene-setup-manager-config--debug-overlay)
- [Setup 3: Using Gestures in Your Own Game Script (C# Events)](#setup-3-using-gestures-in-your-own-game-script-c-events)
- [Setup 4: Using ScriptableObject Channels (Zero-Coupling Inspector Setup)](#setup-4-using-scriptableobject-channels-zero-coupling-inspector-setup)
- [Setup 5: Setting Up Virtual On-Screen Controls (UI Canvas)](#setup-5-setting-up-virtual-on-screen-controls-ui-canvas)
  - [5A. Create the UI Canvas & Fix the EventSystem (Crucial!)](#5a-create-the-ui-canvas--fix-the-eventsystem-crucial)
  - [5B. Virtual Joystick (Fixed, Floating, or Dynamic)](#5b-virtual-joystick-fixed-floating-or-dynamic)
  - [5C. Virtual D-Pad (4-Way or 8-Way)](#5c-virtual-d-pad-4-way-or-8-way)
  - [5D. Virtual Button (Jump / Attack / Interact)](#5d-virtual-button-jump--attack--interact)
  - [5E. Virtual Touchpad (Right-Half Camera Look Zone)](#5e-virtual-touchpad-right-half-camera-look-zone)
  - [5F. Virtual Aim Stick (Twin-Stick / MOBA Skill-Shot)](#5f-virtual-aim-stick-twin-stick--moba-skill-shot)
- [Setup 6: Splitting the Screen Into Touch Zones](#setup-6-splitting-the-screen-into-touch-zones)
- [Setup 7: Testing Touch Inside the Unity Editor](#setup-7-testing-touch-inside-the-unity-editor)
- [Setup 8: Building & Testing on an Android Phone](#setup-8-building--testing-on-an-android-phone)
- [Setup 9: Building & Testing on an iPhone / iPad (iOS)](#setup-9-building--testing-on-an-iphone--ipad-ios)
- [Setup 10: Running the 21 Automated Tests](#setup-10-running-the-21-automated-tests)
- [Troubleshooting Checklist (Common Mistakes & Quick Fixes)](#troubleshooting-checklist-common-mistakes--quick-fixes)

---

## About the Project

### What Is This Project?

This project is a **complete, reusable Mobile Touch Input System** for Unity (built on Unity `6000.3.6f1` and **Unity's New Input System** `1.18.0`, stored inside `Assets/ModularInput/`).

Instead of writing custom touch code from scratch for every game, this package gives you:
- **All common mobile touch gestures** out of the box (raw touch down/move/up, `Tap`, `DoubleTap`, `MultiTap`, `Hold`, `TapAndDrag`, `Drag`, `Swipe`, `EdgeSwipe`, `Stroke` drawing, `Pinch` zoom, `Rotate` twist, `TwoFingerPan`, `TwoFingerTap`, `MultiFingerTap`, `MultiFingerSwipe`, `MultiFingerHold`).
- **5 multi-touch-safe Virtual On-Screen Controls** (`VirtualJoystick`, `VirtualDPad`, `VirtualButton`, `VirtualTouchpad`, `VirtualAimStick`).
- **Screen Zones (`TouchZone`)**, **UI protection** (so UI buttons don't trigger world taps), **ScriptableObject Channels**, and a **multi-device hub** ready to add Keyboard, Mouse, and Game Controller in Phase 2.

*(For a full catalog of every gesture and file in the project, see [GUIDE_A_TO_Z.md](GUIDE_A_TO_Z.md).)*

---

### What Is the Purpose?

The main goal is **"Build once, pick only what you need for any future game"**:
1. **Reusable Toolbox**: You build and test touch input once, then reuse `Assets/ModularInput/` across endless runners, puzzle games, RTS/city-builders, drawing games, and action shooters.
2. **Take Only What You Need**: If your game only needs `Tap` and `Swipe`, you turn on only those two—all other gesture recognizers stay asleep and consume zero CPU.
3. **Consistent Feel Across Devices**: Using physical **inches** instead of raw pixels ensures a swipe or drag feels the same on a small budget phone, a high-DPI flagship phone, and a tablet.
4. **Future-Proof for PC & Console**: Designed around clean interfaces so Keyboard, Mouse, and Gamepad support can plug in later without rewriting your game's scripts.

---

### How Does It Work? (Plain-English Walkthrough)

Every frame while your game runs, a finger touching the screen passes through a 6-step pipeline:

1. **Read Hardware (`EnhancedTouchSource`)**: Listens to Unity's New Input System (`EnhancedTouch`) so even very quick taps are captured accurately. (In the Unity Editor, `TouchSimulation` lets your mouse act as 1 finger.)
2. **Check UI (`EventSystemOcclusionFilter`)**: Checks whether the finger started on top of a UI button, slider, or joystick. If yes, background gameplay gestures ignore that finger.
3. **Track Fingers (`TouchTracker` & `TouchContact`)**: Gives each finger a unique ID and follows where it started, how far it moved, and how fast it's moving—recycling memory so there are no frame stutters.
4. **Apply Screen Zones (`TouchZone`)**: Checks if the finger landed in a restricted zone (for example, Left Half = Drag only, Right Half = Tap & Swipe only).
5. **Run Active Recognizers (`GestureRecognizerRegistry`)**: Only the gesture "specialists" (`IGestureRecognizer`) you enabled inspect the finger data and resolve conflicts (e.g., dragging cancels tap; 2-finger pinch pauses 1-finger drag).
6. **Notify Your Game (`TouchGestureDispatcher` / Channels / Virtual Controls)**: Fires clean events or drives New Input System actions (`OnScreenControl`) so your Player, Camera, or UI scripts react immediately.

---

### Advantages (Pros)

- **Pay Only for What You Use**: Unchecked gestures in `TouchGestureType` do not run at all—no wasted performance.
- **No Spaghetti Code**: Input detection is completely separated from your Player/Camera/UI logic (easy to read, debug, and maintain).
- **Works Across All Phone Sizes**: Thresholds are measured in DPI-independent **inches** (`TouchMetrics`), not raw pixels.
- **Built-In Conflict & UI Protection**: Tapping a Pause button won't shoot your gun; dragging a camera won't accidentally fire a Tap; twisting 2 fingers won't break at 180°.
- **Multi-Touch Safe Virtual Controls**: Each on-screen joystick/button locks onto its own finger ID (`pointerId`), so left thumb + right thumb + action button work simultaneously.
- **Zero-Allocation Hot Path**: Pools `TouchContact` and `Stroke` objects to avoid Garbage Collection lag spikes on mobile devices.
- **3 Flexible Ways to Connect**: Subscribe via C# events, wire via ScriptableObject Channels in the Inspector, or feed `InputSystem_Actions` via `OnScreenControl`.
- **Verified by 21 Automated Tests**: You can test single-finger, multi-finger, UI blocking, and real `Touchscreen` integration inside Unity in under a second.
- **Ready for Phase 2**: `UnifiedInputHub` (`IInputDeviceSource`) is already in place for adding Keyboard, Mouse, and Gamepad next.

---

### Disadvantages & Trade-Offs (Cons)

- **More Initial Setup Than a One-Liner**: If you only want a tiny 10-minute prototype with a single screen tap, adding a Manager, Config, or Channels takes a few extra clicks compared to writing a single `if` check.
- **Requires Unity's New Input System**: Built specifically for `com.unity.inputsystem` (`activeInputHandler` set to New or Both). Legacy `UnityEngine.Input` and old `StandaloneInputModule` UI components will not work with it.
- **Multi-Finger Gestures Need a Real Screen (or Automated Tests) to Test**: Because a PC mouse only has one cursor, Editor mouse simulation can test all 1-finger gestures, while 2+ finger gestures (`Pinch`, `Rotate`, `TwoFingerPan`, `MultiFingerTap`) require building to a phone/tablet (or running the included automated tests).
- **Virtual Controls Target uGUI (`Canvas`)**: `VirtualJoystick`, `VirtualButton`, `VirtualDPad`, `VirtualTouchpad`, and `VirtualAimStick` are built for Unity's uGUI `Canvas` + `EventSystem` (not UI Toolkit `UIDocument`).
- **Threshold Tuning Per Game Genre**: Default inch/time values in `TouchInputConfig` work well generally, but fast-paced games (e.g., rhythm vs. strategy) may still need minor Inspector tuning for ideal game feel.

---

## Setup 1: Verify Unity Project Settings (Do This Once)

Before adding anything to a scene, confirm these 3 project settings:

1. **Check Active Input Handling**:
   - In Unity's top menu, click **Edit > Project Settings...**.
   - In the left sidebar, click **Player**.
   - Expand **Other Settings** and scroll down to **Configuration**.
   - Check **Active Input Handling**: it should be **Input System Package (New)** (or **Both** if you have legacy plugins). *In this project it is already set to Input System Package (New).*
2. **Check Input System Package Is Installed**:
   - Click **Window > Package Management > Package Manager**.
   - Change the top-left filter to **In Project** and confirm **Input System** (`1.18.0`) is listed.
3. **Check Your Scene Is in Build Settings**:
   - Click **File > Build Profiles**.
   - Look under **Scene List** and confirm your scene (e.g., `Assets/Scenes/Mobile Inputs.unity`) is listed and checked.

---

## Setup 2: Core Scene Setup (Manager, Config & Debug Overlay)

Every scene that uses mobile touch gestures needs a `MobileTouchInputManager`.

### Step 2.1 — Create a Config Asset (So You Can Tune Settings)
1. In the **Project** window, open (or create) a folder like `Assets/Settings/` or `Assets/Input/`.
2. In Unity's top menu, click **Tools > Modular Input > Create Touch Input Config**.
3. Name the new file `TouchInputConfig` and press **Enter**.
4. Click on `TouchInputConfig` in the Project window to view it in the **Inspector**:
   - **Enabled Gestures**: Leave as **Everything** (`All`) while testing, or uncheck everything and tick **only** the gestures your game uses (for example, only `Tap` and `Swipe`).
   - **Enable Touch Simulation In Editor**: Keep **checked** so your mouse acts as a finger when pressing Play in Unity.
   - **Ignore Touches Starting Over UI**: Keep **checked** so pressing UI buttons does not accidentally trigger world taps or drags.

### Step 2.2 — Add the Manager to Your Scene
1. Open your scene (for example, `Assets/Scenes/Mobile Inputs.unity`).
2. In Unity's top menu, click **Tools > Modular Input > Add Mobile Touch Input Manager to Scene**.
   - This creates a GameObject named `MobileTouchInputManager` in the Hierarchy.
3. Select `MobileTouchInputManager` and look at the **Inspector**:
   - **Config**: Drag your `TouchInputConfig` asset from the Project window into this slot. *(If you leave it empty, it still works using built-in defaults, though you won't be able to edit settings in the Inspector.)*
   - **Dont Destroy On Load**: Check this **only** if you want the same touch manager to survive when loading between scenes (e.g., from Main Menu to Level 1).

### Step 2.3 — Add the Live Debug Overlay (For Testing)
1. With `MobileTouchInputManager` still selected, click **Add Component** at the bottom of the Inspector.
2. Type `Touch Debug Overlay` and click **Touch Debug Overlay**.
3. Leave **Show Overlay** checked while testing. *(When you are ready to ship your final game, simply uncheck **Show Overlay** or remove this component.)*

---

## Setup 3: Using Gestures in Your Own Game Script (C# Events)

Use this method if you want a script (like `PlayerController` or `CameraController`) to react directly to gestures.

### Step 3.1 — Create a Script
1. In the **Project** window, right-click > **Create > Scripting > Empty C# Script** (or **MonoBehaviour Script**).
2. Name it `MyTouchPlayer`.
3. Double-click it to open it, replace its contents with the example below, and save:

```csharp
using ModularInput;
using UnityEngine;

public class MyTouchPlayer : MonoBehaviour
{
    [Header("Drag MobileTouchInputManager Here")]
    [SerializeField] private MobileTouchInputManager m_TouchManager;

    private void OnEnable()
    {
        if (m_TouchManager == null)
            m_TouchManager = MobileTouchInputManager.Instance;

        if (m_TouchManager == null) return;

        // Pick ONLY the gestures this game needs:
        m_TouchManager.SetEnabledGestures(TouchGestureType.Tap | TouchGestureType.Swipe | TouchGestureType.Pinch);

        // Subscribe ONLY to those events:
        m_TouchManager.Dispatcher.OnTap += OnTap;
        m_TouchManager.Dispatcher.OnSwipe += OnSwipe;
        m_TouchManager.Dispatcher.OnPinch += OnPinch;
    }

    private void OnDisable()
    {
        if (m_TouchManager == null || m_TouchManager.Dispatcher == null) return;

        m_TouchManager.Dispatcher.OnTap -= OnTap;
        m_TouchManager.Dispatcher.OnSwipe -= OnSwipe;
        m_TouchManager.Dispatcher.OnPinch -= OnPinch;
    }

    private void OnTap(TapGestureData tap)
    {
        Debug.Log($"Player jumped! Tapped at {tap.Position}");
    }

    private void OnSwipe(SwipeGestureData swipe)
    {
        Debug.Log($"Swiped {swipe.CardinalDirection} at speed {swipe.VelocityPixelsPerSec:F0}");
    }

    private void OnPinch(PinchGestureData pinch)
    {
        if (pinch.State == GestureState.Changed)
            Debug.Log($"Zoom scale factor: {pinch.ScaleFactor:F3}");
    }
}
```

### Step 3.2 — Attach It in the Scene
1. Select your Player (or create an empty GameObject named `Player`) in the Hierarchy.
2. Click **Add Component > MyTouchPlayer**.
3. Drag `MobileTouchInputManager` from the Hierarchy into the **Touch Manager** slot on `MyTouchPlayer`.
4. Press **Play** and click/swipe in the Game view—you'll see your messages in the **Console** window!

---

## Setup 4: Using ScriptableObject Channels (Zero-Coupling Inspector Setup)

Use this method if you want prefabs (like Enemies, Doors, UI Popups, or Camera) to listen to gestures **without** dragging scene objects around or tightly coupling scripts.

### Step 4.1 — Create Only the Channel Assets You Need
1. In the **Project** window, create a folder named `Assets/InputChannels`.
2. Right-click inside `Assets/InputChannels` > **Create > Modular Input > Channels**.
3. Pick **only** the gesture channels your game uses. For example, for a puzzle game:
   - Click **Tap Channel** -> name it `TapChannel`.
   - Click **Swipe Channel** -> name it `SwipeChannel`.

### Step 4.2 — Bundle Them Into a Channel Set
1. Right-click inside `Assets/InputChannels` > **Create > Modular Input > Touch Input Channel Set**.
2. Name it `PuzzleGameChannelSet`.
3. Click `PuzzleGameChannelSet` in the Project window.
4. Drag `TapChannel` into the **Tap** slot, and drag `SwipeChannel` into the **Swipe** slot. Leave all other slots empty (`None`).

### Step 4.3 — Connect the Channel Set to the Manager
1. Click `MobileTouchInputManager` in the **Hierarchy**.
2. Drag `PuzzleGameChannelSet` into the **Channel Set** slot.
3. Check **Derive Mask From Channel Set**.
   - *Result*: The manager automatically turns on **only** `Tap` and `Swipe`, and turns off all unused gestures!

### Step 4.4 — Listen to a Channel in Any Script or Prefab
```csharp
using ModularInput;
using UnityEngine;

public class SwipeListenerExample : MonoBehaviour
{
    [SerializeField] private SwipeInputChannelSO m_SwipeChannel;

    private void OnEnable()
    {
        if (m_SwipeChannel != null)
            m_SwipeChannel.OnRaised += HandleSwipe;
    }

    private void OnDisable()
    {
        if (m_SwipeChannel != null)
            m_SwipeChannel.OnRaised -= HandleSwipe;
    }

    private void HandleSwipe(SwipeGestureData swipe)
    {
        Debug.Log($"Channel heard a {swipe.CardinalDirection} swipe!");
    }
}
```
Drag `SwipeChannel` from your Project folder into **Swipe Channel** on any prefab—no scene references needed!

---

## Setup 5: Setting Up Virtual On-Screen Controls (UI Canvas)

Follow these steps if your game uses visible thumbsticks, D-pads, aim sticks, or action buttons.

### 5A. Create the UI Canvas & Fix the EventSystem (Crucial!)

1. In the **Hierarchy**, right-click empty space > **UI > Canvas**.
   - Unity automatically creates two objects: **Canvas** and **EventSystem**.
2. **Fix the EventSystem (Very Important!)**:
   - Click **EventSystem** in the Hierarchy.
   - Look at the Inspector. If you see **Standalone Input Module** with a button saying **"Replace with InputSystemUIInputModule"**, **click that button immediately!**
   - *(Why? Because this project uses the New Input System, and the old `StandaloneInputModule` will not respond to clicks or touches.)*
   - If you don't see the button, click **Add Component > Input System UI Input Module**, and remove any `StandaloneInputModule`.
3. **Configure the Canvas for Mobile Screens**:
   - Click **Canvas** in the Hierarchy.
   - In **Canvas Scaler**:
     - Set **UI Scale Mode** to **Scale With Screen Size**.
     - Set **Reference Resolution** to `1080` x `1920` (for portrait) or `1920` x `1080` (for landscape).
     - Set **Match** slider to `0.5`.

---

### 5B. Virtual Joystick (Fixed, Floating, or Dynamic)

A Virtual Joystick needs 3 nested UI pieces: a **Touch Zone** (where your thumb can land), a **Background Ring**, and a **Handle Knob**.

1. **Create the Touch Zone**:
   - Right-click **Canvas** > **UI > Image**. Rename it `LeftJoystickZone`.
   - Position it on the left side of the screen (e.g., Anchor to **Bottom-Left** or stretch across the left half: Width `540`, Height `600`).
   - In its **Image** component, click **Color** and set **A (Alpha)** to `0` (completely invisible) — OR `30` while testing so you can see the box.
   - Make sure **Raycast Target** is **checked**!
2. **Create the Outer Ring**:
   - Right-click `LeftJoystickZone` > **UI > Image**. Rename it `JoystickBackground`.
   - Set Width = `200`, Height = `200`.
   - Give it a circle sprite (e.g., Unity's built-in `Knob` or `UISprite`) and set its Alpha to `120` so it looks semi-transparent.
   - **Uncheck** `Raycast Target` on `JoystickBackground` (so only the zone catches clicks).
3. **Create the Inner Thumb Knob**:
   - Right-click `JoystickBackground` > **UI > Image**. Rename it `JoystickHandle`.
   - Set Width = `90`, Height = `90`.
   - Give it a circle sprite, **uncheck** `Raycast Target`.
4. **Add & Wire the `VirtualJoystick` Component**:
   - Select `LeftJoystickZone` in the Hierarchy.
   - Click **Add Component > Modular Input > Virtual Controls > Virtual Joystick**.
   - Configure the Inspector:
     - **Control Path**: `<Gamepad>/leftStick` *(leaves it working with Unity's standard `Move` action! Leave blank if you only want C# events or SO Channels).*
     - **Output Channel**: *(Optional)* Drag a `Vector2Channel` asset here if using ScriptableObject channels.
     - **Mode**:
       - `Fixed`: Ring stays locked in place.
       - `Floating`: Ring jumps to wherever your thumb first touches inside `LeftJoystickZone`.
       - `DynamicFollow`: Floating, plus the ring slides along if you drag far past the edge.
     - **Movement Range**: `75` (how far in UI units the knob can travel from center).
     - **Deadzone**: `0.1` (ignores tiny accidental thumb jitter).
     - **Hide When Released**: Check if you want the ring hidden until the player touches the screen.
     - **Background**: Drag `JoystickBackground` here.
     - **Handle**: Drag `JoystickHandle` here.

---

### 5C. Virtual D-Pad (4-Way or 8-Way)

1. Right-click **Canvas** > **UI > Image**. Rename it `DPad`.
2. Set Width = `220`, Height = `220`, position at bottom-left, keep **Raycast Target** checked.
3. Click **Add Component > Modular Input > Virtual Controls > Virtual D-Pad**.
4. In the Inspector:
   - **Control Path**: `<Gamepad>/dpad` (optional).
   - **Allow Diagonals**: Checked = 8-way (Up, UpRight, Right, etc.); Unchecked = strict 4-way (Up, Down, Left, Right).
   - **Deadzone Normalized**: `0.2` (touching the dead center does nothing until you slide toward an edge).

---

### 5D. Virtual Button (Jump / Attack / Interact)

1. Right-click **Canvas** > **UI > Image**. Rename it `JumpButton`.
2. Set Width = `140`, Height = `140`, position at bottom-right, keep **Raycast Target** checked.
   - *(Optional)* Add a TextMeshPro child object saying `"JUMP"`; uncheck `Raycast Target` on the text.
3. Click **Add Component > Modular Input > Virtual Controls > Virtual Button**.
4. In the Inspector:
   - **Control Path**: `<Gamepad>/buttonSouth` (or `<Gamepad>/buttonWest` for Attack, etc.).
   - **Output Channel**: *(Optional)* Drag a `ButtonChannel` asset here.
   - **Cancel On Pointer Exit**:
     - Unchecked = normal button (stays pressed even if thumb wiggles slightly off edge).
     - Checked = sliding your finger off the button cancels it without triggering `OnReleased`.

---

### 5E. Virtual Touchpad (Right-Half Camera Look Zone)

Ideal for FPS or 3rd-person games where dragging on the right half of the screen rotates the camera.

1. Right-click **Canvas** > **UI > Image**. Rename it `CameraLookZone`.
2. Stretch it across the **right half** of the screen (e.g., Anchor Min `X=0.5, Y=0`, Anchor Max `X=1, Y=1`, Left/Right/Top/Bottom offsets = `0`).
3. Make sure this panel is **above** buttons in the Hierarchy (higher up in the Canvas list) so `JumpButton` sits *in front* of `CameraLookZone` and still receives button taps!
4. Set its Image **Color Alpha** to `0` (invisible) and keep **Raycast Target** checked.
5. Click **Add Component > Modular Input > Virtual Controls > Virtual Touchpad**.
6. In the Inspector:
   - **Control Path**: `<Gamepad>/rightStick` (optional).
   - **Sensitivity**: `X = 0.15`, `Y = 0.15` (raise or lower to make camera turning faster or slower).
   - **Invert Y**: Check if you want dragging up to look down.
   - **Smoothing**: `0` for raw instant response, or `0.2`–`0.4` for smoother camera movement.

---

### 5F. Virtual Aim Stick (Twin-Stick / MOBA Skill-Shot)

1. Follow the same 3-piece UI hierarchy as `VirtualJoystick` (Zone Image + Ring Background + Handle Knob).
2. On the Zone Image, click **Add Component > Modular Input > Virtual Controls > Virtual Aim Stick**.
3. Set **Max Radius** (`90`), **Cancel Radius Normalized** (`0.18` — dragging back inside the inner 18% circle puts it in Cancel state), and drag the Knob into **Handle**.
4. In your weapon/ability script, subscribe to:
   - `aimStick.OnAimChanged` -> rotate your aiming arrow/reticle.
   - `aimStick.OnCancelStateChanged` -> turn aiming arrow red when `true` ("Release to Cancel").
   - `aimStick.OnAimReleased` -> fire projectile in `aimVector` direction!
   - `aimStick.OnAimCanceled` -> abort ability cleanly.

---

## Setup 6: Splitting the Screen Into Touch Zones

If you want **gestures** (not UI controls) to behave differently on the left side vs. the right side of the screen:

1. Select `MobileTouchInputManager` in the **Hierarchy**.
2. Expand **Zones** in the Inspector and click **`+`** twice to add 2 zones.
3. **Zone 0 (Left Half)**:
   - **Zone Id**: `LeftHalf`
   - **Normalized Rect**: `X = 0`, `Y = 0`, `W = 0.5`, `H = 1` *(left 50% of screen, full height)*
   - **Priority**: `1`
   - **Allowed Gestures**: Check only `Drag` (or whatever left-side gestures you want).
4. **Zone 1 (Right Half)**:
   - **Zone Id**: `RightHalf`
   - **Normalized Rect**: `X = 0.5`, `Y = 0`, `W = 0.5`, `H = 1` *(right 50% of screen, full height)*
   - **Priority**: `1`
   - **Allowed Gestures**: Check only `Tap` and `Swipe`.
5. Now touching the left side will never fire `Tap`/`Swipe`, and touching the right side will never fire `Drag`!

---

## Setup 7: Testing Touch Inside the Unity Editor

You can test **all single-finger gestures and virtual controls** on your PC before touching a phone:

1. Look at the **Game** tab in Unity.
2. In the top-left of the Game tab, change the dropdown from **Game** to **Simulator**.
3. Pick a phone device from the device dropdown (e.g., *Google Pixel 7* or *Apple iPhone 15*) so you see realistic screen proportions and DPI.
4. Make sure `TouchInputConfig` has **Enable Touch Simulation In Editor** checked (it is `true` by default).
5. Press **Play**:
   - **Click quickly**: Triggers `Tap`.
   - **Click twice quickly**: Triggers `DoubleTap`.
   - **Click and hold still**: Triggers `Hold` (`Started` -> `Progress` -> `Performed`).
   - **Click and drag slowly**: Triggers `Drag` and `Stroke`.
   - **Click and flick fast**: Triggers `Swipe` (and `EdgeSwipe` if started right next to a screen edge).
   - **Drag Virtual Joystick / Tap Virtual Buttons**: Works just like a finger!
6. *Limitation*: A standard PC mouse only has 1 cursor, so **2-finger and 3-finger gestures** (`Pinch`, `Rotate`, `TwoFingerPan`, `MultiFingerTap`, `MultiFingerSwipe`, `MultiFingerHold`) must be tested either on a real phone (Setup 8/9) or via the automated tests (Setup 10).

---

## Setup 8: Building & Testing on an Android Phone

### Step 8.1 — Install Android Support in Unity Hub (If Not Installed)
1. Open **Unity Hub** > **Installs**.
2. Click the gear icon next to Unity `6000.3.6f1` > **Add modules**.
3. Check **Android Build Support** (expand it and make sure **OpenJDK** and **Android SDK & NDK Tools** are also checked) and click **Install**.

### Step 8.2 — Turn On USB Debugging on Your Android Phone
1. On your phone, open **Settings > About phone**.
2. Tap **Build number** 7 times in a row until it says *"You are now a developer!"*.
3. Go back to **Settings > System > Developer options** (or search *Developer options* in Settings).
4. Turn on **USB debugging**.
5. Plug your phone into your PC using a USB data cable.
6. Unlock your phone and tap **Allow** on the popup *"Allow USB debugging?"* (check *"Always allow from this computer"*).

### Step 8.3 — Build and Run From Unity
1. In Unity, click **File > Build Profiles**.
2. Click **Android** in the left list, then click **Switch Platform** (wait a moment for Unity to import assets for Android).
3. Verify `Assets/Scenes/Mobile Inputs.unity` is checked under **Scene List**.
4. Check **Development Build** (so debug info works cleanly).
5. Next to **Run Device**, click **Refresh**, then select your Android phone from the dropdown.
6. Click **Build And Run**, choose a folder/filename (e.g., `Builds/TouchTest.apk`), and click **Save**.
7. Once the app opens on your phone, test 1, 2, and 3 fingers while watching the `TouchDebugOverlay` panel in the top-left corner!

---

## Setup 9: Building & Testing on an iPhone / iPad (iOS)

*(Building for iOS requires a Mac computer with Xcode installed.)*

1. In Unity on macOS, open **File > Build Profiles**, select **iOS**, and click **Switch Platform**.
2. Click **Player Settings** > **Other Settings**, and set a unique **Bundle Identifier** (e.g., `com.yourname.touchtest`).
3. Click **Build** and save into a folder (e.g., `Builds/iOS`).
4. Double-click `Unity-iPhone.xcodeproj` in that folder to open **Xcode**.
5. In Xcode, select the **Unity-iPhone** target > **Signing & Capabilities** > choose your **Team** (free Apple ID works for personal device testing).
6. Plug in your iPhone/iPad via USB, select it at the top of Xcode, and press the **Play (Run)** button.

---

## Setup 10: Running the 21 Automated Tests

You can verify that every single gesture (including Pinch, Rotate, 3-finger Tap, UI blocking, and New Input System Touchscreen) works anytime in less than 1 second:

1. In Unity's top menu, click **Window > General > Test Runner**.
2. Click the **EditMode** tab at the top of the Test Runner window.
3. Expand `ModularInput.Tests.dll` (or click **Run All**).
4. All **21 tests** should turn green!
   - `SingleFingerGestureTests` (9 tests)
   - `MultiFingerGestureTests` (6 tests)
   - `IsolationAndConflictTests` (5 tests)
   - `EnhancedTouchIntegrationTests` (1 test driving real `UnityEngine.InputSystem.Touchscreen`)

---

## Troubleshooting Checklist (Common Mistakes & Quick Fixes)

| Problem | Most Likely Cause | How to Fix It |
| :--- | :--- | :--- |
| **Clicking Virtual Buttons or Virtual Joystick does nothing** | `EventSystem` is still using the old `StandaloneInputModule`. | Click `EventSystem` in Hierarchy > click **Replace with InputSystemUIInputModule**. |
| **Tapping a UI button ALSO triggers a world `Tap` gesture** | `Ignore Touches Starting Over UI` is off, OR the button's `Image` has `Raycast Target` unchecked. | Check `IgnoreTouchesStartingOverUI` in `TouchInputConfig`, and check `Raycast Target` on the button's `Image`. |
| **Mouse clicks in Editor don't trigger `Tap` / `Swipe`** | `Enable Touch Simulation In Editor` is turned off, OR `MobileTouchInputManager` is disabled/missing. | Ensure `MobileTouchInputManager` is active in the scene and `EnableTouchSimulationInEditor` is checked in `TouchInputConfig`. |
| **Specific gesture (e.g., `Pinch` or `Stroke`) never fires** | That gesture's checkbox is unchecked in `Enabled Gestures`, OR `Derive Mask From Channel Set` is checked without assigning that channel. | Check `Enabled Gestures` on `TouchInputConfig` (or check your `TouchInputChannelSetSO` slots). |
| **Single `Tap` fires before `DoubleTap`** | By default, `Tap` fires immediately on the 1st lift for zero input lag. | If you only want `DoubleTap` without `Tap` firing first, check **Delay Single Tap For Double Tap** in `TouchInputConfig`. |
| **Right-side `VirtualTouchpad` blocks taps on `VirtualButton`** | `CameraLookZone` is lower in the Canvas Hierarchy than the buttons (so it draws on top and steals raycasts). | Drag `CameraLookZone` **above** your buttons inside the Canvas Hierarchy so buttons sit in front of it. |
| **`Swipe` doesn't trigger when I drag my finger** | You moved too slowly or too short (`SwipeMaxDuration` = `0.45s`, `SwipeMinVelocityInchesPerSec` = `1.5"/s`). | Flick faster, or lower `SwipeMinVelocityInchesPerSec` / raise `SwipeMaxDuration` in `TouchInputConfig`. |
| **Cannot test Pinch / Rotate with mouse** | A computer mouse only simulates 1 finger. | Build & Run on an Android/iOS device (Setup 8/9) or run `MultiFingerGestureTests` in Test Runner (Setup 10). |

