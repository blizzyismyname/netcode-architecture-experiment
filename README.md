# Strange Crystal

**An early multiplayer prototype of Strange Crystal, built with Unity 6 and Netcode for GameObjects.**

> **Status:** Prototype snapshot (2026). Development continued in [strange-crystal-farm](https://github.com/blizzyismyname/strange-crystal-farm), a newer iteration with a reworked architecture (FishNet, Steam lobbies, service locator, FSM-driven gameplay).

---

## What's implemented

- **Session flow** — UI Toolkit main menu with *Start Host*, *Connect*, *Start Singleplayer* and *Settings*. Host/connect use Unity Transport with editable IP and port; singleplayer runs on `SinglePlayerTransport`; release (non-development) builds switch to `FacepunchTransport` for Steam.
- **Networking layer** — `NetworkServiceProvider` selects an `INetworkService` implementation for the active `NetworkingMode` (Singleplayer, Multiplayer Dev, Multiplayer Release) via `NetworkServiceFactory`. `PlayerConnectionHandler` spawns the player prefab when a member connects; host start triggers a networked scene change to `Game`.
- **Event bus** — typed buses (`NetworkEventBus`, `UiEventBus`, `SceneChangerEventBus`) on top of `EventBusBase`, decoupling systems through events such as `HostStartedEvent`, `MemberConnectedEvent`, `SceneLoadStartEvent` and `CursorLockedEvent`.
- **Player controller** — `Player` assembled from configs: locomotion finite state machine (Idle, Walk, Sprint, Crouch, Jump, Airborne) with coyote time and jump buffer, camera controller, collider adjuster, health and inventory.
- **Inventory & items** — `PlayerInventory`, `InventorySlot`, `InventoryItem` (id, max stack, description, sprite, holdable prefab); item ids include `crystal_default`.
- **Menus & settings** — UI Toolkit documents (UXML/USS) for the main menu, settings and escape menu; a `SettingsService` with serializable settings snapshots.
- **Composition** — VContainer: `ProjectEntryPoint` + `DiContainerBootstrap` register project-wide services; scene bootstraps (`MainMenuBootstrap`, `GameBootstrap`, `NetworkFactoriesBootstrap`) build the per-scene scope.

---

## Architecture

The code under `Assets/Game/Scripts` is split into three assemblies:

```
Root            composition root: entrypoints, DI bootstrap, scene scopes
 ├── Infrastructure ──► (networking, events, input, settings, scene flow, UI controller)
 └── Game ──► (player, FSM, inventory, items, factories, systems, UI windows)
```

- **`Root`** — `ProjectEntryPoint`, `DiContainerBootstrap`, `ProjectContext`, `SceneContext`, scene entrypoints.
- **`Infrastructure`** — `NetworkServiceProvider` and `INetworkService` implementations for singleplayer, dev (Unity Transport) and release (Facepunch/Steam); event buses and events; input controller and snapshots; settings; scene changer; UI controller.
- **`Game`** — player entity and FSM, movement helpers, inventory and items, factories, `GameStarter`, `PlayerConnectionHandler`, UI views.

---

## Tech stack

| | |
|---|---|
| Engine | Unity **6000.3.18f1** (Unity 6.3) |
| Render pipeline | Universal Render Pipeline 17.3.0 |
| Multiplayer | Netcode for GameObjects 2.12.0, Multiplayer Play Mode 2.0.2, Facepunch Transport |
| DI | VContainer 1.17.0 |
| Input | Input System 1.19.0 |
| UI | UI Toolkit (UXML/USS), uGUI 2.0.0 |
| Other | AI Navigation 2.0.13, Newtonsoft Json 3.2.2 |

---

## Repository layout

```
Assets/Game/
  Scripts/
    Root/             # entrypoints, DI bootstrap, scene contexts
    Game/             # entities, FSM, inventory, items, factories, systems, UI
    Infrastructure/   # networking, event bus, input, settings, scene flow
  Visuals/Ui/         # UXML/USS menus
  Scenes/ReleaseScenes/   # MainMenu.unity, Game.unity (build scenes)
  Scenes/TestScenes/
  Prefabs/ Configs/ Prototype/
Packages/
ProjectSettings/
```

---

## Getting started

1. Install **Unity 6000.3.18f1**.
2. Open the project and load `Assets/Game/Scenes/ReleaseScenes/MainMenu.unity`.
3. Press **Play** and choose *Start Host* (or *Start Singleplayer*) to enter the game scene; a second instance can join through *Connect* using the host's IP and port.
4. For local multiplayer tests, use the **Multiplayer Play Mode** package to run virtual players in the editor.
5. The Facepunch/Steam transport is only compiled into non-development builds; in the editor and development builds the project uses Unity Transport.
