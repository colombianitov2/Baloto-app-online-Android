$ErrorActionPreference = 'Stop'
$sourceRoot = Split-Path $PSScriptRoot -Parent
# Android help and description are maintained in Assets.
# Extract the existing PNG representation from the original ICO without redrawing it.
$icon = [IO.File]::ReadAllBytes((Join-Path $sourceRoot 'BalotoApp.ico'))
$entries = [BitConverter]::ToUInt16($icon,4)
$found = $false
for ($i=0; $i -lt $entries; $i++) {
    $entry=6+16*$i
    $size=[BitConverter]::ToInt32($icon,$entry+8)
    $offset=[BitConverter]::ToInt32($icon,$entry+12)
    if ($icon[$offset] -eq 137 -and $icon[$offset+1] -eq 80) {
        $drawable=Join-Path $PSScriptRoot 'Resources\drawable'
        [IO.Directory]::CreateDirectory($drawable) | Out-Null
        [IO.File]::WriteAllBytes((Join-Path $drawable 'app_icon.png'),$icon[$offset..($offset+$size-1)])
        $found=$true
        break
    }
}
if (-not $found) {
    Add-Type -AssemblyName System.Drawing
    $drawable=Join-Path $PSScriptRoot 'Resources\drawable'
    [IO.Directory]::CreateDirectory($drawable) | Out-Null
    $originalIcon=[Drawing.Icon]::new((Join-Path $sourceRoot 'BalotoApp.ico'),256,256)
    $bitmap=$originalIcon.ToBitmap()
    $bitmap.Save((Join-Path $drawable 'app_icon.png'),[Drawing.Imaging.ImageFormat]::Png)
    $bitmap.Dispose()
    $originalIcon.Dispose()
}
Write-Output 'Original text and icon prepared; incremental transport preserved.'
