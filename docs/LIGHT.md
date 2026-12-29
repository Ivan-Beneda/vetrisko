# Druhé svetlo · A second light

**Vetrisko 1.3.0** · Guide, production and verification · 29 December 2026

[Ada’s first journey](REVIEW.md) · [Father’s signal](RETURN.md) · [A map home](FLIGHT.md) · [Controls in both languages](../PLAY.txt) · [Build guide](BUILD.md)

Po oprave mlyna v Háji sa v denníku ukáže úloha *Dve polovice*. Ak sa práve vraciaš z letu, nemusíš začínať odznova. Zájdi k modrým sklíčkam na trhu alebo na prievoz pri Tichom plese. Sklárka Ruža a prievozníčka Zora potrebujú svetlo na noc. Lenže v peci ostala jediná šošovka.

The glass chapter starts after the mill turns. A completed journey can enter this branch directly. The visit order, the sister who gets the lens and the earlier decision at the tower are independent. There are now thirteen jobs in the valley. The journal only counts the ones Ada knows about.

| The Grove | Silent Lake |
| --- | --- |
| ![Ruža has half a clasp](stills/light/ruza.webp) | ![Zora runs the ferry](stills/light/zora.webp) |

## From the market to the kiln

1. **Two halves.** Talk to either sister. Ask about the glass and take a half-clasp. The second piece fits immediately. You can meet both sisters before the mill runs, but their quest waits for the mill.
2. **The cold kiln.** Equip the prism clasp. It occupies the charm slot. Removing your locket or chime leaves it in the pack. Follow the journal west past the stone ring. Finish any fight or goat escort before starting at the brass handle. If you have the clasp in your pack, you can pin it on here.
3. **A second light.** Once you have tested the path of the light, pull the bellows. Full health and stamina return at the start of the encounter. The lens is yours once the third glass rib breaks. You can carry it back, ask about both destinations and change your mind before handing it over.

### Steering light

Tap **C** once. Ada catches the light on a curved track. Hold **A** or **D** to move. Release as the line meets the target. A brief catch helps you stop without overshooting. **S** returns to the centre. On a touchscreen, tap a labelled direction. The clasp bends a continuous beam through one of three panes. The small graduated scale is a view across that same arc. A filled pane stays lit as you move to the next one.

| Stage | Path across the rear wall | Read the warning |
| --- | --- | --- |
| Practice | Left, then right | Take your time. No attacks. |
| First rib | Left | The tail hits the position you occupied when the warning began. Move away. |
| Second rib | Right, then centre | A wave follows the tail. A timed dodge carries you across the wave. |
| Third rib | Centre, left, right | Dodge the wave, take the gap between the twin flames and then watch for the tail. |

The shaded, hatched region shows where the next attack will land. Use **Space** or the on-screen dodge as the countdown closes. The cue switches to *Dodge now!* if you are in danger. Finish the last pane ahead of a strike and the circuit interrupts it. There is no need to keep guard held or to match colours.

| Beam and threat | Two bars for the opening |
| --- | --- |
| ![The light behind Ada bends towards a pane as a wave approaches](stills/light/newt.webp) | ![Time and health left on the exposed rib](stills/light/strike.webp) |

When all the panes in a sequence are lit, **R** sends a gust through them. Regular movement and attacks return. Run in with **W** and strike with **Z**, or shoot with your bow. A companion or area attack can help, but a weapon must deliver the last point of damage. If the rib closes, raise guard again. Damage already dealt remains for that encounter. Each rib has 80 health. A single hit cannot break two ribs.

On standard difficulty you have eight seconds to hit a rib. Story mode gives thirteen seconds, adds 0.57 s to each warning, widens the protected interval of a dodge and cuts burn damage. The encounter can be interrupted from pause. Leaving the 13 m court during an opening or falling in battle also clears the encounter. Visit the handle to try again.

## Using the fieldbook

Use **I**, **J**, **M** or **K** to switch between equipment, journal, map and talents. The active job stays at the head of the job list. You can read another entry without changing your route. Filter the list to show unfinished business, or choose *Letters* to read the notes you collected.

| Equipment | Routes |
| --- | --- |
| ![The clasp, its benefit and link to a job](stills/light/pack.webp) | ![The journal offers directions to each sister](stills/light/routes.webp) |

The pack is split into **All**, **Gear**, **Stores** and **Story**. Unique charms also appear under Gear. A story object links straight to its job page. Touch normally scrolls. Select *Reorder items* before dragging an object and *Done* to go back to scrolling. On a keyboard use the focus outline and confirm the highlighted action. Page Up and Page Down scroll the focused list.

<details>
<summary>After the handover · spoilers</summary>

While equipped, the clasp stores a charge from a successful guard in ordinary combat. The next charged gust deals 18 extra damage. The charge expires on leaving combat. The handover permanently changes this effect.

| Ruža lights the cart road | Zora lights the ferry |
| --- | --- |
| ![Vilo pulls a hand cart around the bend](stills/light/cart.webp) | ![Two sisters in the first night crossing](stills/light/tea.webp) |
| The gust reaches 3 m farther. Carts can travel after dark. Zora receives two lanterns. | The gust restores up to 16 health. The boat can cross at night. Ruža brings two mugs. |

The choice is made at the second confirmation. The scene can be paused with **P** and skipped with **Esc**. Returning to the lit lamp replays it without awarding the lens or experience again. The camera, caption clock, prop poses and sounds are temporary. Reading the lamp after a reload reconstructs the scene from the location flag.

</details>

## Production

### Building a face that can answer back

| 1.2.0 | 1.3.0 |
| --- | --- |
| ![Mila on the original market street](stills/flight/mila.webp) | ![At the market Ada can ask Mila about her father](stills/light/mila.webp) |
| ![The earlier equipment layout](stills/flight/pack.webp) | ![Equipment with a story pocket](stills/light/pack.webp) |

In a wide view, the actor stands to the left of her lines. The camera looks towards the market, with the mill and awnings visible. A narrow display uses a closer, higher view with the dialogue below. Mila has an optional line about Ada’s father. Her first answer still sends Ada after Niko. Asking about her father then returning to the same conversation does not advance the repair.

- The fifteen models in [the Blender studio](../Art/studio.py) have individually constructed armatures, vertex groups and tools. The workshop uses metres, a consistent forward axis and one named set of sockets for the game. The portrait renders use the same models. The square framing keeps their proportions in the two-destination journal.
- [The exporter](../Art/spine.py) tests the evaluated deformed mesh before writing each FBX. It rotates five joints, requires at least 301 vertices to move and at least 121 vertices to have multiple weights, restores the rest pose and checks a maximum displacement under 0.00001 m. Vertex weight sums must be within 0.0002 of one.
- [Sculpture](../Assets/Vetrisko/Play/Sculpture.cs) preserves the imported bind rotations under runtime controls. Skinning allows four weights. [Performance](../Assets/Vetrisko/Play/Performance.cs) sets gaze, lids, brows, jaw, shoulders and scarf. The feet follow a two-joint solve as Ada turns, runs or moves along the arc. Speech is suggested by the timing of expressions and gestures. There is no recorded dialogue or phoneme track.
- [The guardian](../Art/fireglass.py) uses a low head, hinged jaw, limbs, a segmented tail and opening panels of glass. [KilnGuardian](../Assets/Vetrisko/Play/KilnGuardian.cs) draws the pose and warning for the current attack. The [UI Toolkit scale](../Assets/Vetrisko/Interface/GlassGauge.cs) uses the same [threat function](../Assets/Vetrisko/Core/Refraction.cs) as the hit test. A step away from a pane keeps its partial charge.
- [The ending scenes](../Assets/Vetrisko/Play/Afterglow.cs) use the valley, rigs and the models in [downriver.py](../Art/downriver.py). Each has three shots of 4.46 seconds. The film controls and captions stay separate from the camera. The cup and lamp handles follow the achieved hand positions. The ferrymaster’s arms steer the oar. On the road, the axle rotation and Vilo's stride share the distance travelled. Camera movement pauses with the text.

### Save compatibility

The three pages and backups retain the existing record format and keys. Job, item and place identifiers are append-only. [TravelBook](../Assets/Vetrisko/Core/TravelBook.cs) accepts the following count combinations and rejects mixed lengths.

| Writer | Items | Jobs | Landmarks |
| --- | ---: | ---: | ---: |
| 1.0.0 | 22 | 8 | 34 |
| 1.1.0 | 23 | 9 | 37 |
| 1.2.0 | 24 | 10 | 38 |
| 1.3.0 | 27 | 13 | 44 |

Prior saves begin with no clasp or lens. Unlocking *Two halves* depends on the existing mill flag. [GlassBook](../Assets/Vetrisko/Core/GlassBook.cs) checks the relationships between the two visits, the clasp, the furnace, a carried lens and at most one lit lamp. The newt exists only during the encounter. Completing a sequence at the cold kiln and taking the lens are distinct safe points. Fight timers, the active attack, beam progress, a pending confirmation, the camera and cutscene time are never written to a page. Older builds cannot load a page written by 1.3.0.

## Evidence from 1.3.0

### Rules and authoring

- A clean destination and a background Blender 5.3.1 session exported 64 FBX files. Their names match all the meshes used by this project. The fifteen weighted bodies each have 27–31 joints, 5,665–7,911 vertices and 10,630–14,726 triangles before rigid accessories. In the deformation check, 4,807–6,848 vertices moved and 1,513–1,953 had more than one weight per character. These are counts from the authoring meshes.
- [GlassChecks](../Checks/GlassChecks.cs) recorded 50,795 assertions, 51 deliveries and four interruption cases. Runs varied sister order, difficulty, weapon and the simulation step at 10, 15, 24, 30, 60 and 120 Hz. The rates describe the step supplied to the simulation.
- [The combined walks](../Checks/Footpath.cs) covered all three tower decisions, both difficulty settings and three simulation rates at 15, 30 and 60 Hz. All eighteen reached the flight, handover, kiln and return to a lamp. The wider suite reported 24 story routes, 72 clean flights, 27 recoveries in the air and 6,942 save round trips, including interrupted writes and invalid records.
- The [UI Toolkit Play Mode run](../Assets/Vetrisko/Interface/Tests/FieldbookTests.cs) produced 52 state images at 640 × 480. The initial display broke the words on several filter buttons. In compact landscape they now run across both columns. The test measures all seven filter labels against their own content widths. It also checks the item-to-journal link, scrolling, the guard action, direction taps, escape from a fight, cancelling a handover and the pause, resume and skip actions at the lamp.

### Contrast sample

The in-engine fixture renders the controls above light and dark backgrounds. For a repeatable point sample, convert the 8-bit RGB values to linear sRGB luminance. Compare an interior letter pixel with an adjacent flat patch of the same surface, using `(lighter + 0.05) / (darker + 0.05)`. To avoid relying on a single outlier, sort the pixels of the stated text region by luminance and use the eighth-brightest sample. Coordinates start in the upper left and include the listed corners.

| Capture and label | Text region | Patch | Light | Dark |
| --- | --- | --- | ---: | ---: |
| `tail` · phase | 349,18 to 486,35 | 541,66 | 6.62 | 8.91 |
| `tail` · warning | 386,68 to 496,87 | 540,67 | 10.22 | 13.76 |
| `tail` · pause | 575,40 to 619,56 | 575,24 | 8.62 | 15.19 |
| `tail` · right | 313,424 to 373,456 | 322,421 | 11.68 | 14.55 |
| `oars` · speaker | 280,401 to 352,418 | 89,412 | 5.21 | 9.87 |
| `oars` · dialogue | 190,424 to 464,448 | 77,432 | 7.68 | 14.53 |
| `oars` · pause | 450,17 to 516,42 | 452,23 | 7.94 | 14.55 |

The field pause button measured 4.48 on the initial light background. The higher-opacity control now measures 8.62 there. The measurements cover only the specified samples.

### Windows player

The [package check](../Checks/Package.ps1) ran three DX11 journeys from the extracted archive. Each used the game’s verification mode, which drives the simulation and UI Toolkit and keeps its page store in memory. All three reached the tower ending, landed the wing, delivered the chart, broke all three ribs, gave the lens away and recovered the selected lamp from a save. The English run deliberately missed a flight gate once to check the retry.

| Tower | Display and language | Flight marks | Lamp | UI submissions | Falls |
| --- | --- | ---: | --- | ---: | ---: |
| Hearth | 1280 × 720, English | 8/8 | Ferry | 158 | 0 |
| March | 768 × 1280, Slovak, touch layout | 9/9 | Road | 156 | 0 |
| Free | 1600 × 900, Slovak | 10/10 | Road | 200 | 0 |

Two separate recording runs took the full Slovak route to opposite lamps. Another took the English village route at 768 × 1280 with the touch layout. The [build notes](BUILD.md) give the capture flags and the distinction between player inputs and browser events.

The archive has 201 members and 51,688,008 bytes. The packaging check compared the contents with the prepared files. The archive scan found no local profile paths. The executable is unsigned.

`Vetrisko-Windows-1.3.0.zip` SHA-256

`b02847d89cd3ce6ab253952acda353d0ac671f65cfba6832e094227a550eb3c1`

### Browser and saves

The six files in [dist](../dist) total 22,653,936 bytes, an increase of 1,937,322 over 1.2.0. The game data accounts for 1,889,820 of the extra bytes. The [privacy check](../Checks/Privacy.ps1) also inspected the contents of the compressed files. Both builds completed in Unity 6000.7.1f1 with zero reported warnings.

All seven [Playwright checks](../Web/play.cjs) passed on the checked-in files. A fresh keyboard journey asked Mila about Ada’s father, came back to the main request and checked the changed conversation after reloading. The touch test moved between the tonic and the worn blade using the filter strip and opened the journal. Earlier checks also covered local restart, switching input styles, rotation, both frame-sizing options and fullscreen.

A local Edge test loaded practice saves made by the previous three builds in separate browser contexts at the same origin and path. Each went through *Continue*, *Pause* and a fresh write. The check compared position, money, level, experience, deaths, kills, companion, ending, equipment, talents, trials, rest point and defeated enemies. It verified the extended lists and the old job unlocks. New glass items and landmarks all started empty.

Starting from a completed 1.2.0 journey with the map locket equipped, the player met Ruža and Zora, equipped the clasp from the Story pocket and travelled to the kiln. The browser test used keys and clicks. Its feedback came from the live text under `#valley-news` and the visible panel. Ada lit both cold panes and broke all three ribs with a bow. The combat run used five dodges. The old ten jobs and the locket survived.

Two isolated continuations from the same carried lens took opposite choices. Both declined the first offer before committing. The cart scene paused, resumed and skipped back to Ruža. The English touch run watched all three ferry shots and returned to Zora. Both endings reloaded with all thirteen jobs complete, exactly one lit lamp, the clasp worn and the lens consumed.

For the earlier flight chapter, another 1.2.0 save opened at the mast. Ada chose *Two banks*, steered all ten gates with the keyboard and collected all ten stamps without a retry. The landing returned control in the meadow and retained the equipped locket and the original tower choice.

### On the phone layout

The second Edge session used a 390 × 844 viewport, emulated touch and reduced movement. In the Slovak cold trial, Ada raised her guard and steered to the two outer panes before the gust. In the English encounter, she caught the light three times, dodged twice and broke each rib with the on-screen bow. The equipment page then showed the new lens. Its link opened the correct job and a return link selected the worn clasp. A comparison of thirteen saved records from both sessions checked the job stages, gear, lens consumption, old locket, new landmarks and exclusive lamp choice.

| Cold practice | Warning and lanes | Weapon window |
| --- | --- | --- |
| ![Raise guard at the cold kiln, Slovak touch layout](stills/light/touch-cold.webp) | ![The wave covers all three lanes](stills/light/touch-wave.webp) | ![Ada has the bow ready and a short window to strike](stills/light/touch-open.webp) |

The [lens in the Story pocket](stills/light/touch-lens.webp) and the [journal with both portraits](stills/light/touch-journal.webp) are captures from the same web session.

### Recorded play

The [edit script](../Checks/Footage.py) cuts Windows player frames and their original 48 kHz stereo mix. Each recording retains 30 frames per second. The showcase includes a continuous 291-frame sequence from the third rib. FFmpeg decoded both sizes, the separate uninterrupted flight and the silent hover excerpt.

| Cut | Picture | Frames | Bytes | Timed lines per language |
| --- | --- | ---: | ---: | ---: |
| A second light | 1440 × 810 | 1,162 | 15,413,863 | 13 |
| Compact | 960 × 540 | 1,162 | 4,286,687 | 13 |
| Continuous approach to the mill | 1600 × 900 | 289 | 9,584,398 | 3 |
| Silent loop | 960 × 540 | 150 | 494,212 | 0 |

Edge activated each Slovak and English [WebVTT cue](https://www.w3.org/TR/webvtt1/) at its midpoint, played the films and wrapped the loop. The initial text sat over the keys during combat. Eight cues in each showcase track now specify their vertical position. The hazard descriptions sit above the controls and the last translated line stays clear of the dialogue in the boat. These tracks explain the on-screen actions. They do not transcribe every effect or the score.

### Limits

The browser sessions ran locally on Windows in headless Edge 159.0.4402.78 through Playwright 1.66.0. The two play sessions used 17 isolated browser contexts and made 126 GET requests to the local server. No HTTP, shader or page errors were recorded. No account data or private saves are included. The physical phone, controller and screen reader experience remains untested. Other browser engines and a second PC were outside this test. Simulation rates, capture timing and the number of submitted events do not establish frame rates on other hardware.

## Sources and scope

Consulted on 28–29 December 2026. These are references for design and implementation. All game dialogue, geometry, icon paths and animation for this chapter were made for Vetrisko with extensive assistance from OpenAI Codex. See the [credits](../CREDITS.md) for the existing Sound score, fonts and tools.

- **Designing a choice.** [Guerrilla’s interview with Blake Rebouche](https://www.guerrilla-games.com/read/guerrilla-spotlight-blake-rebouche), [the studio’s quest design overview](https://www.guerrilla-games.com/read/balancing-action-and-rpg-in-horizon-zero-dawn-quests) and [Joshua Sawyer’s GDC session summary on choice architecture](https://gdcvault.com/play/1016166/Do-%28Say%29-The-Right-Thing) informed the two visits and the distinction between asking and committing. The new job can enter from two locations. Both routes converge on the same kiln and diverge at the handover.
- **Reading danger.** [Santa Monica Studio’s published accessibility options](https://www.playstation.com/en-us/games/god-of-war-ragnarok/accessibility/) and [PlayStation’s combat guide](https://www.playstation.com/en-us/games/god-of-war-ragnarok/god-of-war-combat-refresher-course/) were references for communicating opportunities to block or dodge. The newt has a separate local rule for each attack. [Xbox guidelines on text](https://learn.microsoft.com/en-us/xbox/accessibility/xbox-accessibility-guidelines/101), [additional cues](https://learn.microsoft.com/en-us/xbox/accessibility/xbox-accessibility-guidelines/103), [controls](https://learn.microsoft.com/en-us/xbox/accessibility/xbox-accessibility-guidelines/107), [difficulty](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/108) and [distraction and motion](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/117) informed labels, hatch marks, one-press actions and the pausable close-ups. The checks below are specific to this build, with no claim of formal accessibility certification.
- **Objects and movement.** [Pohronské múzeum’s exhibitions](https://pohronskemuzeum.sk/?page_id=659) and the town’s [Variácie zo skla](https://www.novabana.sk/aktuality/oznamy/variacie-zo-skla) provided regional context for a glassmaking story. [San Diego Zoo on newts](https://animals.sandiegozoo.org/animals/salamander-and-newt) and [Smithsonian’s hellbender profile](https://nationalzoo.si.edu/animals/hellbender) were references for the creature’s silhouette. The sisters, valley and machinery are fictional. [Animation Mentor on faces](https://www.animationmentor.com/blog/facial-animation-101/) and [staging poses](https://www.animationmentor.com/blog/choosing-the-best-poses-for-your-acting-shot/) informed the separate eye, hand and jaw timings.
- **Implementation.** The original generators use [Blender armatures](https://docs.blender.org/manual/en/5.3/animation/armatures/skinning/parenting.html), [armature modifiers](https://docs.blender.org/manual/en/5.3/modeling/modifiers/deform/armature.html) and [vertex groups](https://docs.blender.org/api/5.3/bpy.types.VertexGroup.html). Runtime skinning uses Unity 6000.7 [mesh bind poses](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/mesh/bindposes.md) and [renderer bones](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/skinnedmeshrenderer/bones.md). The fieldbook uses [Painter2D](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/uielements/painter2d.md) and [pointer capture](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-events/uie-capture-the-pointer.md).
