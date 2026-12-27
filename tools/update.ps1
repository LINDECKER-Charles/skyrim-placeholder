<#
.SYNOPSIS
    Pin one published component and rebuild the pack. Requires gh and the .NET SDK.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidateSet('TGTP', 'DPMP', 'UFTP')][string]$Component,
    [ValidatePattern('^\d+\.\d+\.\d+$')][string]$Version
)
$ErrorActionPreference = 'Stop'
$Component = $Component.ToUpperInvariant()
$repos = @{
    TGTP = @('skyrim-thief-guilde-placeholder', 'ThievesGuildTrophyPlaceholders')
    DPMP = @('skyrim-labyrinthian-placeholder', 'DragonPriestMaskPlaceholders')
    UFTP = @('skyrim-underforge-placeholder', 'UnderforgeTotemPlaceholders')
}
Push-Location (Split-Path -Parent $PSScriptRoot)
try {
    $repo, $stem = $repos[$Component]
    $arguments = @('release','view','-R',"LINDECKER-Charles/$repo",'--json','tagName,assets,isDraft,isPrerelease')
    if ($Version) { $arguments += "v$Version" }
    $json = & gh @arguments
    if ($LASTEXITCODE) { throw 'GitHub release lookup failed.' }
    $release = $json | ConvertFrom-Json
    if ($release.isDraft -or $release.isPrerelease -or $release.tagName -cnotmatch '^v(\d+\.\d+\.\d+)$') {
        throw 'A stable release tagged vX.Y.Z is required.'
    }
    $target = $Matches[1]
    $name = "$stem-$target.zip"
    $asset = @($release.assets | Where-Object { $_.name -ceq $name })
    if ($asset.Count -ne 1 -or $asset[0].digest -cnotmatch '^sha256:([a-f0-9]{64})$') {
        throw "Expected one $name with a GitHub SHA-256 digest."
    }
    $digest = $Matches[1]
    $path = Join-Path $PWD 'dependencies.json'
    $original = [IO.File]::ReadAllText($path)
    $pins = $original | ConvertFrom-Json
    if ($pins.$Component.version -eq $target -and $pins.$Component.sha256 -ne $digest) {
        throw 'The asset changed under the same tag. Review it before changing the lock.'
    }
    $pins.$Component.version = $target
    $pins.$Component.sha256 = $digest
    $lines = foreach ($key in @('TGTP','DPMP','UFTP')) {
        '  "' + $key + '": { "version": "' + $pins.$key.version + '", "sha256": "' + $pins.$key.sha256 + '" }'
    }
    try {
        $lf = [char]10
        [IO.File]::WriteAllText($path, '{' + $lf + ($lines -join (',' + $lf)) + $lf + '}' + $lf)
        dotnet run --project src/Pack -c Release -- build
        if ($LASTEXITCODE) { throw 'Build failed. Restoring the previous lock.' }
    } catch {
        [IO.File]::WriteAllText($path, $original)
        throw
    }
    Write-Host "$Component v$target - $digest"
} finally {
    Pop-Location
}
