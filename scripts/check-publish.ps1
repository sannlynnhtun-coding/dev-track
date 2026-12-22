param(
    [Parameter(Mandatory)][string]$ApiPath,
    [Parameter(Mandatory)][string]$WebPath
)
$ErrorActionPreference = 'Stop'
foreach ($file in @("$ApiPath/DevTrack.Api.dll", "$ApiPath/Data/devtrack.seed.db", "$WebPath/DevTrack.WebApp.dll")) {
    if (-not (Test-Path -LiteralPath $file -PathType Leaf)) { throw "Missing published file: $file" }
}
$expected = (Get-FileHash -LiteralPath "$PSScriptRoot/../database/devtrack.seed.db").Hash
$actual = (Get-FileHash -LiteralPath "$ApiPath/Data/devtrack.seed.db").Hash
if ($expected -ne $actual) { throw 'Published snapshot differs from the source.' }
foreach ($directory in @($ApiPath, $WebPath)) {
    $unexpected = Get-ChildItem -LiteralPath $directory -Recurse -File | Where-Object {
        $_.Name -eq 'devtrack.key' -or ($_.Extension -eq '.db' -and $_.Name -ne 'devtrack.seed.db') -or
        $_.Name -match '\.db-(wal|shm|journal)$'
    }
    if ($unexpected) { throw 'Runtime state was included in publish output.' }
}
Write-Output 'Publish contents verified.'
