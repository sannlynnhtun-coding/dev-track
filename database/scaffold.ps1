param(
    [string]$ConnectionString = $env:DEVTRACK_CONNECTION_STRING
)

$ErrorActionPreference = 'Stop'
if ([string]::IsNullOrWhiteSpace($ConnectionString)) {
    throw 'Set DEVTRACK_CONNECTION_STRING to the SQL Server connection string.'
}

Push-Location (Split-Path $PSScriptRoot -Parent)
try {
    & dotnet tool restore
    if ($LASTEXITCODE -ne 0) { throw 'EF CLI tool restore failed.' }

    & dotnet ef dbcontext scaffold $ConnectionString Microsoft.EntityFrameworkCore.SqlServer `
        --project DevTrack.Database --output-dir Generated --context DevTrackDbContext `
        --namespace DevTrack.Database.Entities --no-onconfiguring --no-pluralize --force
    if ($LASTEXITCODE -ne 0) { throw 'EF Core scaffolding failed.' }
}
finally {
    Pop-Location
}
