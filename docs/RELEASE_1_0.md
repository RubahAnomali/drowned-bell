# Drowned Bell 1.0

Ship the 29-room, four-boss Windows campaign as the first complete release. Give the existing rooms a consistent final art pass and confirm the game can survive a save and resume, a death and retry, and the trip from a fresh download to the credits. The campaign plan targets 55–80 minutes. Earlier players did not record times, so measure that before using a playtime claim on the download page.

## Release gates

1. **Windows package.** Build with the project’s Unity Editor, package with `python tools/package_windows.py`, and test a fresh extraction. Run the built-in autopilot through all four chapters, credits and restart. Scan its report and player log for errors.
2. **Fresh manual runs.** Record chapter splits, deaths, the first Tidekeeper hammer/wave identification, optional route discovery and time from boss death to first input in the next attempt. Include one quit and resume from the Tidal Engine, one fullscreen/windowed check, and a check of audio, pause and credits. Get at least three first-time runs before quoting a typical duration. Record free-text feedback separately from the measurements.
3. **Art and level legibility.** Integrate the approved Belfry, Works and Archive plates in chapter order. Inspect the scrolling shaft and gallery against the static collision, then check every exit, ledge, enemy tell and state-dependent prop in the build. Compare the revised Tidekeeper at the Sea Gate and the Night Watch shelf before pickup, immediately after pickup, and on reload.
4. **Download and portfolio.** Prepare a Windows x64 ZIP, the player instructions, three clean screenshots and a short trailer showing movement, a boss read and the dawn ending. The case study should show how movement measurements became gap limits, how a training encounter prepares the player for a later boss, and how pixel silhouettes changed after review. Use timings and outcomes from actual tests alongside examples from the game.

For a first-time test, record one row per chapter. Ask the player to explore normally and describe the moments they got lost or read an attack incorrectly.

| Chapter | Time entering | Time leaving | Deaths | Longest boss retry | Route or tell missed |
|---|---|---|---:|---|---|
| Drowned Belfry | | | | | |
| Sluice Works | | | | | |
| Sounding Archive | | | | | |
| Tidal Engine | | | | | |

## A longer game after the core route is measured

Implemented locally on 5 December 2026: **The Undertow**, an optional two-room branch off the Sounding Archive. The first room introduces a visible tide cycle with a guaranteed ledge above the surge. The second combines that cycle with a delayed echo and offers a keeper dispatch as the reward. Open a shortcut back to the Archive lamp from the far side. Keep the original exit usable on the first pass, reserve difficult dash and pogo combinations for the optional route, and let the new branch develop the flood story.

If that slice earns its place in a playtest, add one optional mastery room each to the Belfry and Sluice Works, followed by boss rematches unlocked at the dawn ending. Each addition should introduce a new decision using the existing hook and dash. That provides exploration and replay value without slowing down boss retries or extending the mandatory route.

## Current verification

Unity built the Windows x64 player on 5 December 2026. The extracted 1.0 package completed the automated campaign through dawn, including both Undertow rooms and the courier lift. The credits and fresh restart were captured. The run recorded zero runtime errors. On 10 December all 156 packaged files matched the tested extraction. The QA pilot staged the optional Night Watch visit and opened credits programmatically. First-time pacing, physical credits-menu input and second-PC compatibility remain open. See [the standalone report](qa-windows-1.0.txt).

The final headless suite passed 266 checks, including a continuous Service Dock to Night Watch and back through the hatch, then through the ending with zero deaths. The shipped game assembly was checked for the results-screen C binding and the credits return action. The release ZIP is the same artifact as the standalone campaign check above.
