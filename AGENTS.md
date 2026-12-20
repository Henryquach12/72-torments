# 72 Torments — Project Asset & Art Rules

## Strict Palette (Red-Blood Pain 4+1)
- **Core 4 colors ONLY** for all backgrounds, architecture, characters, and equipment:
  - `#7e1f23` — Deep dark crimson (sky background, dark blood shadows)
  - `#c4181f` — Bright blood red (clouds, sky glow, blood streams, sword veins, main character eye sclera)
  - `#120a19` — Near-black dark purple-black (silhouettes, structures, ground, trees, human figures, eye pupils)
  - `#5e4069` — Muted dusty purple (pixel-art edge highlights, stone/metal texture, cloak rim outlines, dithering)
- **5th Accent Color (`#ffffff` pure white)** is allowed **STRICTLY for VFX/highlights ONLY**: dash wind streaks, glass vial shine, and sword-slash motion trails.
- **NEVER** use skin tones (peach, beige, pink) or any other off-palette colors.

## Art Style & Silhouette Rules
- Authentic 2-bit retro dark gothic pixel art with crisp pixels and dithering.
- **Human / NPC figures**: NEVER show faces or skin tones. Render strictly as dark `#120a19` silhouettes with subtle `#5e4069` rim outlines to convey posture and clothing.
- **Main Character**: Very short, frail, thin, small-statured boy wearing a pitch-black hooded cloak (`#120a19` silhouette with minimal subtle `#5e4069` rim edges, matching the exact dark silhouette style of the villagers and weeping women). Face completely swallowed in pitch-black shadow inside the hood — **NO eyes, NO facial features, NO skin tones**. Small cloth coin pouch on right hip, small glass blood vial (`#c4181f` + tiny `#ffffff` shine) on left hip. Carries a colossal, oversized heavy blood-veined Gothic greatsword (~1.5×–1.7× taller than his small body) **floating ominously diagonally behind his back** (NO back strap or cloth sheath).
- **No readable text** in art assets (carved plaques/inscriptions must be illegible pixel dashes).

## Target Platform & Asset Formats
- **Platform**: Android mobile — **16:9 Landscape** (horizontal screen) for all backgrounds.
- **Character Sprites**: Horizontal sprite strips (`1 row × N uniform cells`), solid clean background for easy slicing, facing **RIGHT** (engine flips horizontally for left).

## Folder Organization & Naming Convention
Always place assets in clearly named category subfolders under `assets/`:
- `assets/maps/` — Map backgrounds (`map_01_<name>.jpg`, ...)
- `assets/weapons/` — Standalone weapons (`weapon_<name>.jpg`)
- `assets/items/` — Consumables, vials, pouches (`item_<name>.jpg`)
- `assets/characters/player/` — Main character (`ref_player_master.jpg`, `no_sword/player_nosword_<action>.jpg`, `with_sword/player_sword_<action>.jpg`)
- `assets/characters/npcs/` — NPCs, villagers, demons, bosses (`npc_<name>_<action>.jpg`)

## Google Flow Generation Workflow
1. Always generate assets in the active **Google Flow** project using existing in-project assets as visual continuity references (do not attempt automated local file uploads on `flow.google.com`).
2. Always download the **2K / Original size** asset, inspect it directly with `read_file` to verify palette strictness and all requested details before presenting it, and copy the verified file into `assets/`.
3. Deliver **one asset/mechanic at a time** and wait for explicit user approval before proceeding to the next.
