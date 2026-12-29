# Vetrisko · Kam sa stratil vietor

**Where the wind went** is a bilingual portfolio game for Ivan Beneda. The brief specified a mountain valley at sunset, moving mills, villagers and creatures, an inventory, quests, a story, Windows and web releases, and a UI Toolkit interface.

## Production

OpenAI Codex assisted extensively with the design, writing in both languages, code, tests, original scripted 3D and 2D assets, animation, lighting, builds and gameplay capture. This repository documents the resulting work and makes no claim of unassisted authorship.

- The Blender generators in `Art/` construct the meshes and rigs used by the game. The painted portraits are separate renders from these rigs. The landscape, vegetation placement, character motion and combat effects also use runtime code.
- The drawn glyphs, map and mill insignia live under `Assets/Vetrisko/Interface`. The printmaking script in `Art/imprint.cjs` uses Node.js and [@napi-rs/canvas](https://github.com/Brooooooklyn/canvas) at authoring time. No external icon pack is required to play.
- The four original instrumental cues `the-grove`, `the-ridge`, `the-stag` and `free-wind` were generated for the game with OpenAI Sound. The processed Ogg files are included. The original generation sessions, service identifiers and raw takes are not required. `Art/loops.py` documents the processing. Short effects and the puzzle bells are synthesised in `Play/Foley.cs`.
- For 1.1.0, the water wheel, three independently filled chambers and watch bell were constructed in Blender with `Art/relay.py`. Pavol’s rig and portrait use `Art/cast.py` and `Art/cameos.py`. The chime icon has its own SVG path and corresponding raster. The landscape, brass vessels, pennants, combat labels and pressure rings use original geometry or drawing commands. The four music cues are unchanged.
- In 1.2.0, `Art/wing.py` constructs the canvas wing, mast, survey marks and a variable crest. `Art/joinery.py` makes the mill and village roof details. The villagers use the facial parts and tools built in `Art/likeness.py` and `Art/trades.py`, animated by `Play/Manners.cs`. New motion is scripted without performance capture or recorded dialogue.
- `Art/weather.cjs` generates the three channels used by the relief shader. The valley floor, distant ridges, shoreline, stands of trees and crops are generated from local rules. The route drawing, live stamp strip and direction markers are vector paths in `Interface/WindInk.cs`. The flying cloth and wind use the game’s synthesis code. This update adds no music or external asset pack.
- In 1.3.0, `Art/spine.py`, `Art/faces.py`, `Art/couture.py` and `Art/studio.py` build and test fifteen articulated characters and render their portraits in Blender. Their gestures, gaze and facial expression are animated in Unity. `Art/fireglass.py`, `Art/glasshouse.py` and `Art/downriver.py` construct the glass newt, kiln, optical hardware, ferry, cart, lanterns and tableware. The two short scenes at the lamps use these meshes, the game camera and the same character rigs as conversations. They play in real time.
- The glass chapter uses original drawings, text in both languages and procedural, non-musical effects from `Play/Foley.cs`. There are no new songs or recorded voices. The original OpenAI Sound score and both typefaces are retained. The [chapter notes](docs/LIGHT.md) distinguish design references from assets in the build.
- The screenshots and video come from the game. For reproducible camera runs, `Play/Rehearsal.cs` uses scripted inputs and menu actions in the Windows player. The edit selects passages of that run and its captured stereo audio. Screenshots, compression and cuts are disclosed separately from interactive gameplay.

## Fonts

Both families are used under the SIL Open Font License 1.1. The repository and Windows ZIP include both copyright notices and the complete licence texts.

| File | Authors and source | Notice |
| --- | --- | --- |
| AlegreyaSC-Bold.ttf | [The Alegreya Project Authors, 2011](https://github.com/google/fonts/tree/d50d12f162efc7bde4ce60f64b03949c56c9f317/ofl/alegreyasc) | [alegreyasc-OFL.txt](Assets/Vetrisko/Interface/Fonts/alegreyasc-OFL.txt) |
| AlegreyaSans-Medium.ttf | [The Alegreya Sans Project Authors, 2013](https://github.com/google/fonts/tree/d50d12f162efc7bde4ce60f64b03949c56c9f317/ofl/alegreyasans) | [alegreyasans-OFL.txt](Assets/Vetrisko/Interface/Fonts/alegreyasans-OFL.txt) |

In the Windows archive these two text files are next to this file.

## Toolchain

Unity 6000.7.1f1 provides the runtime, the Universal Render Pipeline, UI Toolkit, Input System and test environment. The packages and resolved versions are listed in `Packages/`. Unity runtime and redistributables retain their respective licences. Blender is used to export meshes. FFmpeg is an external tool for encoding the showcase. Neither authoring program is bundled with the player.

## Slovenčina

Hra vznikla pre portfólio Ivana Benedu s výraznou pomocou OpenAI Codex pri návrhu, písaní scenára, programovaní, výrobe grafiky, testovaní a zázname hry. Hudbu vytvoril OpenAI Sound. Snímky aj zostrih pochádzajú zo spustenej hry so skriptovaným ovládaním. V rozšírení Mapa návratu pribudli vlastné modely krídla, stavieb a nástrojov, mimika, vegetácia a zvuk letu. V kapitole Druhé svetlo dostalo pätnásť postáv nové kostry, odev a portréty. Skláreň, mlok, voz, čln a rekvizity vznikli v Blenderi. Obe scény pri lampách prehráva priamo hra. Zvuky pece, skla, kolies a vesla vznikajú syntézou. Zdrojové súbory modelov, pravidlá hry, rozhranie a testy sú v repozitári.
