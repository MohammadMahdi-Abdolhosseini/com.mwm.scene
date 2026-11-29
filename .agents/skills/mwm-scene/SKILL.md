---
name: mwm-scene
description: Use when using com.mwm.scene for Unity startup splashes, loading overlays, or Single-mode scene transitions.
---

# MWM scene

## Implementations

Include the scene in the active build profile. Use `AutoSceneLoader` for startup or a loading scene. For game-driven navigation, map game scene IDs to paths and share one `SceneTransition`. Inject a persistent `ISceneLoadingScreen` when the overlay must survive activation.

## Best practices

Keep redirects, reload semantics and analytics in the game's navigation facade. Check existing splash, buttons and overlay references before replacing scripts.

## Verify the integration

Exercise splash, redirected routes and reload. Verify the overlay can fade out over the destination.

## Use cases

Show a loading overlay during level changes. Configure a startup splash to transition automatically.

For complete setup and dependency details, read README.md and package.json from the installed package or its matching Git tag. Check the project manifest and lockfile for the revision actually in use.
