$ErrorActionPreference = "Stop"
$modName = (Get-Item $PSScriptRoot).Name
$target = Join-Path $env:RIMWORLD ("Mods\" + $modName + ".Experimental")

# Preserve the experimental Workshop ID from the existing deployment before refreshing it.
$existingId = Join-Path $target "About\PublishedFileId.txt"
if (Test-Path $existingId) {
    Copy-Item $existingId (Join-Path $PSScriptRoot "About\PublishedFileId.Experimental.txt") -Force
}

if (Test-Path $target) {
    Remove-Item $target -Recurse -Force
}
New-Item -ItemType Directory -Path $target -Force | Out-Null

Copy-Item (Join-Path $PSScriptRoot "About") $target -Recurse -Force
if (Test-Path (Join-Path $PSScriptRoot "Textures")) {
    Copy-Item (Join-Path $PSScriptRoot "Textures") $target -Recurse -Force
}
Copy-Item (Join-Path $PSScriptRoot "1.7") $target -Recurse -Force

# Exclude local build caches from the deployed mod.
Get-ChildItem (Join-Path $target "1.7") -Directory -Recurse |
    Where-Object { $_.Name -in @("bin", "obj") } |
    ForEach-Object { Remove-Item $_.FullName -Recurse -Force }
Get-ChildItem (Join-Path $target "1.7") -File -Recurse -Filter "packages.config" |
    Remove-Item -Force

# Keep the separate experimental package identity and prevent conflict with the Workshop build.
$aboutPath = Join-Path $target "About\About.xml"
$about = [System.IO.File]::ReadAllText($aboutPath)
$about = $about.Replace("<name>1trickPwnyta's Defaults</name>", "<name>[Experimental] 1trickPwnyta's Defaults</name>")
$about = $about.Replace("<packageId>defaults.1trickPwnyta</packageId>", "<packageId>experimental.defaults.1trickPwnyta</packageId>")
$about = $about.Replace("<li>experimental.defaults.1trickPwnyta</li>", "<li>defaults.1trickPwnyta</li>")
[System.IO.File]::WriteAllText($aboutPath, $about, [System.Text.UTF8Encoding]::new($true))

$experimentalId = Join-Path $target "About\PublishedFileId.Experimental.txt"
if (Test-Path $experimentalId) {
    Move-Item $experimentalId (Join-Path $target "About\PublishedFileId.txt") -Force
}
