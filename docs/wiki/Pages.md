Each page is a `.md` file next to `MOTDManager.json`, in `/csgo/addons/counterstrikesharp/configs/plugins/MOTDManager/`. Open it in any text editor. If your text has letters like é or д, save it as UTF-8.

The files are read again at every map start. To see a change now, run `css_motd_reload`.

# What you can write

| Line | Looks like |
| ---- | ---------- |
| `# My server` | The title (the first one). Leave it out for none, like with a banner that has your name |
| A plain line right after the title | A smaller line under it, like "Play fair and have fun" |
| `## Rules` | A heading |
| `1. No spam` | A numbered rule |
| `- No spam` | A bullet |
| `> Have fun` | A highlighted note |
| `! No second chances` | A red warning. Another one right under it is a smaller second line |
| `` - `!rtv` New map `` | A command, two in a row |
| `---` | A divider |
| `<!-- a comment -->` | Nothing: a note to yourself |

An empty line between two plain lines leaves some space.

# An example
```markdown
<!-- Only you see this line -->
# Welcome
Glad you're here

## :star: New this week
A **new map** every Friday at **20:00**.

## :shield: Rules
1. No cheats or scripts
2. Respect everyone
3. No mic or chat spam

! Breaking the rules can get you kicked or banned.
! Admins have the final say.

## :command: Commands
- `!rules` Server rules
- `!rtv` New map

## :clock: Timer commands [Surf, Bhop]
- `!r` Restart
- `!top` Best times

---
> Have fun!
```

# Icons
A heading or warning can start with an icon, like `## :clock: Timer commands`:

`warning`, `shield`, `command`, `clock`, `star`, `info`, `chat`, `people`, `trophy`, `flag`

A warning without one gets the `warning` icon. To use other pictures for these names, see [Workshop Addon](https://github.com/nickj609/MOTDManager/wiki/Workshop-Addon#change-the-icons).

# Highlights
`**text**` is in the accent color, up to twice in a line. Keep those lines short: they don't wrap as neatly.

# Sections for some game modes
End a heading with modes in brackets, like `## Timer commands [Surf, Bhop]`. It and everything under it, up to the next heading, only show in those modes. See [Game Modes](https://github.com/nickj609/MOTDManager/wiki/Game-Modes).

# Limits
- **40 lines** in one mode. The rest isn't shown, and the log says so. Longer pages scroll, but short ones get read.
- **No links, HTML or pictures in the text.** The game doesn't allow them there. A banner at the top is possible: see [Workshop Addon](https://github.com/nickj609/MOTDManager/wiki/Workshop-Addon#add-your-banner).
- **One text for every language.** It's shown as you wrote it.

# When the text changes
Pages with `ShowOnJoin` set to `once` open again for everyone after you change their text. The title, the line under it, comments and sections for some modes don't count, so you can change those without asking everyone again.
