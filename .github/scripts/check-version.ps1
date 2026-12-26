# Fails when ModuleVersion in src/MOTDManager/Plugin.cs isn't a version, or is lower than the last release's.
# The last release is GitHub's latest one (gh, with GH_TOKEN), else the highest v* tag. Needs the tags: fetch-depth 0.
#   -Base v1.0.0    Compare with that tag instead
# Runs on Windows PowerShell 5.1 and PowerShell 7.

param([string]$Base)

$ErrorActionPreference = "Stop"
$repo = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path

# "1.1.0-beta.1" -> 1.1.0, for comparing
function ConvertTo-Version([string]$Text) {
    $core = ($Text.TrimStart('v') -split '[-+]', 2)[0]
    $parsed = $null
    if ([version]::TryParse($core, [ref]$parsed)) { return $parsed }
    return $null
}

$pluginCs = Get-Content (Join-Path $repo "src\MOTDManager\Plugin.cs") -Raw
$version = [regex]::Match($pluginCs, 'ModuleVersion => "([^"]+)"').Groups[1].Value
if (-not $version) { throw "No ModuleVersion found in src\MOTDManager\Plugin.cs" }
$now = ConvertTo-Version $version
if (-not $now) { throw "ModuleVersion $version isn't a version (major.minor.patch)" }

# A failing gh or git is an answer here (no release yet, say): Windows PowerShell would stop on its message under "Stop"
$ErrorActionPreference = "Continue"
if (-not $Base -and (Get-Command gh -ErrorAction SilentlyContinue)) {
    Push-Location $repo
    $Base = & gh release view --json tagName --jq .tagName 2>$null
    if ($LASTEXITCODE -ne 0) { $Base = $null }
    Pop-Location
}
if (-not $Base) {
    $Base = @(& git -C $repo tag --list "v*" 2>$null) | Where-Object { $_ -and (ConvertTo-Version $_) } |
        Sort-Object { ConvertTo-Version $_ } | Select-Object -Last 1
}
$global:LASTEXITCODE = 0
$ErrorActionPreference = "Stop"

if (-not $Base) {
    "ok: no earlier release to compare $version with"
    exit 0
}
$released = ConvertTo-Version $Base
if (-not $released) { throw "The last release, $Base, isn't a version" }
if ($now -lt $released) {
    "ModuleVersion $version is lower than the last release, $Base. Set a higher version in src/MOTDManager/Plugin.cs."
    exit 1
}
"ok: $version, the last release is $Base"
