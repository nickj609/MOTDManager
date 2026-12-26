The game only draws files that players have, so the pages' look is in a Workshop addon that players download when they join. This guide makes your own version of it, with your banner, colors or icons. You don't need any experience with it: you edit a picture or a text file, run a script and upload the result.

**Do you need your own?** Not for your text, the six accent colors, the page's width or the `default` banner: those are settings, and work with the ready-made addon. You do for your own banner, other colors, sizes or icons.

| You use | Workshop item in `mm_extra_addons` |
| ------- | ---------------------------------- |
| MOTDManager alone, with the default look | `3863923166` |
| MOTDManager with GameModeManager, with the default look | Nothing to add: GameModeManager's item, `3831211166`, has the pages |
| Your own look | Your own item, from this guide |

# What you need
- A Windows PC with Counter-Strike 2 in Steam, on an account that can use the Steam Workshop.
- **CS2's Workshop Tools**, free: in your Steam library, right-click Counter-Strike 2, then **Properties > DLC**, and tick **Counter-Strike 2 Workshop Tools**. It's a big download.
- **The addon kit**: `MOTDManager-addon-kit_v<version>.zip` from the [latest release](https://github.com/nickj609/MOTDManager/releases/latest). Extract it to a folder of its own. A copy of [the repository](https://github.com/nickj609/MOTDManager) works too.

In the kit:

| File | What it is |
| ---- | ---------- |
| `addon/banners/` | Put your own banners here |
| `addon/motd.css` | Colors and sizes |
| `addon/images/` | The icons and the default banner |
| `addon/motd.xml` | The page's parts. Leave it as it is |
| `tools/build-addon.ps1` | The script that builds the addon |

# 1. Change the look
Do only the parts you want.

## Add your banner
1. Make a picture of **1624 x 290 pixels** and save it as a **PNG**. Other sizes get stretched, and a `.jpg` renamed to `.png` doesn't work.
2. Name it with small letters, numbers, `_` and `-` only, like `my_server.png`. The name `default` is taken.
3. Put it in `addon/banners`.

The name, without `.png`, is what you put in a page's `Banner` setting later. You can add more than one, for different pages. In the game a banner is about half this size or smaller, so use big letters.

## Change the colors and sizes
Open `addon/motd.css` in a text editor. It looks like a website's CSS, but it's the game's own version (Panorama), so not everything from the web works. Good places to start:

| What | Where |
| ---- | ----- |
| The accent color | Replace every `#f5a623`. The dark shades of it are `#38260b` (behind rule numbers) and `#1b1409` (behind notes). Keep `Accent` on `orange` in the settings |
| The background | `background-color` in `.motd-root` |
| The page's width | `width` in `.motd-root` (normal) and `.is-wide` |
| The text's size and color | `font-size` and `color` in `.motd-text`, and in `.motd-part, .motd-hot` for lines with highlights |
| The title | `.motd-title`, and `.motd-sub` for the line under it |
| How tall a page gets before it scrolls | `max-height` in `.motd-body`, and in `.has-banner .motd-body` with a banner |
| The button | `.motd-ok`, and `.motd-ok:hover` with the mouse on it |

Change a little, build, and look at it in the game. Keep the names (like `.motd-root`) as they are: the plugin uses them.

## Change the icons
The icons are white PNGs of 64 x 64 pixels in `addon/images`, and `motd.css` colors them. Replace one with your own white picture **under the same name**, like `trophy.png`. New names don't work: the plugin only knows these ten.

## What isn't possible
The pages are a `custom_hud_layout`, and the game is strict about those:

- Only four kinds of parts: `Panel`, `Label`, `Image` and `Button`. With anything else in `motd.xml`, the game doesn't show the page at all.
- No HTML, JavaScript, web pages or videos.
- No pictures from a link. Everything players see, except the text, has to be inside the addon. So a new banner always means building and uploading again.

# 2. Build it
Close CS2 and the Workshop Tools first. In the kit's folder, right-click an empty spot, choose **Open in Terminal**, and run:

```powershell
powershell -ExecutionPolicy Bypass -File tools\build-addon.ps1 -AddonName my_motd -Layout my_motd
```

It finds CS2 by itself, makes the addon and ends with `[OK]`. You can run it again after every change.

| Option | What it does |
| ------ | ------------ |
| `-AddonName` | The addon's name in the Workshop Tools: letters, numbers and `_`. `motd_addon` when you leave it out |
| `-Layout` | The page's file name in the addon: `a-z`, `0-9`, `_` and `-`. `motd` when you leave it out. The `Layout` setting on your server has to be the same |
| `-BannerFolder` | Another folder with your banners, instead of `addon/banners` |
| `-CS2Path` | CS2's folder (`Counter-Strike Global Offensive`), when the script doesn't find it |
| `-CopyTo` | Only copies the files into an addon's content folder, without building. For people with a build script of their own |

> [!TIP]
> Give your addon its own `-Layout` name, like here. Then it never clashes with another addon that has the pages.

# 3. Upload it
Use one of these:

- **CS2's Workshop Tools:** in Steam, press **Play** and choose **Launch Counter-Strike 2 Workshop Tools**. Pick your addon (`my_motd`) in the list, open it, and use the tools' Workshop upload to make a new item.
- **[CS2 Workshop Manager](https://developer.valvesoftware.com/wiki/CS2_Workshop_Manager):** a free program by the community that uploads an addon without opening the tools. Steam has to be running, on the account that owns the item.

Give it a title and a preview picture. Then open the item's page on Steam and set its visibility to **Public** or **Unlisted**. With Unlisted, only people with the link find it, and your server can still use it. With Hidden or Friends-only, players can't download it.

The **item ID** is the number at the end of the page's address: `https://steamcommunity.com/sharedfiles/filedetails/?id=`**`1234567890`**.

For a later change, build again and **update the same item**. The ID stays the same, so nothing changes on your server.

# 4. Put it on your server
1. In `/csgo/cfg/multiaddonmanager/multiaddonmanager.cfg`, add your item's ID. IDs you already have there stay, separated by commas. Take `3863923166` out if it's there:
   ```
   mm_extra_addons "1234567890"
   ```
2. In `/csgo/addons/counterstrikesharp/configs/plugins/MOTDManager/MOTDManager.json`, set `Layout` to your `-Layout` name, and `Banner` to your banner's name on each page that gets it. These are the lines to change, not the whole file:
   ```
   "Layout": "my_motd",
   "Banner": "my_server"
   ```
3. Restart the server.
4. Join it again and type `!motd`.

Players get the new version when they rejoin. If Steam hasn't updated the item for them yet, restarting CS2 or Steam does it.

# With GameModeManager's addon
[GameModeManager](https://github.com/nickj609/GameModeManager) adds its own Workshop item, `3831211166`, to MultiAddonManager by itself. It has the menus and also these pages, with the `motd` layout and the `default` banner.

**With the default look**, use it as it is: keep `Layout` on `motd` and add nothing to `mm_extra_addons`.

**With your own look**, use both:

1. Build yours with another `-Layout` name, like `-Layout my_motd`. Not `motd`: two addons with the same file replace each other, and you can't be sure which one players see.
2. Upload it and add its ID to `mm_extra_addons`. GameModeManager keeps adding its own item for the menus.
3. Set `"Layout": "my_motd"` in `MOTDManager.json` and restart the server.

# After an update of MOTDManager
When a release's notes say the addon changed, download the new kit, copy your banners and changes into it, build, and update your item. Otherwise your addon keeps working as it is.

# Troubleshooting

| What you see | Why, and what to do |
| ------------ | ------------------- |
| Only a mouse pointer, no page | The addon didn't load for you. Type `!agree` to close the page, then go through the list below |
| Steam says "Access Denied" when you upload | Steam is still checking the last upload: the item's page says it's awaiting analysis. Wait until that's gone and upload again. If it isn't, check that you're signed in to the account that owns the item |
| Still the old look, or only a mouse pointer after an update | Steam hasn't replaced the old addon yet. It can't while CS2 is running: close CS2, exit Steam and start it again. If that isn't enough, open `steam://open/console` with Win + R, and type `workshop_download_item 730 <your item's ID>` with CS2 closed |
| The page shows, but without your banner | `Banner` isn't the picture's name without `.png`, or you added the picture after building. Build and upload again |
| The banner is stretched | It isn't 1624 x 290 |
| The script says CS2 wasn't found | Tick the Workshop Tools under **Properties > DLC** in Steam, or pass `-CS2Path` |
| The script says CS2 or Workshop Tools is running | Close both and run it again |
| The script says compile failed | Usually a mistake in `motd.css`, like a missing `;` or `}`. The lines above the error say where. Start again from the kit's file if you're stuck |

**Only a mouse pointer?** Check these:

1. MultiAddonManager is loaded: `meta list` in the server console shows it.
2. The ID in `mm_extra_addons` is right, and you restarted the server after changing it.
3. The item is Public or Unlisted.
4. `Layout` in `MOTDManager.json` is the same as the `-Layout` you built with, or `motd` for the ready-made addon and GameModeManager's.
5. You changed `motd.xml`? Go back to the kit's file and build again.
6. Leave the server, restart CS2 and join again.

Still stuck? See the [FAQ](https://github.com/nickj609/MOTDManager/wiki/FAQ-(Frequently-Asked-Questions)) or [create a new issue](https://github.com/nickj609/MOTDManager/issues/new/choose).
