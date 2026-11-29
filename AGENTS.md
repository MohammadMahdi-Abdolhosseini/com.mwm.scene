# com.mwm.scene

## Use in a game

Enable the destination in the active build profile. Use `AutoSceneLoader` in a splash or dedicated loading scene. For game-driven navigation, share one `SceneTransition`, map game scene IDs to paths, then await `LoadAsync`. Inject an `ISceneLoadingScreen` or use the persistent `BlackLoadingScreen`. See [README.md](README.md) and [package.json](package.json) for installation and dependencies.

## Current game implementations

Both games use `SceneLoader`, `SplashController`, `UIButtonSceneLoader`, and custom `SceneLoadingUI` under their scene utilities.

Source review of the Deck-Fleet checkout (Unity 6000.4.11f1) and the Cobal checkout (Unity 6000.0.25f1). Neither game lists this package in its UPM manifest or lockfile. Runtime behavior in those projects was not exercised.

## Functional gaps and adoption work

The shared service always loads in Single mode. Keep one-shot redirects, scene enums, reload routing, analytics and bespoke loading UI in the game facade. `AutoSceneLoader.Start` still uses an `IEnumerator` coroutine for its delay and busy wait, contrary to the shared-systems async convention.

## Verify changes

Compare splash, menu, reload and redirected routes in each game's build profile. Verify UI survives the scene load when it needs to fade out over the destination.
