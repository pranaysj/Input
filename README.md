[Modular_Mobile_Touch_Input_Setup_Guide.md](https://github.com/user-attachments/files/35929726/Modular_Mobile_Touch_Input_Setup_Guide.md)
# 📱 Modular Mobile Touch Input System — Complete Setup Guide

> **A reusable, zero-allocation mobile touch input framework for Unity (`6000.3.6f1` + New Input System `1.18.0`).**  
> Configure gestures, ScriptableObject channels, virtual controls, screen zones, Editor simulation, mobile builds, and automated tests—step by step, from scratch.

---

## 📑 Quick Navigation

| Section | What You'll Configure |
| :--- | :--- |
| **[1. Project Overview](#1-project-overview)** | Architecture, 6-step pipeline, pros & trade-offs |
| **[2. Project Settings](#2-verify-unity-project-settings)** | New Input System package & Build Profiles |
| **[3. Core Scene Setup](#3-core-scene-setup)** | `TouchInputConfig`, `MobileTouchInputManager`, & Debug Overlay |
| **[4. C# Event Integration](#4-using-gestures-in-c-scripts)** | Direct event subscription (`Tap`, `Swipe`, `Pinch`) |
| **[5. ScriptableObject Channels](#5-scriptableobject-channels-zero-coupling)** | Decoupled prefab wiring with `TouchInputChannelSet` |
| **[6. Virtual On-Screen Controls](#6-virtual-on-screen-controls-ui-canvas)** | Joystick, D-Pad, Button, Camera Touchpad, & Aim Stick |
| **[7. Screen Touch Zones](#7-splitting-the-screen-into-touch-zones)** | Left/Right split-screen gesture filtering |
| **[8. Editor & Device Testing](#8-testing-on-editor-android--ios)** | Device Simulator, Android USB builds, & iOS Xcode builds |
| **[9. Automated Test Suite](#9-running-the-21-automated-tests)** | Running all 21 EditMode unit & integration tests |
| **[10. Troubleshooting](#10-troubleshooting-checklist)** | Quick fixes for common setup mistakes |

---

## 1. Project Overview

### 🎯 What Is This Project?
Stored inside `Assets/ModularInput/`, this framework eliminates repetitive touch boilerplate across Unity mobile projects. Out of the box, it provides:

* **17+ Built-In Touch Gestures** — Raw touch states (`Down`/`Move`/`Up`), `Tap`, `DoubleTap`, `MultiTap`, `Hold`, `TapAndDrag`, `Drag`, `Swipe`, `EdgeSwipe`, `Stroke` drawing, `Pinch` zoom, `Rotate` twist, `TwoFingerPan`, `TwoFingerTap`, `MultiFingerTap`, `MultiFingerSwipe`, and `MultiFingerHold`.
* **5 Multi-Touch Virtual Controls** — `VirtualJoystick`, `VirtualDPad`, `VirtualButton`, `VirtualTouchpad`, and `VirtualAimStick`.
* **Smart Filtering & Decoupling** — `TouchZone` screen regions, automatic uGUI raycast blocking, `ScriptableObject` event channels, and `UnifiedInputHub` (ready for Keyboard, Mouse, and Gamepad in Phase 2).

*(For a complete API & file catalog, see `GUIDE_A_TO_Z.md`.)*

---

### 🔄 How It Works (6-Step Frame Pipeline)

```text
[1. Hardware Input] ──► EnhancedTouchSource reads Unity's New Input System (or Mouse simulation)
         │
         ▼
[2. UI Occlusion]   ──► EventSystemOcclusionFilter blocks touches starting on UI buttons/sticks
         │
         ▼
[3. Finger Tracking]──► TouchTracker assigns finger IDs & pools TouchContact objects (0 GC)
         │
         ▼
[4. Screen Zones]   ──► TouchZone filters allowed gestures by normalized screen region
         │
         ▼
[5. Recognizers]    ──► Only enabled IGestureRecognizers evaluate input & resolve conflicts
         │
         ▼
[6. Dispatch]       ──► Fires C# Events, ScriptableObject Channels, or OnScreenControl actions
```

---

### ⚖️ Advantages vs. Trade-Offs

| ✅ Advantages (Pros) | ⚠️ Trade-Offs (Cons) |
| :--- | :--- |
| **Pay Only for What You Use:** Disabled gestures consume zero CPU cycles. | **More Setup Than a Quick Hack:** Takes a few clicks to create Config/Manager assets vs. a 1-line prototype check. |
| **DPI-Independent Feel:** Thresholds use physical **inches** (`TouchMetrics`), ensuring identical feel across phones and tablets. | **New Input System Only:** Requires `com.unity.inputsystem` (`StandaloneInputModule` and legacy `UnityEngine.Input` are unsupported). |
| **Built-In Conflict Protection:** UI taps won't trigger world clicks; dragging cancels tap; 2-finger pinch pauses 1-finger drag. | **Multi-Touch Needs Hardware/Tests:** PC mice only simulate 1 finger; 2+ finger gestures require a phone/tablet or Test Runner. |
| **Zero-Allocation Hot Path:** Object pooling (`TouchContact`, `Stroke`) prevents mobile Garbage Collection frame spikes. | **Targets uGUI (`Canvas`):** Virtual controls are built for `Canvas` + `EventSystem`, not UI Toolkit (`UIDocument`). |
| **Multi-Touch Safe Controls:** Each virtual stick/button locks its own `pointerId` for simultaneous movement, aiming, and firing. | **Per-Genre Tuning:** Default inch/duration thresholds work broadly, though fast rhythm or RTS games may need minor tweaking. |

---

## 2. Verify Unity Project Settings

Complete this one-time check before setting up your scene:

1. **Active Input Handling**
   * Open **Edit > Project Settings... > Player > Other Settings > Configuration**.
   * Confirm **Active Input Handling** is set to **Input System Package (New)** (or **Both**).
2. **Package Installation**
   * Open **Window > Package Management > Package Manager**, switch the filter to **In Project**, and verify **Input System (`1.18.0`)** is installed.
3. **Scene Build List**
   * Open **File > Build Profiles** and verify your active scene (e.g., `Assets/Scenes/Mobile Inputs.unity`) is listed and checked under **Scene List**.

---

## 3. Core Scene Setup

Every scene using touch gestures requires a configured `MobileTouchInputManager`.

### Step 3.1 — Create a Config Asset
1. In the **Project** window, navigate to `Assets/Settings/` (or `Assets/Input/`).
2. From the top menu, select **Tools > Modular Input > Create Touch Input Config** and name it `TouchInputConfig`.
3. Select `TouchInputConfig` and configure the **Inspector**:
   * **Enabled Gestures:** Keep set to **Everything (`All`)** while testing, or tick **only** the gestures your game needs (e.g., `Tap` and `Swipe`).
   * **Enable Touch Simulation In Editor:** Keep **checked** so your mouse acts as a finger in Play Mode.
   * **Ignore Touches Starting Over UI:** Keep **checked** to prevent UI clicks from leaking into gameplay.

### Step 3.2 — Add the Manager to Your Scene
1. Open your scene and click **Tools > Modular Input > Add Mobile Touch Input Manager to Scene**.
2. Select the newly created `MobileTouchInputManager` in the **Hierarchy**:
   * **Config:** Drag your `TouchInputConfig` asset into this slot.
   * **Dont Destroy On Load:** Check **only** if the manager should persist across scene transitions.

### Step 3.3 — Attach the Live Debug Overlay *(Optional for Testing)*
1. With `MobileTouchInputManager` selected, click **Add Component > Touch Debug Overlay**.
2. Keep **Show Overlay** checked during development to view live touch telemetry on-screen. *(Uncheck or remove before shipping.)*

---

## 4. Using Gestures in C# Scripts

Use direct C# events when a gameplay script (such as `PlayerController` or `CameraRig`) needs immediate access to gesture payloads.

```csharp
using ModularInput;
using UnityEngine;

public class MyTouchPlayer : MonoBehaviour
{
    [Header("Scene References")]
    [SerializeField] private MobileTouchInputManager m_TouchManager;

    private void OnEnable()
    {
        if (m_TouchManager == null)
            m_TouchManager = MobileTouchInputManager.Instance;

        if (m_TouchManager == null) return;

        // Enable ONLY the gestures this game uses
        m_TouchManager.SetEnabledGestures(
            TouchGestureType.Tap | TouchGestureType.Swipe | TouchGestureType.Pinch
        );

        // Subscribe to matching events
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
        Debug.Log($"Swiped {swipe.CardinalDirection} at {swipe.VelocityPixelsPerSec:F0} px/s");
    }

    private void OnPinch(PinchGestureData pinch)
    {
        if (pinch.State == GestureState.Changed)
            Debug.Log($"Zoom scale factor: {pinch.ScaleFactor:F3}");
    }
}
```

**Wiring in Scene:** Attach `MyTouchPlayer` to your Player GameObject, assign `MobileTouchInputManager` in the Inspector, and press **Play**.

---

## 5. ScriptableObject Channels (Zero-Coupling)

Use Channels so prefabs (Enemies, Doors, Popups, Cameras) can react to gestures without direct scene dependencies.

### Step 5.1 — Create Channel Assets
1. Create a folder at `Assets/InputChannels`.
2. Right-click inside it > **Create > Modular Input > Channels** and create only what you need (e.g., **Tap Channel** `TapChannel` and **Swipe Channel** `SwipeChannel`).

### Step 5.2 — Bundle Into a Channel Set
1. Right-click inside `Assets/InputChannels` > **Create > Modular Input > Touch Input Channel Set** and name it `PuzzleGameChannelSet`.
2. Assign `TapChannel` and `SwipeChannel` to their matching slots; leave unused slots as `None`.

### Step 5.3 — Link to the Manager
1. Select `MobileTouchInputManager` in the **Hierarchy**.
2. Assign `PuzzleGameChannelSet` to **Channel Set** and check **Derive Mask From Channel Set**.
   > 💡 **Auto-Optimization:** The manager automatically activates *only* the gestures assigned in the Channel Set and disables everything else.

### Step 5.4 — Subscribe Inside Any Prefab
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
        Debug.Log($"Channel received {swipe.CardinalDirection} swipe!");
    }
}
```

---

## 6. Virtual On-Screen Controls (UI Canvas)

### 6A. Create the Canvas & Upgrade EventSystem *(Critical Step!)*

> ⚠️ **Important:** Legacy `StandaloneInputModule` will **not** respond to touches in this project.

1. Right-click in the **Hierarchy** > **UI > Canvas** (this creates both `Canvas` and `EventSystem`).
2. Select **EventSystem** > look at the Inspector > click **Replace with InputSystemUIInputModule** *(or manually add `InputSystemUIInputModule` and remove `StandaloneInputModule`)*.
3. Select **Canvas** > **Canvas Scaler**:
   * **UI Scale Mode:** `Scale With Screen Size`
   * **Reference Resolution:** `1080 x 1920` *(Portrait)* or `1920 x 1080` *(Landscape)*
   * **Match:** `0.5`

---

### 6B. Virtual Controls Quick-Setup Reference

| Control | Hierarchy & Visual Setup | Component & Key Settings |
| :--- | :--- | :--- |
| **🕹️ Virtual Joystick**<br>*(Fixed / Floating / Dynamic)* | 1. `LeftJoystickZone` (`Image`, `540x600`, Alpha `0` or `30`, **Raycast Target ON**)<br>2. Child: `JoystickBackground` (`200x200` circle, Raycast OFF)<br>3. Child of Ring: `JoystickHandle` (`90x90` circle, Raycast OFF) | Add **Virtual Joystick** to `LeftJoystickZone`:<br>• **Control Path:** `<Gamepad>/leftStick`<br>• **Mode:** `Fixed`, `Floating`, or `DynamicFollow`<br>• **Movement Range:** `75` \| **Deadzone:** `0.1`<br>• **Hide When Released:** Optional<br>• Assign **Background** & **Handle** |
| **➕ Virtual D-Pad**<br>*(4-Way or 8-Way)* | • `DPad` (`Image`, `220x220`, bottom-left, **Raycast Target ON**) | Add **Virtual D-Pad**:<br>• **Control Path:** `<Gamepad>/dpad`<br>• **Allow Diagonals:** Checked = 8-way; Unchecked = 4-way<br>• **Deadzone Normalized:** `0.2` |
| **🔘 Virtual Button**<br>*(Jump / Attack / Interact)* | • `JumpButton` (`Image`, `140x140`, bottom-right, **Raycast Target ON**)<br>• Optional TMP Label child (Raycast OFF) | Add **Virtual Button**:<br>• **Control Path:** `<Gamepad>/buttonSouth`<br>• **Cancel On Pointer Exit:** Checked = sliding finger off cancels press |
| **🎥 Virtual Touchpad**<br>*(Camera Look Zone)* | • `CameraLookZone` (`Image` stretched across right half, Alpha `0`, **Raycast Target ON**)<br>• ⚠️ Place **above** buttons in Hierarchy so buttons stay clickable! | Add **Virtual Touchpad**:<br>• **Control Path:** `<Gamepad>/rightStick`<br>• **Sensitivity:** `X = 0.15, Y = 0.15`<br>• **Invert Y:** Optional \| **Smoothing:** `0`–`0.4` |
| **🎯 Virtual Aim Stick**<br>*(Twin-Stick / Skill-Shot)* | • Same 3-piece hierarchy as `VirtualJoystick` (`Zone` → `Background` → `Handle`) | Add **Virtual Aim Stick**:<br>• **Max Radius:** `90` \| **Cancel Radius Normalized:** `0.18`<br>• Events: `OnAimChanged`, `OnCancelStateChanged`, `OnAimReleased`, `OnAimCanceled` |

---

## 7. Splitting the Screen Into Touch Zones

Restrict background gameplay gestures to specific regions of the screen without adding UI blockers:

1. Select `MobileTouchInputManager` in the **Hierarchy** and expand **Zones**.
2. Click **`+`** twice to create two zones:

| Zone | Zone Id | Normalized Rect `(X, Y, W, H)` | Priority | Allowed Gestures |
| :--- | :--- | :--- | :--- | :--- |
| **Zone 0** | `LeftHalf` | `(0, 0, 0.5, 1)` *(Left 50%)* | `1` | `Drag` only |
| **Zone 1** | `RightHalf` | `(0.5, 0, 0.5, 1)` *(Right 50%)* | `1` | `Tap` and `Swipe` only |

---

## 8. Testing on Editor, Android & iOS

### 🖥️ Unity Editor (Device Simulator)
1. Switch the **Game** tab dropdown (top-left) from **Game** to **Simulator** and pick a target phone (e.g., *Google Pixel 7* or *iPhone 15*).
2. Ensure `Enable Touch Simulation In Editor` is checked on `TouchInputConfig`.
3. Press **Play**:
   * **Quick Click** → `Tap` \| **Double Click** → `DoubleTap`
   * **Click & Hold** → `Hold` (`Started` → `Progress` → `Performed`)
   * **Slow Drag** → `Drag` & `Stroke` \| **Fast Flick** → `Swipe` / `EdgeSwipe`
   * **UI Controls** → Full single-thumb joystick/button interaction.
   > *Note: Multi-finger gestures (`Pinch`, `Rotate`, `TwoFingerPan`, `MultiFinger*`) require a physical touchscreen or the automated test suite.*

---

### 🤖 Android Phone (USB Build)
1. **Install Modules:** In **Unity Hub > Installs > `6000.3.6f1` > Add modules**, install **Android Build Support** (including **OpenJDK** and **Android SDK & NDK Tools**).
2. **Enable Developer Mode on Phone:** Go to **Settings > About phone**, tap **Build number** 7 times, then enable **USB debugging** under **Developer options**. Connect via USB and tap **Allow**.
3. **Build & Run:**
   * Open **File > Build Profiles**, select **Android**, and click **Switch Platform**.
   * Check **Development Build**, select your device in **Run Device** (click **Refresh** if needed), and click **Build And Run** (`Builds/TouchTest.apk`).

---

### 🍎 iPhone / iPad (iOS via macOS & Xcode)
1. On macOS, open **File > Build Profiles**, select **iOS**, and click **Switch Platform**.
2. In **Player Settings > Other Settings**, set a unique **Bundle Identifier** (e.g., `com.yourname.touchtest`).
3. Click **Build** (`Builds/iOS`), open `Unity-iPhone.xcodeproj` in **Xcode**, select your **Signing Team** under **Signing & Capabilities**, connect your device via USB, and click **Run (▶)**.

---

## 9. Running the 21 Automated Tests

Validate single-finger, multi-finger, UI blocking, and real `Touchscreen` integration in under 1 second:

1. Open **Window > General > Test Runner**.
2. Select the **EditMode** tab, expand `ModularInput.Tests.dll`, and click **Run All**.
3. Confirm all **21 tests** pass:
   * `SingleFingerGestureTests` *(9 tests)*
   * `MultiFingerGestureTests` *(6 tests)*
   * `IsolationAndConflictTests` *(5 tests)*
   * `EnhancedTouchIntegrationTests` *(1 real `UnityEngine.InputSystem.Touchscreen` test)*

---

## 10. Troubleshooting Checklist

| Symptom | Likely Cause | Quick Fix |
| :--- | :--- | :--- |
| **Virtual buttons/joysticks don't respond** | `EventSystem` uses legacy `StandaloneInputModule`. | Select `EventSystem` > click **Replace with InputSystemUIInputModule**. |
| **Tapping UI also fires world `Tap`** | `Ignore Touches Starting Over UI` is off, or `Raycast Target` is unchecked. | Enable `IgnoreTouchesStartingOverUI` in `TouchInputConfig` and check `Raycast Target` on the UI `Image`. |
| **Mouse clicks in Editor do nothing** | Touch simulation is disabled or `MobileTouchInputManager` is inactive. | Enable `EnableTouchSimulationInEditor` in `TouchInputConfig` and verify the manager is active. |
| **Specific gesture (`Pinch`, `Stroke`) never fires** | Unchecked in `Enabled Gestures` or omitted from `Channel Set`. | Tick the gesture in `TouchInputConfig` or assign its channel in `TouchInputChannelSetSO`. |
| **Single `Tap` fires before `DoubleTap`** | Immediate single-tap dispatch is enabled by default for zero latency. | Check **Delay Single Tap For Double Tap** in `TouchInputConfig`. |
| **`VirtualTouchpad` blocks `VirtualButton` taps** | `CameraLookZone` is below buttons in the Canvas Hierarchy (rendering on top). | Drag `CameraLookZone` **above** your buttons in the Hierarchy. |
| **`Swipe` fails to trigger on flicks** | Movement is slower than `1.5"/s` or longer than `0.45s`. | Flick faster, or adjust `SwipeMinVelocityInchesPerSec` / `SwipeMaxDuration` in `TouchInputConfig`. |
| **Can't test `Pinch` or `Rotate` with mouse** | A standard mouse only simulates a single contact point. | Test on an Android/iOS device (Section 8) or run `MultiFingerGestureTests` (Section 9). |
