<div align="center">
  <img src="Assets/Icons/AppIcon.png" width="128" alt="MemoryMZ application icon" />
  <h1>MemoryMZ</h1>
  <p><strong>Flip. Match. Remember.</strong></p>
  <p>A pixel art memory game built with Unity and C# for Windows and Android, with an experimental Web build.</p>
  <p>
    <img src="https://img.shields.io/badge/Version-v1.1.2-7950B4?style=for-the-badge" alt="Version 1.1.2" />
    <img src="https://img.shields.io/badge/Unity-6.3%20LTS-252038?style=for-the-badge&amp;logo=unity" alt="Unity 6.3 LTS" />
    <img src="https://img.shields.io/badge/C%23-.NET-7950B4?style=for-the-badge" alt="C#" />
    <img src="https://img.shields.io/badge/Platform-Windows%20%7C%20Android%20%7C%20Web%20(Experimental)-EFBB32?style=for-the-badge" alt="Windows, Android and experimental Web" />
  </p>
  <p><a href="README.md">Türkçe</a> · <strong>English</strong></p>
  <p>
    <a href="https://github.com/zahidkaya1/Hafiza_Oyunu/releases/download/v1.1.2/MemoryMZ-v1.1.2-Windows-x64.zip"><img src="https://img.shields.io/badge/Windows-x64%20ZIP-7950B4?style=for-the-badge" alt="Download for Windows" /></a>
    <a href="https://github.com/zahidkaya1/Hafiza_Oyunu/releases/download/v1.1.2/MemoryMZ-v1.1.2-Android.apk"><img src="https://img.shields.io/badge/Android-ARM64%20APK-EFBB32?style=for-the-badge&amp;logo=android&amp;logoColor=201743" alt="Download for Android" /></a>
  </p>
  <p><a href="https://github.com/zahidkaya1/Hafiza_Oyunu/releases">All releases</a> · <a href="CHANGELOG.md">Changelog (Turkish)</a></p>
  <img src="docs/screenshots/windows-menu-dark-en.png" width="900" alt="Dark mode main menu from an earlier release" />
</div>

## About the game

MemoryMZ (formerly Memory Game / Hafıza Oyunu) is a 2D card-matching game in which players remember the positions of face-down cards to find matching pairs. Race against time and move limits, compete with a friend on the same device, or challenge a bot.

**v1.1.3 — Game Feel & Polish** adds card animations, matching and result effects, smooth UI transitions, new retro sound effects, Android haptics and accessibility preferences. All 32 core development tasks are implemented, with 358 numerically reported manual test passes. Final Android/Web version checks are complete; distribution is pending. The latest published release remains v1.1.2.

| Game modes | Difficulty levels | Card themes | Achievements | Languages |
| :---: | :---: | :---: | :---: | :---: |
| 3 | 4 | 4 | 21 | TR / EN |

## Screenshots

> Screenshots may be from earlier releases. The branding, main menu, settings, scores and achievement screens may differ in the current version.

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
- **Audio:** Master volume, independent music and sound effect controls, and a global mute that preserves volume levels.
- **Platform support:** Mouse, fullscreen and windowed modes on Windows; touch input, landscape orientation and long-press tooltips on Android.

- **Performance:** Configurable FPS limit, optional FPS counter, adjustable FPS counter position and performance-focused optimizations.
- **Settings:** A fixed top-right settings button, a single panel with five categories, optional tooltips, version information and a reset that preserves scores and achievements. Dark mode is the default for new players.
- **Main menu:** How to play, mode and difficulty descriptions, last-played mode and difficulty, and quick play.
- **Game flow:** Replay, restart and return-to-menu confirmations, mode and difficulty indicators, and automatic pause when the application moves to the background.
- **Tutorial and accessibility:** First-game tutorial, non-color matching cues and desktop keyboard shortcuts.
- **Scores and achievements:** Personal best comparisons, new record notifications, optional hiding of locked achievement descriptions and unlock dates. Unknown historical unlock dates are not fabricated.
- **Branding and save compatibility:** New MemoryMZ logo and icons, one-time Windows PlayerPrefs migration, and preserved Android package identity and signing key.

### New in v1.1.3

- Sequential card dealing, optional single-player countdown and smooth preview transitions; no countdown in competitive modes.
- Improved card flip, hover, press, match and mismatch animations; matching particles, glow, hint highlights and low-time warning.
- Win/loss/draw feedback, victory confetti, personal best and achievement animations.
- Animated buttons, panels and scene fades.
- New synthesized retro sound effects and Android action-specific haptics; correct bot result audio.
- Persistent animation, visual effects, reduced-motion and countdown preferences; Android-only vibration control. Essential matching indicators remain visible.
- Tooltip wrapping and empty tooltip fixes, verified in the Editor and Windows build.

## Desktop keyboard shortcuts

| Key | Action |
| --- | --- |
| ESC | Pause / resume or cancel an open confirmation |
| H | Hint |
| R | Restart confirmation |
| F11 | Fullscreen (Windows) |
| F3 | FPS counter |
| M | Global mute |

## Download and installation

> The v1.1.2 packages have been released and are available below. The v1.1.3 release candidate is being prepared; download links below will remain on v1.1.2 until publication.

| Platform | Package | Approximate size |
| --- | --- | ---: |
| Windows x64 | [Download ZIP](https://github.com/zahidkaya1/Hafiza_Oyunu/releases/download/v1.1.2/MemoryMZ-v1.1.2-Windows-x64.zip) | 40.50 MiB |
| Android ARM64 | [Download APK](https://github.com/zahidkaya1/Hafiza_Oyunu/releases/download/v1.1.2/MemoryMZ-v1.1.2-Android.apk) | 34.83 MiB |
| WebGL (experimental) | [Web ZIP](https://github.com/zahidkaya1/Hafiza_Oyunu/releases/download/v1.1.2/MemoryMZ-v1.1.2-Web.zip) | 14.13 MiB |

**Windows:** Extract the entire ZIP archive into a folder and run `MemoryMZ.exe`. Do not run it directly from the archive; keep the accompanying build files in the same folder. The build targets 64-bit Windows 10/11. Existing supported player preferences are migrated automatically on the first launch after the upgrade.

**Android:** Transfer the APK to an ARM64 device running Android 8.0 (API 26) or later and install it. If necessary, allow your file manager to install unknown apps and revoke that permission afterward. This package is intended for direct distribution through GitHub. When upgrading, install over the existing app without uninstalling it.

**WebGL (experimental):** The [itch.io test page](https://zahidkaya1.itch.io/memorymz) currently has restricted access. Serve the extracted ZIP contents from a compatible web server with Brotli support. Mobile browser compatibility and a custom Web template are planned for v1.2.0.

## Technical overview

| Technology | Purpose |
| --- | --- |
| Unity 6000.3.30f1 LTS | Game engine and platform builds |
| C# | Game logic, bot, score and achievement systems |
| Unity UI (UGUI) / TextMeshPro | UI, pixel art font and dynamic layout |
| Unity Input System | Mouse and touch input, tooltip interactions |
| PlayerPrefs | Local settings, scores and achievement persistence |
| Mono / IL2CPP / WebAssembly | Windows / Android / experimental Web build technologies |
| Git / GitHub | Version control and distribution |

## Run from source

```bash
git clone https://github.com/zahidkaya1/Hafiza_Oyunu.git
```

1. Add the cloned project folder in Unity Hub.
2. Open it with Unity `6000.3.30f1` (LTS).
3. Open `Assets/Scenes/MainMenu.unity` and press Play.
4. Android builds require the Android Build Support, SDK, NDK and OpenJDK modules. Use your own signing key.
5. Web builds require the Web Build Support module.

## Roadmap

- [x] **v1.0.0** — Initial Windows release.
- [x] **v1.1.0** — Pixel art UI, Android support and gameplay improvements.
- [x] **v1.1.1** — Performance, FPS controls, mobile UI and gameplay balance.
- [x] **v1.1.2** — User experience, Unity 6.3 LTS and MemoryMZ branding (released).
- [x] **v1.1.3** — Game feel, animations and effects (development complete; release pending).
- [ ] **v1.2.0** — Official Web support and additional platform goals.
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
