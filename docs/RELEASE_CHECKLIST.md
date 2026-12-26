# Release checklist

Merging to `main` publishes a release when the version is new, so go through this first.

## Before the first release
- [ ] The ready-made Workshop item is uploaded and set to Public or Unlisted, and its ID is in `README.md` and `docs/wiki` where they say `WORKSHOP_ID`. The release workflow stops until it is.
- [ ] The repository's wiki has a first page, made by hand on GitHub. The workflow can't push to a wiki that has none.
- [ ] Private vulnerability reporting is on (Settings > Security), for the link in `SECURITY.md`.
- [ ] `main` is protected (Settings > Rules > Rulesets): no deleting, no force-pushes, and changes only through a pull request with a passing `build` check.

## Before merging
- [ ] Set the new version in `src/MOTDManager/Plugin.cs` (`ModuleVersion`). Versions follow [SemVer](https://semver.org): a patch for fixes, a minor version for new features, a major one for removed or changed settings.
- [ ] The pull request's checks pass.
- [ ] If anything in `addon` changed: the Workshop item is built with `tools/build-addon.ps1` and uploaded, you've seen it on a PC that isn't using your local build, and the pull request's **Upgrade notes** say that people with their own addon have to build it again. GameModeManager's addon has these files too, so build and upload that one as well.
- [ ] Tested on a server without GameModeManager: `!motd`, `!rules`, `!agree`, a page that opens on joining, `RequireAgree` with `Freeze` and `Kick`, `css_motd_mode`, `css_motd_reload`, a map change and `css_plugins reload MOTDManager`.
- [ ] Tested with GameModeManager: a section for one mode, the chat line, and the pages' rows in `!game`.
- [ ] If `addon/motd.css` changed: `addon/mockups/scenes.html` matches it, and `tools/render-visuals.ps1` has drawn the README's pictures again.
- [ ] If `docs/wiki` changed, it reads correctly. It replaces the wiki, and a page removed there is removed from the wiki too.
- [ ] The pull request description is ready, because it becomes the release notes. Anything a server owner must do beyond copying the files in goes under **Upgrade notes**.

## After merging
- [ ] The release and its two zips are on GitHub.
- [ ] Paste the Discord post from the Actions run's summary into the channel.
- [ ] Close the issues it fixes.
