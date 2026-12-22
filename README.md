# DevTrack

DevTrack manages training batches, developers, calendars, attendance, and reports with .NET 10, ASP.NET Core MVC, a Web API, and a local SQLite database compatible with Turso import.

## Run locally

Install the .NET 10 SDK. From the repository root:

```powershell
./database/setup.ps1
dotnet run --project DevTrack.Api
# In a second terminal:
dotnet run --project DevTrack.WebApp
```

Setup copies the populated [development snapshot](database/devtrack.seed.db) to `DevTrack.Api/Data/devtrack.db`. API startup also creates this copy when missing. Both preserve an existing runtime file. No database server, Turso account, or auth token is needed. This uses Microsoft.EntityFrameworkCore.Sqlite with a portable SQLite file; it does not run the native Turso engine or connect to Turso Cloud.

The snapshot contains all 69 rows migrated from the existing development database across 12 tables, preserving IDs, account hashes, training data, and the hash-only session record. Source data is unchanged. Runtime changes stay in the ignored local database; the Git snapshot is a fixed development copy. See [database instructions](database/README.md) for verification and backups.

Development accounts are `admin` / `admin@123` and `staff` / `staff@123`. Admin has full access; staff has read access. Domain startup adds missing accounts and sample data, preserving existing passwords, account status, roles, and grants. For deployments, provision your own data and credentials rather than exposing the development snapshot.

`ConnectionStrings:DefaultConnection` defaults to `Data Source=Data/devtrack.db;Foreign Keys=True;Default Timeout=30`, resolved relative to the API content root. Set MVC `ApiSettings:BaseUrl` to the API URL when changing ports.

## Architecture

- `DevTrack.Domain/Features/<Feature>/0X_*Action.cs` contains one UI-independent business operation per class, exposed through its feature ModuleService with an XML flow summary, with manual validation, mapping, structured logs, and Results.
- API controllers and MVC controllers/views are organized under their host's `Features/<Feature>/` folder. MVC calls the API through feature-local HTTP clients. Its authentication API calls also use separate actions.
- `DevTrack.Models` shares feature-specific requests and responses between API and MVC. `DevTrack.Shared` owns Result, pagination, and constants.
- `DevTrack.Database/Generated` contains only EF CLI-generated context and `Tbl*` entities. Schema scripts and scaffolding tooling live in `database/`.
- EF handles simple single-table CRUD. Parameterized Dapper SQL handles joins, pagination, aggregates, reports, permissions, and complex writes. Attendance and roster writes are transactional.
- Both hosts write Serilog console and daily rolling file logs under `logs/`, flushing on shutdown. Credentials and session secrets are excluded.

See the [architecture guide](docs/architecture/development-guide.md), [database setup/scaffolding](database/README.md), and [documentation index](docs/README.md). The supplied [universal reference](docs/architecture/universal-feature-action-reference.md) is retained as historical guidance; the latest local-database requirement overrides its SQL Server and stored-procedure requirements. Historical SQL Server scripts remain in `database/legacy/`.

## Authentication

`POST /api/auth/login` accepts username/password and returns only `accessToken`. JWT payloads contain exactly one random `sid` claim, signed using HS256. The server stores only SHA-256 hashes of complete tokens and enforces expiration, revocation, active users, and current permissions on each request. Session lifetime uses `AccessToken:ExpiresMinutes` (default 480).

Startup creates or reuses a random local `devtrack.key` when `AccessToken:SigningKey` is unset. A configured signing key must be at least 32 random bytes encoded as Base64. Preserve the key file across restarts, or supply a stable external key. Never commit keys or token values.

MVC retains the original access token inside its encrypted authentication cookie. Identity, roles, and permission grants are never stored in that cookie or JWT. The global permission filter loads protected `/me` once per authenticated request into a scoped `CurrentUser`, which drives server-side checks and visible actions. `/me` returns the current profile and grants; login and permission-check never return grant lists. On `/me` HTTP 401 MVC clears the cookie and challenges; other API/profile failures become server errors.

`POST /api/auth/logout` revokes the authenticated session; MVC revokes it before clearing its cookie. Role/grant changes and disabled users take effect on existing sessions. `/health` is public and reports API availability. In Development, use `/swagger` to log in and paste the returned token into Authorize without the Bearer prefix.

Permissions: `dashboard.read`, `batches.read`, `batches.write`, `developers.read`, `developers.write`, `training.read`, and `training.write`. Attendance screens also load batches and require `batches.read`. Manage users, roles, and grants in the local database; no management UI is included.

## Verify

```powershell
dotnet build DevTrack.slnx
dotnet test DevTrack.slnx
```

Tests run the production SQLite schema and SQL queries in isolated temporary files, then clean them up. The suite covers MVC/API authentication, current grants, startup preservation, actions, attendance calculations, concurrency, and transactional rollback. No external database server is needed.

## Containers

The Docker image runs API and MVC and publishes the development snapshot with the API. Persist `/app/api/Data` for database changes and persist `AccessToken__KeyFile` or configure `AccessToken__SigningKey`. Set `ConnectionStrings__DefaultConnection` when using a different mounted database path. The MVC API URL defaults to the API process inside the container. Logs are written under `logs/` in the working directory.
