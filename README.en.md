[AI work guide](AI_WORK_GUIDE.md) | [Common development rules](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)

[한국어](README.ko.md) | [English](README.en.md)

# 1trickPwnyta's Defaults

A RimWorld 1.7-only mod that saves reusable defaults for colony setup and automatically applies them to relevant gameplay systems, including new colonies, pawns, workbenches, and zones.

This repository maintains compatibility work based on the original [Defaults mod by 1trickPwnyta](https://github.com/1trickPwnyta/DefaultsMod). Original attribution and credits are retained.

## Settings categories

| Category | Function |
|---|---|
| Storyteller | Default storyteller, difficulty, and custom difficulty values |
| World | Planet, world, map, and faction generation settings |
| Schedules | Default and alternating colonist schedules |
| Policies | Apparel, food, drug, and reading policies, plus pawn-type policy assignments |
| Baby feeding | Automatic feeding and food restrictions based on parent relationship and lactation (Biotech) |
| Medicine | Default treatment medicine, carried medicine, and carry amount |
| Rewards | Quest reward preferences |
| Resource categories | Default expanded state of resource-tree categories |
| Storage | Stockpile zones, storage buildings, shelves, and custom storage-zone types |
| Workbench bills | Default bills and ingredient-search, skill, and store settings for new workbenches |
| Allowed areas | Default areas and automatic assignment to colonists, animals, and other pawns |
| Fishing | Default fishing-zone settings (Odyssey) |
| Work priorities | New-colonist priorities based on skills and passions |
| Play settings | Defaults for gameplay toggles |
| Miscellaneous | Starting xenotype, hostility response, pregnancy approach, plant type, caravan auto-select, temperature targets, mech work modes, and more |

DLC-specific entries appear only when their required DLC is active.

## Usage

1. Open 1trickPwnyta's Defaults in Mod Settings.
2. Select a category tile to edit its stored defaults.
3. Use the checkbox in the upper-right corner of each category tile to enable or disable that category.
4. Restart RimWorld after changing category activation.
5. Configure settings backup, or create and restore backups, from General settings.

A disabled category does not apply its defaults or enable its category-specific patches. Reading-policy database creation still uses a null-safe vanilla fallback when that category is disabled, so a missing ThingClass does not prevent game setup.

## Versions and build

This repository supports RimWorld 1.7 only. The build target is 1.7/Source/Source.csproj, which targets .NET 10 and references the RimWorld 1.7 assemblies.

Run Build.bat from the mod root on Windows to build the 1.7 Release assembly. The deployment scripts include only root About/textures and the 1.7 folder. The build expects Assembly-CSharp.dll and UnityStubs.dll in the RimWorld installation root, plus the Harmony 3.0 RimWorld 1.7 assembly. GitHub Actions builds the same project. When the DLL changes, it commits 1.7/Assemblies/Defaults.dll together with the matching About PATCH number and CHANGELOG entry. The PATCH value is calculated from the branch's cumulative commit count including that build commit.

## Translation and credits

The original UI language files are retained. The Korean language folder currently translates the category-enable checkbox added in this repository; other inherited UI strings may still appear in English.

Original author: 1trickPwnyta  
Original repository: https://github.com/1trickPwnyta/DefaultsMod  
Settings category icons: Jerek Dain  
Mod icon: mouse_draws  
Contributors: scarf005, a-certain-existence  
License: No LICENSE/NOTICE file or explicit license declaration was found in the upstream repository or this repository. The license and redistribution permissions remain unconfirmed.


### Minimum fish population setting

The minimum-population percentage is applied from 0–100%, and 0% is a valid value. A configured 0% is no longer raised to the water body's 10-fish minimum. The Odyssey Fishing tab slider can also be set to 0%. The Defaults settings window also provides a numeric field beside the slider for direct 0–100% entry. With the repeat mode set to Do forever, a 0% threshold does not stop fishing based on population, allowing fishing to continue until the water body's fish population reaches zero. Other vanilla conditions, such as forbidden cells, ice, and valid fishing cells, still apply.

Defaults settings windows are dimmed only when another Defaults dialog is stacked above them. Opening a vanilla game menu no longer adds an extra dark overlay to the settings window.
