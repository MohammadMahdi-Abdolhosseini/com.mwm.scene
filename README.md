# MWM Scene

Install from disk in Unity Package Manager by selecting this package's package.json. The package declares Unity 6000.0 as its minimum version. Add the destination scene to the active build profile's scene list.

- **Startup splash**. Attach AutoSceneLoader to an active object in the game's startup splash scene. Set Destination Scene to the game's first screen and Seconds Before Loading to the minimum splash display time. The game chooses which scene starts the app.
- **Before gameplay**. Attach AutoSceneLoader to an active object in the game's loading scene. Set Destination Scene to the gameplay scene. Leave Seconds Before Loading at zero to load immediately, or set it to four seconds to retain Deckfleet's current delay. The game opens the loading scene when play begins.

Use a full scene path if names are ambiguous. The optional On Progress event starts at zero, then reports Unity's loading progress on a 0–1 scale while the loading object is alive. A Single-mode load replaces the scene, so the source UI may disappear before it observes 1. The delay uses real time and elapses before loading begins. Unity activates the destination automatically.

Keep a single active loader in the splash or loading scene. To adopt the package, replace the existing component on that scene's object and copy the destination by name or path and the delay in seconds. Keep startup analytics, routing, and UI in game scripts. Porrang currently preloads during its splash delay. Switching to this component starts loading when the delay ends.

## Game-initiated transitions

Create one SceneTransition per game flow and share it across the callers that can start that flow. Resolve the game's scene IDs (including any one-time override) in the game, then pass the destination name or build scene path to LoadAsync. Await it on Unity's main thread. A second call on the same instance fails while the first is active.

```csharp
using System.Threading.Tasks;
using Mwm.Scene;

public sealed class GameNavigation
{
    private readonly SceneTransition transition;

    public GameNavigation(ISceneLoadingScreen loadingScreen)
    {
        transition = new SceneTransition(loadingScreen);
    }

    public Task OpenAsync(string destinationScene)
    {
        return transition.LoadAsync(destinationScene);
    }
}
```

Pass a game-owned ISceneLoadingScreen to show an overlay or play a fade. ShowAsync finishes before loading starts. ReportProgress receives values from zero to one. HideAsync runs after activation or when a transition fails after opening the screen. Keep the screen alive across Single-mode scene changes if it needs to fade out over the destination. A caller can also pass a progress callback to LoadAsync without an overlay. An invalid destination faults the task before the screen opens.

To adopt the service behind existing buttons, keep the game's current navigation facade and resolve its enum, override, and analytics in that facade. Forward the resolved destination to LoadAsync. When a game routes through a dedicated loading scene, that scene's AutoSceneLoader handles its onward transition. Use the same service without an overlay for the first leg if the loading scene provides the presentation.
