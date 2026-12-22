# Local database

The application uses Microsoft.EntityFrameworkCore.Sqlite and a local SQLite file compatible with Turso import. There is no hosted account, token, network database, or native Turso engine dependency. SQLite does not support stored procedures; feature actions use parameterized Dapper SQL and explicit transactions.

Run from the repository root:

```powershell
./database/setup.ps1
dotnet run --project DevTrack.Api
dotnet run --project DevTrack.WebApp
```

Setup copies `devtrack.seed.db` to `DevTrack.Api/Data/devtrack.db` only when missing. API startup can do this itself. Existing runtime data is preserved. `-DatabasePath` selects another copy location; configure API `ConnectionStrings:DefaultConnection` to match. Paths in API connection strings are relative to the API content root unless absolute. Both development and production defaults point to `Data/devtrack.db`. Startup initialization and missing-data seeding belong to Domain.

## Portable snapshot

`devtrack.seed.db` contains all 69 rows from the existing `DevTrackDevelopment` database: 8 developers, 2 batches, 8 roster entries, 11 calendar entries, 12 attendance records, 3 submissions, 2 leaves, 2 users, 2 roles, 7 permissions, 11 grants, and 1 hash-only session. IDs and values are preserved. Username, role, and permission names use `NOCASE` collation to retain case-insensitive ASCII identity lookup and uniqueness. The original SQL Server database was read only during export and remains intact.

The snapshot includes development credentials as password hashes and one session hash; no raw token or signing key is included. The default accounts are documented in the root README. It is development data, not a production database. Old sessions cannot authenticate with a newly generated signing key.

The file uses WAL mode and was checkpointed before inclusion in Git. Only this intentional snapshot is tracked. Runtime copies, WAL/SHM files, logs, and signing keys stay ignored. To back up a running runtime database, use SQLite's online backup API rather than copying just its main file while writes are active. Python's standard library can produce a consistent backup:

```python
import sqlite3
with sqlite3.connect('DevTrack.Api/Data/devtrack.db') as source:
    with sqlite3.connect('devtrack-backup.db') as destination:
        source.backup(destination)
```

Verify a backup with `PRAGMA integrity_check` (must return `ok`) and `PRAGMA foreign_key_check` (must return no rows). The included snapshot passed both checks, and every exported table was compared to its source. Uploading the snapshot in Git shares the populated local database; no Turso Cloud database was created. A future hosted deployment requires a separate account and import.

## Database-first changes

Tables use the `Tbl` prefix. `schema.sql` defines the SQLite schema. Embedded query files live in `DevTrack.Domain/Features/<Feature>/Sql/`; the shared query loader supplies them to parameterized Dapper commands. Attendance and roster actions validate and write inside explicit transactions. EF handles simple single-table CRUD and transactional batch/calendar creation.

Change the schema in a development database first, update `schema.sql` and the portable snapshot for new environments, then regenerate:

```powershell
# Defaults to the checked-in snapshot; optionally target your own local database.
$env:DEVTRACK_CONNECTION_STRING = 'Data Source=D:\path\to\devtrack.db'
./database/scaffold.ps1
dotnet build DevTrack.slnx
```

EF CLI 10.0.11 is pinned in `.config/dotnet-tools.json`. `DevTrack.Database/Generated` contains only CLI output; never edit its entities or context by hand. Scaffolding excludes connection configuration. Existing runtime databases require an explicit schema migration; startup does not alter them or call EnsureCreated.

Historical SQL Server DDL and stored procedures are archived under `legacy/sqlserver/` and are not executed by setup or startup.

## Tests

`dotnet test DevTrack.slnx` creates isolated `DevTrackTest_<random>.db` files under the temporary directory using the production schema. It executes actual queries and transactions without an external server. Files and sidecars are removed when the shared test collection finishes. A first-startup test also verifies snapshot copying and preservation of subsequent runtime changes.

## Versioned upgrades and recovery

Python 3 is required only for these maintenance commands. Stop API processes before upgrading or restoring. Startup never applies schema changes.

```powershell
python database/manage.py verify DevTrack.Api/Data/devtrack.db
python database/manage.py backup DevTrack.Api/Data/devtrack.db backups/devtrack.db
python database/manage.py upgrade DevTrack.Api/Data/devtrack.db
python database/manage.py restore backups/devtrack.db restored/devtrack.db
# To replace a stopped runtime database deliberately:
python database/manage.py restore backups/devtrack.db DevTrack.Api/Data/devtrack.db --replace
python -m unittest discover -s database -p test_manage.py -v
```

Upgrades apply contiguous numbered scripts in one transaction and record `PRAGMA user_version`. Newer unsupported schemas are rejected. A consistent safety backup is created before an upgrade or replacement restore. Backup destinations must be new files. Integrity and foreign keys are verified; signing keys remain independent and must be backed up separately. Keep backups outside public directories and Git.
