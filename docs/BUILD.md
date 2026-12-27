# Build and test

The checked-in web player is directly usable. Rebuilding the game requires a licensed Unity installation. Build output, raw frames and the Editor cache are intentionally outside the published source.

## Play the web build locally

Use Node.js 24 and run the following command at the repository root.

```powershell
node Web/serve.mjs
```

Open [the Slovak start screen](http://127.0.0.1:4236/?lang=sk) or [a new story-mode journey in English](http://127.0.0.1:4236/?lang=en&story=1). Serve the six files in `dist` together. Keep the three gzip payloads with the extension `.unityweb`. The loader provides a decompression fallback for static hosts. Use a stable path to keep the browser's local save location stable. Opening the HTML directly from a file URL is unsupported.

## Build from the project

Use a short checkout path. Unity 6000.7.1f1 with Windows x64 Mono and Web Build Support was used. URP, input and interface dependencies are pinned in [the package lock](../Packages/packages-lock.json). Use the project root and open [the playable scene](../Assets/Vetrisko/Vetrisko.unity). In the Editor, switch to the chosen platform and select **Vetrisko / Build web player** or **Vetrisko / Build Windows player**.

For the Unity CLI, close other Editors using this checkout. Run one command at a time. The static methods write into `Builds/Browser` and `Builds/Windows` respectively.

```powershell
unity build . --target WebGL --execute-method Vetrisko.Editor.Publication.Browser --format json
./Web/Publish.ps1
./Checks/Privacy.ps1 -Web dist

unity build . --target StandaloneWindows64 --execute-method Vetrisko.Editor.Publication.Desktop --format json
./Checks/Package.ps1 -Smoke
```

Inspect the build result and the **VETRISKO BUILD PASS** message. The Editor menu exporter checks platform and scene, uses strict mode and rejects the wrong browser compression settings. Packaging needs PowerShell 7. It accepts a different runtime folder via `-Player` and requires an unused destination via `-Archive` for repeated runs. It includes the player, runtime dependencies, instructions, credits and both font licences. It checks every archive entry against its source and scans for local profile paths. A successful smoke test runs the executable extracted from that ZIP through all three decisions and reloads the saved journey. The executable is unsigned.

## Test independently

| Check | How to run |
| --- | --- |
| Deterministic C# rules, .NET SDK 11 | `dotnet run --project Checks -c Release` |
| UI Toolkit | Play Mode test runner, `Vetrisko.Checks.FieldbookTests.States`. Captures are written below `Temp/UIStates`. |
| Browser | With Playwright and Edge available to Node, run `node --test Web/play.cjs`. Set `CHANNEL` to a locally installed Chromium channel if needed. The tests start their own loopback server and use isolated contexts. |
| Packaged Windows | `./Checks/Package.ps1 -Smoke` runs the three routes and verifies the exit markers. It leaves the extracted test copy and logs beside the test archive. |

The optional Windows verification mode uses a per-run in-memory copy of the page store. Run the program in its own empty working directory. For example, from PowerShell, with `$exe` set to the absolute path of the extracted Vetrisko executable, run

```powershell
$flags = '-batchmode -force-d3d11 -screen-fullscreen 0 -screen-width 1600 -screen-height 900 -logFile journey.log -vetrisko-check -vetrisko-shots'
$p = Start-Process -FilePath $exe -ArgumentList $flags -WorkingDirectory $PWD -WindowStyle Hidden -PassThru
$p.WaitForExit()
if ($p.ExitCode -ne 0) { throw 'Player check failed' }
Select-String -Path journey.log -Pattern 'VETRISKO PLAYER PASS'
```

The check uses actual gameplay requests, UI actions and save validation. `-vetrisko-short` selects the shorter route. Add `-vetrisko-home` for the village decision or leave both switches out for the letters route. `-vetrisko-en`, `-vetrisko-lite`, `-vetrisko-big` and `-vetrisko-touch` adjust the test presentation. A test with simulated touch controls does not certify any physical handset.

For the showcase, use the full Slovak route with `-vetrisko-film` and 1600 × 900. Keep graphics enabled. Run `python Checks/Footage.py path/to/Proof-id path/to/new/output` with NumPy and FFmpeg on the path. This cut expects the full route's clip sequence and a 48 kHz stereo device. It preserves 30 frames per second, extracts the original stereo passages, adds short gain fades at cuts and produces the film, a silent hover excerpt and two caption files. Test captures are larger than the released game.

## Optional art work

The prepared meshes, portraits, fonts and sounds are already included. To inspect the generators, work in fresh output directories to avoid altering imported resources.

```powershell
blender --background --factory-startup --python-exit-code 1 --python Art/export.py -- --group all --output Builds/art/meshes
blender --background --factory-startup --python-exit-code 1 --python Art/cameos.py -- --output Builds/art/cast
node Art/imprint.cjs Builds/art/prints
```

The last command needs `@napi-rs/canvas` resolved by Node. Blender scripts supply original mesh geometry and named parts. [The runtime sculpture loader](../Assets/Vetrisko/Play/Sculpture.cs) animates the parts. The Ogg masters are checked in, so no generative service or raw WAV takes are needed to rebuild the application.
