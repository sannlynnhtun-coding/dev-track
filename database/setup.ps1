param(
    [string]$Server = '.',
    [ValidatePattern('^[A-Za-z][A-Za-z0-9_]{0,100}$')]
    [string]$DatabaseName = 'DevTrackDevelopment'
)

$ErrorActionPreference = 'Stop'

& sqlcmd -S $Server -E -C -b -d master -Q "IF DB_ID(N'$DatabaseName') IS NULL CREATE DATABASE [$DatabaseName];"
if ($LASTEXITCODE -ne 0) { throw 'Database creation failed.' }

foreach ($file in @('schema.sql', 'queries.sql')) {
    & sqlcmd -S $Server -E -C -b -d $DatabaseName -i (Join-Path $PSScriptRoot $file)
    if ($LASTEXITCODE -ne 0) { throw "Applying $file failed." }
}
