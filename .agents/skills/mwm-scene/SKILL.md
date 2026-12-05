---
name: mwm-scene
description: Use when wiring Unity startup splashes, shared loading overlays, or Single-mode scene transitions.
---

# MWM Scene

## How to use

Enable destination scenes in the active build profile. For an automatic splash or loading leg, add one `AutoSceneLoader` and assign the destination asset. Set **Seconds Before Loading** for an intentional start delay and **Minimum Preload Seconds** for the activation hold. Both timers use unscaled time.

## Implementation

- Create one `SceneTransition` per navigation flow and reuse it across buttons and gameplay. Resolve the game's typed route to a full scene path and await `LoadAsync` on the main thread. Use the existing navigation facade for route overrides and analytics.
- For the same overlay on automatic and manual legs, call `AutoSceneLoader.Initialize` with the shared transition from scene setup `Awake`. Keep the overlay alive across Single-mode transitions. Use `BlackLoadingScreen` for a fade or implement `ISceneLoadingScreen` for a custom view.

## Best practices

Guard repeated input while a load is active. Show progress as a value from zero to one and account for the source scene disappearing before its final callback. Use activation holds deliberately because they can stall other Unity async scene operations. Re-select a scene asset if its path changes.

## Verify

Test splash-to-menu and menu-to-game paths, rapid navigation clicks, and overlay cleanup after success or load failure.

For exact dependencies and supported versions, check the installed package's README and package.json and match them to the project's manifest and lockfile.
