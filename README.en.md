<div align="center">
  <img src="Assets/Icons/AppIcon.png" width="128" alt="Memory Game application icon" />
  <h1>Memory Game</h1>
  <p><strong>Discover the cards. Match the pairs. Challenge your memory.</strong></p>
  <p>A pixel art memory game for Windows and Android, built with Unity and C#.</p>
  <p>
    <img src="https://img.shields.io/badge/Version-v1.1.1-7950B4?style=for-the-badge" alt="Version 1.1.1" />
    <img src="https://img.shields.io/badge/Unity-6-252038?style=for-the-badge&amp;logo=unity" alt="Unity 6" />
    <img src="https://img.shields.io/badge/C%23-.NET-7950B4?style=for-the-badge" alt="C#" />
    <img src="https://img.shields.io/badge/Platform-Windows%20%7C%20Android-EFBB32?style=for-the-badge" alt="Windows and Android" />
  </p>
  <p><a href="README.md">Türkçe</a> · <strong>English</strong></p>
  <p>
    <a href="https://github.com/zahidkaya1/Hafiza_Oyunu/releases/download/v1.1.1/HafizaOyunu-v1.1.1-Windows-x64.zip"><img src="https://img.shields.io/badge/Windows-x64%20ZIP-7950B4?style=for-the-badge" alt="Download for Windows" /></a>
    <a href="https://github.com/zahidkaya1/Hafiza_Oyunu/releases/download/v1.1.1/HafizaOyunu-v1.1.1-Android.apk"><img src="https://img.shields.io/badge/Android-ARM64%20APK-EFBB32?style=for-the-badge&amp;logo=android&amp;logoColor=201743" alt="Download for Android" /></a>
  </p>
  <p><a href="https://github.com/zahidkaya1/Hafiza_Oyunu/releases">All releases</a> · <a href="CHANGELOG.md">Changelog (Turkish)</a></p>
  <img src="docs/screenshots/windows-menu-dark-en.png" width="900" alt="Memory Game main menu in dark mode" />
</div>

## About the game

Memory Game is a 2D card-matching game in which players remember the positions of face-down cards to find matching pairs. Race against time and move limits, compete with a friend on the same device, or challenge a bot.

**v1.1.1** focuses on performance and optimization, introducing FPS controls, mobile UI improvements, a rebalanced medium difficulty level and a simplified settings screen.

| Game modes | Difficulty levels | Card themes | Achievements | Languages |
| :---: | :---: | :---: | :---: | :---: |
| 3 | 4 | 4 | 21 | TR / EN |

## Screenshots

> Some screenshots were captured in an earlier version. The medium difficulty level and settings screen may differ in the current release.

### Windows

| Gameplay — Dark | Gameplay — Light |
| :---: | :---: |
| <img src="docs/screenshots/windows-gameplay-dark-en.png" alt="Animal card gameplay" width="420" /> | <img src="docs/screenshots/windows-gameplay-light-tr.png" alt="Shape card gameplay" width="420" /> |
| **Difficulty selection** | **Achievements** |
| <img src="docs/screenshots/windows-difficulty-dark-en.png" alt="Four difficulty levels" width="420" /> | <img src="docs/screenshots/windows-achievements-dark-en.png" alt="Achievement list" width="420" /> |

### Android

Landscape UI adapted for mobile devices, with touch controls and safe area support.

| Main menu | Gameplay |
| :---: | :---: |
| <img src="docs/screenshots/android-menu-dark-en.png" alt="Android main menu in English" width="420" /> | <img src="docs/screenshots/android-gameplay-light-tr.png" alt="Android gameplay in Turkish" width="420" /> |

<details>
<summary>View more screenshots</summary>

| Windows — Dark / English | Windows — Light / Turkish |
| :---: | :---: |
| <img src="docs/screenshots/windows-settings-dark-en.png" width="420" alt="Dark settings" /> | <img src="docs/screenshots/windows-settings-light-tr.png" width="420" alt="Light settings" /> |
| <img src="docs/screenshots/windows-scores-dark-en.png" width="420" alt="English scores" /> | <img src="docs/screenshots/windows-scores-light-tr.png" width="420" alt="Turkish scores" /> |
| <img src="docs/screenshots/windows-achievements-light-tr.png" width="420" alt="Light achievements" /> | <img src="docs/screenshots/windows-menu-light-tr.png" width="420" alt="Turkish main menu" /> |

| Android — Dark / English | Android — Light / Turkish |
| :---: | :---: |
| <img src="docs/screenshots/android-gameplay-dark-en.png" width="420" alt="Dark mobile gameplay" /> | <img src="docs/screenshots/android-menu-light-tr.png" width="420" alt="Light mobile main menu" /> |
| <img src="docs/screenshots/android-settings-dark-en.png" width="420" alt="Dark mobile settings" /> | <img src="docs/screenshots/android-settings-light-tr.png" width="420" alt="Light mobile settings" /> |

</details>

## Game modes

| Mode | Description |
| --- | --- |
| Single Player | Find every matching pair within the time and move limits. |
| Two Player | Take turns on the same device and compete to find the most pairs. |
| Play With Bot | Challenge a bot that remembers previously revealed cards. |

## Difficulty levels

| Difficulty | Grid | Cards | Time | Moves | Hints |
| --- | :---: | ---: | ---: | ---: | ---: |
| Easy | 3 × 4 | 12 | 45 sec | 18 | 3 |
| Medium | 4 × 5 | 20 | 70 sec | 30 | 2 |
| Hard | 4 × 6 | 24 | 85 sec | 36 | 1 |
| Very Hard | 4 × 7 | 28 | 105 sec | 44 | 1 |

Time, move and hint limits apply to Single Player mode. The timer starts when the first card is revealed. A 3-second cooldown begins after the hint cards close.

## Features

- **Pixel art UI:** Main menu, settings, difficulty selection, HUD, scores, achievements and end-of-game screens.
- **Customization:** Shapes, animals, fruits and emojis; light and dark appearances; Turkish and English.
- **Gameplay:** Optional initial card preview, hint countdown, card shake on mismatches and a smoothly changing timer bar.
- **Progression:** 21 achievements, achievement filters, best scores and persistent player preferences.
- **Audio:** Independent music and sound effect volume controls.
- **Platform support:** Mouse, fullscreen and windowed modes on Windows; touch input, landscape orientation and long-press tooltips on Android.

- **Performance:** Configurable FPS limit, optional FPS counter, adjustable FPS counter position and performance-focused optimizations.
- **Settings:** A fixed settings button in the top-right corner of the main menu and a centered settings dialog.

## Download and installation

| Platform | Package | Approximate size |
| --- | --- | ---: |
| Windows x64 | [Download ZIP](https://github.com/zahidkaya1/Hafiza_Oyunu/releases/download/v1.1.1/HafizaOyunu-v1.1.1-Windows-x64.zip) | 37.32 MB |
| Android ARM64 | [Download APK](https://github.com/zahidkaya1/Hafiza_Oyunu/releases/download/v1.1.1/HafizaOyunu-v1.1.1-Android.apk) | 33.2 MB |

**Windows:** Extract the entire ZIP archive into a folder and run `Hafıza Oyunu.exe`. Do not run it directly from the archive; keep the accompanying build files in the same folder. The build targets 64-bit Windows 10/11.

**Android:** Transfer the APK to an ARM64 device running Android 8.0 (API 26) or later and install it. If necessary, allow your file manager to install unknown apps and revoke that permission afterward. This package is intended for direct distribution through GitHub.

## Technical overview

| Technology | Purpose |
| --- | --- |
| Unity 6000.0.17f1 | Game engine and platform builds |
| C# | Game logic, bot, score and achievement systems |
| Unity UI (UGUI) / TextMeshPro | UI, pixel art font and dynamic layout |
| Unity Input System | Mouse and touch input, tooltip interactions |
| PlayerPrefs | Local settings, scores and achievement persistence |
| Mono / IL2CPP | Windows / Android scripting backends |
| Git / GitHub | Version control and distribution |

## Run from source

```bash
git clone https://github.com/zahidkaya1/Hafiza_Oyunu.git
```

1. Add the cloned project folder in Unity Hub.
2. Open it with Unity `6000.0.17f1`.
3. Open `Assets/Scenes/MainMenu.unity` and press Play.
4. Android builds require the Android Build Support, SDK, NDK and OpenJDK modules. Use your own signing key.

## Roadmap

- [x] **v1.0.0** — Initial Windows release.
- [x] **v1.1.0** — Pixel art UI, Android support and gameplay improvements.
- [x] **v1.1.1** — Performance, FPS controls, mobile UI and gameplay balance.
- [ ] **v1.1.2** — User experience improvements.
- [ ] **Future releases** — New gameplay mechanics, customization, statistics and online multiplayer.

### Project documentation

The following project documents are maintained in Turkish:

- [Changelog](CHANGELOG.md)
- [Development roadmap](ROADMAP.md)
- [Current project status](PROJECT_STATUS.md)
- [Development backlog](BACKLOG.md)

## Developer

**Mehmet Zahid Kaya** — A solo Unity game development project.

[GitHub profile](https://github.com/zahidkaya1) · [Report an issue / suggest a feature](https://github.com/zahidkaya1/Hafiza_Oyunu/issues)
