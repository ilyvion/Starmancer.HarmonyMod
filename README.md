# HarmonyMod

HarmonyMod is a bootstrap mod for [Starmancer](https://store.steampowered.com/app/1062000/Starmancer/) that loads [Harmony](https://github.com/pardeike/Harmony) into the game and initializes every other installed mod. Other mods can depend on it to patch game code, and can implement `IModInitializer` to run setup logic once HarmonyMod has finished bootstrapping — no manual registration required, the type just needs to be discovered on scan.

## Installation

> [!TIP]
> Not sure where your `Starmancer` directory is? In Steam, go to your Library, right-click Starmancer, and choose **Manage > Browse Local Files**. This opens the `Starmancer` directory referenced in the steps below.

1. Download the Unity 2022.3.44 reference assemblies from <https://unity.bepinex.dev/corlibs/2022.3.44.zip>. These are needed for running external managed code (like this mod) for this version of Unity; the assemblies shipped with the game have been [stripped, which causes issues for modders](https://hackmd.io/@ghorsington/rJuLdZTzK).
2. Extract the zip's contents into `Starmancer/Starmancer_Data/Managed`, overwriting any existing files.
3. Download the latest release of this mod from the **Releases** section.
4. Extract and copy the `HarmonyMod` directory into `Starmancer/StarData/Mods`.
5. Copy any additional mods into `Starmancer/StarData/Mods` as well. HarmonyMod must be present for other mods that rely on it to function.
6. Launch the game. HarmonyMod patches the game and initializes the other installed mods automatically on startup. You'll know it's working if the version number looks like this in-game:

![HarmonyMod loaded](mod_loaded.png)

> [!TIP]
> Not sure where `Player.log` is? Consult the [Unity docs](https://docs.unity3d.com/2022.3/Documentation/Manual/LogFiles.html)'s "Player-related log locations" to locate the Player.log on your operating system. Substitute `Ominux Games/Starmancer` for the documentation's `CompanyName/ProductName`.

If a mod fails to load, check the game's Player.log for `HarmonyMod:` messages — patching and initialization failures are caught and logged there instead of crashing the game.

## License

Licensed under either of

- Apache License, Version 2.0, ([LICENSE.Apache-2.0](LICENSE.Apache-2.0) or http://www.apache.org/licenses/LICENSE-2.0)
- MIT license ([LICENSE.MIT](LICENSE.MIT) or http://opensource.org/licenses/MIT)

at your option.

`SPDX-License-Identifier: Apache-2.0 OR MIT`

### Contribution

Unless you explicitly state otherwise, any contribution intentionally submitted
for inclusion in the work by you, as defined in the Apache-2.0 license, shall be
dual licensed as above, without any additional terms or conditions.
