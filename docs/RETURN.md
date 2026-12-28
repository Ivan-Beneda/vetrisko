# Vetrisko 1.1.0 · Otcov signál

**Build review · 28 December 2026**

Two brass plates at the head of the valley share a single bell. Four sentries guard them. To find out who is tapping on the pipes, Ada has to keep her footing long enough to make each plate ring.

[How to play](../PLAY.txt) · [Build guide](BUILD.md) · [First release](REVIEW.md) · [Production and licences](../CREDITS.md)

## A second route through the valley

The three tower decisions still stand. The final page now looks out on a different live location for each ending. A scrap of map on the lever points south. A completed journey can go straight back to the lake, and an earlier save can continue the original route.

| Mechanism | Player decision | Implementation |
| --- | --- | --- |
| The water wheel | Move eight litres between vessels of capacity eight, five and three. The first pair must hold four each. | [Transfer and hint search](../Assets/Vetrisko/Core/Signal.cs) preserve the amount. The hint is the first edge of a shortest route from the current state. Undo and reset work before the lock opens. |
| The watch bell | Stand on the active plate, dodge away and return. A strike restores stamina, knocks out incoming bolts, stuns sentries and damages them. | The active plate keeps its partial charge. Its neighbour becomes active after the first strike. The northern ending reverses the order. The marked perimeter has a radius of 13 metres. Leaving it or falling permits a fresh attempt. |
| The keepsake | Speak to Pavol once the plates have both sounded and all four sentries have fallen. Wear the pass bell in the charm slot. | [The parry](../Assets/Vetrisko/Core/Combat.cs) restores up to twelve health and readies Gust with the charm on. The last conversation refers back to the choice in the tower. |

The journal lists one story and seven optional jobs during the first journey. The ninth entry appears after the decision. An incomplete water puzzle resets when closed. The game records the solved lock, successful fight, reunion and equipment on the same local pages as the original story. It does not record an active fight. There is no network account.

## Findings from playing 1.0

A keyboard run in an isolated Edge profile reached the village, both outlying mechanisms, the tower, all three choices from a shared checkpoint and the optional arena. The review also covered the two hounds and spindle with emulated multi-touch, including a rotation and reload. These were browser inputs. They were separate from the scripted Windows route.

| Observation | Revision |
| --- | --- |
| When a conversation opened at arm’s length, Ada could hide the speaker. A follow-up could send the player straight back to a silent villager. | The camera frames the actual character above the measured height of the text. An illustrated portrait identifies the speaker beside the choices. Follow-up replies stay in the exchange. |
| The first equipment page gave a rating without the change in total attack or defence. Ingredient quantities were easy to overlook. | Equipment compares current and resulting values. Crafting shows held and required quantities. The final charm describes the move that activates it. |
| Trees or grass could grow through the middle of the bridge where the two road segments stop. | [A shared clearance check](../Assets/Vetrisko/Core/Valley.cs) covers the deck and approaches. Two pairs of moving pennants mark the crossing. |
| A charging hart passing behind Ada filled the view. A projectile could cross the lens at full scale. | The camera rises and draws back for the encounter, even when the target lock changes. A cutaway preserves the silhouette around Ada. The hart’s tell occupies the free quest corner on a wide screen. Projectiles taper and leave the image near the lens. |
| The interaction strip hid Ada’s upper body on a phone. A tall frame could persist after rotating to a short screen. | The touch verb fits between the thumb controls. The host can own both frame dimensions. Larger text applies to item and touch labels. |
| A quick succession of actions could discard rewards as dialogue closed. | The fieldbook holds two receipts until gameplay resumes. Each has a dark ink ground and a coloured edge. Text distinguishes the outcome without relying on colour. |

### Pairs from the running game

Each comparison puts WebGL 1.0 at left and 1.1 at right. Both sides come from the same size of browser viewport. The runs used separate gameplay inputs. The characters and cameras can face slightly different directions.

![Before and after the conversation camera update, 568 by 320](stills/return/speaker-pair.webp)

![The bridge where grass and a conifer crossed the deck, then the same crossing after the clearance correction](stills/return/bridge-pair.webp)

![The health readout moves from above the hart to a warning banner in the free corner. The ground marks the charge lane.](stills/return/hart-pair.webp)

![The same level eleven archer and inventory. The detail page now reports total attack including equipment and talents.](stills/return/pack-pair.webp)

<details>
<summary>Portrait touch controls, 390 × 844</summary>

![The prompt moves from the centre of the character to the gap between the movement stick and actions.](stills/return/phone-pair.webp)

[Village interaction](stills/return/mobile.webp) · [Touch controls during the bell fight](stills/return/touch.webp) · [Charge warning in the Windows player](stills/return/stag.webp)

</details>

## Drawing and interaction checks

The game uses a single UI Toolkit Panel Renderer. The [runtime panel](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-render-runtime-ui/panel-renderer-component), [panel scale](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-render-runtime-ui/uie-runtime-panel-settings), [USS properties](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/properties/reference) and [Painter2D](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/uielements/painter2d) inform the structure and drawing code. The scene keeps its sunset lighting, pre-existing URP configuration, windmill insignia and Alegreya typefaces.

- A first UI Toolkit test exposed light text against bright scenery and a threat overlapping the quest strip on a light test background.
- The next pass added cut pennants behind the location and shortcuts and a separate brass-edged threat marker. The charm had to be selected again in the screenshot fixture to show its actual detail instead of the default weapon. The closing action now remains outside the story scroll.
- A second design pass connected the three vessels to one brass pipe, drew the four-litre marks, added distinct source indicators and animated the fill. Reduced motion skips the transition. Fresh tests covered 29 images, including both selected and unselected vessels, the two HUD backgrounds and the charm.
- A 640 × 480 headless Editor screen capture showed the cover controls over black. The active camera reported a 47-degree field of view and 49 enabled mesh renderers inside its frustum. The Windows player rendered the full landscape behind the cover. The Editor capture is excluded from the showcase. Unity's Visual Studio integration reported a UDP port conflict during editor reloads. No runtime dependency on that integration was added.

The readability review used the Xbox guidance on [text](https://learn.microsoft.com/en-us/xbox/accessibility/xbox-accessibility-guidelines/101), [contrast](https://learn.microsoft.com/en-us/xbox/accessibility/xbox-accessibility-guidelines/102), [additional cues](https://learn.microsoft.com/en-us/xbox/accessibility/xbox-accessibility-guidelines/103), [input](https://learn.microsoft.com/en-us/xbox/accessibility/xbox-accessibility-guidelines/107) and [context](https://learn.microsoft.com/en-us/xbox/accessibility/xbox-accessibility-guidelines/114). The web frame was checked with the W3C guidance on [target size](https://www.w3.org/WAI/WCAG22/Understanding/target-size-minimum.html) and [minimum contrast](https://www.w3.org/WAI/WCAG22/Understanding/contrast-minimum.html) in mind. The checks are limited to the tested layouts and interactions. They do not establish accessibility conformance.

## Hosting and old journeys

Append `fit=host` to an embedded player URL when the containing page controls the frame. The game fills that viewport and omits the height feedback message. On older embeds the original height message remains available. Keep the same origin, storage partition and game path on upgrades. Windows and browser saves remain separate.

The old layout contains 22 inventory entries, eight job states and 34 flags. New fields are appended. The [reader](../Assets/Vetrisko/Core/TravelBook.cs) accepts the complete old layout or the complete new one and rejects mixed counts. A finished 1.0 journey gains the new task. A tracked side job stays selected. The next write uses 1.1.0 and requires a compatible player.

## Verification

The .NET 11 checks passed 45,185 assertions over 24 paths and 18 full walks at 15, 30 and 60 simulation updates per second. The walks covered three endings, both difficulties and the extra chapter, with zero falls on the scripted routes. Recovery separately completed 3,988 round trips and 50,597 checks. The hint search covered all sixteen reachable water states. These checks exercise the rules independently of rendering.

| Check | Result |
| --- | --- |
| Unity 6000.7.1f1 | Both builds completed with zero reported warnings. The final Play Mode run of `Vetrisko.Checks.FieldbookTests.States` passed. |
| Windows x64 | Each run used the actual player with scripted controls and isolated in-memory save pages. The extracted archive completed Hearth in English at 1280 × 720, March with larger touch labels in Slovak at 768 × 1280 and Free in Slovak at 1600 × 900. All three went on to solve the water lock, win the fight, claim the charm, equip it, save and reload. The same build also completed March at 568 × 320 and Hearth at 1920 × 1080 with fewer details. |
| Browser | All five [Playwright checks](../Web/play.cjs) passed on Edge, covering Slovak keyboard input, English touch input, local restart, an input change in the same profile and both embedding modes. |
| Saved games | Six browser checkpoints earned in 1.0 were reopened under the same local origin and path. They cover the ridge, the decision in the tower, each ending and a completed set of eight jobs. Skills, equipment, letters, coins, chests and outcomes matched the earlier pages. Selecting each ending again from the fork opened the new chapter. |
| Story mode with a keyboard and mouse | Loading the eight-job checkpoint, the player reached the water wheel, used a hint, undid and reset a transfer, solved the lock in seven moves, travelled from the lake to the ridge and completed the bell. After the reunion and a browser restart the inventory still held the equipped chime, nine completed jobs, four letters, five visited waystones, six opened chests, 36 defeated enemies, zero falls and the same tower ending. |
| Emulated touch | A fresh start reached Mila using the movement pad. Two earned checkpoints let the reviewer replay the water puzzle and the fight with touch input. The first vessel stayed selected across rotation. The seven moves included portrait at 390 × 844 and landscapes at 568 × 320 and 844 × 390. Moving and casting Gust together, holding the two plates, defeating the sentries and finishing the conversation all worked with larger type. |
| Distribution | All 201 members of the 47,797,876 byte Windows ZIP matched the source files. The archive and the six web files, including expanded gzip payloads, passed local profile checks. The release exporter maps the project’s assembly path. An upstream diagnostic path is present in the unchanged vendor build of Newtonsoft.Json. The hash of that DLL matched the Unity package. |

Two regressions were found during these checks. A saved keyboard setting could hide the movement stick when a profile moved to a touch environment. The two environments now remember their layout choices separately. A pointer resting on the just-equipped item left dark text on a dark action button. The disabled state now retains a paper background under the pointer.

The final separate browser review used 16 isolated local sessions and 103 review captures. It recorded zero browser or HTTP errors. Tests cover simulated pointer, touch and keyboard input. A physical phone, physical controller, assistive technology session, Safari, Firefox and an independent Windows machine are outside this review. A browser save copied to a different local port did not appear in the new session. Keep the hosting address and partition stable.

## Recorded footage

The Windows recording used the game’s scripted 1600 × 900 route with its own stereo output. The edit selects 1,487 rendered frames at 30 fps. It ends during the second plate sequence, before the final conversation. The long version is 1440 × 810. The compact version is 960 × 540 and uses the same frames, timing, audio passages and subtitle times. The five-second silent loop is 150 consecutive rendered frames. Each caption track has fifteen cues. Edge loaded both versions and activated all thirty cues per version at the tested seek times. The edited movies play for 49.567 seconds. The [encoding script](../Checks/Footage.py) checks for skipped frames inside each passage. The [credits](../CREDITS.md) cover production tools, assets and assistance.

## Further field testing

- Have a first-time player navigate from the first clue to the lake with the compass switched off. The wheel is a strong landmark at the last bend, but the valley offers few recognisable shapes from the distant paths.
- At the tower, test whether players can distinguish the consequences of the three outcomes before committing. The ending scene now reflects the choice. A future return to each settlement could show a different workshop in operation.
- On a physical phone, check the held movement input during rotation and the moment when multiple reward messages arrive. A player-adjustable HUD scale and left-handed action layout would be useful to evaluate.
- On the ridge, measure whether the camera cutaway and the cue above the enemy suffice when a near target and a distant projectile overlap. A positional sound comparison should include a player who relies mainly on the visual cues.
