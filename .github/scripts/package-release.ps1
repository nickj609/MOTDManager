# Builds MOTDManager and packs the release's two zips:
#   MOTDManager_v<version>.zip            the plugin, with addons/ at its root like in game/csgo
#   MOTDManager-addon-kit_v<version>.zip  what you need to build your own Workshop addon: addon/, tools/ and the guide
# LICENSE and THIRD-PARTY-NOTICES.txt go in both, and in the plugin's folder.
# Used by .github/workflows/release.yml and by a server repo's test build, so a test build is the same package as a release.
# Prints both paths, the plugin zip's as its last line. Runs on Windows PowerShell 5.1 and PowerShell 7.

param(
    [string]$OutDir = (Join-Path $PSScriptRoot "..\..\bin\package"),
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"
$repo = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path

$pluginCs = Get-Content (Join-Path $repo "src\MOTDManager\Plugin.cs") -Raw
$version = [regex]::Match($pluginCs, 'ModuleVersion => "([^"]+)"').Groups[1].Value
if (-not $version) { throw "No ModuleVersion found in src\MOTDManager\Plugin.cs" }
$licenses = @((Join-Path $repo "LICENSE"), (Join-Path $repo "THIRD-PARTY-NOTICES.txt"))

# A clean Public folder: files of earlier builds must not end up in the package
$public = Join-Path $repo "bin\$Configuration\net10.0\Public"
if (Test-Path $public) { Remove-Item $public -Recurse -Force }

& dotnet build (Join-Path $repo "MOTDManager.sln") -c $Configuration --nologo -v quiet | Out-Host
if ($LASTEXITCODE -ne 0) { throw "dotnet build failed" }

# Only the plugin's own DLL: CounterStrikeSharp's and GameModeManager's API come from the server, and a copy beside the plugin
# breaks them. A library added on purpose needs its license in THIRD-PARTY-NOTICES.txt, and its name here
$pluginDir = Join-Path $public "addons\counterstrikesharp\plugins\MOTDManager"
if (-not (Test-Path (Join-Path $pluginDir "MOTDManager.dll"))) { throw "MOTDManager.dll is missing from the build output" }
$extra = @(Get-ChildItem $public -Recurse -Filter *.dll | Where-Object { $_.Name -ne "MOTDManager.dll" } | ForEach-Object { $_.Name })
if ($extra.Count -gt 0) { throw "The build output has DLLs that don't belong in the zip: $($extra -join ', ')" }

New-Item -ItemType Directory -Force -Path $OutDir | Out-Null
$OutDir = (Resolve-Path $OutDir).Path
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

# Files: the path in the zip -> the file. Entries use forward slashes, so Linux unzips them into folders too
function New-Zip([string]$Path, [System.Collections.IDictionary]$Files) {
    if (Test-Path $Path) { Remove-Item $Path -Force }
    $zip = [System.IO.Compression.ZipFile]::Open($Path, [System.IO.Compression.ZipArchiveMode]::Create)
    try {
        foreach ($entry in $Files.Keys) {
            [void][System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $Files[$entry], $entry)
        }
    }
    finally { $zip.Dispose() }
}

function Add-Folder([System.Collections.IDictionary]$Files, [string]$Root, [string]$Folder) {
    $rootPath = (Resolve-Path $Root).Path.TrimEnd('\', '/')
    foreach ($item in Get-ChildItem (Join-Path $rootPath $Folder) -Recurse -File | Sort-Object FullName) {
        $Files[$item.FullName.Substring($rootPath.Length + 1).Replace('\', '/')] = $item.FullName
    }
}

# The plugin
$plugin = [ordered]@{}
Add-Folder $plugin $public "addons"
foreach ($license in $licenses) {
    # At the root, where whoever unzips it sees them, and with the plugin, so a server keeps them
    $name = Split-Path $license -Leaf
    $plugin[$name] = $license
    $plugin["addons/counterstrikesharp/plugins/MOTDManager/$name"] = $license
}
$pluginZip = Join-Path $OutDir "MOTDManager_v$version.zip"
New-Zip $pluginZip $plugin

# The addon kit. Banners in addon/banners are someone's own: never in it
$kit = [ordered]@{}
Add-Folder $kit $repo "addon"
foreach ($entry in @($kit.Keys)) {
    if ($entry -like "addon/mockups/*") { $kit.Remove($entry); continue }
    if ($entry -like "addon/banners/*" -and $entry -notin "addon/banners/.gitkeep", "addon/banners/README.md") { $kit.Remove($entry) }
}
foreach ($file in "tools/build-addon.ps1", "docs/wiki/Workshop-Addon.md", "LICENSE", "THIRD-PARTY-NOTICES.txt") {
    $kit[$file] = (Resolve-Path (Join-Path $repo $file)).Path
}
$kitZip = Join-Path $OutDir "MOTDManager-addon-kit_v$version.zip"
New-Zip $kitZip $kit

Write-Output $kitZip
Write-Output $pluginZip
