# Writes the release notes:
#   [> [!IMPORTANT] when the config version changed]  ## Features / ## Bug Fixes / ## Misc  ## Installation  Wiki  Full Changelog
# The sections come from the merged pull request's description when it has "## " headings, else from the commit
# subjects since the previous release (feat: -> Features, fix: -> Bug Fixes, everything else -> Misc).
# Notes from the description get a ## Contributors section thanking anyone else whose commits it doesn't mention.
# Preview locally: .github\scripts\release-notes.ps1 -PreviousTag v1.0.0

param(
    [string]$Repo = "nickj609/MOTDManager",
    [string]$Sha = "HEAD",
    [string]$PreviousTag,
    [string]$OutFile,
    [string]$Owner = "nickj609"
)

$ErrorActionPreference = "Stop"
$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path

function Read-AtRef([string]$Ref, [string]$Path) {
    # A missing path is an answer, not an error: Windows PowerShell would stop on git's message under "Stop"
    $ErrorActionPreference = "Continue"
    $text = & git -C $repoRoot show "${Ref}:$Path" 2>$null
    if ($LASTEXITCODE -ne 0) { return "" }
    return ($text -join "`n")
}

function Read-PluginFile([string]$Ref, [string]$Name) {
    if (-not $Ref) { return "" }
    return Read-AtRef $Ref "src/MOTDManager/$Name"
}

# $null when gh isn't signed in or the request fails: the notes then fall back to local git
function Get-GitHubJson([string]$Endpoint) {
    $previous = [Console]::OutputEncoding
    [Console]::OutputEncoding = [System.Text.Encoding]::UTF8
    try {
        $text = & gh api $Endpoint 2>$null
        if ($LASTEXITCODE -ne 0 -or -not $text) { return $null }
        return (($text -join "`n") | ConvertFrom-Json)
    }
    catch { return $null }
    finally { [Console]::OutputEncoding = $previous }
}

function Get-ConfigVersion([string]$Text) {
    return [regex]::Match($Text, 'public (?:override )?int Version \{ get; set; \} = (\d+)').Groups[1].Value
}

# "feat: added x (#60)" -> "Added x (#60)"; someone else's commit -> "Added x (Thanks @them! #60)"
function Format-Subject([string]$Subject, [string]$Login) {
    $text = ($Subject -replace '^\s*[A-Za-z]+(\([^)]*\))?!?:\s*', '').Trim()
    if (-not $text) { return $null }
    $text = $text.Substring(0, 1).ToUpperInvariant() + $text.Substring(1)
    if ($Login -and $Login -ne $Owner -and $Login -notmatch '\[bot\]$') {
        $pr = [regex]::Match($text, '\s*\(#(\d+)\)\s*$')
        if ($pr.Success) { $text = $text.Substring(0, $pr.Index) + " (Thanks @$Login! #$($pr.Groups[1].Value))" }
        else { $text = "$text (Thanks @$Login!)" }
    }
    return "- $text"
}

$version = [regex]::Match((Read-PluginFile $Sha "Plugin.cs"), 'ModuleVersion => "([^"]+)"').Groups[1].Value
if (-not $version) { throw "No ModuleVersion in src/MOTDManager/Plugin.cs at $Sha" }

# The last published release. None: this is the first one, with every commit in it
if (-not $PreviousTag -and (Get-Command gh -ErrorAction SilentlyContinue)) {
    # gh's "release not found" is an answer: Windows PowerShell would stop on it under "Stop". Anything else is an error,
    # or a later release would be written up as the first one
    $ErrorActionPreference = "Continue"
    $answer = @(& gh release view --repo $Repo --json tagName --jq .tagName 2>&1 | ForEach-Object { "$_" })
    $failed = $LASTEXITCODE -ne 0
    $ErrorActionPreference = "Stop"
    $global:LASTEXITCODE = 0
    if (-not $failed) { $PreviousTag = $answer[0] }
    elseif (($answer -join " ") -notmatch 'release not found') { throw "Could not read the latest release; pass -PreviousTag. $($answer -join ' ')" }
}

# Sections: the pull request's description
$sections = ""
$prBody = ""
if (Get-Command gh -ErrorAction SilentlyContinue) {
    $pulls = Get-GitHubJson "repos/$Repo/commits/$(& git -C $repoRoot rev-parse $Sha)/pulls"
    if ($pulls -and @($pulls)[0].body) { $prBody = @($pulls)[0].body }
}
$prBody = [regex]::Replace($prBody, '(?s)<!--.*?-->', '').Replace("`r`n", "`n")
$prBody = [regex]::Replace($prBody, '(?ms)^## Installation\b.*\z', '').Trim()
if ($prBody -match '(?m)^## \S') {
    # Headings left empty from the pull request template don't go into the notes
    $sections = [regex]::Replace("$prBody`n", '(?m)^## [^\n]*\n\s*(?=^## |\z)', '').Trim()
}

# The commits since the previous release, as "login<tab>subject". Without gh the login is empty.
$commits = $null
$compare = $null
if (Get-Command gh -ErrorAction SilentlyContinue) {
    if ($PreviousTag) { $compare = Get-GitHubJson "repos/$Repo/compare/$PreviousTag...$(& git -C $repoRoot rev-parse $Sha)" }
    if ($compare) {
        $commits = @($compare.commits | Where-Object { @($_.parents).Count -eq 1 } |
            ForEach-Object { "$($_.author.login)`t$(($_.commit.message -split "`n")[0])" })
    }
}
$range = if ($PreviousTag) { "$PreviousTag..$Sha" } else { $Sha }
if (-not $commits) { $commits = & git -C $repoRoot log $range --no-merges --reverse --format="`t%s" }

# Notes from the description still thank everyone else whose commits are in the release, unless the description already does
if ($sections) {
    $thanks = @()
    foreach ($commit in @($commits)) {
        $parts = "$commit" -split "`t", 2
        if ($parts.Count -lt 2 -or -not $parts[0] -or $parts[0] -eq $Owner -or $parts[0] -match '\[bot\]$') { continue }
        if ($sections -match "@$([regex]::Escape($parts[0]))\b") { continue }
        $line = Format-Subject $parts[1] $parts[0]
        if ($line -and $thanks -notcontains $line) { $thanks += $line }
    }
    if ($thanks.Count -gt 0) { $sections = "$sections`n`n## Contributors`n$($thanks -join "`n")" }
    if ($PreviousTag -and -not $compare) { Write-Warning "Couldn't read the commits from GitHub, so contributors aren't credited" }
}

# Sections: otherwise the commit subjects
if (-not $sections) {

    $groups = [ordered]@{ "Features" = @(); "Bug Fixes" = @(); "Misc" = @() }
    $seen = New-Object 'System.Collections.Generic.HashSet[string]' ([StringComparer]::OrdinalIgnoreCase)
    foreach ($commit in @($commits)) {
        $parts = "$commit" -split "`t", 2
        if ($parts.Count -lt 2) { continue }
        $line = Format-Subject $parts[1] $parts[0]
        if (-not $line) { continue }

        # The same subject twice (two "refactoring" commits) is listed once, whatever its case, prefix or PR number
        $key = (($parts[1] -replace '^\s*[A-Za-z]+(\([^)]*\))?!?:\s*', '') -replace '\s*\(#\d+\)\s*$', '').Trim()
        if (-not $seen.Add($key)) { continue }
        $group = if ($parts[1] -match '^\s*feat') { "Features" } elseif ($parts[1] -match '^\s*fix') { "Bug Fixes" } else { "Misc" }
        $groups[$group] += $line
    }
    $sections = (@($groups.Keys | Where-Object { $groups[$_].Count -gt 0 } | ForEach-Object { "## $_`n$($groups[$_] -join "`n")" }) -join "`n`n")
}

# A changed config version gets a notice, unless the description already has one
$important = ""
$configNow = Get-ConfigVersion (Read-PluginFile $Sha "Config.cs")
$configBefore = Get-ConfigVersion (Read-PluginFile $PreviousTag "Config.cs")
if ($configNow -and $configBefore -and $configNow -ne $configBefore -and $sections -notmatch '\[!IMPORTANT\]') {
    $important = "> [!IMPORTANT]`n> - If moving from $PreviousTag or earlier, back up your ``MOTDManager.json`` configuration file and let the plugin generate the new version. Your pages' ``.md`` files stay as they are.`n>`n`n"
}

$changelog = if ($PreviousTag) { "https://github.com/$Repo/compare/$PreviousTag...v$version" } else { "https://github.com/$Repo/commits/v$version" }
$notes = @"
$important$sections

## Installation
1. Download ``MOTDManager_v$version.zip`` and copy its ``addons`` folder to ``/csgo/``.
2. Add the pages' Workshop addon to ``mm_extra_addons`` in MultiAddonManager's config. Do this with GameModeManager too: its own addon only has its menus.
3. Restart the server. The first start makes ``MOTDManager.json`` and the pages' text files next to it.

``MOTDManager-addon-kit_v$version.zip`` is only for making your own Workshop addon, with your own banner and colors: see [Workshop Addon](https://github.com/$Repo/wiki/Workshop-Addon). For everything else, see the [Wiki](https://github.com/$Repo/wiki).

**Full Changelog**: $changelog
"@
$notes = $notes.Replace("`r`n", "`n").Trim() + "`n"

if ($OutFile) { [System.IO.File]::WriteAllText($OutFile, $notes, (New-Object System.Text.UTF8Encoding($false))) }
else { Write-Output $notes }
