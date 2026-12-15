> Current map update (2026-11-07): Stage01 now uses the supplied sunset plaza with two working manholes. The previous open-edge map notes below are historical. See [map change and verification](Tools/Reports/ManholePlaza20261107/README.md).

# SUNTUKAN

Double-click **PLAY-SUNTUKAN.cmd**, or run **Builds/Windows/SUNTUKAN.exe**. Keep the executable beside its Data folder and Unity DLLs.

The active Unity project is **C:/Users/jlimj/Desktop/suntukangame**, Unity **6000.6.4f1**. The nested suntukangame folder preserves the original assets and earlier project.

## Cleaner game-mode gloves (V15)

SELECT GAME MODE now uses clean transparent boxing-glove illustrations matching the approved opponent-screen props. Classic keeps an opposing red/charcoal pair; Tag Team keeps two red gloves and two charcoal gloves grouped by team. Broad shading and clear pixel outlines replace the noisy surface detail. The original shaded gym shows behind the gloves, with centered mode labels and no opaque picture backplate. Full glove silhouettes and wrist cuffs are uniformly fitted from measured solid-alpha bounds.

The approved V14 computer/controller artwork and its renderer are preserved. Windows V15 built with zero errors and passed the executable smoke check. Native captures: `Tools/Reports/VisualV15`; evidence: `Tools/Reports/presentation-v15-release.json`. Launch **PLAY-SUNTUKAN.cmd**.

New images: `Assets/SUNTUKAN/Resources/UI/ModeV15`. Exact built-in imagegen prompts/provenance: `Tools/ArtPrompts/modes-v15.json`.

## Cleaner opponent artwork (V14)

VS COMPUTER now uses a retro CRT computer terminal with a microchip symbol. LOCAL VERSUS uses redesigned cream/red/gold fight sticks with simpler shapes and broad shading. The noisy weathered-machine illustrations have been replaced with transparent pixel-art props over the existing shaded gym. The preview uses measured alpha bounds and uniform scaling, preserving complete outlines and cables. Opaque preview backplates have been removed; the approved SELECT GAME MODE art is unchanged.

Windows V14 built with zero errors and passed the executable smoke check. Four native 1920x1080 captures cover both opponent choices in Classic and Tag Team: `Tools/Reports/VisualV14`. Evidence: `Tools/Reports/presentation-v14-release.json`. Launch **PLAY-SUNTUKAN.cmd**.

New images: `Assets/SUNTUKAN/Resources/UI/OpponentV14`. Exact built-in imagegen prompts/provenance: `Tools/ArtPrompts/opponents-v14.json`.

## Opponent artwork (V13)

SELECT OPPONENT now has its own two illustrations: a mechanical boxing reaction trainer for VS COMPUTER, and two arcade fight-stick controllers for LOCAL VERSUS. The approved Classic/Tag Team glove artwork is preserved byte-for-byte and remains on SELECT GAME MODE. The new images use the original gym's pixel-art style and lighting, with Point filtering and no texture compression. Both work in 1v1 and 2v2.

Windows V13 is built with zero errors and passed its executable smoke check. The keyboard walkthrough passed 34 checks and the tag walkthrough passed 30. Native screenshots: `Tools/Reports/VisualV13`; build evidence: `Tools/Reports/presentation-v13-release.json`. Launch **PLAY-SUNTUKAN.cmd**.

Artwork: `Assets/SUNTUKAN/Resources/UI/OpponentV13`. Exact built-in imagegen prompts/provenance: `Tools/ArtPrompts/opponents-v13.json`. Existing roster view options, victory poses, title credit and combat are preserved.

## Roster artwork and victory presentation (V12)

The gallery uses all eight complete user images from `suntukangame/champions/for roster`. Choose **PICTURE** or **IDLE SPRITE** using Up/Down, G / controller Y / Triangle, or the on-screen tabs; the preference is saved. Left/Right chooses a fighter, and Enter/V switches Profile/Move List. The original cards are preserved byte-for-byte.

All eight fighters have new victory sprite sequences based on their existing designs. Results show the actual winning fighter or both winning teammates, using their match palettes. Poses appear before the result title and options. Mode/opponent previews use two new pixel-art boxing-glove illustrations: an opposing pair for Classic and paired sets for Tag Team, matching the original industrial gym. The original title logo now has the subtitle **by Ezekel Limjoco**.

New source art: `Assets/SUNTUKAN/Art/VictoryV12` and `Assets/SUNTUKAN/Resources/UI/ModeV12`; built-in imagegen prompts and provenance: `Tools/ArtPrompts/victory-v12.json` and `Tools/ArtPrompts/modes-v12.json`. Native screenshots: `Tools/Reports/VisualV12`.

**Build status:** Windows V12 built with zero errors and passed its executable smoke test. Native verification: 752 assertions; keyboard flow: 34 checks including saved gallery switching; tag flow: 30 checks; source/content preservation: 1692 checks; independent rules: 171 assertions. All eight roster picture/sprite pages and victory poses were captured, along with the mode screens, title credit and team results. Final evidence: `Tools/Reports/presentation-v12-release.json`. Launch `PLAY-SUNTUKAN.cmd`.

## Full-body selection, crouch and shaded menus (V11)

Character selection now follows the latest supplied still: large animated full-body previews, faded portrait backdrops, names and available profile fields at the sides, and the eight-fighter grid lower in the center. Fighting style, origin and signature use existing character data; unsupported height/weight/nationality figures are not invented. The original gym remains visible behind the UI.

Secondary menus now soften the gym using a cached two-pass blur and a 57% dark scrim. Foreground fighter previews, text and thumbnails stay sharp. Pause shades the entire frozen match/HUD by 68%, with bright interactive buttons on top. The original title/main-menu artwork remains clear. The new HUD follows the supplied fighting still: angled orange/gold rails, dark outlined timer digits, circular round lights, names below the rails and life retained toward the timer. Actual health, damage trails, tag reserves and super gauges still drive the display.

All eight fighters have new standing-strike, crouch and low-strike poses generated with built-in imagegen from each fighter's existing appearance. Sources and sliced frames: Assets/SUNTUKAN/Art/MotionV11. Exact prompts/provenance: Tools/ArtPrompts/motion-v11.json. Technical slicing measures the transparent row gutters, isolates overlapping neighbors, uses one uniform scale per champion, and aligns every frame to the existing 512x288 canvas and y=272 foot pivot. No source champion or stage image is overwritten.

Hold **S** (P1), **Down Arrow** (P2), or **D-pad/stick down** to crouch. Crouching now bends the actual knees instead of lowering a standing sprite through the floor; its capsule/hurtbox becomes shorter. Low guard stays in a crouched pose, attacks from crouch use the low-strike frames, and release plays a short rise before returning to standing. Strike sampling now shows anticipation, contact, follow-through and recovery from the new poses on the fixed 60 Hz clock. Movement/dash sampling follows travel. Shared stats, damage and timing remain unchanged.

Native review captures: Tools/Reports/VisualV11. The actual Unity simulation strike preview is Tools/Reports/MotionV11/strike-preview.gif. Current verification includes 704 native assertions, including all eight fighters' crouch height/foot alignment, low guard, low strike damage and release, plus independent keyboard/controller crouch inputs. Remaining unique kick/grab/jump-strike animations still reuse the reviewed basic strike poses; specials/ultimates keep their previous reviewed frames. Further authored in-between poses remain production work.

## Previous screenshot-directed presentation update (V10)

The approved main menu remains intact. Secondary menus now use a background-only derivative of that same industrial gym, with its logo/buttons removed. The V9 hall/archive/office theme is retained on disk but no longer used. New clean plate: Assets/SUNTUKAN/Resources/UI/ReferenceV10/GymClean.png; exact built-in imagegen edit prompt: Tools/ArtPrompts/gym-clean-v10.json.

Character select follows the supplied classic reference: large original champion face portraits on both sides, eight portraits in a central 4x2 grid, red name ribbons, two independent cursors and team slots. A functional 15-second selection counter locks remaining picks when it expires; selecting a team member resets the counter. The builder references the larger face portraits extracted from the original champion sheets through FighterData.menuPortrait, without replacing gameplay sprites.

Stage select now has one large framed preview above two rows of thumbnails, including the first question-mark RANDOM tile. The visible order and controller/keyboard navigation agree; RANDOM still draws once from valid stages with equal probability. Rules, mode, player setup, roster, controls, options, VS and results use the original gym theme and approved button skins. A keyboard/controller/mouse title screen leads to the preserved main menu.

The provisional arcade HUD uses long silver-edged health rails, damage trails, an open centered timer, round markers, individual reserve health and bottom special gauges. ROUND, READY, FIGHT, K.O. and FINAL ROUND use short slanted gradient announcements. FINAL ROUND is based on both sides being one win from victory (including best-of-1), with native checks for best-of-1/3/5/7 in classic and tag modes.

Reference limitation: both user-supplied YouTube links (1whEuVEghnA and Z8p6Tw6D7SE at 277 seconds) could not be fetched or inspected here. The HUD and startup are provisional SUNTUKAN implementations, not verified copies of those videos. Character and stage selection use the supplied stills directly. Video stills or accessible footage are still needed for exact HUD/startup/menu matching.

Current captures: Tools/Reports/VisualV10. Verification/build record: Tools/Reports/presentation-v10-release.json. Gameplay balance, movement, camera and tag mechanics retain the previous behavior.

## Previous illustrated menu backgrounds (V9)

Three new pixel-art backgrounds were created with the built-in imagegen tool using the original SUNTUKAN gym as the visual reference. They are real scene artwork: FightHall for mode/opponent/devices/fighter selection, VS and results; FighterArchive for profiles and move lists; GymOffice for Controls, Options, match rules, arena selection, roulette and exit confirmation. Files are in Assets/SUNTUKAN/Resources/UI/BackgroundsV9. Exact prompts and provenance: Tools/ArtPrompts/menu-backgrounds-v9.json.

The large blue/red menu backplates are removed. Characters stand directly in the illustrated hall; profile copy fits the archive's paper board; controls and match rules use dark lettering on the office's paper. Selection uses small corner brackets, underlines and borders. Pause keeps the current fight visible with neutral paper buttons. The original five-option main menu, champions, stage artwork and combat rules remain unchanged.

Native 1920x1080 review captures: Tools/Reports/VisualV9. The built-player smoke check now also checks that all three new backgrounds ship, load at full resolution and use Point filtering. Import uses no mipmaps or default texture compression. The final verification/build record is Tools/Reports/presentation-v9-release.json.

## Previous menu artwork update (V8)

Roster, Controls, Display/Sound and every screen after PLAY now use the supplied arena artwork across the full screen. Large opaque black fills and the dim right-side gym crop are removed. Translucent blue panels, red selection panels and pale-gold focused prompts preserve visibility of the environments while keeping text readable. Roster environments complement the selected champion; arena selection, roulette, VS and results use the selected stage. The approved five-button main menu remains unchanged.

Implementation: MenuAtmosphere.cs, SuntukanGame.cs, SuntukanPresentation.cs and FightSetupScreens.cs. Native 1920x1080 captures are in Tools/Reports/VisualV8, including all four reported screens. This update changes menu presentation; the V7 shared stats and tag mechanics remain in place.

## Latest balance, tag gameplay and Play flow update (V7)

All eight fighters now share the same core health, movement speed, jump speed, reach and timing for matching attacks. Base damage is shared per action type, including identical special, ultimate and assist damage budgets. Unique appearances and special behaviors remain. FighterBalance.cs is the common baseline; the asset builder no longer applies per-character stat multipliers. The roster's Power/Speed/Reach/Health ratings and numeric damage/frame data in the move list are removed.

Tag play now preserves attack inputs pressed during the switch and delivers them when the incoming fighter takes control. The AI reevaluates immediately after a partner change. Assists enter from a safe position, move into attack range, perform their move and leave; they no longer start and finish an attack out of range behind the player. Reserve health/meter and the same team controls are retained.

The screens after PLAY were rebuilt together: mode, opponent, devices, character/team selection, match rules, arena selection, roulette, VS and results. They share a red/charcoal arcade theme, progress header, focused input hints and clear team lineups. Stage selection has a large featured preview and ten arena thumbnails plus RANDOM. Its arrow navigation follows the new two-column layout. The approved main menu and source artwork remain unchanged.

Current native screenshots are in Tools/Reports/VisualV7. The core integration report includes equal-stat checks, actual special/ultimate damage comparisons for every champion, all eight assists landing their shared damage budget, incoming-partner input handling and all eight CPU partners continuing after a KO tag. The classic and tag keyboard walkthroughs have separate reports, keyboard-flow.txt and tag-flow.txt. The Windows-player smoke test checks shared stats and a real assist attack/return in the built game.

## Previous fight presentation update (V6)

The fight camera starts about 20% wider than V5. Normal standing height is now about 43-48% of the full view, with extra zoom-out when fighters separate. Backgrounds are uniformly reframed around their original ground lines; arena limits scale with that framing so their positions stay tied to the artwork.

Removed the dark pause overlay and rectangular announcement backplates. Fight announcements are hidden during pause. The HUD now uses pixel-cut metal frames, gold health rails, delayed damage trails, an arcade timer badge, round-win stamps, bottom super gauges and a dedicated reserve panel in tag mode.

All fighters now use the 60 Hz combat clock for animation. Walk cycles follow travel distance, starts/stops have short acceleration/deceleration, attacks begin in anticipation and reach their strike pose during active hit frames. Attack stepping replaces instant dash-special position jumps; whole-sprite 8-14 degree tilts were removed. Knockdown now passes through a reverse-pose get-up sequence and air knockdowns wait for landing before getting up. Pause and hit-stop freeze animation as well as combat.

These changes improve playback and movement using the existing reviewed poses. They do not add missing authored in-between frames or replace the remaining action-animation fallbacks.

New source: Scripts/CombatHUD.cs and FighterMotion.cs. Updated camera, fighter controller/data, stage composition, scene builder and verification. Native screenshots: Tools/Reports/VisualV6/fight.png, pause.png, damage-and-meter.png and tag-team.png.

## Previous visual rebuild (V5)

- All eight champions have revised sprite sets based on their individual original sheets. Original artwork is preserved. Sources: Assets/SUNTUKAN/Art/GeneratedSheets. Reviewed gameplay frames: Art/FightersV5. Generation used the built-in imagegen tool; prompts and provenance are in Tools/ArtPrompts/prompts.json.
- The roster now presents each fighter individually: animated pose, original biography, origin, fighting style, tactical specialty, signature move, a separate move list (V7 removes the original comparative ratings). It never displays a whole source sheet as its interface.
- UI uses licensed **Chakra Petch Bold/Regular** for clearer text at supported PC resolutions. This is an angular arcade-style approximation, not a claim to have identified the exact font baked into the original menu.
- The original gym/logo remain. PLAY, ROSTER, CONTROLS, OPTIONS, EXIT appear in that order in edit-mode preview and the running game.
- Shared 512x288 frame canvases, measured standing heights, foot anchors, point filtering, uniform scaling and a 1920x1080 gameplay target replace the tiny source previews and 640x360 target.
- V5 used about 52-58% standing height; V6 pulls the camera back as requested. Their feet share the ground plane; contact shadows and a restrained background grade improve separation. Source stage image pixels are unchanged.
- Guard uses a single upright pose, avoiding the old falling/hurt animation loop. Shinra uses a planted idle row; Aegis keeps the sword visible through idle.
- Existing 1v1/2v2, AI/local play, tags, assists, health/meter, combat, mirror palettes, rules, stages, random selection and results remain integrated.

## Verification and previews

Current machine-readable reports are in **Tools/Reports**:

- compilation.txt: runtime and editor C# compilation.
- unity-verification.txt: actual Unity integration assertions for every champion, combat, devices, team rules and stage boundaries.
- keyboard-flow.txt and tag-flow.txt: virtual-keyboard navigation through the classic and two-fighter-team setup flows.
- content-validation.txt: original-asset preservation and both legacy/revised frame integrity.
- rules-tests.txt: independent combat/settings assertions.
- windows-build.txt and windows-player-smoke.log/.exit: build result and actual Windows-player startup/combat check.
- VisualV12/: current supplied roster cards, idle gallery views, eight victory poses, team results, glove mode illustrations and title credit.
- VisualV11/: full-body selection, shaded menus/pause, HUD and all eight crouch captures.
- MotionV11/: native simulation strike samples and animated GIF preview.
- VisualV10/: previous screenshot-directed presentation captures.
- VisualV9/: previous illustrated background layouts.
- VisualV8/: previous arena-backed menus.
- VisualV7/: previous native 1920x1080 Play-flow, roster and move-list captures.
- VisualV6/: fight, pause, damage/meter and tag-HUD captures from the previous presentation update.
- VisualV5/: prior eight profile, move-list and menu captures.

Controller checks use simulated Input System devices; physical controller hardware has not been manually exercised here. Screenshots verify composition, not animation quality over time.

## Unity editor

Open **Assets/SUNTUKAN/Scenes/SUNTUKAN.unity**. The menu preview appears without Play Mode. Use Unity's top Play button for interactive gameplay, then focus the Game view. For play without Unity, use the Windows launcher above. Stop Play Mode before **SUNTUKAN > Rebuild Game Assets**.

## Default controls

| Action | Player 1 | Player 2 | Xbox / PlayStation |
|---|---|---|---|
| Move / jump / crouch | WASD | Arrows | Stick / D-pad |
| Light | F | Numpad 1 | X / Square |
| Heavy | G | Numpad 2 | Y / Triangle |
| Kick | H | Numpad 3 | B / Circle |
| Special | T | Numpad 0 | A / Cross |
| Block | Left Shift | Numpad 4 | LB / L1 |
| Tag | Q | Numpad 5 | RB / R1 |
| Assist | E | Numpad 6 | LT / L2 |
| Ultimate | R | Numpad 7 | RT / R2 |
| Grab | V | Numpad 8 | Right stick click |
| Dash | Left Ctrl + direction | Right Ctrl + direction | Left stick click + direction |
| Pause | Escape | Numpad Enter | Menu / Options |

Menus accept arrows/WASD/D-pad, Enter/A/Cross and Esc/B/Circle. Roster: Left/Right chooses a fighter; Up/Down or G / Y / Triangle chooses Picture/Idle Sprite and saves the choice; Enter or V toggles Profile/Move List. Controls supports remapping and persistent saves. Tag/assist are disabled in 1v1.

## Remaining production work

This is a playable **development build**, not a finished professional release. Replacement animation sheets still need manual pixel/pose cleanup and more authored in-between frames. Some weapon/effect overlaps were excluded during slicing. Kick, grab, jump attack and assists reuse reviewed strike poses; jump/get-up/tag use existing poses; V11 adds authored crouch/low-strike/basic-strike frames and V12 adds victory poses; ultimates extend the special sequence. These are explicit temporary fallbacks, not complete unique animation sets. Full bespoke action animations, final voice/music/sound assets, competitive balance, exhaustive physical controller testing, and additional stage-transition artwork remain. Wall/floor transitions stay disabled without matching destination art.

The new sprites improve detail and presentation; they retain stylized proportions. Uniform scaling increases screen presence without claiming an anatomical redesign.

## References and licenses

Original SUNTUKAN menu/champion/stage assets remain under suntukangame/mainmenu, champions and stages.

Presentation references: [TEKKEN 8 fighter profiles](https://tekken.com/fighters/jin-kazama) and [Capcom's Street Fighter 6 presentation](https://news.capcomusa.com/2022/06/02/street-fighter-6-redefines-the-genre-in-2023/). SUNTUKAN uses its own artwork and profile copy.

[Chakra Petch](https://github.com/google/fonts/tree/main/ofl/chakrapetch) is under the SIL Open Font License, bundled in Resources/UI/Fonts/ChakraPetch-OFL.txt and the Windows build. The retained Silkscreen fallback has its own bundled OFL license.
