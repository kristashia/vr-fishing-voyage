# Fishing Voyage

Sail a boat across lakes and seas, fish at glowing spots and learn about every fish you catch. Plays on your phone (handheld or in a Cardboard-style viewer) and on Windows, macOS and Linux.

## Features

- Procedural ocean with freshwater, saltwater and brackish zones, islands and buoys
- Glowing fishing spots: cast, wait for a bite, hook, then reel while keeping the line tension out of the red
- 10 species, from Bluegill to the legendary Coelacanth, each with a 3D model and an info card: scientific name, habitat, size, diet, conservation status and fun facts
- Fishpedia that saves every species you have caught and your best length

## Controls

| Action | Desktop | Phone (handheld) | Phone (Cardboard) |
|---|---|---|---|
| Sail and steer | WASD / arrow keys | Joystick (bottom left) | Look where you want to go, look down to stop |
| Look around | Hold right mouse | Move the phone or drag the screen | Turn your head |
| Cast, hook, hold to reel | Left click / Space | FISH button | Tap / hold the screen |
| Release fish | E / Enter | FISH button | Tap the screen |
| Fishpedia | Tab | BOOK button | Leave Cardboard first |
| Switch mode | | VR button | Back button |

Gamepads also work on desktop: left stick to sail, right stick to look, A to fish, B to release, Start for the Fishpedia.

## Requirements

- Unity 6 (6000.3 LTS) with the build support modules you need: Android, iOS, Windows, Mac, Linux
- Phone mode needs a gyroscope for motion look. Without one, drag the screen to look around.

## Setup and build

1. Open the project folder in Unity Hub.
2. Run **Fishing Voyage → Configure Project And Scene**.
3. Build from the **Fishing Voyage** menu:

| Menu item | Output |
|---|---|
| Build Android APK | `Builds/Android/FishingVoyage.apk` |
| Build iOS Xcode Project | `Builds/iOS` (open it in Xcode on a Mac) |
| Build Windows | `Builds/Windows/FishingVoyage.exe` |
| Build macOS | `Builds/macOS/FishingVoyage.app` |
| Build Linux | `Builds/Linux/FishingVoyage.x86_64` |
| Build All Desktop | Windows, macOS and Linux |

Command line:

```bash
Unity -batchmode -quit -projectPath . -executeMethod ProjectSetup.Configure
Unity -batchmode -quit -projectPath . -executeMethod ProjectSetup.BuildAndroid
Unity -batchmode -quit -projectPath . -executeMethod ProjectSetup.BuildAllDesktop
```

On macOS, the first time you open the app, right-click it and choose **Open**, because the app is not signed.

## Project layout

| Path | Contents |
|---|---|
| `Assets/Scripts/Core` | Bootstrap and input |
| `Assets/Scripts/World` | Ocean, zones and islands |
| `Assets/Scripts/Player` | Boat and camera rig |
| `Assets/Scripts/Fishing` | Rod, fishing spots and fish models |
| `Assets/Scripts/Data` | Fish species database |
| `Assets/Scripts/UI` | HUD, fish card, Fishpedia and phone controls |
| `Assets/Editor` | Project setup and build menu |

## Play in a web browser

1. In Unity Hub, add the **Web Build Support** module to this Unity version (Installs, the gear icon, Add modules).
2. Open the project and choose **Fishing Voyage > Build Web (browser)**. The build goes to `Builds/Web/FishingVoyage`.
3. Upload that folder to any static host: GitHub Pages, itch.io (zip the folder and mark it as playable in the browser) or a plain web server. Open `index.html` through the host, not from your computer, because browsers block the game files when opened as a local file.

Works in current Chrome, Edge, Firefox and Safari on computers, and in mobile browsers. Without a phone gyroscope in the browser, you drag to look around. Cardboard mode works best in the phone app builds.
