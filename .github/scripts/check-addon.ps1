# Checks that the Workshop addon's files can be put together, without CS2: tools/build-addon.ps1 -CopyTo with the layout's own name
# and another one, with a banner. The layout has to be readable, and every picture the css names has to be there. Compiling needs
# CS2's Workshop Tools, so that stays a step in docs/RELEASE_CHECKLIST.md.
# Run from anywhere:  .github/scripts/check-addon.ps1
# Runs on Windows PowerShell 5.1 and PowerShell 7.

$ErrorActionPreference = "Stop"
$repo = (Resolve-Path ([IO.Path]::Combine($PSScriptRoot, "..", ".."))).Path
$work = Join-Path ([IO.Path]::GetTempPath()) ("motd-addon-" + [guid]::NewGuid().ToString("N"))
$banners = Join-Path $work "banners"
New-Item -ItemType Directory -Force -Path $banners | Out-Null
$problems = New-Object Collections.Generic.List[string]
try {
    Copy-Item ([IO.Path]::Combine($repo, "addon", "images", "banner_default.png")) (Join-Path $banners "test_banner.png")
    foreach ($layout in "motd", "my_motd") {
        $target = Join-Path $work $layout
        $files = & ([IO.Path]::Combine($repo, "tools", "build-addon.ps1")) -Layout $layout -BannerFolder $banners -CopyTo $target
        if (-not $files -or @($files.SourceFiles).Count -ne 2) { $problems.Add("${layout}: build-addon.ps1 didn't return its files"); continue }
        foreach ($file in @($files.SourceFiles) + @($files.ImageFiles)) {
            if (-not (Test-Path (Join-Path $target $file))) { $problems.Add("${layout}: $file is missing") }
        }

        $xml = New-Object Xml.XmlDocument
        $xml.Load((Join-Path $target "panorama/layout/custom_game/$layout.xml"))
        if (-not $xml.OuterXml.Contains("custom_game/$layout.vcss_c")) { $problems.Add("${layout}: the layout doesn't load its own css") }

        $css = [IO.File]::ReadAllText((Join-Path $target "panorama/styles/custom_game/$layout.css"))
        if ([regex]::Matches($css, '\{(?!images\})').Count -ne [regex]::Matches($css, '(?<!\{images)\}').Count) { $problems.Add("${layout}: the css has a { or } too many") }
        if (-not $css.Contains(".banner-test_banner ")) { $problems.Add("${layout}: the css has no class for the banner") }
        $pictures = [regex]::Matches($css, 'file://\{images\}/([^"]+)')
        if ($pictures.Count -lt 12) { $problems.Add("${layout}: only $($pictures.Count) pictures in the css") }
        foreach ($picture in $pictures) {
            $path = "panorama/images/$($picture.Groups[1].Value)"
            if ($files.ImageFiles -notcontains $path) { $problems.Add("${layout}: the css names $path, which isn't in the addon") }
        }
    }
}
finally { Remove-Item $work -Recurse -Force }

if ($problems.Count -gt 0) { $problems | ForEach-Object { Write-Host "::error::$_" }; exit 1 }
Write-Host "The addon's files are complete."
