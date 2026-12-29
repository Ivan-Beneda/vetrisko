# Build and test

The checked-in web player is directly usable. Rebuilding the game requires a licensed Unity installation. Build output, raw frames and the Editor cache are intentionally outside the published source.

## Play the web build locally

Use Node.js 24 and run the following command at the repository root.

```powershell
node Web/serve.mjs
```

Open [the Slovak start screen](http://127.0.0.1:4236/?lang=sk) or [a new story-mode journey in English](http://127.0.0.1:4236/?lang=en&story=1). Serve the six files in `dist` together. Keep the three gzip payloads with the extension `.unityweb`. The loader provides a decompression fallback for static hosts. Keep the same origin, storage partition and path on upgrades. Append `fit=host` to an embedded player URL if the host controls frame size. That mode uses the complete dynamic viewport height and omits the fallback height message. Opening the HTML directly from a file URL is unsupported.

## Build from the project

Use a short checkout path. Unity 6000.7.1f1 with Windows x64 Mono and Web Build Support was used. URP, input and interface dependencies are pinned in [the package lock](../Packages/packages-lock.json). Use the project root and open [the playable scene](../Assets/Vetrisko/Vetrisko.unity). In the Editor, switch to the chosen platform and select **Vetrisko / Build web player** or **Vetrisko / Build Windows player**.

For the Unity CLI, close other Editors using this checkout. Run one command at a time. Without an explicit output, the static methods write into `Builds/Browser` and `Builds/Windows` respectively. The CLI passes `--output` to those methods as `-buildOutput`. Use a new directory for each build. Keep the final directory name `Browser` in the web build because the static loader reads files named `Browser.*`.

```powershell
unity build . --target WebGL --execute-method Vetrisko.Editor.Publication.Browser --format json
./Web/Publish.ps1
./Checks/Privacy.ps1 -Web dist

unity build . --target StandaloneWindows64 --execute-method Vetrisko.Editor.Publication.Desktop --format json
./Checks/Package.ps1 -Smoke
```

Inspect the build result and the **VETRISKO BUILD PASS** message. The Editor menu exporter checks platform and scene, uses strict mode and rejects the wrong browser compression settings. Packaging needs PowerShell 7. It accepts a different runtime folder via `-Player` and requires an unused destination via `-Archive` for repeated runs. It includes the player, runtime dependencies, instructions, credits and both font licences. It checks every archive entry against its source and scans for local profile paths. A successful smoke test runs the executable extracted from that ZIP through all three decisions. Each route continues through the water puzzle, watch bell fight, reunion, survey flight, landing and handover. The Hearth check intentionally misses a mark and retries that leg. Each check verifies the stamp count, the landing save, the equipped locket and a return to the main menu followed by loading the same page. All three checks continue through both sisters, the cold kiln, three ribs, a handover and the selected lamp. Each check pauses and finishes the short scene. The player reloads the same page, walks to the lit lamp, opens the scene again and skips it. The executable is unsigned.

The standalone exporter uses Unity’s [additional compiler arguments](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityeditor/playersettings/setadditionalcompilerarguments) to apply a C# [PathMap](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/compiler-options/appconfig-compiler-option#pathmap) during release builds. The game assembly’s CodeView record then refers to `/_/vetrisko` and the exporter restores the previous arguments. Unity may serialize an empty list for the Standalone target. Keep the mapping out of normal debugging sessions. The packaging check rejects machine paths in this record and checks the contents of the resulting archive for the current home directory. Vendor assemblies stay intact.

## Test independently

| Check | How to run |
| --- | --- |
| Deterministic C# rules, .NET SDK 11 | `dotnet run --project Checks -c Release` |
| UI Toolkit | Play Mode test runner, `Vetrisko.Checks.FieldbookTests.States`. Captures are written below `Temp/UIStates`. |
| Browser | With Playwright and Edge available to Node, run `node --test Web/play.cjs`. Set `CHANNEL` to a locally installed Chromium channel if needed. The tests start their own loopback server and use isolated contexts. One journey approaches Mila from the crossroads, asks about Ada’s father, accepts the job and checks her answer after a reload. Another selects Stores and Gear at 390 × 844 and checks the item names in the web player’s live region before opening the journal. |
| Packaged Windows | `./Checks/Package.ps1 -Smoke` runs the three routes and verifies the exit markers. It leaves the extracted test copy and logs beside the test archive. |

The optional Windows verification mode uses a per-run in-memory copy of the page store. Run the program in its own empty working directory. For example, from PowerShell, with `$exe` set to the absolute path of the extracted Vetrisko executable, run

```powershell
$flags = '-batchmode -force-d3d11 -screen-fullscreen 0 -screen-width 1600 -screen-height 900 -logFile journey.log -vetrisko-check -vetrisko-shots'
$p = Start-Process -FilePath $exe -ArgumentList $flags -WorkingDirectory $PWD -WindowStyle Hidden -PassThru
$p.WaitForExit()
if ($p.ExitCode -ne 0) { throw 'Player check failed' }
Select-String -Path journey.log -Pattern 'VETRISKO PLAYER PASS'
```

The check supplies an input sequence to the gameplay simulation and navigation events to UI Toolkit. It records the actual rendered scene, menu actions and save validation. It does not imitate a physical keyboard or controller. `-vetrisko-short` selects the shorter route. Add `-vetrisko-home` for the village decision or leave both switches out for the letters route. `-vetrisko-en`, `-vetrisko-lite`, `-vetrisko-big` and `-vetrisko-touch` adjust the test presentation. A test with simulated touch controls does not certify any physical handset. Add `-vetrisko-miss` to test leg recovery. A controlled miss is injected through the wrong lane button. `VETRISKO AIR` records route, marks, stamps, retries and pilot steps. `VETRISKO GLASS` records the lamp, reload, ribs, dodges, clear warnings and burns. The Hearth route normally hands the lens to the ferrymaster. Add `-vetrisko-ferry` to choose that lamp on another route.

For the glassworks showcase, use the full Slovak route with `-vetrisko-light -vetrisko-ferry -vetrisko-shots` and 1600 × 900. For a reprise of the valley and flight edit, use `-vetrisko-film -vetrisko-shots` instead. Keep graphics enabled. Run `python Checks/Footage.py path/to/Proof-id path/to/new/output` with NumPy and FFmpeg on the path. This cut expects the full route's clip sequence and a 48 kHz stereo device. It preserves 30 frames per second, extracts the original stereo passages, adds short gain fades at cuts and produces the film, a silent five-second hover excerpt and two caption files. Test captures are larger than the released game.

For the uncut flight above the village mill, run a separate 1600 × 900 check with `-vetrisko-short -vetrisko-home -vetrisko-arrival -vetrisko-shots`. Run the same Python command against its new `Proof-id` and a fresh destination. The edit detects the single `mill-approach` clip and keeps the HUD, sound, frame order and the actual landing transition. It saves `vetrisko-landing.mp4` with Slovak and English WebVTT tracks.

For a second, smaller copy of the full showcase, run `python Checks/Footage.py path/to/Proof-id path/to/new/site-output --compact 960`. The two-pass render goes back to the original frames and audio. It keeps both caption files and every frame. Pass logs stay with the original capture. The compact path checks a budget of 4.0 to 4.6 MB for this cut. The hover clip comes from the full-size run.

## Optional art work

The prepared meshes, portraits, fonts and sounds are already included. To inspect the generators, work in fresh output directories to avoid altering imported resources.

```powershell
blender --background --factory-startup --python-exit-code 1 --python Art/export.py -- --group all --output Builds/art/meshes
blender --background --factory-startup --python-exit-code 1 --python Art/studio.py -- --mode portrait --samples 24 --output Builds/art/cast
node Art/imprint.cjs Builds/art/prints
node Art/weather.cjs Builds/art/weather
```

Choose new destinations. The FBX exporter stops on an existing filename. Use `--group actors` to export only the fifteen weighted rigs. `--group glass` covers the workshop, panes, clasp, ferry and lamps, `--group guardian` the newt, and `--group letters` the two mugs, lantern, cart and paddle. `--group signal` exports the two mechanisms and Pavol. `--group wing` covers the four airborne and ground props, and `--group village` the village buildings and Juro. Use `Art/studio.py -- --mode study --cast Mila Ruza Zora --output Builds/art/study` for larger costume studies. `Art/cameos.py` is the earlier portrait generator. Both Node scripts need `@napi-rs/canvas` resolved by Node. Blender scripts supply original mesh geometry and named parts. [The runtime sculpture loader](../Assets/Vetrisko/Play/Sculpture.cs) animates the parts. The Ogg masters are checked in, so no generative service or raw WAV takes are needed to rebuild the application.
