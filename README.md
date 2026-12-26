![Copyright Nickj609](https://img.shields.io/badge/Copyright-Nickj609-red) ![GitHub License](https://img.shields.io/github/license/nickj609/MOTDManager) ![GitHub Release](https://img.shields.io/github/v/release/nickj609/MOTDManager) ![Issues](https://img.shields.io/github/issues/nickj609/MOTDManager) ![GitHub Downloads (all assets, all releases)](https://img.shields.io/github/downloads/nickj609/MOTDManager/total)

# MOTDManager
A Counter-Strike 2 server plugin that brings back the MOTD window: a welcome message, your server's rules, or any page you like, drawn by the game itself.

## Description
CS2 has no MOTD window any more. MOTDManager gives you one that looks like part of the game, with text you write in simple files.

- **Your own pages:** a welcome page and a rules page to start with, and as many more as you like, each with its own chat commands.
- **Shown when players join:** every time, only until they've seen it, or never. When you change the text, a page can show again.
- **An "I agree" button** for your rules. Players can be held in place until they agree, and kicked if they don't.
- **Simple Markdown:** headings, numbered rules, bullets, notes, warnings, commands, dividers, icons and colored highlights. Long pages scroll.
- **Sections for one game mode:** surf commands only show in surf. It works by itself with [GameModeManager](https://github.com/nickj609/GameModeManager), and with one line in a cfg without it.
- **Your look:** six accent colors, two widths and a banner. Build [your own Workshop addon](https://github.com/nickj609/MOTDManager/wiki/Workshop-Addon) to change anything else.
- **13 languages** for the buttons and chat messages. Your pages are shown as you wrote them.

![The welcome page, with a banner and a list of commands](docs/images/motd.png)

![The rules page, with the "I agree" button and a countdown](docs/images/rules.png)

## Enjoying the plugin?
Please drop a ⭐ star in the repository

## Credits
- The icons are from [Tabler Icons](https://tabler.io/icons) (MIT License). See [`THIRD-PARTY-NOTICES.txt`](THIRD-PARTY-NOTICES.txt).
- [CounterStrikeSharp](https://github.com/roflmuffin/CounterStrikeSharp) by roflmuffin and [MultiAddonManager](https://github.com/Source2ZE/MultiAddonManager) by Source2ZE make this possible.

## Your pages
A page is a text file. This one has a title, a line under it, rules, a warning and a section that only shows in two game modes:

```markdown
# Server rules
Play fair, be decent and have fun

## :shield: Rules
1. No cheats, scripts or exploits
2. Respect **everyone**

! Breaking the rules can get you kicked or banned.

## :clock: Timer commands [Surf, Bhop]
- `!r` Restart
- `!top` Best times
```

[Pages](https://github.com/nickj609/MOTDManager/wiki/Pages) has everything a page can do.

## Using it with GameModeManager (optional)
Install both, and there's nothing to set up:

- Sections like `## Timer commands [Surf]` follow the current mode.
- Players who don't get a page on joining see one chat line when a page has something for the mode.
- `!game` gets a row for each page (GameModeManager 2.7.0 or newer).
- GameModeManager's Workshop addon already has the pages.

Without GameModeManager, put `css_motd_mode Surf` in your surf cfg. See [Game Modes](https://github.com/nickj609/MOTDManager/wiki/Game-Modes).

## Make it your own
The colors, sizes, icons and banners are in the Workshop addon. To change them, build your own copy with the addon kit in each release (`MOTDManager-addon-kit_v<version>.zip`): add a picture, run one script and upload it. [Workshop Addon](https://github.com/nickj609/MOTDManager/wiki/Workshop-Addon) goes through it step by step, for beginners too.

## Requirements
You need these on your server already, on Windows or Linux:
- [Metamod:Source](https://github.com/alliedmodders/metamod-source/) 2.0
- [CounterStrikeSharp](https://github.com/roflmuffin/CounterStrikeSharp) **v1.0.378+** (the with-runtime build)
- [MultiAddonManager](https://github.com/Source2ZE/MultiAddonManager), installed and turned on. It sends players the Workshop addon that draws the pages. Players don't need to install anything.

[GameModeManager](https://github.com/nickj609/GameModeManager) 2.1.0 or newer is optional.

## Commands

| Command                | Who           | Description |
| :--------------------- | :------------ | :---------- |
| `!motd`, `!rules`      | Everyone      | Opens a page, and closes it again. You choose each page's commands. |
| `!agree`               | Everyone      | The same as clicking the page's button. |
| `css_motd_reload`      | `@css/root`   | Reads the pages' text again. |
| `css_motd_mode <name>` | Console, cfgs | The game mode that's running, on servers without GameModeManager. |

# Getting Started

## Installation
1. Download `MOTDManager_v<version>.zip` from the [latest release](https://github.com/nickj609/MOTDManager/releases/latest).
2. Copy its `addons` folder to `/csgo/`.
3. Add the Workshop addon to MultiAddonManager, in `/csgo/cfg/multiaddonmanager/multiaddonmanager.cfg`. IDs you already have there stay, separated by commas:
   ```
   mm_extra_addons "3863923166"
   ```
   **Do you use GameModeManager?** Skip this step: its own addon (`3831211166`) already has the pages.
4. Restart the server. The first start makes `MOTDManager.json`, `motd.md` and `rules.md` in `/csgo/addons/counterstrikesharp/configs/plugins/MOTDManager/`.
5. Put your own text in the two `.md` files, then run `css_motd_reload` in the server console.
6. Join the server, and type `!motd` or `!rules`.

> [!NOTE]
> Do you only see a mouse pointer? Then the Workshop addon didn't load. Type `!agree` to close the page, and see [Troubleshooting](https://github.com/nickj609/MOTDManager/wiki/Workshop-Addon#troubleshooting).

## Settings
In `MOTDManager.json`. Run `css_plugins reload MOTDManager` or restart the server after changing it. [Configuration](https://github.com/nickj609/MOTDManager/wiki/Configuration) explains each one.

| Setting        | Description |
| -------------- | ----------- |
| `Layout`       | The page's layout in the Workshop addon. Only change it for [your own addon](https://github.com/nickj609/MOTDManager/wiki/Workshop-Addon). |
| `Accent`       | `orange`, `red`, `blue`, `green`, `purple` or `white`. |
| `ModeSections` | Sections that only show in some game modes, on or off. |
| `ModeMessage`  | A chat line that tells players a page has something for this mode, on or off. |
| `Agreement`    | What happens until a player agrees: `Freeze`, `Seconds` and `Kick`. |
| `Pages`        | Your pages: `File`, `Commands`, `ShowOnJoin`, `RequireAgree`, `Width` and `Banner`. |

# Need Help?
If you have a question, check out our [FAQ](https://github.com/nickj609/MOTDManager/wiki/FAQ-(Frequently-Asked-Questions)) and if you still need help, [create a new issue](https://github.com/nickj609/MOTDManager/issues/new/choose). Want to help? See [CONTRIBUTING.md](CONTRIBUTING.md).
