# QuickStackStore (mixed-server fork)

**English** | [Español](README.es.md)

Fork of [QuickStackStore](https://github.com/Goldenrevolver/QuickStackStore) by Goldenrevolver. It quick stacks into chests, restocks from them, sorts the inventory and trashes items.

This fork adds two things:

- **"Always carry"**. From the inventory you choose how many of an item you want on you, with a minimum and a maximum.
- **Area quick stacking and restocking that is safe in multiplayer**. The mod asks the owner of each chest before touching it, the same way the game does.

The mod is installed **only on the client** of whoever wants to use it. Other players on the server need nothing.

## Download and install

1. Install [BepInEx for Valheim](https://thunderstore.io/c/valheim/p/denikson/BepInExPack_Valheim/).
2. Download `QuickStackStore.dll` from the [latest release](https://github.com/Charlisim/QuickStackStore/releases/latest).
3. Copy it into `Valheim/BepInEx/plugins/`. A subfolder is fine.
4. Start the game. The config is created at `Valheim/BepInEx/config/goldenrevolver.quick_stack_store.cfg`.

If you used the original version, replace its DLL with this one. Your config and favorites are kept.

## Shortcuts

All of them can be changed in the config file or with an in-game configuration mod.

| Action | Default key | Setting |
| --- | --- | --- |
| Quick stack into chests | `P` | `QuickStackKeybind` |
| Restock from chests | `L` | `RestockKeybind` |
| Sort inventory or chest | `O` | `SortKeybind` |
| Set "always carry" for the hovered item | Middle mouse button | `CarryAlwaysEditKeybind` |
| Favorite an item | `Alt` + left click | `FavoritingModifierKeybind1`, `FavoritingModifierKeybind2` |
| Favorite a slot | `Alt` + right click | the same |
| Trash the item held on the cursor | `Delete` | `TrashKeybind` |
| Trash everything flagged as trash | unbound | `QuickTrashKeybind` |
| Store all into the open chest | unbound | `StoreAllKeybind` |
| Take all from the open chest | unbound | `TakeAllKeybind` |

The actions also have buttons in the inventory and in the chest window.

### Which chests `P` and `L` use

- **With a chest open** they act only on that chest.
- **With no chest open** they act on the chests within 10 meters.

The first behaviour is changed with `QuickStackHotkeyBehaviorWhenContainerOpen` and `RestockHotkeyBehaviorWhenContainerOpen`. The radius is changed with `QuickStackToNearbyRange` and `RestockFromNearbyRange`.

## Always carry

It lets you say "I always want to carry between 3 and 5 of this food".

1. Open the inventory and hover an item that stacks.
2. Press the **middle mouse button**.
3. Move the **Minimum** and **Maximum** sliders.
4. Press **Save**.

With the rule set:

- **Restocking (`L`)** fetches the item once you carry fewer than the minimum, even none, and fills up to the maximum.
- **Quick stacking (`P`)** stores only what exceeds the maximum.
- **The item only arrives if it fits.** It first tops up stacks you already carry and then uses a free slot. It does not reserve empty slots.
- **The item tooltip** shows the range, for example "Always carry: 3-5".

To change or remove a rule, press the middle mouse button on the item again. Rules are stored in the `CarryAlways` setting, but you do not need to edit it by hand.

Limitations: it does not work for items that do not stack, and it cannot be opened with a gamepad yet.

## Multiplayer

Area quick stacking and restocking are enabled in multiplayer. Before moving anything, the mod asks the owner of the chest for it, with the same request the game uses when you open one. If the chest is in use or the owner does not answer within 3 seconds, that chest is skipped.

This works even when the chest owner does not have the mod. Turn it off with `AllowAreaStackingInMultiplayerWithoutMUC`.

## Building on Linux

You need the .NET SDK and a Valheim install with BepInEx.

```bash
VALHEIM_INSTALL=/path/to/Valheim build-linux/build.sh
```

The DLL ends up in `build-linux/out/QuickStackStore/QuickStackStore.dll`.

---

# Original documentation

QuickStackStore is a BepInEx mod for the game Valheim that allows players to
- quickly stack their items into the current or nearby chests
- quickly restock the items they want (like food and ammo) from the current or nearby chests
- store all items into the current chest (complementary to the 'take all' button)
- sort the player inventory or the current chest by configurable criteria
- trash the currently held item or quick trash all previously trash flagged items in the player inventory

All these features are controlled by the option to favorite items or slots similar to games like Terraria.

For further information visit its [Nexus page](https://www.nexusmods.com/valheim/mods/2094).

## Building the project

#### Game Directory
- If your Valheim game directory is not coincidentally at the same location as mine (`D:\Steam\steamapps\common\Valheim`), edit [GameDir.targets](/QuickStackStore/GameDir.targets) accordingly. The standard windows location is `C:\Program Files (x86)\Steam\steamapps\common\Valheim`.
- Remember to not stage and commit any changes to `GameDir.targets`
#### BepInEx
 - Download and install [BepInEx](https://valheim.thunderstore.io/package/denikson/BepInExPack_Valheim/) *(this is a Valheim specific pack)*
 - Follow the information under manual install
 - Alternatively, use a mod manager to install BepInEx
#### BepInEx Publicizer
 - To get access to private members, you need the publicized assembly files
 - Download the assembly publicizer for BepInEx from: https://github.com/elliotttate/Bepinex-Tools/releases
 - The publicizer is just like any other mod. So install it with a mod manager or manually take the `Bepinex-Publicizer` folder from the `.zip` and place it under `<ValheimGameDirectory>\BepInEx\plugins`
 - Run the game once, the BepInEx console should pop-up. In the background, BepInEx Publicizer will create assemblies under `<ValheimGameDirectory>\valheim_Data\Managed\publicized_assemblies`
 - You can now remove or deactive the publicizer, or keep it there, so it automatically updates the assemblies when the game updates
#### Packages
 - If your IDE does not prompt you to download the required NuGet packages 'ILRepack.Lib.MSBuild.Task' and 'YamlDotNet', download them through the NuGet package manager of your IDE (be sure to download the ones for .NET framework 4.8)

You should now successfully build this project 🎉

## Credits

- QuickStackStore is based on the [Quick Stack mod](https://www.nexusmods.com/valheim/mods/29) by damnsneaker, who gave me permission to upload this (and has since changed the nexus permission settings)
- QuickStackStore is actually forked off of the [Quicker Stack mod](https://github.com/klaoude/QuickerStack) by klaoude, which is a decompiled version with a few bug fixes of the Quick Stack mod and is released under MIT licence, but the threading that is special to Quicker Stack was removed from QuickStackStore
- The sorting was based on the [Inventory Sorting mod](https://github.com/end360/Valheim-Inventory-Sorting) by end360, which is under MIT licence, even if most of it has been rewritten by now
- The trashing is based on the [Trash Items mod](https://github.com/virtuaCode/valheim-mods/tree/main/TrashItems) by virtuaCode which has permissive settings on its [nexus page](https://www.nexusmods.com/valheim/mods/441)
- various good Valheim coding practises like Keybind checking from Aedenthorn's mods (https://github.com/aedenthorn/ValheimMods), public domain
