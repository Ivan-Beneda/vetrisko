# Vetrisko

**Kam sa stratil vietor** · 1.2.0 · A compact single-player 3D action RPG in Slovak and English for the browser and Windows.

[Hra v portfóliu](https://ivan-beneda.vezen.chatgpt.site/?p=vetrisko) · [English](https://ivan-beneda.vezen.chatgpt.site/?p=vetrisko&lang=en) · [Windows build and SHA-256](https://github.com/Ivan-Beneda/vetrisko/releases/latest) · [Controls](PLAY.txt) · [Build guide](docs/BUILD.md) · [Mapa návratu · flight guide and tests](docs/FLIGHT.md) · [Otcov signál · earlier chapter](docs/RETURN.md) · [First release](docs/REVIEW.md) · [Credits and asset sources](CREDITS.md)

![Ada banks towards the lake on her way home](docs/stills/flight/wing.webp)

Veterné mlyny nad Hájom stíchli. Ada sa po siedmich rokoch vracia domov a zisťuje, že jej otec zmizol. Oslov Milu pri stánkoch, oprav mlyn a skús rozlúštiť, kam vedú štyri roztrúsené listy. Na druhú stranu mosta sa dá dostať aj bez nich.

**Otcov signál** sa otvorí po rozhodnutí vo veži. Ak už máš príbeh dohraný, načítaj svoju cestu a vydaj sa k vodnému kolesu na brehu plesa.

**Mapa návratu** pokračuje po stretnutí s otcom. Na hrebeni pri rázcestí rozopni Pavlovo plátenné krídlo. Prvú trasu určí tvoje rozhodnutie vo veži. Zvoľ dráhu, chyť poryv tesne pred značkou a dones mapu Mile. Potom si môžeš preletieť všetky tri trasy. Hra načíta pozície z 1.0 aj 1.1. Po novom uložení pokračuj vo verzii 1.2.

## Play

Ada returns after seven years to find the village mills idle. The mechanism feeding the valley also sustains the kilns beyond the ridge. Choose where to go after meeting the miller. The abandoned lift, a sequence of bells and the vane mechanism lead to three seals. Letters, neighbours and a missing courier reveal another possibility at the tower.

| Exploration | Combat |
| --- | --- |
| ![Mila explains what went missing](docs/stills/flight/mila.webp) | ![Ada faces the brass hart as a storm gathers](docs/stills/flight/stag.webp) |
| Track a job or mark a destination on the map. Find five waystones and travel between the ones you have visited. | Read the warning on the ground, dodge a charge, parry or switch to a bow. A kestrel or a fox joins the journey. |
| ![The valley map](docs/stills/flight/atlas.webp) | ![Ada inspecting her pack and equipment](docs/stills/flight/pack.webp) |
| The original journey has seven side jobs including an escort, gathering, a rescue and a repeatable three-wave trial. | Buy, sell and craft. Equip a weapon, armour and a charm. Spend points across four talents. Seven recipes are split between two workshops. |

### Father’s signal

After any of the three endings, a clue sends Ada back to the lake. Solve the sluice, cross the valley and ring the watch bell on the mountain. The order of the plates and a final conversation depend on the choice at the tower. A new charm changes the reward for a well-timed parry.

| The lake | The ridge |
| --- | --- |
| ![Ada approaches the waterwheel with her kestrel](docs/stills/flight/wheel.webp) | ![The opened bridge leads to the ridge](docs/stills/flight/bridge.webp) |
| ![Three linked vessels at the sluice](docs/stills/flight/lock.webp) | ![Ada charges a gold plate beside the bell](docs/stills/flight/pulse.webp) |

### A map home

On returning from the watch bell, check the journal for a route to Pavol’s wing. Ada’s choice at the tower determines whether the village needs a flour road, a hand mill or a crossing between the two banks. Take off at the ridge waystone. The current carries you along the hills. **The return chart** shows the next mark. **Tap A, S or D once** to change lane. When the arrow and the lane match, use **R** in the last twelve metres for an optional stamp. Use **P** to pause, steady the camera or give yourself more time. If you miss a mark, you can retry that leg.

| Above the mills | Back on foot |
| --- | --- |
| ![The last mark of the flour road above the mill](docs/stills/flight/flyover.webp) | ![The map locket in Ada’s pack](docs/stills/flight/medallion.webp) |
| The wing lands by itself. Confirm the landing to step into the meadow and save. | Give the map to Mila. The new charm readies a dodge on gust and recovers up to 24 stamina. |

See the [same walk before and after the valley update](docs/FLIGHT.md#the-same-walk-in-two-releases). The [chapter guide](docs/FLIGHT.md) covers the three routes, camera, assist options, save compatibility and test limits. The game takes place in one valley. The wing follows a designed course with three steering lanes.

### Starting and returning

- A new journey starts on a free page. Three pages, each with a backup, stay on the current device. On the web, keep the same site, storage partition and game path. Clearing site data can remove progress. There is no account or cloud save.
- The game reads journeys from 1.0.0 and 1.1.0. New saves require 1.2.0. Leaving mid-flight returns you to the mast. Save outside combat, trials and puzzles. Entering pause while safe saves changed progress. After the decision at the tower, continue exploring with the ending intact.
- Use **WASD** and **F** to get started. **I** opens the pack, **J** the journal and **M** the map. **F1** opens the guide. On a touchscreen use the left pad for movement and drag on the right to look.
- Switch languages at the title screen. Settings include story difficulty, camera speed, larger text, touch controls, field hints, the compass, reduced movement, a calm flight camera, flight assistance, environment detail and separate music and effects levels.

## What is here

The deployed player is built from the same C# game rules and Unity scene as the Windows executable. The compact game is set in one continuous valley. Combat, the job graph and the recording format have headless tests independent of the renderer. The playable builds use the actual camera, characters, input, audio and UI Toolkit fieldbook.

| Location | Responsibility |
| --- | --- |
| [Core](Assets/Vetrisko/Core) | Combat, navigation, dialogue, crafting, job state, local save validation and the ground and air test routes |
| [Play](Assets/Vetrisko/Play) | Unity input and session management, scene construction, animation, audio and optional Windows verification |
| [Interface](Assets/Vetrisko/Interface) | UXML, USS, focus and touch controls, map, inventory, flight log and steering cues |
| [Art](Art) | Blender generators, portraits, procedural texture plates, icon rasterisation and loop processing |
| [Checks](Checks) | C# rules, save recovery, packaging, path checks and the edit of a player recording |
| [Web](Web) | Static host, progress display, build checks and Playwright journeys |
| [dist](dist) | Six files for static hosting with WebGL 2 support |

Development and testing were extensively assisted by OpenAI Codex. The score was generated with OpenAI Sound. See [production notes and font licences](CREDITS.md).
