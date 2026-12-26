### Players only see a mouse pointer
The Workshop addon didn't load for them. `!agree` closes the page. See [Troubleshooting](https://github.com/nickj609/MOTDManager/wiki/Workshop-Addon#troubleshooting).

### Do players have to install something?
No. The game downloads the Workshop addon when they join.

### Do I need GameModeManager?
No. MOTDManager works alone. With GameModeManager, sections for some modes follow the current mode by themselves, and `!game` lists your pages.

### How do I add a page?
Add another block to `Pages` in `MOTDManager.json`, with its own `File` and `Commands`, and run `css_plugins reload MOTDManager`. It makes the file for you to fill in.

### How do I turn a page off?
Take its block out of `Pages`. To keep the command but not show it on joining, set `ShowOnJoin` to `never`.

### I changed the text and nothing happens
Run `css_motd_reload`, or wait for the next map. For a change in `MOTDManager.json`, run `css_plugins reload MOTDManager`.

### How do I ask everyone to agree again?
Change the page's text. Or stop the server, delete `/csgo/addons/counterstrikesharp/plugins/MOTDManager/data/agreed.txt` and start it again. That asks everyone about every page.

### The page doesn't open when I join
Pick a team first. With `ShowOnJoin` set to `once`, it doesn't open again after you've closed it. With `always`, it opens when you connect, not on every map.

### Can a page have links, pictures or a website?
No, the game doesn't allow them. You can have one banner at the top, built into [your own Workshop addon](https://github.com/nickj609/MOTDManager/wiki/Workshop-Addon).

### Can I have my text in several languages?
Not per player. The buttons and chat messages are translated, and your pages are shown as you wrote them. You can make a page for each language with its own command, like `!rules` and `!regeln`.

### Can I change the colors?
Six come with it: see `Accent` in [Configuration](https://github.com/nickj609/MOTDManager/wiki/Configuration#settings). For any other color, build [your own Workshop addon](https://github.com/nickj609/MOTDManager/wiki/Workshop-Addon#change-the-colors-and-sizes).

### Players can move although `Freeze` is on
It only counts for pages with `RequireAgree`, when they open on joining. A page opened with a command never holds anyone.
