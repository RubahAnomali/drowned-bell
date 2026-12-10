# Drowned Bell artist handoff

After every art creation or revision, append a dated entry here in the same work session. Include the chapter, exact source and export paths, the visual decision, how it was checked, whether the build displays it, and the next concrete action. When a later pass closes an item, reference the earlier entry so the next artist can follow it.

## Earlier passes · 27 November 2026

- **Tidal Engine.** Seven room plates, Ballast Knight and Tidekeeper animations, the nave at dawn, and credits. [Asset guide and atlas coordinates](TidalEngine/Art%20guide.md). The two GIFs in `TidalEngine/Previews` are authored art mockups. Later game work integrated the chapter. In-game captures are under `docs/screenshots/engine_*`.
- **Four-chapter completion pass.** Added the Sluice portrait and gauge, Archive pipe diagram, machinery and recoil poses, chapter seals and save layouts, dawn sky, memorial variants and completion design. [Inventory and dimensions](Campaign/README.md). Mara Vale, Ivo Reed and Nel Orr are the chosen keeper names. The completion artwork uses blank fields for the game's time and deaths.

## 27 November 2026 · All-chapter re-review and Night Watch pickup

| Chapter | Art reviewed | Finding |
|---|---|---|
| I · Drowned Belfry | Title portrait, diver, enemies, Undertoll, lamp, winch, Brass Lung, HUD and checkpoint designs. Compared the sprite definitions with archived room and boss captures. | Older QA captures include early geometric sprites. Use the pixel-art Ripple Walk, Undertoll and release-title captures as visual references. The Belfry portrait has finer shading than the other three. Preserve that distinction unless a future brief calls for a unified portrait pass. |
| II · Sluice Works | Piston Limpet, Chain Porter, both Warden attacks, recoil, machinery, pressure gauge, portrait and save art. | The vent raises three caps. The sweep lowers the casing and shifts the arm behind it. Their silhouettes remain distinct in the saved motion clips. |
| III · Sounding Archive | Actor and fixture atlases, recorder and ledger, pipe map, chapter portrait, save design and attack clip. | Keep the decoy's body identical to the Archivist. The moving clapper identifies the real one. The existing clip is useful for poses but is too wide to judge clapper readability at small window sizes. |
| IV · Tidal Engine | Seven rooms, fittings, tiles, discharges, both editable actors, records, four boss attacks, phase-two crown, nave, memorial, completion and credits. | The Night Watch pickup capture shows the card still on the shelf while the collection banner is visible. The room renderer uses a plate with the card painted in. |

**Changed artwork.** [WatchCollected.png](TidalEngine/WatchCollected.png) is the 512 × 288 Night Watch plate after collection. It restores the background behind the punched card. Compared with [Watch.png](TidalEngine/Watch.png), exactly 488 pixels change, all inside x=411–436, y=124–150, counted from the top left. Compositing the existing 48 × 48 card from `Fittings.png` (source x=240, y=0) back at x=399, y=114 reproduces the original plate pixel-for-pixel.

**Checks.** Before adding the collected plate, decoded 37 design PNGs, 37 Unity resource PNGs, 20 archived capture PNGs and every frame of seven GIFs. Reviewed contact sheets of the designs, atlases, captures and sampled motion frames. All 31 PNGs in `Assets/Resources/Art` matched their design sources on dimensions and RGBA pixels. All 37 resource texture metadata files specified point filtering and disabled mipmaps. Aseprite opened the Ballast Knight (19 cels, four tags) and Tidekeeper (90 cels, twelve tags). The new plate was reopened and checked separately. These checks used existing captures; no fresh interactive playthrough was performed.

**Next work, in order**

1. **Game integration owner:** Select the collected plate once the third record is owned, including after reload. Compare the shelf before pickup, after the banner clears and after resuming the save. The alternative plate is currently only in the art folder. [Original pickup evidence](../docs/screenshots/engine_watch_record.png).
2. **Artist:** When current build captures are available, inspect the Archive clapper against the shelves and the Tidekeeper's hammer versus vertical slam at native 512 × 288. Capture the peak windups without labels before deciding whether either pose needs another cel.
3. **Artist:** Inspect the open governor latch and rotating bypass wheel against their painted backgrounds. Both have state overlays. Check for a second handle or rim before preparing additional clean plates. This is a verification item, not a confirmed defect.

## 28 November 2026 · All campaign room plates

**Delivered.** [Room art index and four galleries](Rooms/README.md). New originals and exports share a basename in `art/Rooms/I-Belfry` (7), `II-Sluice` (7), `III-Archive` (6) and `Test` (1). The seven existing Chapter IV plates complete the 27-room campaign. The movement lab is an additional room.

**Design.** The Belfry uses organ banks, pointed nave windows and bell rigging. The Works uses pressure lines, impellers and sediment hoppers. The Archive uses catalogue shelves, listening cells, an engraved wall diagram and recording horns. Each editable source separates the wall, landmark, surface detail and fixed terrain so the environment can be adjusted around interactive sprites.

**Verified.** Matched room names and bounds against RoomData, SluiceWorks, ArchiveData, EngineData and TestRoom. Checked every newly painted rock-top and one-way landing edge against its grid row. Inspected the four galleries. Exported all 21 new Aseprite documents using the installed Aseprite application and compared each export with its PNG pixel-for-pixel. Wide and tall rooms retain their full map extents.

**Build status and next work.** This was an art-only pass. The 21 new plates are outside Unity and have no new standalone captures. For integration, first compare the scrolling Choir Gallery and Gutter Shaft at room boundaries. Then check live doors, pickups, enemy windups and repeated landmarks against the plates before capturing all chapters. The previous entry tracks the separate Chapter IV state and readability checks.

## 28 November 2026 · Fullscreen player and enemy readability

**Exports.** [Fullscreen review, stills and attack reel](Rooms/Fullscreen/README.md). Composited the player, room actors and attack poses over all four chapters using the existing room PNGs, game sprite atlases and pixel-map definitions. Produced 31 fullscreen stills, four native-size pose GIFs and one 1920 × 1080 viewing reel. The current display is 1920 × 1080 and the game's display-rectangle formula uses 3.75× point scaling at this size.

**Checked.** Inspected all room compositions and compared the peak poses for the crab, Warden, Archivist and Tidekeeper at native size. All 31 fullscreen PNGs round-tripped through 512 × 288 pixel-for-pixel. Verified the MP4 dimensions and 31.47-second duration. These are staged art studies; the live game window was not operated.

**Next artist.** Start with the Tidekeeper hammer versus wave windup against the gate hardware. Capture them without text or damage lanes to test recognition before altering either silhouette. Then test discovery of the Impeller Well drain, Listening Cells climb and Condenser hatch with a viewer who has not seen the maps. The clapper remains visible in the staged moving comparison. Its readability during actual combat with damage effects still needs a build capture. No room plate or actor master changed during this pass.

## 28 November 2026 · Tidekeeper silhouettes and route markers

**Finding and change.** On the Sea Gate plate the two old peak poses put the hammer almost directly over the helmet. The alternate hammer pose opens the shoulder and lifts the head behind the crown. For the floor wave the Tidekeeper plants its feet apart, lowers its body and grips the tool forward across its chest. The change covers both crown phases. Only the four intermediate/held anticipation cels per gesture and phase were redrawn (16 total). The impact and recovery cels retain their established weapon positions.

**Files.** [Original and revised silhouettes](Rooms/Fullscreen/Refinements/Pose%20comparison.png), [unlabelled 1920 × 1080 animation](Rooms/Fullscreen/Refinements/Tidekeeper%20fullscreen.mp4) and [editable alternate master](Rooms/Fullscreen/Refinements/Tidekeeper.aseprite). Corresponding atlas exports are `Attacks.png` and `OpenCrown.png` in that same Refinements folder. Prior masters remain under `art/TidalEngine`. Use the still, movie and GIF as staged comparisons, not as standalone game captures.

**Wayfinding.** [Four in-context sign designs](Rooms/Fullscreen/Refinements/Route%20details.png) and a transparent `Route-markers.png` strip. Its four 32 × 32 cells run in chapter order. Native top-left preview placements are Bell Ropes (122,218), Impeller Well (205,215), Listening Cells (99,40) and Condenser Bridge (66,179). Downward marks call out the bell drop, drain and hatch. An upward-left mark follows the shelf route to Map Loft. Each named 1920 × 1080 PNG in the folder can be compared with its corresponding original in the parent chapter folder.

**Verified and pending.** Compared the poses against the actual gate backdrop, with the diver present and without labels or attack lanes in the motion study. All 48 exported hammer/wave cels across both phases matched Aseprite, and all 90 master frame durations and 12 tags were retained. The reel is 1920 × 1080 and lasts 5.03 seconds. These art-only alternatives have not been adopted by the live build. Next, have a viewer identify the two attacks and find the optional routes without prompting. Observe whether the Loft sign remains visible while ascending. Keep the Archive clapper check from the prior entry open for a live combat capture.

## 5 December 2026 · 1.0 art integration

Promoted the revised Tidekeeper windup atlases from the Refinements folder into `Assets/Resources/Art`. Imported `WatchCollected.png` and connected it to record ownership. The unchanged Tidekeeper atlas cells continue to use the established animation mapping. Verified the exported files against their source and compiled the generated C# projects. The current Windows build needs a licensed Unity Editor. Capture the revised windups and verify the shelf after pickup and save reload once the build is available.

## 5 December 2026 · Undertow Gauge and Dispatch Vault

Added two 512 × 288 original pixel murals and a transparent 224 × 24 water surface under art/Rooms/III-Archive, with matching runtime PNGs under Assets/Resources/Art. Gauge dials and depth marks introduce the hazard. Dispatch drawers, rails and an upward brass arrow identify the reward lift. Unity draws the platforms and actor states separately. Undertow preview.png shows a staged high-tide composition of both rooms. The headless route and editor project compile passed. Fullscreen standalone visual review remains pending Unity license activation.
