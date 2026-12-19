# QuickStackStore (fork para servidores mixtos)

Fork de [QuickStackStore](https://github.com/Goldenrevolver/QuickStackStore) de Goldenrevolver. Sirve para apilar rápido en cofres, reabastecerse, ordenar el inventario y tirar objetos.

Este fork añade dos cosas:

- **"Llevar siempre"**. Eliges desde el inventario cuántas unidades de un objeto quieres llevar encima, con un mínimo y un máximo.
- **Apilado y reabastecimiento en área seguros en multijugador**. El mod pide permiso al dueño de cada cofre antes de tocarlo, igual que hace el juego.

El mod se instala **solo en el cliente** de quien lo quiera usar. Los demás jugadores del servidor no necesitan nada.

## Descarga e instalación

1. Instala [BepInEx para Valheim](https://thunderstore.io/c/valheim/p/denikson/BepInExPack_Valheim/).
2. Descarga `QuickStackStore.dll` de la [última release](https://github.com/Charlisim/QuickStackStore/releases/latest).
3. Cópialo a `Valheim/BepInEx/plugins/`. Puede ir en una subcarpeta.
4. Arranca el juego. La configuración se crea sola en `Valheim/BepInEx/config/goldenrevolver.quick_stack_store.cfg`.

Si usabas la versión original, sustituye su DLL por este. La configuración y los favoritos se conservan.

## Atajos

Todos se pueden cambiar en el archivo de configuración o con un mod de configuración dentro del juego.

| Acción | Tecla por defecto | Ajuste |
| --- | --- | --- |
| Apilado rápido en cofres | `P` | `QuickStackKeybind` |
| Reabastecer desde cofres | `L` | `RestockKeybind` |
| Ordenar inventario o cofre | `O` | `SortKeybind` |
| Definir "llevar siempre" del objeto bajo el ratón | Botón central del ratón | `CarryAlwaysEditKeybind` |
| Marcar un objeto como favorito | `Alt` + clic izquierdo | `FavoritingModifierKeybind1`, `FavoritingModifierKeybind2` |
| Marcar una casilla como favorita | `Alt` + clic derecho | los mismos |
| Tirar el objeto que llevas en el cursor | `Supr` | `TrashKeybind` |
| Tirar todo lo marcado como basura | sin tecla | `QuickTrashKeybind` |
| Guardar todo en el cofre abierto | sin tecla | `StoreAllKeybind` |
| Coger todo del cofre abierto | sin tecla | `TakeAllKeybind` |

Las acciones también tienen botones en el inventario y en la ventana del cofre.

### Qué cofres usan `P` y `L`

- **Con un cofre abierto** actúan solo sobre ese cofre.
- **Sin ningún cofre abierto** actúan sobre los cofres en 10 metros a la redonda.

El primer comportamiento se cambia con `QuickStackHotkeyBehaviorWhenContainerOpen` y `RestockHotkeyBehaviorWhenContainerOpen`. El radio se cambia con `QuickStackToNearbyRange` y `RestockFromNearbyRange`.

## Llevar siempre

Sirve para decir "de esta comida quiero llevar siempre entre 3 y 5".

1. Abre el inventario y pon el ratón sobre un objeto que se apile.
2. Pulsa el **botón central del ratón**.
3. Mueve los deslizadores de **Mínimo** y **Máximo**.
4. Pulsa **Guardar**.

Con la regla puesta:

- **Reabastecer (`L`)** trae el objeto cuando llevas menos del mínimo, aunque no te quede ninguno, y lo rellena hasta el máximo.
- **El apilado rápido (`P`)** guarda en los cofres solo lo que pasa del máximo.
- **El objeto solo llega si cabe.** Primero rellena montones que ya llevas y después usa una casilla libre. No reserva casillas vacías.
- **El tooltip del objeto** muestra el rango, por ejemplo "Llevar siempre: 3-5".

Para cambiar o quitar una regla, pulsa otra vez el botón central sobre el objeto. Las reglas se guardan en el ajuste `CarryAlways`, pero no hace falta editarlo a mano.

Limitaciones: no funciona con objetos que no se apilan y todavía no se puede abrir con mando.

## Multijugador

El apilado y el reabastecimiento en área vienen activados en multijugador. Antes de mover nada, el mod pide el cofre a su dueño con la misma petición que usa el juego al abrirlo. Si el cofre está en uso o el dueño no contesta en 3 segundos, ese cofre se salta.

Esto funciona aunque el dueño del cofre no tenga el mod. Se desactiva con `AllowAreaStackingInMultiplayerWithoutMUC`.

## Compilar en Linux

Hace falta el SDK de .NET y una instalación de Valheim con BepInEx.

```bash
VALHEIM_INSTALL=/ruta/a/Valheim build-linux/build.sh
```

El DLL queda en `build-linux/out/QuickStackStore/QuickStackStore.dll`.

---

# Documentación original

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
