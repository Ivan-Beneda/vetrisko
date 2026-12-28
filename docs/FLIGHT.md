# Mapa návratu · A map home

Vetrisko 1.2.0 · Windows and WebGL · 28 December 2026

Po Otcovom signáli si v denníku zvoľ Mapu návratu. Ak si predtým nechal rozrobenú vedľajšiu úlohu, zostane vybraná. Rázcestie pri hrebeni ťa privedie k Pavlovmu krídlu. Kým Adu sprevádza stratená koza, vráť ju Tonovi. Po lete dones mapu Mile pri stánkoch.

Každú dráhu vyberieš jedným ťuknutím alebo stlačením klávesu. Svetlá šípka ukazuje, kam máš zamieriť. Spodný okraj tlačidla označuje zvolenú dráhu. Kým letíš, môžeš v pauze zapnúť pomoc alebo pokojnejšiu kameru. Všetky tri trasy si vieš zopakovať po odovzdaní mapy. Pôvodný záver ostáva.

## One choice, three routes

After the reunion, Ada finds Pavol’s canvas wing by the ridge waystone. The decision she made at the tower changes the problem facing the village and which route opens first. Distances below measure the horizontal centre line. The pilot also gains height and changes lanes.

| Tower | First flight | Route and purpose | Marks | Length |
| --- | --- | --- | ---: | ---: |
| Hearth | Múčna cesta · Flour road | Find a cart road past the western quarry after a slide. | 8 | 273.7 m |
| March | Iskra pre sedlo · A spark for the pass | Bring an intact hand mill back from the lake while the kilns use the wind. | 9 | 303.8 m |
| Free | Oba brehy · Two banks | Connect the miners and shepherds while the wind alternates. | 10 | 359.2 m |

The wing follows a current through the actual valley. The pilot decides when to change lane and spend a gust. A miss returns to the previous mark after confirmation. Switching on assist slows the current and holds the wing before a missed mark until it is aligned. The last descent happens automatically. A gust in the correct lane during the last 12 m earns one optional stamp. Stamps and retries describe one flight and carry no economic reward.

| Action | Keyboard | Gamepad labels | Touch |
| --- | --- | --- | --- |
| Choose lane once | A, S, D or arrows | LB, Y, RB or D-pad | Left, centre or right at the lower left |
| Gust | R or Space | X | Gust |
| Pause | P or Esc | Start or B | II |
| Resume, retry or leave the ridge | Move focus and confirm | Move focus and confirm | Tap a choice |

Mila reads the completed map in the market. Her response depends on the tower decision. The map locket restores up to 24 stamina and readies a dodge on a ground gust. It shares the charm slot with the pass bell, so a player can choose between mobility and parry recovery. On later visits to the mast, all three routes are available. Replaying a route leaves the ending and reward intact.

| Briefing at the mast | Final descent |
| --- | --- |
| ![The flight chart sketches the route across the valley](stills/flight/chart.webp) | ![The glider descends to the wind rose with ten marks and ten stamps](stills/flight/landing.webp) |

## How the flight works

[AirRoute.cs](../Assets/Vetrisko/Core/AirRoute.cs) samples a Catmull–Rom path 48 times per leg and looks up the travelled horizontal distance. The right normal follows each bend. Lanes are 6.1 m apart and the acceptance half-width is 2.75 m. A damped lateral controller moves the glider towards the requested lane. This gives a visible response to a single press, without requiring players to hold an input. Simulation ticks are divided into steps of at most 1/120 s. A stalled frame contributes at most 160 ms to the simulation.

Normal and assisted speeds settle at 9.6 m/s and 6.6 m/s. A gust adds a short speed and lift impulse. Assistance prevents an unaligned wing from crossing the last four metres. The final marked leg hands off to an 8 m/s descent. On the flour road, the last ring is 22 m above the mill’s central axis. The course is a designed traversal through a fictional valley. Gate checks use the horizontal course and lane offsets. The pilot cannot freely vary altitude or leave the current.

[Above.cs](../Assets/Vetrisko/Play/Above.cs) draws a path of feathers and keeps the horizon level while the wing banks. Calm camera reduces banking and smooths changes in yaw and pitch. [FlightBook.cs](../Assets/Vetrisko/Interface/FlightBook.cs) puts a route sketch in the briefing, pause and outcome pages. [WindInk.cs](../Assets/Vetrisko/Interface/WindInk.cs) draws the knot count, lane pointer and survey line with UI Toolkit. The banner combines destination, direction, distance, current action and stamp count. The browser live region receives short cues on a change of state. It does not announce every metre.

## Valley and characters

- [Landscape.cs](../Assets/Vetrisko/Play/Landscape.cs) shares the vertices of the terrain surface. The road follows the same lines as the planting exclusions. The local height field still determines where Ada and the wildlife stand.
- [Weather](../Art/weather.cjs) packs procedural noise, cut reeds and split slate into one periodic 512 × 512 texture. It is imported as linear data with mipmaps, trilinear filtering and anisotropy 3. [Relief.shader](../Assets/Vetrisko/Resources/Relief.shader) reads it at multiple scales to break up washes of colour, define the road and put movement on the water.
- [Grove.cs](../Assets/Vetrisko/Play/Grove.cs) places rowans, conifers, ferns, fields, orchard trees and flowers. [Backcountry.cs](../Assets/Vetrisko/Play/Backcountry.cs) fills the southern view opened up by the flight and extends the ridges behind the river. The distant landscape is scenery.
- The sunset still uses the original directional light, sky and volume. [Facet.shader](../Assets/Vetrisko/Resources/Facet.shader) adds leaf transmission and a soft secondary term for faces under hats. The distance veil grows in the direction of the sun. Near the player, a camera sightline test raises the lens above an intervening crest.
- [Likeness](../Art/likeness.py), [trades](../Art/trades.py), [joinery](../Art/joinery.py) and [the wing](../Art/wing.py) supply original Blender geometry. [Manners.cs](../Assets/Vetrisko/Play/Manners.cs) moves brows, lids, eyes and mouths, varies gaze by character and solves the arms against the work tool. Dialogue is written, with no voice track.
- [Foley.cs](../Assets/Vetrisko/Play/Foley.cs) synthesises wind and cloth from filtered noise, then varies the sound with the wing. Mark, miss and landing cues also have on-screen counterparts. The four music cues keep their [existing credits](../CREDITS.md).

## The same walk in two releases

The pairs below show Windows 1.1.0 at left and 1.2.0 at right. Both runs use the same scene entry point and the corresponding stops along the full route at 1600 × 900. Character poses and ambient motion differ between renders.

![The path into the Grove. Connected ground, verges, wheel tracks and a darker keyboard hint replace the earlier colour blocks.](stills/flight/entrance-pair.webp)

![Mila by her house. The new face, pose and portrait have a common source rig.](stills/flight/miller-pair.webp)

![At the forest cabin, the ranger steps sideways when Ada would otherwise stand directly in front of her.](stills/flight/forest-pair.webp)

![The road continues from the bridge up through the trees.](stills/flight/bridge-pair.webp)

Once the camera began to follow Ada through the market gate, the hanging cloth blocked the view. The entrance now uses the same visibility test as the bridge gate. A new playthrough confirmed the sightline. The [touch comparison](stills/flight/phone-pair.webp) shows the prompt by Mila on two 390 × 844 Edge viewports. Those saves are at different points in the story.

## Saves

The ground position stays at the mast while flying. A pause in flight has no save action. Leaving returns there. Confirming a landing moves Ada to the meadow, marks the trip and writes through the existing save path. A player can stop there and give the map to Mila later. Both a map handover and the locket are single rewards. No server, account, extra storage key or flight log is involved.

[TravelBook.cs](../Assets/Vetrisko/Core/TravelBook.cs) accepts the exact old and current array sizes together. A 1.0 journey with a tower decision gains Father’s signal. A 1.1 journey with a reunion gains A map home. Previously selected side jobs stay selected. The reader rejects combinations of array lengths from different versions and inconsistent flags, rewards or quest state. Use version 1.2.0 after saving.

| Save source | Inventory | Jobs | World marks |
| --- | ---: | ---: | ---: |
| 1.0.0 | 22 | 8 | 34 |
| 1.1.0 | 23 | 9 | 37 |
| 1.2.0 | 24 | 10 | 38 |

## Test coverage

The [.NET checks](../Checks/ChartChecks.cs) cover the three routes at 10, 15, 24, 30, 60 and 120 simulation ticks per second, with assistance both ways and with or without stamp attempts. The run counted 123,408 geometry and input checks, 72 clean flights and a forced miss and recovery for each of the 27 marks. The larger suite passed 45,214 assertions and 18 complete walking routes, including the flight and handover. [Recovery](../Checks/Recovery.cs) recorded 4,478 round trips and 62,204 checks. These are deterministic rule tests. Their tick rates do not measure graphics performance.

The Play Mode test opens the fieldbook with both light and dark backdrops, switches input styles and exercises takeoff, a deliberate miss, assist, retry, pause, stamps, landing and the new charm. It produced 39 captures per complete review. The first design pass added the chart and brass strip. The second separated the desired direction from the current steering selection with a pennant and a lower border. A final copy check clarified the Slovak instructions. A first batch Editor preview used an empty startup scene. Opening the playable scene resolved the save-dialog assertion and the next in-context capture showed the moving mill behind the title at 640 × 480. The player runs exposed a missing gate support, characters standing too close and cramped walk controls. Both sides of the raised portcullis now ride in timber runners. Villagers step aside for the player, with the interaction ring anchored at their feet.

The walking prompt now has real separators and a darker underlay. The following spot samples use the [W3C sRGB luminance calculation](https://www.w3.org/WAI/WCAG22/Understanding/contrast-minimum.html). For each text region in a 640 × 480 lossless capture, the eighth brightest pixel estimates a filled letter stroke. The background is an adjacent flat patch of the same ribbon. These are sample ratios across two test backgrounds, with no claim about every pixel, device or accessibility conformance.

| Field | Light backdrop | Dark backdrop |
| --- | ---: | ---: |
| Walk keys | 9.22 | 13.81 |
| Flight destination | 7.09 | 14.41 |
| Flight action | 6.29 | 12.79 |
| Stamp count | 5.82 | 11.82 |

## Playing the packaged game

Both [release targets](BUILD.md) built in Unity 6000.7.1f1 with zero reported warnings. The [Windows package check](../Checks/Package.ps1) launches the extracted DX11 player three times with scripted inputs and isolated in-memory save pages. The controls go through the running game and its UI Toolkit presentation. Each route ended with a landing, delivery, equipped map locket and save validation.

| Tower | Window | Language and presentation | Stamps | Retried legs | Falls |
| --- | --- | --- | ---: | ---: | ---: |
| Hearth | 1280 × 720 | English, forced wrong lane at one mark | 8/8 | 1 | 0 |
| March | 768 × 1280 | Slovak, touch layout, larger text, lower detail | 9/9 | 0 | 0 |
| Free | 1600 × 900 | Slovak, full journey | 10/10 | 0 | 0 |

An additional English run at 768 × 1280 with the touch layout completed March and captured [the equipped charm in a short inventory column](stills/flight/pass.webp). The inventory detail has its own scroll area. At this size with larger text, the stats below the equipment buttons require scrolling.

### Browser journeys

The five [stock browser checks](../Web/play.cjs) passed in Edge. They cover a local restart, input changes on a shared page, portrait inventory, rotation, and both frame-sizing options including fullscreen. A separate local review used Playwright 1.66.0 with headless Edge 159.0.4402.78 on Windows. The browser opened the released static files at the same local origin and path as the earlier test profiles. Only local GET traffic was allowed. It made 161 requests in 20 isolated contexts and recorded 89 review captures. The game reported no browser or HTTP errors. The review used browser input events, menu state and the live-region text for steering cues.

1. Six test saves from 1.0.0 and six from 1.1.0 loaded and saved into the current format. The review compared position, story mode, equipment, inventory, talents, resources, level, tower choice, earlier jobs, world flags, enemy state and the expected new quest focus with each previous page. The pages stay outside the distribution. A previous ending, partial progress and the finished reunion were all represented.
2. On the resumed Two banks journey, use the mast. Open the flight chart, launch, pause and continue. The keyboard route earned ten stamps in ten marks without a retry. The saved position was still the mast before the landing confirmation. After confirmation and reload, Ada was in the meadow and Mila needed the map.
3. Give the map to Mila, equip the locket and reload. The inventory still had one map locket and the pass bell. The locket was equipped and all ten job records were complete. Another conversation left the count at one.
4. On an English touch viewport, disable assistance and miss the first mark. Enable assistance, retry and pause. Resize from 390 × 844 through 320 × 568 and 844 × 390, then return to portrait. Resume without steering. The wing waited four metres from the first mark. Tapping the three lane buttons and Gust earned all ten stamps with one retry. After reload, use the face control, thumb pad and talk button to complete the delivery.
5. On the completed page, travel from the village waystone to the ridge. Revisit the mast. Fly the Flour road with assist and calm camera off. Replay A spark for the pass in Slovak with landscape touch controls. Both routes landed in the meadow with all marks stamped. The original Free ending, completed jobs, equipped locket and single reward were preserved.

| Missed mark | Assisted stop | Gust timing |
| --- | --- | --- |
| ![Retrying one missed mark with assist off](stills/flight/retry.webp) | ![With assist on the glider waits four metres from the mark for a direction](stills/flight/held.webp) | ![The orange pointer moves to the Gust button in the twelve metre zone](stills/flight/steering.webp) |

| Landing after one retry | Mila reads the chart | Replaying a route |
| --- | --- | --- |
| ![All ten stamps and one retry](stills/flight/report.webp) | ![Mila explains where the two carts met](stills/flight/dinner.webp) | ![Three named sails at the mast after delivery](stills/flight/routes.webp) |

| Flour road · desktop keyboard | A spark for the pass · landscape touch |
| --- | --- |
| ![Eight of eight marks on a completed western course](stills/flight/west.webp) | ![Nine marks and nine stamps under the eastern map](stills/flight/east.webp) |

The [wide touch controls](stills/flight/turn.webp) and [portrait combat layout](stills/flight/touch.webp) were exercised in browser emulation. Physical phones, a physical gamepad, a screen reader session, Safari, Firefox and a second Windows computer remain untested. The visual review covers the recorded displays. Browser recording and simulation steps provide no frame-rate guarantee.

### Files and recordings

The Windows archive contains 201 members and 49,428,718 bytes. The packaging check compared every member with its source and scanned the archive and all six web files, including expanded gzip streams, for local profile paths. The upstream Newtonsoft.Json assembly matched the Unity package’s AOT binary. The Windows application is unsigned.

`Vetrisko-Windows-1.2.0.zip` SHA-256

`529e25e934d51051a70024426228e5a302aa9fcd1be78b16a6c253bd84ded251`

The web directory totals 20,716,614 bytes, up 1,596,340 bytes from 1.1.0. The terrain and actor update accounts for most of the new data. The six-file total includes the loader and start image, so it differs from Unity’s build report.

The [editing script](../Checks/Footage.py) preserves frame timing inside each passage from the actual Windows player and cuts the original stereo audio with the picture. FFmpeg decoded all four outputs. Edge activated each Slovak and English WebVTT cue at its midpoint, played the video and wrapped the silent loop. The short approach captures one continuous flight over the mill with the HUD and landing screen.

| Recording | Picture | Frames at 30 fps | Bytes | Captions per language |
| --- | --- | ---: | ---: | ---: |
| Full cut | 1440 × 810 | 1,189 | 20,210,425 | 14 |
| Web cut, same timing | 960 × 540 | 1,189 | 4,313,442 | 14 |
| Mill approach | 1600 × 900 | 289 | 9,580,096 | 3 |
| Silent loop | 960 × 540 | 150 | 665,485 | None |

## Design and engineering references

Consulted on 28 December 2026. All meshes, route paths, interface drawings and shaders for the update were created for this game.

- Unity 6000.7 [Panel Renderer](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-render-runtime-ui/panel-renderer-component), [Panel Settings](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-render-runtime-ui/uie-runtime-panel-settings), [generating visual content](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-ui-renderer/uie-generate-2d-visual-content) and [Painter2D](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/uielements/painter2d) informed the existing panel integration and vector drawing.
- Unity [URP lighting](https://docs.unity3d.com/6000.0/Documentation/Manual/urp/use-built-in-shader-methods-lighting.html) and [shadow methods](https://docs.unity3d.com/6000.0/Documentation/Manual/urp/use-built-in-shader-methods-shadows.html) are from the Unity 6 manual. The actual player targets the version in [ProjectVersion.txt](../ProjectSettings/ProjectVersion.txt).
- Microsoft’s Xbox accessibility guidelines on [text](https://learn.microsoft.com/en-us/xbox/accessibility/xbox-accessibility-guidelines/101), [additional information channels](https://learn.microsoft.com/en-us/xbox/accessibility/xbox-accessibility-guidelines/103), [input](https://learn.microsoft.com/en-us/xbox/accessibility/xbox-accessibility-guidelines/107), [objective clarity](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/109), [context](https://learn.microsoft.com/en-us/xbox/accessibility/xbox-accessibility-guidelines/114) and [motion](https://learn.microsoft.com/en-us/xbox/accessibility/xbox-accessibility-guidelines/117) informed the steering cues and the assist controls. These references do not establish platform certification.
- The GDC [session description on flight animation](https://gdcvault.com/play/1025840) informed how takeoff, banking and arrival read. NVIDIA’s [GPU Gems chapter on vegetation](https://developer.nvidia.com/gpugems/gpugems3/part-iii-rendering/chapter-16-vegetation-procedural-animation-and-shading-crysis) discusses how wind can affect different parts of a plant. The SIGGRAPH [paper on eye control](https://history.siggraph.org/wp-content/uploads/2022/09/2017-Talks-Lopez_The-Eyes-Have-It-Comprehensive-Eye-Control-for-Animated.pdf) informed the separation of gaze and facial motion.
