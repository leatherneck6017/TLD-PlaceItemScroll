# Place Item Scroll

[![Total Downloads](https://img.shields.io/github/downloads/leatherneck6017/TLD-PlaceItemScroll/total.svg?label=total%20downloads)](https://github.com/leatherneck6017/TLD-PlaceItemScroll/releases)
[![Latest Downloads](https://img.shields.io/github/downloads/leatherneck6017/TLD-PlaceItemScroll/latest/total.svg?label=latest%20downloads)](https://github.com/leatherneck6017/TLD-PlaceItemScroll/releases/latest)

When you interact with a cooking slot on a campfire or stove, the game opens the PLACE ITEM picker. In vanilla you move through it by clicking the < and > arrows on either side of the item or pressing the left and right arrow keys, but the mouse wheel does nothing. Place Item Scroll fixes that. Scroll up for the previous item, scroll down for the next one, then hit SELECT like you normally would. If the list is long, press END to jump straight to the last item, or HOME to go back to the first.

![Scrolling through the PLACE ITEM picker with the mouse wheel](imgs/PlaceItemScroll-demo.gif)

## Features

- Mouse wheel scrolling in the PLACE ITEM picker on campfires and stoves.
- Wheel up acts like the < arrow and wheel down acts like the > arrow, so the item name, condition and weight update just like they do when you click.
- It also works when you pick a pot or can to boil water, since the game uses the same picker for that.
- Press HOME to jump straight to the first item and END to jump straight to the last one. That's handy when the list is long and the wheel takes a while.
- The weapon picker during an animal struggle is left alone.

## Requirements

- The Long Dark (tested on v2.61)
- MelonLoader v0.7.2

## Installation

1. Download the latest release and extract it.
2. Copy the `PlaceItemScroll` folder into your game's `Mods` folder (for example, `E:\SteamLibrary\steamapps\common\TheLongDark\Mods`), so it looks like this:

   ```
   TheLongDark
   └── Mods
       └── PlaceItemScroll
           ├── PlaceItemScroll.dll
           └── manifest.json
   ```

   MelonLoader only loads a mod in a subfolder when `manifest.json` is next to the DLL, so keep both files together.
3. Launch the game.

## Credits

- Hinterland Studio for creating this amazing game
- Other TLD modders for inspiration and reference materials
- No3371 for [TLD-QoL](https://github.com/No3371/TLD-QoL), whose picker patches showed the way to hook this panel and read the wheel
- The TLD Modding Discord server for guidance, testing, and feedback
- Modding Framework and Libraries: MelonLoader, Harmony (HarmonyLib), and Il2CppInterop

## Building from Source

1. Clone or open the project in Visual Studio / .NET SDK targeting `net6.0`.
2. Update `TLDPath` in `src/PlaceItemScroll/PlaceItemScroll.csproj` to point to your The Long Dark installation directory (currently set to `E:\SteamLibrary\steamapps\common\TheLongDark`).
3. Build the project so references from `$(TLDPath)\MelonLoader\net6\*.dll` and `$(TLDPath)\MelonLoader\Il2CppAssemblies\*.dll` resolve.
4. On a successful build, `BuildActions.targets` copies `PlaceItemScroll.dll` and `manifest.json` into `Mods\PlaceItemScroll\` automatically.

## Issues

If you encounter any, please report them on the [GitHub Issues](https://github.com/leatherneck6017/TLD-PlaceItemScroll/issues) page or contact me directly on the [TLD Modding Discord](https://discord.gg/tldmodding) (@leatherneck6017).

## AI Disclaimer

AI tools were consulted during the development of this mod as part of my learning process for exploring The Long Dark's IL2CPP APIs and troubleshooting. All code was tested and verified in-game.

## License

This project is open source and available under the [MIT License](LICENSE.txt).
