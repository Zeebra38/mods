# Can 'Em All Infinite Ammo

A BepInEx 6 IL2CPP plugin that keeps player weapon ammunition and turret ammunition at their maximum value in **Can 'Em All**.

## Requirements

- Can 'Em All (Windows x64)
- BepInEx 6 IL2CPP, tested with `6.0.0-be.793`

## Installation

1. Install BepInEx 6 IL2CPP (`Unity.IL2CPP-win-x64`) into the game folder and launch the game once.
2. Extract this archive into the Can 'Em All game folder, alongside `Can 'Em All.exe`.
3. Launch the game.

The installed file path is:

```text
BepInEx/plugins/CanEmAllInfiniteAmmo/CanEmAllInfiniteAmmo.dll
```

## Configuration

After the first launch, edit this file with the game closed:

```text
BepInEx/config/zeebra38.canemall.infiniteammo.cfg
```

- `InfinitePlayerAmmo = true` keeps player weapon ammunition and fuel full.
- `InfiniteTurretAmmo = true` keeps turret ammunition full.

## Weapon coverage

- Pistol
- AK-47
- SMG
- Chainsaw
- Shotgun
- Rocket Launcher
- Flamethrower
- Turrets

## Uninstall

Delete this folder:

```text
BepInEx/plugins/CanEmAllInfiniteAmmo
```

The plugin does not modify game saves.

## Notes

- Intended for single-player use.
- Please back up your save before installing any mod.

