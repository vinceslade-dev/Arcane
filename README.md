# ARCANE

> *"I already knew what you were going to do."*

A competitive first-person PvP prediction dueling game for Android.  
Victory comes from reading patterns, manipulating expectations, and predicting your opponent — not from bigger stats or faster reflexes.

---

## Design Goals

| Goal | Notes |
|---|---|
| Mobile First | Unity 6 + Android |
| Fast Matches | 2–4 minutes |
| Easy to Learn / Hard to Master | Simple inputs, deep systems |
| No Pay-to-Win | Cosmetics only |
| Esports & Spectator Friendly | Clean event architecture |

---

## Tech Stack

| Layer | Choice |
|---|---|
| Engine | Unity 6 (LTS) |
| Language | C# |
| Networking | Photon Fusion 2 |
| Backend | PlayFab (auth, profiles, ranked, leaderboards) |
| Auth | Google · Apple · Guest |
| Analytics | Unity Analytics + Firebase |
| Crash / Push | Firebase Crashlytics + Cloud Messaging |

---

## Project Structure

```
Assets/
  Art/           Characters · Arenas · UI · Icons · Materials · VFX · Concepts
  Audio/         Music · SFX · Voice
  Animations/    FirstPerson · Characters · Finishers
  Prefabs/       Characters · UI · Weapons · FX · Environment
  Scenes/        Bootstrap · MainMenu · Lobby · Arena_*
  Resources/
    Actions/     ActionData .asset files (data-driven actions)
  Scripts/
    Core/        Bootstrap · Managers · Services · Events · SaveSystem
    Combat/      Actions · ActionResolver · Prediction · ReadMeter
                 Momentum · Pressure · Energy · Clash · Damage · Cooldowns
    Characters/  Base · Passives · Classes/
    AI/          PatternLearning · PracticeMode
    Multiplayer/ Photon · Matchmaking · Synchronization
    UI/          HUD · Menus · Combat · Animations
    Systems/     Progression · Cosmetics · BattlePass · Achievements · DailyRewards
    Utilities/
```

---

## Architecture Overview

### The Three-Layer Separation

```
Action System       — what each player chose
       ↓
Prediction Engine   — how those choices interact (pure data lookup)
       ↓
Animation System    — visualises the result
```

Rebalancing is done by editing **ActionData ScriptableObject assets** — no code changes required.

### Event Bus

All systems communicate via `GameEvents` (a static pub/sub bus).  
No system holds a direct reference to another.  This keeps each system independently testable and replaceable.

```
ReadMeterSystem  ─┐
MomentumSystem   ─┤─► GameEvents ◄─► CombatLoopManager
EnergySystem     ─┤                       │
PressureSystem   ─┘                   PredictionEngine
                                           │
                                       ActionRegistry (loads ActionData assets)
```

### Data-Driven Actions

Every action is a `ActionData.asset` file with fields:

```
ActionId · DisplayName · EnergyCost · SpeedTier
BaseDamage · DamageType · CounterIds[]
ReadMeterGain · MomentumShift · PressureApplied
CooldownSeconds · AnimationTrigger · FXPrefab · SFX
```

New actions require zero code.

---

## MVP Scope

| Feature | Status |
|---|---|
| Arcanist character | 🏗 Stub |
| Technomancer character | 🏗 Stub |
| Arena — Cyber Cathedral | 🏗 Placeholder |
| Actions: Attack · Counter · Dodge · Focus · Burst | 🏗 Asset files needed |
| Energy system | ✅ Implemented |
| Read Meter | ✅ Implemented |
| Momentum | ✅ Implemented |
| Pressure | ✅ Implemented |
| Prediction Engine | ✅ Implemented |
| Practice AI (Novice/Adept/Master) | ✅ Implemented |
| Pattern Tracker | ✅ Implemented |
| Combat HUD | ✅ Implemented |
| Photon Fusion 2 integration | 🏗 Interface stub |
| PlayFab integration | 🏗 Stub |

---

## Getting Started

1. Install **Unity 6 LTS** and open the project.
2. Import **Photon Fusion 2** via the Package Manager.
3. Import **PlayFab SDK** via the Package Manager.
4. Open `Assets/Scenes/Bootstrap` as the first scene in Build Settings.
5. Create `ActionData` assets under `Assets/Resources/Actions/` for each MVP action.
6. Assign `CharacterData` ScriptableObjects to the Arcanist and Technomancer prefabs.
