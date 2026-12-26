MOTDManager brings back the MOTD window in Counter-Strike 2: a welcome message, your server's rules, or any page you like. You write the text in simple files, and the game draws it.

# Getting Started
Make sure these are on your server, on Windows or Linux:

- [Metamod:Source](https://github.com/alliedmodders/metamod-source/) 2.0 and [CounterStrikeSharp](https://github.com/roflmuffin/CounterStrikeSharp) **1.0.378 or newer** (the with-runtime build).
- [MultiAddonManager](https://github.com/Source2ZE/MultiAddonManager), installed and turned on. It sends players the Workshop addon that draws the pages.

## Installation
1. Copy the `addons` folder from `MOTDManager_v<version>.zip` ([latest release](https://github.com/nickj609/MOTDManager/releases/latest)) to `/csgo/`.
2. Add `3863923166` to `mm_extra_addons` in `/csgo/cfg/multiaddonmanager/multiaddonmanager.cfg`. Skip this if you use GameModeManager: its addon already has the pages.
3. Restart the server. That makes `MOTDManager.json`, `motd.md` and `rules.md` in `/csgo/addons/counterstrikesharp/configs/plugins/MOTDManager/`.
4. Put your own text in the `.md` files, and run `css_motd_reload` in the server console.
5. Join the server and type `!motd` or `!rules`.

# Guides

| Page | What's in it |
| ---- | ------------ |
| [Configuration](https://github.com/nickj609/MOTDManager/wiki/Configuration) | Every setting |
| [Commands](https://github.com/nickj609/MOTDManager/wiki/Commands) | Who can use what |
| [Languages](https://github.com/nickj609/MOTDManager/wiki/Languages) | Changing the texts of the buttons and messages |
| [Pages](https://github.com/nickj609/MOTDManager/wiki/Pages) | How to write a page, with an example |
| [Game Modes](https://github.com/nickj609/MOTDManager/wiki/Game-Modes) | Sections that only show in some modes, with or without GameModeManager |
| [Workshop Addon](https://github.com/nickj609/MOTDManager/wiki/Workshop-Addon) | Your own banner, colors and icons, step by step |
| [FAQ](https://github.com/nickj609/MOTDManager/wiki/FAQ-(Frequently-Asked-Questions)) | Short answers |

# Updating
Copy the new zip's `addons` folder over the old one and restart the server. Your settings, pages and the list of who agreed aren't in the zip, so they stay. The files in `lang` are replaced: keep a copy if you changed them. Each release's notes say if there's more to do.

# Need Help?
If you have a question, check out the [FAQ](https://github.com/nickj609/MOTDManager/wiki/FAQ-(Frequently-Asked-Questions)) and if you still need help, [create a new issue](https://github.com/nickj609/MOTDManager/issues/new/choose).
