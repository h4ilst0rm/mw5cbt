# MechWarrior 5 Custom Build Tool

MW5:Mercs mod editor provides 2 places for us modders to place assets in:

* `Content/` that gets packaged in to `<mod content path>`
* `ModOverride/` that gets packaged in to `<vanilla content path>`

There is no simple way to override content from another mods path.
This tool adds that simple way: anything in `ModOverride/Mods/<name>` gets redirected to that mod's content path.

## Install

This tool is a modified version of the `MW5.Automation.dll` shipped with the editor and used during mod packaging.

1. Open `<Editor>/Engine/Binaries/DotNET/AutomationScripts/MW5/`.
2. Rename PGI's `MW5.Automation.dll` to `MW5.Automation.dll.pgi`.
3. Copy [`MW5.Automation.dll`](MW5.Automation.dll) from this repository into that folder.

Editor updates revert back to PGI's dll: replace it again after an update.
If an update changed PGI's packaging code, [build the dll](#build-the-dll) for the updated editor.

## Uninstall

Delete the dll and rename `MW5.Automation.dll.pgi` back, or verify the editor's files through Epic Games Launcher.

## Where assets go

Where each folder of your mod ends up in the pak and during runtime:

| In source | In pak | In Game | Purpose |
|---|---|---|---|
| `Content/<path>` | `Plugins/<Mod>/Content/<path>` | `/<Mod>/<path>` | your new assets |
| `ModOverride/<path>` | `Content/<path>` | `/Game/<path>` | overrides vanilla assets |
| `ModOverride/Mods/<OtherMod>/Content/<path>` | `Plugins/<OtherMod>/Content/<path>` | `/<OtherMod>/<path>` | **overrides another mod's assets** (this tool) |
| (generated during packaging) | `Plugins/<Mod>/AssetRegistry.bin` | | asset list of your mod |

Everything except the `ModOverride/Mods` follows PGI's default process.

## How to override mods

1. Put the other mod's source plugin in the editor's `MW5Mercs/Plugins` folder.
2. Copy the asset you want to override from the other mod to yours, duplicating its path exactly: `<OtherMod>/Content/<path>` -> `ModOverride/Mods/<OtherMod>/Content/<path>`.
   `<OtherMod>` must be the other mod's plugin folder name, exactly as it appears under `Plugins/` in its pak.
   Source for the other mod is not required if you can match the original assets path, type and properties so it still works in game. Test these thoroughly.
3. Give your mod a higher load order so it loads later than the mod you're overriding.

See packaging log for `MW5CBT:` lines that show which mods are redirected and where.
Tool warns about anything in `ModOverride/Mods` that isn't inside a `<OtherMod>/Content/` as those assets will not override anything.

## Mod sample

`cbt_sample` overrides an autocannon from three sources:

| Weapon | Source | File in `cbt_sample` |
|---|---|---|
| AC/20 | MW5 Mercenaries | `ModOverride/Objects/Weapons/AC20/Autocannon20.uasset` |
| IS Ultra AC/20 | Yet Another Weapon | `ModOverride/Mods/YetAnotherWeapon/Content/Objects/Weapons/AutoCannon/UltraAC/Ultra79Autocannon20.uasset` |
| Clan Ultra AC/20 | Yet Another Weapon Clan | `ModOverride/Mods/YetAnotherWeaponClan/Content/Objects/Weapons/AutoCannon/CUltra/CUltra79Autocannon20.uasset` |

To build: copy `cbt_sample`, Yet Another Weapon and Yet Another Weapon Clan sources into the editor's Plugin folder, then package `cbt_sample`.

The finished pak contains:
```
Content/Objects/Weapons/AC20/Autocannon20.uasset / .uexp
Plugins/YetAnotherWeapon/Content/Objects/Weapons/AutoCannon/UltraAC/Ultra79Autocannon20.uasset / .uexp
Plugins/YetAnotherWeaponClan/Content/Objects/Weapons/AutoCannon/CUltra/CUltra79Autocannon20.uasset / .uexp
Plugins/cbt_sample/AssetRegistry.bin
Config/...
```

## Checking a packaged mod

To list a pak's contents, use UnrealPak bundled with the editor:

```
"<Editor>\Engine\Binaries\Win64\UnrealPak.exe" "<PathToMod>\Paks\<Mod>.pak" -List
```

## Build the dll

Requires [.NET SDK](https://dotnet.microsoft.com/download) and the editor.
Pass editor install folder as -p:Editor=<Editor>

```
dotnet build MW5CBT.csproj -c Release -p:Editor=<Editor>
```

This compiles PGI's `MW5.cs` from the editor, with one line routed through [`MW5CBT.cs`](MW5CBT.cs), and writes `MW5.Automation.dll` next to the project.

## Troubleshooting

- **Pak contains `Content/Mods/<OtherMod>/...` instead of `Plugins/<OtherMod/>...`**, or the output log has no `MW5CBT:` lines:
- - the editor is using PGI's dll. [Install](#install) again.
- **Assets don't override in game**: 
- - check that your mod loads after the other mod.
- - list your pak and the other mod's pak and compare the `Plugins/<OtherMod>/Content/...` paths. They must match exactly. 
- **`MW5.cs has changed`** while building or **`could not find the default override line in the pak response file`** while packaging:
- - editor update changed PGI's packaging code in a way this tool version doesn't support.

## Credits

- MW5 Mercenaries Mod Editor and its packaging tool: Piranha Games
- Sample override weapondata assets: Yet Another Weapon and Yet Another Weapon Clan by cszolee79

## Quirks

You can only override assets that actually exist in the target mod. You can't have new stuff that lingers in the mod->mod override folder like you can do in normal modoverrides. 
This tool moves things to a different path after your assetregistry.bin is already made, so the mod->mod override files are only loaded by the registry of the target mod, not yours.

Mod.json will list mod->mod overrides as if they were vanilla overrides with paths that do not match whats inside the built pak.
These entries are only used to show potential conflicts between mods, and they do not affect functionality.

## Sample build log

```
UATHelper: Packaging cbt_sample (Windows): ************************* UNREALPAK STEP INITIATED
UATHelper: Packaging cbt_sample (Windows): MW5CBT: Start
UATHelper: Packaging cbt_sample (Windows): MW5CBT: ModOverride/Mods/YetAnotherWeapon/Content -> Plugins/YetAnotherWeapon/Content
UATHelper: Packaging cbt_sample (Windows): MW5CBT: ModOverride/Mods/YetAnotherWeaponClan/Content -> Plugins/YetAnotherWeaponClan/Content
UATHelper: Packaging cbt_sample (Windows): MW5CBT: Stop
UATHelper: Packaging cbt_sample (Windows): Mod PAK GENERATION: Waiting for UnrealPak processes to complete
```
