# MWM Scene

Install from disk in Unity Package Manager by selecting this package's package.json. The package declares Unity 6000.0 as its minimum version. Add the destination scene to the active build profile's scene list.

- **Startup splash**. Attach AutoSceneLoader to an active object in the game's startup splash scene. Set Destination Scene to the game's first screen and Seconds Before Loading to the minimum splash display time. The game chooses which scene starts the app.
- **Before gameplay**. Attach AutoSceneLoader to an active object in the game's loading scene. Set Destination Scene to the gameplay scene. Leave Seconds Before Loading at zero to load immediately, or set it to four seconds to retain Deckfleet's current delay. The game opens the loading scene when play begins.

Use a full scene path if names are ambiguous. The optional On Progress event starts at zero, then reports Unity's loading progress on a 0–1 scale while the loading object is alive. A Single-mode load replaces the scene, so the source UI may disappear before it observes 1. The delay uses real time and elapses before loading begins. Unity activates the destination automatically.

Keep a single active loader in the splash or loading scene. To adopt the package, replace the existing component on that scene's object and copy the destination by name or path and the delay in seconds. Keep startup analytics, routing, and UI in game scripts. Porrang currently preloads during its splash delay. Switching to this component starts loading when the delay ends.
