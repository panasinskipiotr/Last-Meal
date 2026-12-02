# Nocna Zmiana: Ropuch (Night Shift: Feeding the Paranoia)

A 3D First-Person Psychological Horror & Convenience Store Shift-Simulation game built in Unity 6 (URP) using the imported `RetroStyleGames` gas station store, `Forst` conifer woods, and `npc_casual_set_00` customer roster.

---

## Scene & Setup

- **Main Scene:** `Assets/Scenes/RopuchNightShift.unity` (registered as scene index `0` in Build Settings).
- **Editor Scene Builder:** Menu item **Ropuch → Build Ropuch Night Shift Scene** (`Assets/Editor/RopuchSceneBuilder.cs`) rebuilds the entire scene, upgrades NPC materials to URP/Lit, configures the `CCTVOnly` layer, and bakes the `NavMeshSurface`.
- **Input System:** Uses Unity's New Input System (`UnityEngine.InputSystem`, `activeInputHandler: 1`).

---

## Controls

| Key / Input | Action |
|---|---|
| **W / A / S / D** | Move |
| **Left Shift** | Sprint |
| **Mouse** | Look around |
| **E** or **Left Mouse Button** | Interact (pick up item, cook, clean spill, restock shelf, serve customer, switch CCTV camera) |
| **Q** | Refuse service directly when aiming at a customer at the counter *(or press `[E]` on the red **ODMÓW** counter button)* |
| **F** | Toggle Flashlight |
| **Right Mouse Button (Hold)** | Inspect Zoom (closely examine customer faces, skin, and neck posture) |
| **G** | Drop / clear currently held item |

---

## Core Gameplay Loop (`00:00` – `06:00`)

You are working the solo night shift inside **ROPUCH** (~4.5 real-time minutes per shift). Survive until **06:00 AM** without maxing out either lose condition:

### 1. Store Duties (`ChoreManager.cs` & `Interactables.cs`)
- **Deep Fryer & Roller Grill:** Grab raw fries (`FRYTKI (SUR.)`) or raw hot-dogs (`HOT-DOG (SUR.)`), place them into the **Frytkownica** or **Grill rolkowy**, wait **8 seconds**, and collect before they burn (`18s`).
- **Cold Drinks:** Grab cold sodas from the **NAPOJE** cooler.
- **Mop & Floor Stains:** Pick up the **Mop** in the kitchen corner and clean dirty floor puddles around the aisles.
- **Shelf Restocking:** Carry **Kartony towaru** from the dark backroom storage shelf to empty shelves (`PUSTA PÓŁKA!`).
- **Trash & Dumpster:** Dispose burnt/unwanted items in the kitchen **KOSZ**, and carry full trash bags out the back door to the **KONTENER**.
- **Dark Backroom & Walk-In Freezer:** Houses supply boxes and the glowing **Surowe, zepsute mięso** at the bottom of the cold room. Entering the backroom raises heartbeat tension.

### 2. Customers & Anomaly Detection (`CustomerSpawner.cs` & `CustomerAI.cs`)
- **Non-Repeating Customer Pool:** `CustomerSpawner` uses a Fisher-Yates **Shuffle Bag** across all 12 distinct `Assets/npc_casual_set_00` prefabs so no customer model repeats consecutively until the entire roster has visited.
- **Spotting Mimics (Disguised Emissaries):** Every anomalous customer exhibits 2–3 procedural tells at runtime:
  1. **Neck/Head Bone Distortion (`LateUpdate`):** Elongated/crooked neck posture and eerie head-twitching (especially when you look away).
  2. **Uncanny Material / Shadow Tell:** Sickly pale-greenish tint, heightened glossy reflection, and disabled shadow casting (`ShadowCastingMode.Off`).
  3. **Dialogue / Order Glitch:** Corrupted stuttering Polish dialogue, unsettling remarks, or demanding forbidden **raw tainted meat** from the backroom freezer.
  4. **CCTV Monitor Tell (`CCTVMonitor.cs`):** Press `[E]` on the counter monitor to cycle between `KAM 01 - LADA`, `KAM 02 - SKLEP`, and `KAM 03 - LAS / DROGA`. Anomalous customers project a dark glitch silhouette and glowing red eyes on the `CCTVOnly` layer that is invisible to the naked eye.

### 3. Dual Lose Conditions (`GameManager.cs`)
- **Zwolniony / Fired (`FiredMeter` = 100%):** Neglecting chores, serving wrong items, letting normal customers wait too long, or wrongly refusing a normal human customer (`+25%`) triggers termination.
- **Pożarty / Consumed (`MonsterThreatLevel` = 100%):** Serving any order to a Mimic (`+35%`) feeds the unseen Entity. As threat crosses **25%**, **50%**, and **75%**, fluorescent lights flicker harder, fog thickens, knocks echo on the windows, heavy breathing closes in, shadow silhouettes appear in the forest treeline and backroom, and reaching `100%` triggers a static jumpscare.
