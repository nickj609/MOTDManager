The settings are in `/csgo/addons/counterstrikesharp/configs/plugins/MOTDManager/MOTDManager.json`, which the first start makes. After changing them, run `css_plugins reload MOTDManager` or restart the server.

A mistake in a setting doesn't stop the plugin: it uses the default, and says so in the log.

```json
{
  "Layout": "motd",
  "Accent": "orange",
  "ModeSections": true,
  "ModeMessage": true,
  "Agreement": {
    "Freeze": true,
    "Seconds": 60,
    "Kick": false
  },
  "Pages": [
    {
      "File": "motd.md",
      "Commands": [ "motd" ],
      "ShowOnJoin": "always",
      "RequireAgree": false,
      "Width": "normal",
      "Banner": ""
    },
    {
      "File": "rules.md",
      "Commands": [ "rules" ],
      "ShowOnJoin": "never",
      "RequireAgree": false,
      "Width": "normal",
      "Banner": ""
    }
  ],
  "ConfigVersion": 1
}
```

# Settings

| Setting      | Description |
| ------------ | ----------- |
| Layout       | The name of the page's layout in the Workshop addon. Keep `motd`, unless you built [your own addon](https://github.com/nickj609/MOTDManager/wiki/Workshop-Addon) with another name. |
| Accent       | The color of the side bars, headings, highlights and rule numbers: `orange`, `red`, `blue`, `green`, `purple` or `white`. |
| ModeSections | `true`: a section like `## Timer commands [Surf, Bhop]` shows in those game modes. `false`: sections with modes never show. See [Game Modes](https://github.com/nickj609/MOTDManager/wiki/Game-Modes). |
| ModeMessage  | `true`: players who don't get a page on joining see a chat line when a page has a section for the current mode, once a map. |
| Agreement    | For pages with `RequireAgree`, below. |
| Pages        | Your pages, below. More than one can open on joining: they come one after the other, in this order. |

# Pages
Add as many as you like. Each one has:

| Setting      | Description |
| ------------ | ----------- |
| File         | Its text: a `.md` file next to `MOTDManager.json`. MOTDManager makes it with sample text when it isn't there. See [Pages](https://github.com/nickj609/MOTDManager/wiki/Pages). |
| Commands     | What opens it in chat, without the `!`. Letters, numbers and `_` only. Leave it empty (`[]`) for none. |
| ShowOnJoin   | `always`: every time a player connects, but not again on each map. `once`: until the player agrees or closes it, and again when you change the text. `never`: only with its command. |
| RequireAgree | `true`: the button says "I agree", and `Agreement` counts when the page opens on joining. `false`: the button says "OK". |
| Width        | `normal` or `wide`. |
| Banner       | A picture at the top, by name. `default` is the one in the ready-made addon, and [your own](https://github.com/nickj609/MOTDManager/wiki/Workshop-Addon#add-your-banner) have the name you gave them. Empty for none. |

Pages open on joining when the player has picked a team, so the team menu isn't in the way.

# Agreement
What happens when a page with `RequireAgree` opens on joining:

| Setting | Description |
| ------- | ----------- |
| Freeze  | `true`: the player can't move until they agree. They can still be hurt. |
| Seconds | The time to agree. `0`: no limit. |
| Kick    | When the time is up. `true`: the player is kicked, and the page shows a countdown. `false`: the page closes, and they're asked again the next time they join. |

A page that a player opens with its command never freezes or kicks them.

> [!WARNING]
> A player whose Workshop addon didn't load only sees a mouse pointer. The chat tells them to type `!agree`, but not everyone reads it. Try your setup with `Kick` off first. Turn `Freeze` and `Kick` off for a few days when you add the Workshop addon or change it too, until Steam has updated it for everyone.

For rules that everyone has to agree to once:

```json
{
  "File": "rules.md",
  "Commands": [ "rules" ],
  "ShowOnJoin": "once",
  "RequireAgree": true,
  "Width": "normal",
  "Banner": ""
}
```

Who agreed is saved in `/csgo/addons/counterstrikesharp/plugins/MOTDManager/data/agreed.txt`.
