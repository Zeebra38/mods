# Building from source

## Prerequisites

- .NET SDK 10 or later
- BepInEx 6 IL2CPP installed in the Can 'Em All game folder
- Launch the game once after installing BepInEx so `BepInEx/interop` is generated

## Build

1. Copy the `src` folder to the game root and rename it to `CanEmAllInfiniteAmmo`.
2. Open a terminal in that folder.
3. Run:

   ```text
   dotnet restore
   dotnet build
   ```

The project copies the compiled DLL to:

```text
BepInEx/plugins/CanEmAllInfiniteAmmo/CanEmAllInfiniteAmmo.dll
```

The game must be closed while building because Windows locks loaded plugin DLLs.
