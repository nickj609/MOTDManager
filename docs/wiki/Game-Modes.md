On a server with several game modes, a page can have sections that only show in some of them. Surf players see the timer's commands, and everyone else doesn't.

# Write a section
End a heading with the modes' names in brackets, separated by commas:

```markdown
## :clock: Timer commands [Surf, Bhop]
- `!r` Restart
- `!top` Best times

## :trophy: Gun Game [Gun Game]
1. Every kill gives you the next weapon
```

- The heading and everything under it, up to the next heading, only show in those modes.
- Capital letters don't matter, but the rest of the name has to match.
- Headings without brackets always show.
- The limit of 40 lines counts what shows in one mode.

# With GameModeManager
Nothing to set up: with [GameModeManager](https://github.com/nickj609/GameModeManager) 2.1.0 or newer, MOTDManager always knows the current mode. Use the names from `GameModes.List` in `GameModeManager.json`, the same ones as in `!modes`. The log has a warning when a page names a mode that isn't there.

You don't need `css_motd_mode` then. GameModeManager's mode is always used.

# Without GameModeManager
Tell MOTDManager the mode with `css_motd_mode`, in the cfg that starts each mode. For example, in `surf.cfg`:

```
css_motd_mode "Surf"
```

And in `comp.cfg`:

```
css_motd_mode "Competitive"
```

- The names are yours to choose. Use the same ones in your pages.
- **Put it in every mode's cfg.** The mode stays set until the next `css_motd_mode`, on the next map too, so a cfg without one keeps the last mode's sections. `css_motd_mode` without a name clears it.
- It only works in cfgs and the server console, not for players.
- After a server restart or `css_plugins reload MOTDManager` there's no mode until a cfg sets one.

If your server only has one mode, you don't need any of this: write your sections without brackets.

# The chat line
Players who don't get a page on joining can miss that it has something for this mode. So they see one chat line, once a map, like:

> Surf: type !rules for the commands.

It names the first page with a section for the mode and a command. Set `ModeMessage` to `false` to turn it off. The text is `page.mode` in the [language files](https://github.com/nickj609/MOTDManager/wiki/Languages).

# Settings

| Setting        | Description |
| -------------- | ----------- |
| `ModeSections` | `false`: sections with modes never show, and neither does the chat line. |
| `ModeMessage`  | `false`: no chat line. The sections still show. |

# Questions
**My section never shows.** The mode isn't known, or its name is different. Check the name in the brackets. Without GameModeManager, run `css_motd_mode "Surf"` in the server console and open the page again: if it shows now, the cfg doesn't run that line.

**Does changing a section ask everyone to agree again?** No. Only the text that shows in every mode counts.
