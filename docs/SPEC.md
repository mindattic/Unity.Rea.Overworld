---
layer: spec
status: living
---
# Unity.Rea.Overworld — Product specification

> The complete product, written down before it is built (owner, 2026-11-30, MAT-T360). Every epic, feature and
> story the finished product will have is listed here, built or not. The ticket tree mirrors this file one to one:
> every ID below is a ticket. Nothing gets built unless it is here, and anything taken out of here is closed wont-do
> in the tree. `docs/RELEASE.md` says which part of this the current milestone delivers.

## 1. Product definition
A **product** in `docs/ECOSYSTEM.md` (Games): a Unity.Rea faithful port; owner rule: fix bugs only, never change the gameplay.
A Unity 6 rebuild of the owner's 2006 VB.NET / DirectX 9 *Overworld* prototype: a mouse-driven top-down adventure for a party of three, with a living clock, weather, a script language, quests, books and ring-menu battles, on the 2007 world.

The finished product is the original prototype, faithfully reproduced (fix bugs only, never change the gameplay), shipped as Installed Windows players, with its online mode (clients mirror the host's world) proven between two machines.

## 2. Scope boundary
### 2.1 In the product
- Engine-free core with every number in data and every original file kept
- The 2007 world: movement, walls, event boxes, clock, weather, rest
- The party of three: stats, equipment, sprite packs, game over
- Pickups, inventory, the four quests, the five books, NPCs
- The script language in the console
- Battle mode, the ring menu, enemies and attacks
- Interface, gamepad, sound, window settings, developer tools
- Online on the shared kit, clients drawing the host's world
- Installed Windows players, headless launch

### 2.2 Never in the product
A request that lands here is closed wont-do, not filed as proposed.
- Any change to gameplay, controls feel or content (owner rule).
- Online play beyond what is wired today (the WorldMirror client view).
- New quests, areas or battle systems the prototype never had.
- Mobile, console or store builds.

## 3. Users and roles
- **The owner**: plays it, signs off each milestone.
- **Players**: the party's player locally; online clients watching the host's world.
- **Agents and tooling**: the end-to-end verification harness and headless launch.

## 4. Requirements
Status is **built** (closed ticket, with evidence) or the milestone that delivers it: **MS-82** (active, `docs/RELEASE.md`) or **MS-142** (planned, the finished product). Every unbuilt item is approved and prioritised in build order; the planner splits a story into tasks when the queue reaches it.

### E1. Foundations — U.OVW-T120 — built
Engine-free core, data-driven numbers and every original file kept

#### F1.1 Core and data — U.OVW-T121 — built
Stories A1 to A3

- **S1.1.1 Engine-free foundations (A1)** — U.OVW-T5 — built
  Build U.OVW-US-A1 (owner 2026-10-23, in build order): As the owner, the project is built on engine-free foundations: Overworld.Core (pure C#, noEngineReferences) holds the rules and changes only through commands that carry a player id and produce events, Overworld.Runtime, Overworld.Editor and the test assemblies reference it one way, and the simulation steps at a fixed 60 Hz so the original's per-frame speeds behave identically on any machine (RECONSTRUCTION sections 2 and 19).
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T5 closed.
- **S1.1.2 Every number in data (A2)** — U.OVW-T6 — built
  Build U.OVW-US-A2 (owner 2026-10-23, in build order): As the owner, every number and string the original kept in data or hard-coded in its source lives in validated data files loaded by Core: both world.mdb databases (the engine's data/world.mdb and the later root world.mdb), hero.mdb, the five books, the 372 original pickups and the restored Nitro Bean, the quests and subquests, the two weapons, the three heroes, and the walls and props, with a test that loads them and cross-checks them against RECONSTRUCTION sections 8, 10 and 16.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T6 closed.
- **S1.1.3 All original files kept (A3)** — U.OVW-T7 — built
  Build U.OVW-US-A3 (owner 2026-10-23, in build order): As the owner, all 895 original files (gfx, sfx, data, executable and databases) are catalogued in the repo with a disposition (imported and used, imported and used by the union layer, or recorded and deliberately not shipped), and a test diffs the catalogue against the original's file list so no asset is silently missing (RECONSTRUCTION section 17).
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T7 closed.

### E2. The world — U.OVW-T122 — built
The 2007 world, moving through it, time and weather

#### F2.1 World and movement — U.OVW-T123 — built
World view, mouse movement, walls, the 2007 world and event boxes

- **S2.1.1 The world as the original drew it (A4)** — U.OVW-T8 — built
  Build U.OVW-US-A4 (owner 2026-10-23, in build order): As a player, I see the world as the original drew it: an 11 by 11 grid of 512-pixel area tiles (A1 to F8, one world unit per tile, row A at the top) seen through a 45-degree perspective camera that looks straight down the Z axis from -1 and zooms out to -3.5, everything beyond the render range culled, a magenta-cleared backdrop box behind it, and heroes, tree-trunk props and weapons drawn back to front by Y.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T8 closed.
- **S2.1.2 Right-mouse movement (A5)** — U.OVW-T9 — built
  Build U.OVW-US-A5 (owner 2026-10-23, in build order): As a player, I move my hero by holding the right mouse button toward the cursor (walking when the cursor is near, running when it is far or the run key is held and stamina remains, slowing to a stop on arrival), or with the arrow keys, with the original's 0.003/0.006 walk and run speeds, 0.001 acceleration steps, four-way facing, and the six-frame walk and run cycles of Chrono at 64 pixels.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T9 closed.
- **S2.1.3 World cursor (A6)** — U.OVW-T10 — built
  Build U.OVW-US-A6 (owner 2026-10-23, in build order): As a player, the mouse is a world cursor with the original's arrow, edge-scroll arrows, zoom and eye (examine) sprites: moving it to a screen edge scrolls the camera (three times as fast with Shift) within the original's limits around the hero, the camera eases back to centre on the hero while I move, the wheel or middle button zooms between -1 and -3.5, and F, the numpad and X/Z give the free-camera and isometric debug moves.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T10 closed.
- **S2.1.4 Wall segments (A7)** — U.OVW-T11 — built
  Build U.OVW-US-A7 (owner 2026-10-23, in build order): As a player, six hard-coded wall segments (the horizontal, vertical and angled runs from (1,0) to (4,2)) stop my heroes from walking through them exactly as the original's collision pushed them back, and a hero recalled to the party falls into place from Z -1.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T11 closed.
- **S2.1.5 The later world design (A25)** — U.OVW-T29 — built
  Build U.OVW-US-A25 (owner 2026-10-23, in build order): As a player, the later world design is playable: the root world.mdb areas Grasslands and Lowlands with their eight landscape scenes, sky strips and mountain layer in parallax, the nine terrain segments the heroes walk over, and the placed orchard trees, Stonehenge and the Gateway from its prop table.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T29 closed.
- **S2.1.6 The 2007 world** — U.OVW-T38 — built
  The game's world is the 2007 design (owner 2026-10-23: use the 2007 world, fix what's broken): the root world.mdb (2007), the later, larger world design no code in the original ever read, becomes the world the game starts in and plays, replacing the 2006 data\world.mdb the original engine loaded (kept only as a reference record, not played). Because nothing ever loaded it, find and fix everything in it that does not work: tables or fields the engine's loaders don't match, areas, scenes, exits, NPCs or items that reference graphics, sounds or records that don't exist, missing links between areas, a missing start position, broken or empty text; reuse the 2006 world's working pieces where the 2007 design clearly meant the same thing, and record every fix in docs/BIBLE.md's fixed-defects table. Every later story (areas, scenes, encounters, menus, U.OVW-T29's Grasslands and Lowlands) builds on this world
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T38 closed.
- **S2.1.7 Event boxes run scripts (A26)** — U.OVW-T30 — built
  Build U.OVW-US-A26 (owner 2026-10-23, in build order): As a player, stepping into a data-defined event box runs its script, so the Poison Box hurts, the Healing Box heals and Entering Dark Woods turns the day to night, at the rate the data gives, and the older database's three events (Test, Dark Woods, Cinematic) and three scripts are kept as data.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T30 closed.

#### F2.2 Time, weather and rest — U.OVW-T124 — built
The living clock, weather and resting

- **S2.2.1 The clock (A9)** — U.OVW-T13 — built
  Build U.OVW-US-A9 (owner 2026-10-23, in build order): As a player, the game has a clock that runs one in-game minute per real second from 9:00 AM on 1 January of year 64, divides the day into Day (9 to 18), Evening (18 to 21), Night (21 to 6) and Morning (6 to 9) with the original's ambient tints and fade steps, announces each period on screen, names the months and weekdays with the original's fantasy calendar, and shows the time and date on the HUD and hero screen.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T13 closed.
- **S2.2.2 Weather and scenery (A17)** — U.OVW-T21 — built
  Build U.OVW-US-A17 (owner 2026-10-23, in build order): As a player, the world has its weather and scenery: 2,501 particles of snow, rain, falling leaves and dust storm, cycled with W (starting in snow), 401 drifting clouds with four balloons, the tent at (-0.7,-0.04) and the four props, all falling, drifting and recycling as the original does.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T21 closed.
- **S2.2.3 Rest and sleep (A11)** — U.OVW-T15 — built
  Build U.OVW-US-A11 (owner 2026-10-23, in build order): As a player, I can rest: the rest key kneels me, again lays me down, and while laid I set 1 to 24 hours with left/down and right/up and confirm to sleep, which fades the screen out, restores one-eighth of maximum health, mana and stamina per hour for the whole party (stamina not while poisoned), advances the clock and fades back in, and the Moon Berry and Morningstar sleep until 10 PM and 5 AM.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T15 closed.

### E3. Party and adventure — U.OVW-T125 — built
The party, items, quests, books, NPCs and the script language

#### F3.1 Party — U.OVW-T126 — built
Three heroes, their stats, equipment, sprite packs and game over

- **S3.1.1 A party of three (A8)** — U.OVW-T12 — built
  Build U.OVW-US-A8 (owner 2026-10-23, in build order): As a player, I lead a party of three (Chrono, Belmont and Flagg, all on Chrono's sprites) that follows me: followers run when over 0.2 units away, walk when near, stand within 0.05, are recalled beside me beyond 1 unit, separate when they crowd each other, and I switch leader with [ and ] or a left click on a hero, with the Team/Solo button (apostrophe or the panel) turning following off so the others kneel.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T12 closed.
- **S3.1.2 Health, mana and stamina (A10)** — U.OVW-T14 — built
  Build U.OVW-US-A10 (owner 2026-10-23, in build order): As a player, each hero has health, mana and stamina with the original's maximums (50, 20 and 60), regenerates and spends stamina as the original does (plus 1 standing, plus 2 kneeling, minus 1 running, every 2 seconds), shows the Exhausted, Angry or Poisoned status animation above them when stamina is under 15 percent, health under 5 percent or poisoned, loses a health point every 2 seconds while poisoned, and sees all of it on the status box and the three bottom-left bars.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T14 closed.
- **S3.1.3 Equip from the hero database (A30)** — U.OVW-T34 — built
  Build U.OVW-US-A30 (owner 2026-10-23, in build order): As a player, I can equip heroes from the hero database (Alexander, health 50, strength 1, agility 2, speed 2, with the Steel Sword), its four weapons with their sprite sets, and the empty head, body, arms and feet armour and relic slots, on a hero screen.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T34 closed.
- **S3.1.4 Sprite packs (A31)** — U.OVW-T35 — built
  Build U.OVW-US-A31 (owner 2026-10-23, in build order): As a player, I can choose the Belmont or girl sprite pack for a hero (the original's unused stand, walk, run, jump, dash, kneel and attack sets), kept as selectable art with the facings the engine uses.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T35 closed.
- **S3.1.5 Game over (A24)** — U.OVW-T28 — built
  Build U.OVW-US-A24 (owner 2026-10-23, in build order): As a player, when the current hero's health reaches zero the screen fades to black and the game resets (pickups returned, inventory emptied, the day period set to Morning with the clock unchanged, the camera home) as the original's GameOver and Reset do, with the original's never-restored health defect replaced by restoring the party.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T28 closed.

#### F3.2 Items and quests — U.OVW-T127 — built
Pickups, inventory, quests, books and NPCs

- **S3.2.1 Pickups (A12)** — U.OVW-T16 — built
  Build U.OVW-US-A12 (owner 2026-10-23, in build order): As a player, I find and pick up the original's 372 pickups (plus the restored Nitro Bean as a 373rd, per the BIBLE) at their placements (the named herbs, the 45-plant potato and 49-plant turnip fields, the sword, books, rune, cheese, apple, eggs, coffee and nitro beans, and the randomly scattered gold, 5-gold and satchels), with a name label on the nearest one in reach (0.05), comma and period (or the wheel) cycling among those in reach, picking up kneeling the hero, picked-up herbs and crops growing back after their growth time, gold and satchels paying out at once, and the E key opening the examine box for the one under the cursor.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T16 closed.
- **S3.2.2 Inventory (A13)** — U.OVW-T17 — built
  Build U.OVW-US-A13 (owner 2026-10-23, in build order): As a player, I carry what I pick up in the inventory panel: stacked by name, ten icons per row with a cursor, weight against the party limit (28.5) kneeling me when over-burdened, swapping items with the run key, dropping them back into the world (and picking the drops up again), using them on a chosen party member or on myself, reusable items surviving use, the Delete key and panel button toggling it, and the 1 to 0 keys using items from the quick bar.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T17 closed.
- **S3.2.3 The four main quests (A15)** — U.OVW-T19 — built
  Build U.OVW-US-A15 (owner 2026-10-23, in build order): As a player, I follow the original's four main quests (Farmer Brinn's fields, the centre field, the west-east pair and the far west) and two subquests, walking into each objective's range to complete it and earn the original's experience values, with the quest screen on Page Down (main, subquests, finished tabs) and a marker drawn in the world at every incomplete objective.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T19 closed.
- **S3.2.4 The five books (A16)** — U.OVW-T20 — built
  Build U.OVW-US-A16 (owner 2026-10-23, in build order): As a player, I read the five books (Grimoire de'Alchemiste, Dragon Almanac, Poetry Book, Matt's Book, Colesium Vol I) in a two-page book view with the original's covers, fonts and Roman page numbers, turning pages with left/right or the wheel and cycling books with N, opening a book from its inventory item or the B key.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T20 closed.
- **S3.2.5 Peasant Woman and Magitek (A27)** — U.OVW-T31 — built
  Build U.OVW-US-A27 (owner 2026-10-23, in build order): As a player, I meet the Peasant Woman (standing) and the Magitek Armor (pursuing) placed in Grasslands, drawn with their walking, left, right and front sprites at 0.144 by 0.072.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T31 closed.

#### F3.3 Script language — U.OVW-T128 — built
The original's scripting language in the console

- **S3.3.1 Script console (A14)** — U.OVW-T18 — built
  Build U.OVW-US-A14 (owner 2026-10-23, in build order): As a player, I can type the original's scripting language into the tilde console (CHANGE, MOVE and RUN commands over HERO, CAMERA, TIME, LIGHT, INVENTORY, BOOK, OPTIONS, CURSOR and SCRIPT, compound with ' | ', arithmetic with +/- and assignment otherwise), Insert recalls the last one, and every item's effect, the Rune's teleport and the quest end scripts run through it, with errors reported on screen as 'Script failed to execute.' and exceptions as 'Script failed to run.'
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T18 closed.

### E4. Battle — U.OVW-T129 — built
Battle mode, the ring menu, enemies and combat

#### F4.1 Battles — U.OVW-T130 — built
Stories A18, A19, A28 and A29

- **S4.1.1 Battle mode (A18)** — U.OVW-T22 — built
  Build U.OVW-US-A18 (owner 2026-10-23, in build order): As a player, I toggle battle mode with End: heroes draw their weapon with the original's draw and battle animations (the Steel Sword for Belmont and Flagg, the Fine Axe for Chrono, with their overlay sprites kept in step), the leader's stamina becomes a turn gauge that recharges kneeling at the original's 0.18-second rate, a hero reaching full is Ready and draws, and the team enters and leaves battle together.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T22 closed.
- **S4.1.2 Ring menu (A19)** — U.OVW-T23 — built
  Build U.OVW-US-A19 (owner 2026-10-23, in build order): As a player, in battle I choose from the ring menu around the active hero (Move, End, Skill, Item, Attack; rotated with left/right or the wheel, pulsed with Up, chosen with Enter or click), Move lets me walk only as far as my stamina allows (agility times 0.05 units, shown as a dotted circle), Attack shows my weapon's range circle, Item opens the inventory at a 10 percent stamina cost, a pickup costs 5 percent, and End or running out of stamina passes the turn to the next ready hero with the camera following.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T23 closed.
- **S4.1.3 Data-defined enemies (A28)** — U.OVW-T32 — built
  Build U.OVW-US-A28 (owner 2026-10-23, in build order): As a player, I meet the data-defined enemies (Werelynx, Botherfly, Blue Slime, Red Slime, Toadie) with their health, speed, sensing range, state (passive, aggressive, afraid, defensive), motion (walking, flying, hopping) and class, drawn with the catman and slime sprites in stand, walk, attack and hurt poses, with the original's missing art (Botherfly, Toadie) supplied as placeholders flagged for replacement.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T32 closed.
- **S4.1.4 Attacks and damage (A29)** — U.OVW-T33 — built
  Build U.OVW-US-A29 (owner 2026-10-23, in build order): As a player, attacking and being attacked works: weapon rating, slashing, piercing and blunt values, range and durability (Steel Sword 28 of 30, Fine Axe 41 of 50), enemy health and class, defeat, and the Axe, Steel Sword, Katana and Broad Sword of the hero database, resolved by Core commands and events, with every number a documented decision because the original had no damage code.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T33 closed.

### E5. Interface and platform — U.OVW-T131 — built
Interface, input, sound, settings, owner tooling and online

#### F5.1 Interface — U.OVW-T132 — built
Messages, panels, gamepad, sound and window settings

- **S5.1.1 Complete interface (A20)** — U.OVW-T24 — built
  Build U.OVW-US-A20 (owner 2026-10-23, in build order): As a player, the interface is complete: fading status messages, the tutorial text on start, the F11 options menu (controls list and exit), the PageUp hero screen, the FPS counter, the pause banner, the 12 random loading screens, the team, inventory and turn-bar widgets, and the eye cursor in examine mode.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T24 closed.
- **S5.1.2 Gamepad (A21)** — U.OVW-T25 — built
  Build U.OVW-US-A21 (owner 2026-10-23, in build order): As a player, I can play with a gamepad: the left stick moves and the buttons run, pick up, open the inventory, rest, drop and switch hero as in the original's button map (J toggles it).
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T25 closed.
- **S5.1.3 Sound and music (A22)** — U.OVW-T26 — built
  Build U.OVW-US-A22 (owner 2026-10-23, in build order): As a player, the game has sound: the music track plays and loops (the original constructed it but never played it), and the footsteps, jump, sword draw, swing and hit, defend, charge, regen, death and ambient zombies sounds are wired to the events they were evidently made for, with the original's music, effect and ambient volumes and the F7/F8 regen test.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T26 closed.
- **S5.1.4 Remembered window settings (A23)** — U.OVW-T27 — built
  Build U.OVW-US-A23 (owner 2026-10-23, in build order): As a player, the game remembers its window, resolution and colour depth between runs as the original did in its registry key, shows the first-run welcome, and F12 toggles between windowed and full screen without losing the game.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T27 closed.

#### F5.2 Owner tooling — U.OVW-T133 — built
Unfinished hooks, developer tools, headless launch and end-to-end verification

- **S5.2.1 Unfinished hooks kept (A32)** — U.OVW-T36 — built
  Build U.OVW-US-A32 (owner 2026-10-23, in build order): As the owner, the original's unfinished hooks exist as defined seams so nothing in the original is dropped: the five spell schools and the Flame spell behind the Skill ring entry, the cutscene record, the Mechanical enemy class and the Teleporting, Stationary and Swimming motions, and the Item_Textures table.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T36 closed.
- **S5.2.2 Developer tools** — U.OVW-T47 — built
  Developer tools (BIBLE 'Debug keys' and 'Pause' rows, RECONSTRUCTION 5.1, 5.2, 14.3): behind a developer-tools switch (off in the shipped build) bind the original's F1 wireframe, F2 textures, F3 back-face culling, F5 filter, G/H ring entries (up to 7 with the Book, Coffee Bean and Rune filler icons), U (ToggleHeroMode), L's test message, P/O path points (off/show/set/show2, a 0.02 path.png dot every 0.05 of travel, up to 1001, O clears 20), the - / = game speed keys (0.01 steps, floor 0) and the wall debug lines; bound unconditionally: R (Reset, once A24 lands) as the original had
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T47 closed.
- **S5.2.3 Headless launch** — U.OVW-T100 — built
  Adopt the shared off-by-default --headless launch mode (Unity.Shared)
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T100 closed.
- **S5.2.4 End-to-end verification (A33)** — U.OVW-T37 — built
  Build U.OVW-US-A33 (owner 2026-10-23, in build order): As the owner, the finished game is verified end to end by a scripted run that plays every mechanic against RECONSTRUCTION.md and captures screenshots, with the Windows build launching, so the repo can be called a complete proof of concept of the original.
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T37 closed.

#### F5.3 Online — U.OVW-T134 — built
Online play on the shared kit

- **S5.3.1 Online on Unity.Multiplayer** — U.OVW-T46 — built
  Online-ready via Unity.Multiplayer (family rebuild standard rule 9, as Unity.Chain U.CHN-T26): add rule 9 to AGENTS.md, reference com.mindattic.unity.multiplayer, put the Core Game on one authority with players as NetEntities with seats (the existing player-id commands sent into the authority instead of applied locally), local single-player through the same path and playing exactly as before, the kit's front end (host, join by IP or code, lobby) beside local play, and the kit's NetSessionTest/NetBotTest PlayMode tests
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T46 closed.
- **S5.3.2 Clients draw the host's world** — U.OVW-T51 — built
  Online clients draw their own frozen game: present the host WorldSnapshot on clients (heroes, time, weather, pause, leaders) so a joined player sees the shared world (U.OVW-T46 9566a8b follow-up)
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.OVW-T51 closed.

### E6. Faithful port — U.OVW-T109 — MS-82
Confirmed bugs fixed and a recorded Release play-through that matches the original

#### F6.1 Faithful play without bugs — U.OVW-T110 — MS-82
Fix every confirmed bug without changing gameplay

- **S6.1.1 Exhaustive bughunt** — U.OVW-T105 — MS-82 (task)
  Hunt Unity.Rea.Overworld for real bugs (rooms, input, saves, edge cases) against docs/RECONSTRUCTION.md and fix every confirmed one without changing gameplay (owner rule: fix bugs only); any fix too big for this session goes to its own fix task under Faithful play without bugs

#### F6.2 Release play-through — U.OVW-T111 — MS-82
The deployed Release player played start to finish against RECONSTRUCTION

- **S6.2.1 Release play-through** — U.OVW-T115 — MS-82 (task)
  Play the Release player from R:\MindAttic\Apps\Unity.Rea.Overworld\Release start to finish (walk the world, use items, run the quests, fight a battle, sleep) against docs/RECONSTRUCTION.md, record the run and its evidence in RECONSTRUCTION.md, and file a fix task under Faithful play without bugs for each gap

### E7. Windows release — U.OVW-T112 — MS-82
Players deployed on R: and the owner sign-off

#### F7.1 Installed Windows players — U.OVW-T113 — MS-82
Debug and Release players deploy to R:\MindAttic\Apps and launch

- **S7.1.1 Unity.Rea.Overworld on R:** — U.OVW-T108 — MS-82 (task)
  Unity.Rea.Overworld: adopt (or confirm) the shared run menu over deploy-lib.ps1 Publish-Unity, run Redeploy, and confirm the Development (Debug) and Release Windows players land and start at R:\MindAttic\Apps\Unity.Rea.Overworld\Debug and \Release; repoint anything in the repo still naming an old build path. Outcome: both players exist under R: and launch

#### F7.2 Owner sign-off — U.OVW-T114 — MS-82
The owner plays the Release player end to end

- **S7.2.1 Owner plays Release** — U.OVW-T116 — MS-82 (task)
  OWNER ACTION, not for agents: play the Release player from R:\MindAttic\Apps\Unity.Rea.Overworld\Release end to end (walk the world, use items, run the quests, fight a battle, sleep) and sign off the faithful-port milestone, or file what is wrong

### E8. Online play verified — U.OVW-T135 — MS-142
Online play, already built (O opening the kit's NetFrontEnd, the host's world mirrored on clients (WorldMirror), local play unchanged), proven between two machines and released as 1.1

#### F8.1 Two-machine online session — U.OVW-T136 — MS-142
A host and a joining player on two machines play a full session by the original's rules

- **S8.1.1 Host and join on two machines** — U.OVW-T137 — MS-142
  As a player, I host the Release player on one PC and a friend joins from another, so we play Overworld together online. Acceptance: given two Windows Release players on different machines, when one hosts and the other joins, then both stay in the same game state through a full session; each gap found is filed as a fix task under this feature.
- **S8.1.2 Online keeps the original rules** — U.OVW-T138 — MS-142 (after U.OVW-T137)
  As the owner, an online session plays by exactly the rules of local play, so the port stays faithful online. Acceptance: given the same inputs, when played locally and online, then outcomes match docs/RECONSTRUCTION.md; any difference is a bug, recorded and filed as a fix task.

#### F8.2 Polish and release 1.1 — U.OVW-T139 — MS-142
Fit and finish, docs current, players redeployed to R:, owner sign-off of the finished product

- **S8.2.1 Redeploy, docs current, sign-off** — U.OVW-T140 — MS-142 (after U.OVW-T138)
  As the owner, the 1.1 players are redeployed to R:\MindAttic\Apps\Unity.Rea.Overworld, docs/overview.md, BIBLE and RECONSTRUCTION describe the online mode as verified, and I sign off the finished product. Acceptance: given the redeployed Release player, when the owner plays local and online sessions, then the owner signs off or files what is wrong (owner action for the sign-off).

## 5. Non-functional requirements
Windows only. Remembers window, resolution and colour settings. Keyboard, mouse and gamepad. No accounts, no secrets.

## 6. Interfaces and dependencies
- Platform repos used, by concern (`docs/ECOSYSTEM.md` §2.1): engine kits: Unity.Shared (profiles, settings, headless mode) and Unity.Multiplayer (online host and join); shipping: the shared run menu. Installed players require Unity.Shared's stable package (MAU-T25); online play requires Unity.Multiplayer release 3 (UM-T98).
Unity 6 with URP and the Input System; com.mindattic.unity.shared; Unity.Multiplayer and MindAttic Components (online); com.mindattic.media.capture (scripted-run screenshots); the shared run menu to deploy to R:. Nothing consumes it.

## 7. Release sequence
1. **MS-82 — faithful playable port** (active, `docs/RELEASE.md`): U.OVW-T109 Faithful port (900), U.OVW-T112 Windows release (800). Bugs fixed, a recorded Release play-through, Installed Windows players, the owner's sign-off.
2. **MS-142 — Unity.Rea.Overworld 1.1: online play verified** (planned, the finished product): U.OVW-T135 Online play verified (700), ending with polish and release (U.OVW-T139, 780). When it is reached, the product is finished.

## 8. Change log
| Date | Change to scope | Ticket |
|---|---|---|
| 2026-11-30 | Specification written from the BIBLE, RECONSTRUCTION, charter, code and ticket history. Every built story is a closed ticket under a built epic. The one unbuilt capability the docs describe, the online mode (built, never proven between two machines), became planned milestone MS-142. For the owner: confirm that verifying online play is the right finish line. | MAT-T380 |
| 2026-11-30 | MAT-T462 single-source pass: 2 renamed (renamed to capabilities (features named for an install path or an activity), summaries stripped of paths, scripts and class names), 0 buckets dissolved, 7 requires added (2 cross-repo to the Unity platform kits), 0 platform re-points (the game already uses the owner kits; links make the order explicit) | MAT-T473 |
