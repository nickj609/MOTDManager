MOTDManager's chat and console commands.

| Command                | Who can use it | Description |
| ---------------------- | -------------- | ----------- |
| `!motd`, `!rules`      | Everyone       | Opens the page. Typing it again closes it. Each page's `Commands` sets these. |
| `!agree`               | Everyone       | Agrees to the open page and closes it, like clicking its button. |
| `css_motd_reload`      | Admins with `@css/root`, and the server console | Reads the `.md` files again. Admins can also type `!motd_reload`. Changed settings need `css_plugins reload MOTDManager` instead. |
| `css_motd_mode <name>` | The server console and cfgs | Sets the game mode, on servers without GameModeManager. Without a name, there's no mode. See [Game Modes](https://github.com/nickj609/MOTDManager/wiki/Game-Modes). |
