# Changelog

## 1.2.2 — mobile play

- Add touch-only floating movement and aim sticks, with aim-to-fire and clamped touch origins.
- Show dodge, pause, map, reload, interaction, and weapon-cycle controls only on mobile and tablet devices, and only show contextual actions when available.
- Request fullscreen landscape when a mobile player starts a run; show a landscape prompt when the browser blocks orientation locking.
- Use circular, translucent thumbstick feedback and update the field guide to describe the touch layout.

## 1.2.1 — cursor and title-screen polish

- Keep the operating-system cursor visible and unlocked; remove the stuck coral placeholder cursor sprite.
- Replace the title-screen personal-name footer with a concise provenance notice.
- Replace the landing-page history block with a run-loop guide.
- Keep the full HOLLOW title artwork visible across desktop and mobile layouts, and simplify the landing-page brand header.
- Make Render the primary public play link and retain GitHub Pages as a mirror.


## 1.2.0 — HOLLOW portfolio edition

- Rebranded the project, title screen, player label, standalone application, favicon, and browser page as **HOLLOW**.
- Reworked the browser landing page around the game’s pixel-art palette and typography, with responsive layout, keyboard focus states, reduced-motion support, and on-demand WebGL loading.
- Added browser and Windows x64 release packages, with static-host decompression fallback for GitHub Pages.
- Enabled readable Sprite Atlas data so runtime sprite-outline generation works in player builds.
- Added daily challenge seed support and safer high-score persistence migration from the previous save location.
- Added project documentation, design-system notes, build instructions, and a detailed credits register.

HOLLOW extends the University of Western Ontario student project listed in `CREDITS.md`.
