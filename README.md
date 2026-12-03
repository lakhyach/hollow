# HOLLOW

[![Unity](https://img.shields.io/badge/Unity-2022.3.62f1-black?logo=unity)](ProjectSettings/ProjectVersion.txt)
[![Build](https://img.shields.io/badge/Build-WebGL%20%7C%20Windows-647b2a)](https://github.com/lakhyach/hollow/releases)
[![License](https://img.shields.io/badge/Code-MIT-8da73d)](LICENSE)

**HOLLOW** is a pixel-art, top-down dungeon shooter. Descend through five shifting floors, choose a survivor class, manage weapons and health, and face a boss at the end of each level.

> **Provenance:** HOLLOW is an attributed portfolio extension of an existing University of Western Ontario student project. It is not a from-scratch remake. The original team and asset creators are credited in [CREDITS.md](CREDITS.md) and in the game.

## Screenshot

![HOLLOW gameplay in a generated dungeon](Screenshots/HOLLOW-gameplay.png)

## Play

- **[Play HOLLOW in your browser](https://hollow-playable-game.onrender.com/)** — desktop WebGL build, no install.
- [GitHub Pages mirror](https://lakhyach.github.io/hollow/) — the same game on an alternate host.
- **[Download the latest WebGL package](https://github.com/lakhyach/hollow/releases/latest)**.
- **[Download the Windows x64 build](https://github.com/lakhyach/hollow/releases/latest)**.
- [View the original student project](https://markyu615.itch.io/descent-into-madness).

The browser build requires a desktop browser with WebGL and keyboard/mouse input. Touch controls are not currently provided. The current player-facing interface and instructions are in English; localization is not included.

## Features

- Five-floor dungeon runs assembled from room templates.
- Three playable classes with different health, movement, and starting equipment.
- Twin-stick-style movement and mouse-aimed combat.
- Multiple firearm patterns, magazines, reload times, pickups, and chests.
- Sanity effects, dodge rolls, breakable props, and cover.
- Boss rooms, escalating encounters, score combos, and a minimap for cleared rooms.
- Shared UTC daily challenge seeds, with copyable share codes and seed replay.
- Versioned JSON high-score persistence with a safe migration from the previous portfolio save location.

## Controls

| Input | Action |
| --- | --- |
| `W`, `A`, `S`, `D` | Move |
| Mouse | Aim |
| Left mouse button | Fire |
| `R` | Reload |
| `E` | Interact with chests and tables |
| `1`–`9` | Switch to a collected weapon |
| `Space` or `Shift` + movement | Dodge roll |
| `Tab` | Open the map when the room is clear |
| `Esc` | Pause when the room is clear |

## Daily challenge

Each UTC day supplies a shared default seed. Share a specific run with the in-game copy button. To replay a known challenge:

- **WebGL:** open the game page with `?seed=12345` or enter the number on the play page.
- **Windows:** start `HOLLOW.exe -runSeed 12345`.

A seed shares dungeon generation; it does not promise a bit-for-bit replay across Unity versions or platforms.

## Build from source

1. Install Unity Hub and **Unity 2022.3.62f1**.
2. Add this repository folder as a Unity project.
3. For WebGL, add **WebGL Build Support** to that Editor installation.
4. Use **Tools → Portfolio → Build WebGL** or **Tools → Portfolio → Build Windows (Mono)**.
5. The WebGL helper enables Unity's decompression fallback for static hosts such as GitHub Pages. Windows uses Mono so the optional IL2CPP module is not needed.

The project includes editor automation to apply HOLLOW branding and create reproducible builds. The generated browser package includes its own `index.html`; serve it over HTTP rather than opening it directly with `file://`.

## Repository map

- `Assets/_Resources/_Scripts/` — gameplay, UI, and data code.
- `Assets/_Scenes/` — menu, character select, instructions, level select, score table, and game scenes.
- `Assets/_Branding/` — HOLLOW title background and application icon.
- `Assets/Editor/PortfolioBuild.cs` — Windows and WebGL build entry points.
- `Assets/Editor/PortfolioBranding.cs` — project branding and app icon setup.
- `ProjectSettings/ProjectVersion.txt` — supported Unity Editor version.

## Portfolio changes

This edition adds the daily challenge/share flow, safer score persistence, static-host WebGL support, Windows Mono build tooling, HOLLOW branding, a themed browser landing page, and refreshed project documentation. These changes extend the existing game and keep its original authorship visible.

## Credits and licensing

See [CREDITS.md](CREDITS.md) for the original team and known asset sources. The repository's MIT license applies to the original game code only where the corresponding authors hold those rights. Third-party art, fonts, audio, and templates remain governed by their creators' terms; do not assume the MIT license covers those files.
