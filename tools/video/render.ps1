<#
.SYNOPSIS
    Assemble Skyrim Placeholders from the three local projects. -Check never renders.
#>
[CmdletBinding()]
param(
    [switch]$Check,
    [switch]$Draft,
    [string]$Projects
)

$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
if (-not $Projects) { $Projects = Split-Path -Parent $root }
$work = Join-Path $root 'work\video'
$project = Join-Path $work 'film'
$homePath = if ($env:AVT_HOME) { $env:AVT_HOME } else { Join-Path $env:LOCALAPPDATA 'AIVideoToolkit' }
$avt = Join-Path $homePath 'python\Scripts\avt.exe'

function Wait-ForGame {
    while (Get-Process -Name SkyrimSE -ErrorAction SilentlyContinue) {
        Write-Host "Skyrim is running. Waiting until ten minutes after it closes."
        while (Get-Process -Name SkyrimSE -ErrorAction SilentlyContinue) { Start-Sleep -Seconds 30 }
        Start-Sleep -Seconds 600
    }
}

if (-not $Check) { Wait-ForGame }
python -B (Join-Path $PSScriptRoot 'assemble.py') --projects (Resolve-Path $Projects).Path
if ($LASTEXITCODE) { throw 'Could not assemble the film.' }
& $avt hyperframes lint $project
if ($LASTEXITCODE) { throw 'HyperFrames lint failed.' }
if ($Check) {
    Write-Host "Static checks complete. No render started."
    return
}

Wait-ForGame
& $avt hyperframes check $project
if ($LASTEXITCODE) { throw 'HyperFrames check failed.' }
$quality = if ($Draft) { 'draft' } else { 'delivery' }
$file = if ($Draft) { 'film-draft.mp4' } else { 'film.mp4' }
$film = Join-Path $work $file
Wait-ForGame
& $avt hyperframes render $project -o $film --fps 30 --quality $quality --video-frame-format png
if ($LASTEXITCODE) { throw 'HyperFrames render failed.' }
& $avt check $film
if ($LASTEXITCODE) { throw 'The delivery file failed validation.' }
Write-Host "Film ready in $film"
