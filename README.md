# MWM Scene

Install from disk in Unity Package Manager by selecting this package's package.json. The package declares Unity 6000.0 as its minimum version. Add the destination scene to the active build profile's scene list.

- **Startup splash**. Attach AutoSceneLoader to an active object in the game's startup splash scene. Set Destination Scene to the first playable or menu scene. Use Seconds Before Loading for a deliberate delay and Minimum Preload Seconds when the splash must remain visible while assets load. The game chooses which scene starts the app.
- **Before gameplay**. Attach AutoSceneLoader to an active object in the game's loading scene. Set Destination Scene to the gameplay scene. Leave Seconds Before Loading at zero to load immediately, or choose a delay that suits the game's presentation. The game opens the loading scene when play begins.

Drag a scene asset into Destination Scene. The picker saves its full path and warns if the scene is disabled or missing from the active build profile. Existing saved names and paths are kept until you pick a replacement. If a scene asset moves or is renamed, select it again to refresh the stored path.

The optional On Progress event starts at zero, then reports Unity's loading progress on a 0–1 scale while the loading object is alive. A Single-mode load replaces the scene, so the source UI may disappear before it observes 1. Both timers use real time. Seconds Before Loading elapses before the load starts. Minimum Preload Seconds starts when Unity begins loading and holds activation until the timer expires. Progress can reach 1 while activation is held. Unity may pause other queued async scene operations during that hold, so use it for startup splashes.

Keep a single active loader in the splash or loading scene. To adopt the package, replace the existing component on that scene's object and select the destination asset. Keep startup analytics, routing, and UI in game scripts.

To use the same loading screen for automatic and manual transitions, call `autoSceneLoader.Initialize(sharedTransition)` from the game's scene setup `Awake`. The shared transition and its screen must survive scene changes. If the previous leg is still hiding its screen, the automatic loader waits for it to finish before opening the screen for the next leg. Set any intentional delay on the loader and use this wiring when the onward load should run the same fade hooks.

## Game-initiated transitions

Create one SceneTransition per game flow and share it across the callers that can start that flow. Gameplay passes a game-owned scene ID, such as `SceneName.MainMenu`. The game resolves routing overrides and maps the resulting ID to a full build scene path. Use your game's existing enum values and actual asset paths. The example paths omit the `.unity` extension. Await the transition on Unity's main thread. A second call on the same instance fails while the first is active.

```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mwm.Scene;
using UnityEngine.SceneManagement;

public enum SceneName
{
    MainMenu = 0,
    Game = 1
}

public sealed class GameNavigation
{
    private const string SceneExtension = ".unity";
    private static readonly Dictionary<SceneName, string> ScenePaths = new()
    {
        [SceneName.MainMenu] = "Assets/Scenes/MainMenu",
        [SceneName.Game] = "Assets/Scenes/Game"
    };

    private readonly SceneTransition transition;
    private readonly Dictionary<SceneName, SceneName> nextRoutes = new();

    public GameNavigation(ISceneLoadingScreen loadingScreen)
    {
        transition = new SceneTransition(loadingScreen);
    }

    public Task OpenAsync(SceneName scene)
    {
        if (transition.IsLoading)
            throw new InvalidOperationException("A game transition is already in progress.");

        SceneName destination = nextRoutes.Remove(scene, out SceneName redirected) ? redirected : scene;
        return transition.LoadAsync(ScenePaths[destination]);
    }

    public void RedirectOnce(SceneName requested, SceneName destination)
    {
        nextRoutes[requested] = destination;
    }

    public Task ReloadActiveAsync()
    {
        return transition.LoadAsync(SceneManager.GetActiveScene().path);
    }

    public bool TryGetSceneName(Scene scene, out SceneName sceneName)
    {
        foreach (var entry in ScenePaths)
        {
            if (string.Equals(scene.path, entry.Value + SceneExtension, StringComparison.OrdinalIgnoreCase))
            {
                sceneName = entry.Key;
                return true;
            }
        }

        sceneName = default;
        return false;
    }
}
```

Pass a game-owned ISceneLoadingScreen to show an overlay or play a fade. ShowAsync finishes before loading starts. ReportProgress receives values from zero to one. HideAsync runs after activation or when a transition fails after opening the screen. Keep the screen alive across Single-mode scene changes if it needs to fade out over the destination. A caller can also pass a progress callback to LoadAsync without an overlay. LoadAsync validates the mapped path before opening the screen.

To adopt the service behind existing buttons, keep the game's current navigation facade and resolve its enum, override, and analytics in that facade. Preserve any typed destination property used by gameplay. Use `TryGetSceneName` for music and UI scene-change handlers, with a game-chosen fallback for scenes outside the map. The reload example targets the active scene directly. If the game's reload should respect one-time overrides, look up its ID and call `OpenAsync` instead.

## Black loading screen

Add `Mwm.Scene.UI.BlackLoadingScreen` to a dedicated root GameObject in the game's startup setup. The component creates a full-screen black uGUI Image and keeps its Canvas alive across scene changes. Create one `SceneTransition` with that component as its loading screen and share the instance with manual callers and any automatic loaders that should use the overlay.

The screen starts transparent, fades to black before loading, and fades out after activation. Both fades use unscaled time and default to 0.35 seconds. Set Fade Duration to zero for an instant cut. The overlay intercepts uGUI raycasts from the start of fade-in through the end of fade-out. Its Canvas sorting order defaults to 9999 and can be adjusted in the Inspector.

For a custom loading screen with artwork or tips, pass the game's own `ISceneLoadingScreen` implementation to the same transition service.

## Adoption guide

Use a shared `SceneTransition` for navigation and initialize chained automatic loaders with it in `Awake`. Keep the overlay alive until the destination fade finishes.

See the [package skill](.agents/skills/mwm-scene/SKILL.md) for implementation, migration, and verification guidance.
