# MWM Scene

Install from disk in Unity Package Manager by selecting this package's package.json. The package declares Unity 6000.0 as its minimum version. Add the destination scene to the active build profile's scene list.

- **Startup splash**. Attach AutoSceneLoader to an active object in the game's startup splash scene. Set Destination Scene to the game's first screen and Seconds Before Loading to the minimum splash display time. The game chooses which scene starts the app.
- **Before gameplay**. Attach AutoSceneLoader to an active object in the game's loading scene. Set Destination Scene to the gameplay scene. Leave Seconds Before Loading at zero to load immediately, or set it to four seconds to retain Deckfleet's current delay. The game opens the loading scene when play begins.

Drag a scene asset into Destination Scene. The picker saves its full path and warns if the scene is disabled or missing from the active build profile. Existing saved names and paths are kept until you pick a replacement. If a scene asset moves or is renamed, select it again to refresh the stored path.

The optional On Progress event starts at zero, then reports Unity's loading progress on a 0–1 scale while the loading object is alive. A Single-mode load replaces the scene, so the source UI may disappear before it observes 1. The delay uses real time and elapses before loading begins. Unity activates the destination automatically.

Keep a single active loader in the splash or loading scene. To adopt the package, replace the existing component on that scene's object, select the destination asset, and copy the delay in seconds. Keep startup analytics, routing, and UI in game scripts. Porrang currently preloads during its splash delay. Switching to this component starts loading when the delay ends.

## Game-initiated transitions

Create one SceneTransition per game flow and share it across the callers that can start that flow. Gameplay passes a game-owned scene ID, such as `SceneName.MainMenu`. The game resolves routing overrides and maps the resulting ID to a full build scene path. Use your game's existing enum values and actual asset paths. The example paths omit the `.unity` extension. Await the transition on Unity's main thread. A second call on the same instance fails while the first is active.

```csharp
using System;
using System.Threading.Tasks;
using Mwm.Scene;

public enum SceneName
{
    MainMenu = 0,
    Game = 1
}

public sealed class GameNavigation
{
    private readonly SceneTransition transition;

    public GameNavigation(ISceneLoadingScreen loadingScreen)
    {
        transition = new SceneTransition(loadingScreen);
    }

    public Task OpenAsync(SceneName scene)
    {
        string destinationScene = scene switch
        {
            SceneName.MainMenu => "Assets/Scenes/MainMenu",
            SceneName.Game => "Assets/Scenes/Game",
            _ => throw new ArgumentOutOfRangeException(nameof(scene), scene, "Unknown game scene.")
        };
        return transition.LoadAsync(destinationScene);
    }
}
```

Pass a game-owned ISceneLoadingScreen to show an overlay or play a fade. ShowAsync finishes before loading starts. ReportProgress receives values from zero to one. HideAsync runs after activation or when a transition fails after opening the screen. Keep the screen alive across Single-mode scene changes if it needs to fade out over the destination. A caller can also pass a progress callback to LoadAsync without an overlay. LoadAsync validates the mapped path before opening the screen.

To adopt the service behind existing buttons, keep the game's current navigation facade and resolve its enum, override, and analytics in that facade. Forward the resolved destination to LoadAsync. When a game routes through a dedicated loading scene, that scene's AutoSceneLoader handles its onward transition. Use the same service without an overlay for the first leg if the loading scene provides the presentation.
