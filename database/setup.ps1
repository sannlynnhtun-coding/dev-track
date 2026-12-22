param(
    [string]$DatabasePath = (Join-Path $PSScriptRoot '../DevTrack.Api/Data/devtrack.db')
)

$ErrorActionPreference = 'Stop'
$DatabasePath = [System.IO.Path]::GetFullPath($DatabasePath)
if (Test-Path -LiteralPath $DatabasePath) {
    Write-Output "Existing database preserved: $DatabasePath"
    return
}

$directory = Split-Path $DatabasePath -Parent
New-Item -ItemType Directory -Path $directory -Force | Out-Null
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'devtrack.seed.db') -Destination $DatabasePath -ErrorAction Stop
Write-Output "Local database ready: $DatabasePath"
