# SQL Server persistence

Run from the repository root with SQL Server and `sqlcmd` installed:

```powershell
./database/setup.ps1
dotnet run --project DevTrack.Api
dotnet run --project DevTrack.WebApp
```

Setup creates `DevTrackDevelopment` on the local default SQL Server instance using Windows authentication. It applies the idempotent table script and the `CREATE OR ALTER` procedures. It does not reset data. Startup seeds missing accounts and sample training data through Domain; it does not create or modify the schema.

For another server/database, pass `-Server` and `-DatabaseName` to setup, then configure `ConnectionStrings:DefaultConnection` for the API. Production connections must use a trusted server certificate; the local development example trusts the local certificate. Supply credentials through environment configuration or user secrets.

All current tables use the `Tbl` prefix. `schema.sql` defines the database schema. `queries.sql` owns paged lists, joins, reports, permission/profile reads, session lookup, and transactional attendance/assignment writes. Apply both scripts before starting the API. The scripts do not import existing SQLite files or rename historical SQL Server tables. Keep those databases intact and plan a separate data import if they contain data you need.

## Database-first changes

Change the database schema first, update `schema.sql` for new environments, then regenerate:

```powershell
$env:DEVTRACK_CONNECTION_STRING = 'Server=.;Database=DevTrackDevelopment;Integrated Security=True;TrustServerCertificate=True'
./database/scaffold.ps1
dotnet build DevTrack.slnx
```

The repository pins EF CLI 10.0.11 in `dotnet-tools.json`. `DevTrack.Database/Generated` contains only CLI output. Never hand edit its entities or context, or put application services in that library. The scaffold command deliberately excludes connection configuration from generated code.

`legacy/` contains historical scripts for the former unprefixed SQL Server schema. They are reference material and are not executed by setup.

## Tests

`dotnet test DevTrack.slnx` uses isolated SQL Server databases named `DevTrackTest_<random>`. Set `DEVTRACK_TEST_SQL` to a SQL Server connection string when the local default instance is unavailable. The test login needs permission to create/drop test databases. Test databases are dropped when the shared test collection finishes. Tests run the actual stored procedures; scenario fixtures use sequence defaults in place of identity columns to permit explicit test IDs. Production identity behavior is checked separately.
