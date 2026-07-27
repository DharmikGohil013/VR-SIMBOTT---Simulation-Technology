# VR Accident Investigation Scenario (Unity Assignment)

A complete **VR / PC Industrial Accident Investigation** project built in Unity 6 (`FactoryDay` scene using *Abandoned Factory Lite* asset). 

This project allows inspectors to explore a damaged industrial factory, inspect evidence clues, track investigation progress, analyze root causes, and submit a final investigation report.

---

## 🎯 Assignment Features & Requirements Checklist

| Requirement | Implementation Status | Notes |
| :--- | :---: | :--- |
| **1. Movement & Controls** | ✅ Included | WASD movement, Q (down) / E (up) height control, Mouse Freelook, and clamped factory boundaries. |
| **2. Bounded Factory Camera** | ✅ Included | Camera position is restricted within `[minBounds, maxBounds]` so user cannot clip outside factory walls. |
| **3. Industrial Accident Scene** | ✅ Included | Built using *Abandoned Factory (Lite)* asset with Power Boxes, Barrels, Machinery, and Debris. |
| **4. Interactable Evidence Points** | ✅ Included | 5+ investigation points (PowerBox, Barrels, Debris, Wiring, Machine). |
| **5. Evidence Identification** | ✅ Included | Left-click raycast identifies evidence, highlights mesh color, and displays detailed inspection UI card. |
| **6. Progress & HUD Counter** | ✅ Included | Real-time Canvas HUD showing `Evidence Identified: X / Y (Required: 4)`. |
| **7. Prevent Early Completion** | ✅ Included | Submitting final report before inspecting minimum 4 evidence items triggers warning alert modal. |
| **8. Cause Selection & Validation**| ✅ Included | Dropdown modal allowing cause selection with instant verification (Correct vs. Incorrect). |
| **9. Retry & Stability Mechanism**| ✅ Included | Allows user to retry upon incorrect selection and inspect remaining evidence without crashing or resetting. |

---

## 🕹️ Controls (PC Mode)

| Input | Action |
| :--- | :--- |
| **W / A / S / D** | Move Forward / Left / Backward / Right |
| **E / Q** | Move Camera Elevation **Up** (E) / **Down** (Q) |
| **Shift (Hold)** | Sprint / Speed Boost |
| **Right Mouse Click (Hold & Drag)** | Freelook / Rotate Camera View |
| **Tab** | Lock / Unlock Cursor |
| **Left Mouse Click** | Raycast & Interact with Evidence / Click UI Buttons |

---

## 🏗️ Unity Setup Guide (Step-by-Step)

### Step 1: Open the Factory Scene
1. Open Unity Project `Accident Investigator-VR`.
2. In Project Browser, navigate to: `Assets/TirgamesAssets/Factory/Scenes/FactoryDay.unity`.
3. Double click to open the **FactoryDay** scene.

---

### Step 2: Attach Camera Controller (`PCPlayerController.cs`)
1. In **Hierarchy**, select the `Camera` (or `Main Camera`).
2. Add Component -> Search **`PCPlayerController`** (`VRSim.AccidentInvestigation`).
3. Set Inspector parameters:
   - **Move Speed**: `6`
   - **Vertical Speed**: `4`
   - **Mouse Sensitivity**: `2`
   - **Require Right Click To Look**: `Checked` (True)
   - **Enable Boundary Limits**: `Checked` (True)
   - **Min Bounds**: `X: -30, Y: 1, Z: -50`
   - **Max Bounds**: `X: 30, Y: 15, Z: 50`
   - **Interact Distance**: `6`

---

### Step 3: Setup Investigation Manager (`InvestigationManager.cs`)
1. In Hierarchy, right-click -> **Create Empty** -> Rename to `[Managers]`.
2. Select `[Managers]` -> Add Component -> **`Investigation Manager`**.
3. Configure settings:
   - **Min Required Evidence**: `4`
   - **Correct Cause Index**: `0` *(0 = Electrical Short Circuit in Damaged Power Box)*
   - **Cause Options**:
     - `0`: Electrical Short Circuit in Damaged Power Box
     - `1`: Chemical Leak from Corroded Barrels
     - `2`: Structural Collapse from Heavy Debris
     - `3`: Operator Error / Unsafe Machinery Operation

---

### Step 4: Tag Evidence Objects in Scene (`EvidenceItem.cs`)
Find items inside `Factory1Items` in Hierarchy and attach **`EvidenceItem`** to each:

1. **Damaged Power Box (`PowerBoxes` object)**:
   - Add Component: `EvidenceItem`
   - **ID**: `EV_01`
   - **Title**: `Damaged Main Electrical Panel`
   - **Description**: *Heavy scorch marks and melted wire insulation found near the circuit breaker. Indicates a violent electrical short circuit that initiated the fire.*
   - **Is Key Evidence**: `True`

2. **Toxic Chemical Barrel (`Barrels` object)**:
   - Add Component: `EvidenceItem`
   - **ID**: `EV_02`
   - **Title**: `Corroded Chemical Drum`
   - **Description**: *Leaking industrial solvent barrel. Fire spread quickly due to proximity to uncontained flammable liquids.*
   - **Is Key Evidence**: `True`

3. **Collapsed Steel Beam & Debris (`Debris` object)**:
   - Add Component: `EvidenceItem`
   - **ID**: `EV_03`
   - **Title**: `Fallen Overhead Beam`
   - **Description**: *Structural damage caused by heat expansion during the flash fire event.*
   - **Is Key Evidence**: `False`

4. **Exposed Machinery Motor (`Fans` object)**:
   - Add Component: `EvidenceItem`
   - **ID**: `EV_04`
   - **Title**: `Overheated Ventilation Motor`
   - **Description**: *Ventilation fan stopped working due to power failure during the incident.*
   - **Is Key Evidence**: `False`

5. **Burnt Cables (`Factory1Modular` section)**:
   - Add Component: `EvidenceItem`
   - **ID**: `EV_05`
   - **Title**: `Ripped Ground Cable`
   - **Description**: *Improper grounding allowed voltage surge to arc into nearby fuel storage.*
   - **Is Key Evidence**: `True`

*Ensure each object has a **Collider** attached so Raycasting can hit it.*

---

### Step 5: Canvas UI Setup (`UIManager.cs`)

1. In Hierarchy, right-click -> **UI** -> **Canvas**. (Rename to `UI_Canvas`).
   - Set **Canvas Scaler**: *Scale With Screen Size (1920 x 1080)*.
2. Attach **`UIManager`** component to `UI_Canvas`.

#### Canvas Hierarchy Layout:

```text
UI_Canvas (Canvas + UIManager)
├── HUD_Panel (Panel / Top Container)
│   ├── Progress_Text (Text: "Evidence Identified: 0 / 5 (Required: 4)")
│   ├── Instruction_Text (Text: "WASD: Move | Q/E: Up/Down | Right-Click: Look | Left-Click: Inspect")
│   └── OpenReport_Button (Button: "Submit Final Report")
│
├── EvidenceModal_Panel (Panel - Disabled by default)
│   ├── Title_Text
│   ├── Status_Text
│   ├── Description_Text
│   └── Close_Button
│
├── FinalReportModal_Panel (Panel - Disabled by default)
│   ├── Header_Text ("FINAL ACCIDENT REPORT")
│   ├── Cause_Dropdown (UI Dropdown with 4 cause options)
│   ├── Submit_Button ("Confirm Conclusion")
│   └── Cancel_Button ("Back to Exploration")
│
├── WarningModal_Panel (Panel - Disabled by default)
│   ├── Warning_Text ("Insufficient Evidence Collected!")
│   └── Close_Button ("OK")
│
└── ResultModal_Panel (Panel - Disabled by default)
    ├── ResultTitle_Text ("SUCCESS / INCORRECT")
    ├── ResultDescription_Text
    └── RetryOrClose_Button ("Continue / Retry")
```

3. Drag & Drop all UI Text, Buttons, Dropdown, and Panels into `UIManager` slots in the Unity Inspector.

---

## 🔍 Investigation Game Flow

```mermaid
graph TD
    A[Start Scene in Factory] --> B[Explore Scene with WASD + Q/E Camera]
    B --> C[Click Evidence Objects in Factory]
    C --> D[Object Highlights & Shows Detail Card]
    D --> E[HUD Counter Updates: e.g. 3/5]
    E --> F{Click Submit Final Report?}
    F -- Evidence < 4 --> G[Warning Alert: Inspect More Evidence!]
    G --> B
    F -- Evidence >= 4 --> H[Open Cause Selection Dropdown]
    H --> I[Select Cause & Submit]
    I -- Wrong Cause --> J[Show Failure Modal & Allow Retry]
    J --> B
    I -- Correct Cause --> K[Show Success Modal & Investigation Complete!]
```

---

## 📦 File Architecture

```text
Assets/
└── Scripts/
    ├── PCPlayerController.cs     # WASD, Q/E height, Mouse freelook, Bounded position, Raycast
    ├── EvidenceItem.cs           # Object highlight, evidence status, inspection trigger
    ├── InvestigationManager.cs   # Progress tracking, early completion guard, cause verification
    └── UIManager.cs              # HUD progress bar, inspection card, cause dropdown, modals
```

---

## 👥 Submission Information
- **Unity Version**: Unity 6 / 2022.3 LTS
- **Scene**: `Assets/TirgamesAssets/Factory/Scenes/FactoryDay.unity`
- **Project Repository**: Git tracked with Unity `.gitignore`
