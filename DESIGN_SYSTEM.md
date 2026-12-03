# HOLLOW web design system

The browser page uses the same pixel-art language as the game menu: forest olive, moss green, acid green highlights, coral title accents, square edges, compact pixel labels, and a dark dungeon canvas.

## Tokens

| Role | Value |
| --- | --- |
| Night background | `#11150A` |
| Deep panel | `#171D0C` |
| Raised panel | `#202713` |
| Moss border | `#5D6A35` |
| Acid highlight | `#B9EC45` |
| Coral accent | `#FF927F` |
| Warm text | `#F2ECD2` |
| Muted text | `#B7B99B` |

## Typography and layout

- Pixel labels and controls use the bundled `hollow-pixel.ttf` font.
- Paragraphs use the operating-system sans-serif stack for longer reading.
- The content width caps at 1180 px; the layout collapses to one column below 720 px.
- Game rendering is framed at 16:10 to match the Unity player canvas; controls and seed entry remain available below the viewport.

## Components

- Header: icon, wordmark, edition label, page navigation, and current build tag.
- Hero: HOLLOW title artwork, short premise, and play/download actions.
- Stats strip: floor count, classes, and daily-seed feature.
- Game panel: loading state, live player, fullscreen action, and local-save note.
- Field guide: keyboard/mouse reference and accessible challenge-seed input.
- Run-loop cards: survivor selection, room tactics, and floor progression.
- Footer: build version, technology, and a link to the repository’s full attribution and asset terms in `CREDITS.md`.

All controls expose visible keyboard focus. Reduced-motion preferences disable smooth scrolling and button transitions. The iframe is loaded only when a player starts a run to avoid a large unexpected download. The embedded game requires a modern desktop browser with WebGL.
