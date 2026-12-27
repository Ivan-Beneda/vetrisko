# Build review · 27 December 2026

This record covers the first playable release of **Vetrisko**. It distinguishes screenshots of the Editor, Windows runs and browser sessions. The separate [build instructions](BUILD.md) and [credits](../CREDITS.md) identify tools and asset sources.

## A readable valley

The target was a mountain settlement at sunset with turning mills, people and moving enemies. The player has to read a gate, a moving creature and a distant landmark at the same time. Broad areas of flat painted colour, a restrained haze and dark moving silhouettes separate the play space from the sky. The houses have warm plaster, while shaded slopes and spruce rows stay cool.

| First lighting pass | Reduced haze |
| --- | --- |
| ![First mill view](stills/dawn-first.webp) | ![Mill roofs and their shadows after the near haze was reduced](stills/dawn-read.webp) |
| ![First practice slope](stills/slope-first.webp) | ![Final practice slope with greater separation between the trees and the character](stills/slope-read.webp) |

- The Unity CLI and pipeline package connected to a separate Unity 6000.7.1f1 project. The playable scene started as a copy of the clean URP sample. The sample itself was not modified and is not required in the distributed checkout.
- The active scene is [Assets/Vetrisko/Vetrisko.unity](../Assets/Vetrisko/Vetrisko.unity). All four roots are on layer 0. **Main Camera** keeps the full culling mask and the only AudioListener. **Directional Light** is the realtime sun. **Global Volume** keeps the original sample profile. **Vetrisko** holds Journey and the Panel Renderer linked to its theme, panel settings and UXML.
- The Editor used quality level 1 with the **PC_RPAsset** override in URP 17.7. Examined project settings included Graphics, Quality, Player, Audio, Input and Editor build scenes. Pipeline references under `Assets/Settings` include PC_Renderer, PC_RPAsset, Mobile_Renderer, Mobile_RPAsset, SampleSceneProfile, DefaultVolumeProfile and UniversalRenderPipelineGlobalSettings. These profiles retain their template settings.
- The light-scene pass moved the sun from 50° pitch and 330° yaw to 14.85° and 192.50°. The temperature changed from 5000 K to 3690 K and intensity from 2 to 2.36. Soft shadow strength changed from 1 to 0.87. Ambient intensity finishes at 0.87. The scene uses **West.mat**, **West.shader** and **Facet.shader**. Matte painted surfaces and a runtime-built valley use realtime illumination. No baked lightmaps, permanent preview geometry or reflection probes were added.
- The temporary edit-mode preview in `Play/WesternView.cs` was ended and the scene checked for unsaved changes. Six pairs of views compared close paths, settlements and distant slopes. Warm roof edges stayed visible as the nearer haze was reduced. The images above are regular camera captures from the two passes. The live game below uses the moving player camera.

## A fieldbook that leaves combat visible

The requested interface is UI Toolkit. The create-ui pass used the runtime Panel Renderer and a single book with a map, journal, equipment and talents. The cover carries a working mill seal. The narrow HUD separates the objective from thumb controls. A player can drag equipment or equip it with buttons. Direction, shape and text accompany colour. Combat warnings are in the world.

| Early portrait play view | Revised portrait play view | Browser inventory |
| --- | --- | --- |
| ![Earlier hint crossing the character](stills/phone-first.webp) | ![Hint placed below the objective, away from the character](stills/phone-read.webp) | ![Equipment in the English touch layout](stills/web-en.webp) |

1. The first UI pass established input, focus and panel size. The early portrait hint sat over the player. The next pass moved it below the objective, tightened navigation and separated the touch targets.
2. The printed interface pass added the illustrated map, portraits, inventory marks and typography. A vector background warning showed missing icons in a runtime renderer. The original 32 SVG marks now have raster fallbacks from the same paths. Subsequent captures showed visible symbols. Fractional USS values were corrected and the tests repeated.
3. The Play Mode suite [FieldbookTests.States](../Assets/Vetrisko/Interface/Tests/FieldbookTests.cs) in `com.unity.ui.test-framework` 6.7.0 reviewed 22 screen states. The final run passed. Coverage included both languages, combat warning, enlarged type, equip by drag, trade, crafting, dialogue, the two puzzles, the map and touch layout. The runner writes its review frames to `Temp/UIStates`. [The selected stills](stills/) remain with this repository.
4. The first unattended Windows capture contained a blank scene. The recorder now requests a real render target through the pipeline, with UI and scene captured together. Only the corrected recording is used. It is not a benchmark of interactive frame rate.
5. On touch-enabled Chromium the 6000.7.1f1 event path raised a WebAssembly SuspendError. The game document lets the loader choose its synchronous compatibility path on touch devices without changing the host's WebAssembly object. The input bridge reads coarse pointer and reduced motion preferences, then respects saved options. It also relays selected prompts, menu labels and game feedback into a live region. Those cues do not make real-time action fully screen-reader playable.

## Verification

| Surface | Observed result |
| --- | --- |
| Core against .NET 11 | 43,999 assertions, including 24 story paths and six on-foot runs at 15, 30 and 60 steps per second. The save exercise separately reports 1,186 round trips and 14,434 checks. |
| Windows x64 | The release candidate built with zero warnings and zero errors. All three decisions completed after extraction of the ZIP. Each run checked leaving the finale, returning to the cover and loading back into the same result. |
| Windows short routes | 2,269 simulation steps and 44 UI submissions each at 1280 × 720 in English and 768 × 1280 in Slovak. |
| Windows letters route | 4,080 simulation steps and 89 UI submissions at 1600 × 900 in Slovak. The companion, mountain trail, goat, letters and fight at the tower are in this route. |
| WebGL | A fresh project import and a later build with the input bridge succeeded. Six static files passed the local-path scan, including decompressed gzip data. |
| Edge / keyboard | The Slovak player entered the market, paused, reloaded in the same browser context and resumed at the new location. Journal, map, gear, talents and guide opened from the keyboard. |
| Edge / simulated touch | English at 390 × 844, a rotated 844 × 390 playfield, reduced motion, equipment, pause, reload and continue. Both automated browser cases passed without page exceptions or external network requests. |
| Embedded WebGL | A third test loads the real player inside a portfolio frame, resizes the viewport from 320 to 844 CSS pixels and checks the document width, game width and right edge of the canvas against the frame. The 1.0.0 web shell let the minimum height widen a narrow frame. An explicit width now keeps the right edge visible. This adjustment is web-only. |
| Audio | One listener, 48 kHz Editor output, no AudioMixer. Four prepared stereo Vorbis assets at 44.1 kHz retained the default Decompress On Load setting with no mono conversion. Sources mix as non-spatial stereo. Four loops or cues run 57.8, 68.8, 50.5 and 31 seconds. The film has a stereo 48 kHz mix recorded by Unity. No post-test importer override was applied. |
| Limits | These runs do not establish physical phone performance, coverage on Safari or consoles, or physical gamepad compatibility. Only Windows has been taken through each ending in the packaged player. The web tests cover opening play, menus, a position change and persistence. |

The film has 1,018 selected frames at 30 frames per second. The Windows scene, the quiet menu, the surrender of control during a puzzle, live fights and the end of the journey were visually checked. No Windows usernames, local paths or saved journeys are included in these images.

## Files and tools

The build uses [Publication.cs](../Assets/Editor/Publication.cs), the Unity project settings, the input-actions asset, the package manifest and lock, and the paths below. Companion `.meta` files carry Unity import state. The authored asset tree relative to `Assets/Vetrisko` is listed here for review.

**.** · `Vetrisko.Runtime.asmdef`, `Vetrisko.unity`, `West.mat`

**Core** · `Combat.cs`, `Conversation.cs`, `Journal.cs`, `Pack.cs`, `TravelBook.cs`, `Trip.cs`, `Valley.cs`, `ValleyLife.cs`

**Interface** · `Conversations.cs`, `Fieldbook.cs`, `Goods.cs`, `Ink.tss`, `Journey.uss`, `Journey.uxml`, `Marks.cs`, `Menus.cs`, `Road.cs`, `TravelInput.cs`, `ValleyPanel.asset`, `Wayfinding.cs`

**Interface/Fonts** · `AlegreyaSC-Bold.ttf`, `AlegreyaSans-Medium.ttf`, `alegreyasans-OFL.txt`, `alegreyasc-OFL.txt`

**Interface/Icons** · `Amber.svg`, `Bow.svg`, `Camp.svg`, `Cloak.svg`, `Coat.svg`, `Cog.svg`, `Compass.svg`, `Evade.svg`, `Feather.svg`, `Focus.svg`, `Foil.svg`, `Guard.svg`, `Journal.svg`, `Key.svg`, `Knife.svg`, `Mail.svg`, `Map.svg`, `Pack.svg`, `Pike.svg`, `Plant.svg`, `Plume.svg`, `Plus.svg`, `Rest.svg`, `Rock.svg`, `Salt.svg`, `Save.svg`, `Shaft.svg`, `Soup.svg`, `StormBow.svg`, `Strike.svg`, `Tonic.svg`, `Wind.svg`

**Interface/Portraits** · `Ada.png`, `Bela.png`, `Iva.png`, `Juro.png`, `Lea.png`, `Mila.png`, `Niko.png`, `Oto.png`, `Tana.png`, `Tea.png`, `Tono.png`, `Vilo.png`

**Interface/Press** · `Cartograph.png`, `Folio.png`, `Frost.png`, `GlyphAmber.png`, `GlyphBow.png`, `GlyphCamp.png`, `GlyphCloak.png`, `GlyphCoat.png`, `GlyphCog.png`, `GlyphCompass.png`, `GlyphEvade.png`, `GlyphFeather.png`, `GlyphFocus.png`, `GlyphFoil.png`, `GlyphGuard.png`, `GlyphJournal.png`, `GlyphKey.png`, `GlyphKnife.png`, `GlyphMail.png`, `GlyphMap.png`, `GlyphPack.png`, `GlyphPike.png`, `GlyphPlant.png`, `GlyphPlume.png`, `GlyphPlus.png`, `GlyphRest.png`, `GlyphRock.png`, `GlyphSalt.png`, `GlyphSave.png`, `GlyphShaft.png`, `GlyphSoup.png`, `GlyphStormBow.png`, `GlyphStrike.png`, `GlyphTonic.png`, `GlyphWind.png`, `Paper.png`, `Pigment.png`, `Rag.png`, `Sails.png`, `Seal.png`, `Veil.png`, `Waypoint.png`

**Interface/Tests** · `FieldbookTests.cs`, `Vetrisko.InterfaceTests.asmdef`

**Play** · `AssemblyInfo.cs`, `BrowserHints.cs`, `Brush.cs`, `Effects.cs`, `Foley.cs`, `Journey.cs`, `Landscape.cs`, `Rehearsal.cs`, `Sculpture.cs`, `Shelves.cs`, `Stage.cs`, `Village.cs`, `WesternView.cs`

**Plugins/WebGL** · `Valley.jslib`

**Resources** · `Facet.shader`, `West.shader`

**Resources/Score** · `free-wind.ogg`, `the-grove.ogg`, `the-ridge.ogg`, `the-stag.ogg`

**Resources/Sculpture** · `Ada.fbx`, `Bela.fbx`, `Bells.fbx`, `Blade.fbx`, `Bow.fbx`, `Bridge.fbx`, `Cart.fbx`, `Coffer.fbx`, `Column.fbx`, `Dawn.fbx`, `Fox.fbx`, `Goat.fbx`, `Hart.fbx`, `Hen.fbx`, `Hound.fbx`, `House.fbx`, `Hut.fbx`, `Iva.fbx`, `Juro.fbx`, `Kestrel.fbx`, `Lea.fbx`, `Letter.fbx`, `Market.fbx`, `Mila.fbx`, `Mill.fbx`, `Moth.fbx`, `Niko.fbx`, `Oto.fbx`, `Shop.fbx`, `Skiff.fbx`, `Spear.fbx`, `StormBow.fbx`, `Swift.fbx`, `Tana.fbx`, `Tea.fbx`, `Tono.fbx`, `Tower.fbx`, `Vane.fbx`, `Vilo.fbx`, `Warden.fbx`, `Waystone.fbx`, `Well.fbx`

## Technical reading

The following documentation informed the review, alongside the local Unity CLI, pipeline, UI, lighting and audio guidance. The template and the final settings are both tied to the Editor version indicated in [ProjectVersion.txt](../ProjectSettings/ProjectVersion.txt).

### Direction, colour and shadows

- [Lighting configuration workflow](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting-configuration-workflow)
- [Set the render pipeline asset](https://docs.unity.com/en-us/engine/6000.7/manual/render-pipelines/choose-a-render-pipeline/srp-setting-render-pipeline-asset)
- [Lighting in URP](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting)
- [Ambient light](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting-light-sources/lighting-ambient-light)
- [URP Light component](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/light-component)
- [Shadow configuration](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/shadows/shadow-configuration)
- [Optimize shadow rendering in URP](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/shadows-in-urp/shadows-optimization)
- [Choose a light mode](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting-light-sources/components/configuring/light-modes/choose)
- [Reflection Probes](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/reflections/reflection-probes)
- [use built in shader methods / lighting](https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/writing-custom-shaders-urp/use-built-in-shader-methods/lighting)
- [custom lighting / introduction](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/custom-lighting/introduction)
- [use built in shader methods / shadows](https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/writing-custom-shaders-urp/use-built-in-shader-methods/shadows)
- [writing custom shaders urp / use built in shader methods](https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/writing-custom-shaders-urp/use-built-in-shader-methods)
- [writing shaders urp / unlit color](https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/writing-custom-shaders-urp/writing-shaders-urp/unlit-color)
- [deferred rendering path / make shader compatible with deferred](https://docs.unity.com/en-us/engine/6000.7/manual/render-pipelines/universal-render-pipeline/introduction/urp-concepts/rendering-paths/deferred-rendering-path/make-shader-compatible-with-deferred)

### Panels, input and illustration

- [Panel Renderer component](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-render-runtime-ui/panel-renderer-component)
- [Panel Settings properties](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-render-runtime-ui/uie-runtime-panel-settings)
- [Theme Style Sheet](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/uie-tss)
- [USS properties reference](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/properties/reference)
- [Custom properties](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/variables/custom-properties)
- [USS transitions](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/properties/uie-transitions)
- [Set background images](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/properties/uib-styling-ui-backgrounds)
- [Visual elements reference](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-element-ref)
- [Work with text](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-work-with-text)
- [Events](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-events)
- [Manipulators](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-events/uie-manipulators)
- [Create a drag-and-drop UI](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-events/uie-event-examples/uie-create-drag-and-drop-ui)
- [Generate 2D visual content](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-ui-renderer/uie-generate-2d-visual-content)
- [Create a radial progress indicator](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-ui-renderer/uie-radial-progress-use-vector-api)
- [Painter2D](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/uielements/painter2d)
- [FillGradient](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/uielements/fillgradient)
- [Work with vector graphics](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-ui-renderer/work-with-vector-graphics)
- [Move elements at runtime](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-runtime-examples/uie-move-elements-at-runtime)
- [Capture the pointer](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-events/uie-capture-the-pointer)
- [uie uss / selectors](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/selectors)

### Rendering, packaging and browser compatibility

- [audiorenderer / start](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/audiorenderer/start)
- [audiorenderer / render](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/audiorenderer/render)
- [audiorenderer / getsamplecountforcaptureframe](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/audiorenderer/getsamplecountforcaptureframe)
- [screencapture / capturescreenshotastexture](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/screencapture/capturescreenshotastexture)
- [uielements / navigationsubmitevent](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/uielements/navigationsubmitevent)
- [visualelement / sendevent](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/uielements/visualelement/sendevent)
- [time / captureframerate](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/time/captureframerate)
- [renderpipeline / standardrequest](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/rendering/renderpipeline/standardrequest)
- [renderpipeline / submitrenderrequest](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/rendering/renderpipeline/submitrenderrequest)
- [camera / submitrenderrequest](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/camera/submitrenderrequest)
- [command line arguments / player](https://docs.unity.com/en-us/engine/6000.7/manual/unity-editor/command-line-arguments/player)
- [unityengine / rendertexture](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/rendertexture)
- [multiple / user render requests](https://docs.unity.com/en-us/engine/6000.7/manual/cameras/urp/multiple/user-render-requests)
- [unityengine / waitforendofframe](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/waitforendofframe)
- [ScriptReference / PlayerSettings.SetIcons.html](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/PlayerSettings.SetIcons.html)
- [Manual / webgl deploying.html](https://docs.unity3d.com/6000.0/Documentation/Manual/webgl-deploying.html)
- [Manual / webgl input.html](https://docs.unity3d.com/6000.0/Documentation/Manual/webgl-input.html)
- [ScriptReference / WebGLInput captureAllKeyboardInput.html](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/WebGLInput-captureAllKeyboardInput.html)
- [ScriptReference / PlayerSettings.WebGL decompressionFallback.html](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/PlayerSettings.WebGL-decompressionFallback.html)
- [templates / web templates build configuration](https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/webgl/building-distribution/templates/web-templates-build-configuration)
- [interactingwithbrowserscripting / web interacting browser example](https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/webgl/develop/interactingwithbrowserscripting/web-interacting-browser-example)
- [interactingwithbrowserscripting / web interacting browser js to unity](https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/webgl/develop/interactingwithbrowserscripting/web-interacting-browser-js-to-unity)
- [guides / put a unity game on the web](https://nano133.com/guides/put-a-unity-game-on-the-web)
- [js api / ](https://webassembly.github.io/js-promise-integration/js-api/)
