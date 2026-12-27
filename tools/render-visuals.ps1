# Draws the README's pictures of the pages, and the Workshop page's main picture and screenshots, from addon\mockups with Microsoft
# Edge. They're drawings, not screenshots: after changing addon/motd.css, change the mockup too and run this again. Nothing is
# committed or uploaded.
#
#   .\render-visuals.ps1

[CmdletBinding()]
param(
    [string]$WorkshopDir, # ..\docs\workshop-addon-motd, beside the repository, when left out
    [string]$ReadmeDir,   # docs\images when left out
    [string]$Edge = "${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe"
)

$ErrorActionPreference = "Stop"
if (-not $WorkshopDir) { $WorkshopDir = Join-Path $PSScriptRoot "..\..\docs\workshop-addon-motd" }
if (-not $ReadmeDir) { $ReadmeDir = Join-Path $PSScriptRoot "..\docs\images" }
if (-not (Test-Path $Edge)) { throw "Microsoft Edge not found: $Edge" }
$mockups = "file:///" + ((Join-Path (Split-Path -Parent $PSScriptRoot) "addon\mockups") -replace '\\', '/')

# Each picture: the page and scene, its size, then where it goes
$pictures = @(
    @("scenes.html#motd", "1000,931", $ReadmeDir, "motd.png"),
    @("scenes.html#rules", "1000,745", $ReadmeDir, "rules.png"),
    @("thumbnail.html", "1280,720", $WorkshopDir, "thumbnail.png"),
    @("thumbnail.html#motd", "1280,720", $WorkshopDir, "screenshots\1_motd.png"),
    @("thumbnail.html#rules", "1280,720", $WorkshopDir, "screenshots\2_rules.png")
)

$work = Join-Path ([IO.Path]::GetTempPath()) ("motd-render-" + [guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Force -Path $work, $ReadmeDir, (Join-Path $WorkshopDir "screenshots") | Out-Null
try {
    foreach ($picture in $pictures) {
        $output = Join-Path $work "out.png"
        Remove-Item -LiteralPath $output -ErrorAction SilentlyContinue
        $process = Start-Process -FilePath $Edge -PassThru -Wait -WindowStyle Hidden -ArgumentList "--headless=new", "--disable-gpu", "--hide-scrollbars", "--allow-file-access-from-files", "--user-data-dir=`"$work\edge`"", "--window-size=$($picture[1])", "--virtual-time-budget=4000", "--screenshot=`"$output`"", "`"$mockups/$($picture[0])`""
        if (-not (Test-Path $output)) { throw "Edge didn't draw $($picture[0]) (exit code $($process.ExitCode))" }
        Copy-Item -LiteralPath $output -Destination (Join-Path $picture[2] $picture[3]) -Force
        Write-Host "  $($picture[3])"
    }
}
finally { Remove-Item -LiteralPath $work -Recurse -Force -ErrorAction SilentlyContinue }
Write-Host "[OK] $($pictures.Count) pictures drawn. Commit docs\images, and upload the changed ones on the Workshop page." -ForegroundColor Green
