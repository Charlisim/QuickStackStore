# QuickStackStore (fork para servidores mixtos)

[English](README.md) | **Español**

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

## Documentación original

La descripción del mod original, cómo compilarlo en Windows y los créditos están en el [README en inglés](README.md#original-documentation).
