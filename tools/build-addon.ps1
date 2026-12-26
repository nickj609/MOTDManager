# Builds the Workshop addon that shows MOTDManager's pages in the game, with your own banners.
# Creates the addon in CS2's csgo_addons folders, copies the files from the addon folder beside this one and compiles them.
# Safe to run again, and safe on an addon of your own: it only replaces the files below. Publishing stays manual, in Workshop Tools.
#
#   .\build-addon.ps1
#   .\build-addon.ps1 -AddonName my_addon -BannerFolder "$env:USERPROFILE\Pictures\banners"
#   .\build-addon.ps1 -Layout my_motd       Another file name, so it doesn't clash with someone else's addon on the same server
#   .\build-addon.ps1 -CopyTo C:\some\csgo_addons\my_addon      Only copies the files there, for a build script of your own, and
#                                           returns what to compile (SourceFiles) and what the css brings along (ImageFiles)

[CmdletBinding()]
param(
    [ValidatePattern('^[A-Za-z0-9_]+$')]
    [string]$AddonName = "motd_addon",
    # The Layout setting in MOTDManager.json must be the same
    [string]$Layout = "motd",
    # Your own banners, <name>.png, 1624 x 290. addon\banners when left out
    [string]$BannerFolder,
    [string]$CS2Path,
    [string]$CopyTo
)

$ErrorActionPreference = "Stop"
$addonDir = Join-Path (Split-Path -Parent $PSScriptRoot) "addon"
$utf8 = New-Object Text.UTF8Encoding($false)

function Stop-WithError {
    param([string]$Message)
    Write-Host "[ERROR] $Message" -ForegroundColor Red
    exit 1
}

function Find-CS2 {
    $steam = (Get-ItemProperty "HKCU:\Software\Valve\Steam" -ErrorAction SilentlyContinue).SteamPath
    if (-not $steam) { return $null }

    $libraries = @($steam)
    $vdf = Join-Path $steam "steamapps\libraryfolders.vdf"
    if (Test-Path $vdf) {
        foreach ($match in (Select-String -Path $vdf -Pattern '"path"\s+"([^"]+)"')) {
            $libraries += $match.Matches[0].Groups[1].Value -replace '\\\\', '\'
        }
    }

    foreach ($library in $libraries) {
        $candidate = Join-Path $library "steamapps\common\Counter-Strike Global Offensive"
        if (Test-Path (Join-Path $candidate "game\bin\win64\resourcecompiler.exe")) { return $candidate }
    }
    return $null
}

# Width and height from a PNG's header, or nothing when it isn't a PNG
function Get-PngSize([string]$Path) {
    $header = New-Object byte[] 24
    $stream = [IO.File]::OpenRead($Path)
    try { $read = $stream.Read($header, 0, 24) } finally { $stream.Dispose() }
    if ($read -lt 24 -or [BitConverter]::ToString($header, 0, 8) -ne "89-50-4E-47-0D-0A-1A-0A") { return $null }
    $width = ([int]$header[16] -shl 24) + ([int]$header[17] -shl 16) + ([int]$header[18] -shl 8) + $header[19]
    $height = ([int]$header[20] -shl 24) + ([int]$header[21] -shl 16) + ([int]$header[22] -shl 8) + $header[23]
    return @($width, $height)
}

# Copies the layout, the css and the pictures into an addon's content folder, and returns their paths there
function Copy-AddonFiles([string]$Target) {
    $layoutFile = "panorama/layout/custom_game/$Layout.xml"
    $styleFile = "panorama/styles/custom_game/$Layout.css"
    $imageFolder = "panorama/images/custom_game/$Layout"
    foreach ($folder in "panorama/layout/custom_game", "panorama/styles/custom_game", $imageFolder) {
        New-Item -ItemType Directory -Force -Path (Join-Path $Target $folder) | Out-Null
    }

    $imageFiles = @()
    foreach ($picture in Get-ChildItem -LiteralPath (Join-Path $addonDir "images") -Filter "*.png") {
        Copy-Item -LiteralPath $picture.FullName -Destination (Join-Path $Target "$imageFolder/$($picture.Name)") -Force
        $imageFiles += "$imageFolder/$($picture.Name)"
    }

    # A page's Banner setting is a name here: a css class for each picture
    $names = @("default")
    foreach ($picture in $banners) {
        $name = $picture.BaseName.ToLowerInvariant()
        Copy-Item -LiteralPath $picture.FullName -Destination (Join-Path $Target "$imageFolder/banner_$name.png") -Force
        $imageFiles += "$imageFolder/banner_$name.png"
        $names += $name
    }
    $bannerCss = @($names | ForEach-Object { ".banner-$_ .motd-banner { visibility: visible; background-image: url(`"file://{images}/custom_game/$Layout/banner_$_.png`"); }" }) -join "`r`n"

    # The files say motd. Another layout name goes in their paths, not in their classes and ids, which the plugin uses
    $xml = [IO.File]::ReadAllText((Join-Path $addonDir "motd.xml")).Replace("custom_game/motd.vcss_c", "custom_game/$Layout.vcss_c")
    $css = [IO.File]::ReadAllText((Join-Path $addonDir "motd.css")).Replace("custom_game/motd/", "custom_game/$Layout/")
    [IO.File]::WriteAllText((Join-Path $Target $layoutFile), $xml, $utf8)
    [IO.File]::WriteAllText((Join-Path $Target $styleFile), "$css`r`n$bannerCss`r`n", $utf8)

    Write-Host "  Added the pages ($Layout), with the banner(s): $($names -join ', ')"
    return [pscustomobject]@{ SourceFiles = @($layoutFile, $styleFile); ImageFiles = $imageFiles }
}

# Check the settings and pictures before anything is written
if ($Layout -cnotmatch '^[a-z0-9_-]+$') { Stop-WithError "-Layout can only have a-z, 0-9, _ and -." }
foreach ($file in "motd.xml", "motd.css", "images\banner_default.png") {
    if (-not (Test-Path -LiteralPath (Join-Path $addonDir $file))) { Stop-WithError "$file not found in $addonDir. Keep the addon and tools folders side by side." }
}
if (-not $BannerFolder) { $BannerFolder = Join-Path $addonDir "banners" }
elseif (-not (Test-Path -LiteralPath $BannerFolder -PathType Container)) { Stop-WithError "No banner folder at $BannerFolder." }
$banners = @(Get-ChildItem -LiteralPath $BannerFolder -Filter "*.png" -ErrorAction SilentlyContinue)
foreach ($picture in $banners) {
    if ($picture.BaseName -notmatch '^[A-Za-z0-9_-]+$' -or $picture.BaseName -eq "default") { Stop-WithError "Rename the banner $($picture.Name): only a-z, 0-9, _ and -, and not default." }
    $size = Get-PngSize $picture.FullName
    if (-not $size) { Stop-WithError "$($picture.Name) isn't a PNG picture. Save it as one: renaming the file isn't enough." }
    if ([Math]::Abs($size[0] * 290 / (1624 * [Math]::Max($size[1], 1)) - 1) -gt 0.01) {
        Write-Host "[WARNING] $($picture.Name) is $($size[0]) x $($size[1]), so it will look stretched. Make it 1624 x 290, or the same shape." -ForegroundColor Yellow
    }
}

if ($CopyTo) {
    # .NET has its own current folder, so a relative path needs PowerShell's
    return Copy-AddonFiles $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($CopyTo)
}

if (-not $CS2Path) { $CS2Path = Find-CS2 }
if (-not $CS2Path) { Stop-WithError "CS2 not found. Pass -CS2Path, and tick Counter-Strike 2 Workshop Tools under CS2 > Properties > DLC in Steam." }
$compiler = Join-Path $CS2Path "game\bin\win64\resourcecompiler.exe"
if (-not (Test-Path $compiler)) { Stop-WithError "resourcecompiler.exe not found. Tick Counter-Strike 2 Workshop Tools under CS2 > Properties > DLC in Steam." }
if (Get-Process cs2 -ErrorAction SilentlyContinue) { Stop-WithError "CS2 or Workshop Tools is running. Close it and run this again." }

$CS2Path = (Resolve-Path -LiteralPath $CS2Path).ProviderPath
$contentDir = Join-Path $CS2Path "content\csgo_addons\$AddonName"
$gameDir = Join-Path $CS2Path "game\csgo_addons\$AddonName"
Write-Host "Addon: $contentDir" -ForegroundColor Cyan

# Create the addon, the same two folders Workshop Tools' Create New Addon makes
New-Item -ItemType Directory -Force -Path $contentDir, $gameDir | Out-Null
$addonInfo = Join-Path $gameDir "addoninfo.txt"
if (-not (Test-Path $addonInfo) -or (Select-String -LiteralPath $addonInfo -Pattern '"IsTemplate"' -Quiet)) {
    # An addon marked IsTemplate is hidden from Workshop Tools' addon list
    Set-Content -LiteralPath $addonInfo -Value "`"AddonInfo`"`r`n{`r`n}" -Encoding Ascii
}

$files = Copy-AddonFiles $contentDir

# Compile, then check each compiled file was really written: the compiler's exit code alone isn't trusted.
# The compiler only takes a PNG through a file:// reference in css, and builds it along with that stylesheet.
Write-Host "Compiling..." -ForegroundColor Cyan
$started = (Get-Date).AddSeconds(-2)
$fileList = [IO.Path]::GetTempFileName()
try {
    $files.SourceFiles | ForEach-Object { (Join-Path $contentDir $_) -replace '/', '\' } | Set-Content -LiteralPath $fileList -Encoding Ascii
    $ErrorActionPreference = "Continue"
    $output = & $compiler -nop4 -f -filelist $fileList 2>&1
    $exitCode = $LASTEXITCODE
    $ErrorActionPreference = "Stop"
}
finally {
    Remove-Item -LiteralPath $fileList -ErrorAction SilentlyContinue
}

$missing = @()
foreach ($file in ($files.SourceFiles + $files.ImageFiles)) {
    $compiledName = (($file -replace '\.xml$', '.vxml_c') -replace '\.css$', '.vcss_c') -replace '\.png$', '_png.vtex_c'
    $compiled = Get-Item -LiteralPath (Join-Path $gameDir $compiledName) -ErrorAction SilentlyContinue
    if (-not $compiled -or $compiled.LastWriteTime -lt $started) { $missing += $compiledName }
}
if ($missing.Count -gt 0 -or $exitCode -ne 0) {
    $output | Select-Object -Last 30 | ForEach-Object { Write-Host "  $_" }
    Stop-WithError "Compile failed (exit code $exitCode). Not written: $($missing -join ', ')"
}

Write-Host "[OK] Addon '$AddonName' is built: $($files.SourceFiles.Count) files and $($files.ImageFiles.Count) pictures compiled to $gameDir" -ForegroundColor Green
Write-Host ""
Write-Host "Next, publish it by hand:" -ForegroundColor Cyan
Write-Host "  1. In Steam, launch CS2 with Launch Counter-Strike 2 Workshop Tools and open '$AddonName'."
Write-Host "  2. Use the tools' Workshop upload, then set visibility to Unlisted on the item's Steam page."
Write-Host "  3. Add the ID from the item's URL to mm_extra_addons in game\csgo\cfg\multiaddonmanager\multiaddonmanager.cfg."
Write-Host "  4. In configs\plugins\MOTDManager\MOTDManager.json, set `"Layout`": `"$Layout`", and a page's `"Banner`" to one of: default$(-join @($banners | ForEach-Object { ', ' + $_.BaseName.ToLowerInvariant() }))."
Write-Host "  5. Restart the server. Players get the addon when they join again."
