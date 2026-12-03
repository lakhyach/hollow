# HOLLOW

[![Unity](https://img.shields.io/badge/Unity-2022.3.62f1-black?logo=unity)](ProjectSettings/ProjectVersion.txt)
[![Build](https://img.shields.io/badge/Build-WebGL%20%7C%20Windows-647b2a)](https://github.com/lakhyach/hollow/releases)
[![License](https://img.shields.io/badge/Code-MIT-8da73d)](LICENSE)

**HOLLOW** is a pixel-art, top-down dungeon shooter. Descend through five shifting floors, choose a survivor class, manage weapons and health, and face a boss at the end of each level.

## Screenshot

![HOLLOW gameplay in a generated dungeon](Screenshots/HOLLOW-gameplay.png)

## Play

- **[Play HOLLOW in your browser](https://hollow-playable-game.onrender.com/)** — WebGL build for desktop and touch devices, no install.
- [GitHub Pages mirror](https://lakhyach.github.io/hollow/) — the same game on an alternate host.
- **[Download the latest WebGL package](https://github.com/lakhyach/hollow/releases/latest)**.
- **[Download the Windows x64 build](https://github.com/lakhyach/hollow/releases/latest)**.

The browser build requires WebGL. Desktop play uses a keyboard and mouse; phones and tablets use floating twin sticks and touch actions. Starting a run requests fullscreen landscape on browsers that support orientation locking. Some browsers, including iOS Safari in a regular browser tab, do not allow a site to force screen rotation; those players will get a landscape prompt. The current player-facing interface and instructions are in English; localization is not included.

## Features

- Five-floor dungeon runs assembled from room templates.
- Three playable classes with different health, movement, and starting equipment.
- Desktop keyboard/mouse and mobile twin-stick movement, aim, and combat.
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
| Touch and drag the left half | Move; the stick appears under the thumb |
| Touch and drag the right half | Aim and fire; keep dragging to track targets |
| Touch action buttons | Dodge, available reload/use, weapon cycle, map, pause |
| `R` | Reload |
| `E` | Interact with chests and tables |
| `1`–`9` | Switch to a collected weapon |
| `Space` or `Shift` + movement | Dodge roll |
| `Tab` | Open the dungeon map; click a visited room to fast-travel |
| `Esc` | Pause the current run |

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

## License and asset terms

The MIT license applies only to code its authors can license. Third-party art, fonts, audio, and templates retain their own terms. See [CREDITS.md](CREDITS.md) for provenance and asset sources.
