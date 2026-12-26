# Contributing to MOTDManager

Thanks for helping. By taking part you agree to the [Code of Conduct](CODE_OF_CONDUCT.md). Security problems go in a private report, not an issue: see [SECURITY.md](SECURITY.md).

## Issues
Search the [issues](https://github.com/nickj609/MOTDManager/issues) first, then open one from a template. For a bug, give the steps, your `MOTDManager.json`, and the lines from that day's log in `csgo/addons/counterstrikesharp/logs`, without tokens or IP addresses. For a feature, say what problem it solves on your server.

## Build and test
You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and nothing else:

```bash
git clone https://github.com/nickj609/MOTDManager
cd MOTDManager
dotnet build MOTDManager.sln -c Release            # the plugin and the tests, with no warnings
dotnet test MOTDManager.sln -c Release --no-build  # the tests that run without a game server
```

The build writes the release's layout to `bin/Release/net10.0/Public/`. Pull requests also run these, and so can you with PowerShell:

| Script in `.github/scripts` | Checks |
| --- | --- |
| `check-translations.ps1` | Every language has every text, with the same arguments |
| `check-docs.ps1` | Tables, links and examples in the docs |
| `check-addon.ps1` | The Workshop addon's files are complete, without compiling them |
| `check-version.ps1` | The version isn't lower than the last release's |
| `package-release.ps1` | Builds both release zips, in `bin/package` |

Most of the plugin needs a game server. Say in the pull request what you tried on one, or that you couldn't.

## Code
* **`src/MOTDManager`** is the plugin, one folder per feature like GameModeManager: `Pages` reads the Markdown and shows the pages, `Players` has what holds a player still, and `Integrations/GameModeManager` knows the current mode. `Config.cs` has the settings. The tests have the same folders.
* **`addon`** is the Workshop addon's source: the layout, its style and the pictures. `tools/build-addon.ps1` builds it, on Windows with CS2's Workshop Tools. The plugin and the layout share names (`motd-line-0`, `motd_title`, `has-banner`): change both together, and say in the pull request that the addon has to be uploaded again.
* **GameModeManager stays optional.** The plugin has to load and work without it.
* **Game calls stay on the game thread.**
* **Every text a player sees is translated.** Add it to all 13 files in `src/MOTDManager/lang/`, and format it the way `en.json` does.
* **Comments say why**, in plain English. The code says what.
* **Tests** (xUnit) go in `tests/MOTDManager.Tests`: add one with a bug fix when the code runs without a game server.

## Pull requests
Branch from `main` (`feature/...` or `fix/...`) and open the pull request against `main` with the template: Upgrade notes, Features, Bug Fixes and Misc. They become the release notes. When what people see or do changes, update [the wiki pages](docs/wiki) in the same pull request: they're published with the release.

## Releases
Versions follow [semantic versioning](https://semver.org). Merging a new `ModuleVersion` (in `src/MOTDManager/Plugin.cs`) to `main` publishes the release: see [the checklist](docs/RELEASE_CHECKLIST.md).
