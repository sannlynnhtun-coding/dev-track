# DevTrack

DevTrack manages training batches, developers, calendars, attendance, and reports with .NET 10, ASP.NET Core MVC, a Web API, and SQL Server.

## Run locally

Install the .NET 10 SDK, SQL Server, and `sqlcmd`. From the repository root:

```powershell
./database/setup.ps1
dotnet run --project DevTrack.Api
# In a second terminal:
dotnet run --project DevTrack.WebApp
```

Setup creates `DevTrackDevelopment` on the local default SQL Server instance with Windows authentication. Development configuration uses that database. Production configuration defaults to `DevTrack`; supply `ConnectionStrings:DefaultConnection` for your deployment. Set the MVC `ApiSettings:BaseUrl` to the API's URL when changing ports.

Startup adds missing `admin` / `admin@123` and `staff` / `staff@123` accounts. Admin has full access; staff has read access. Restarting preserves passwords, status, roles, and grants. Domain also seeds sample training data into an empty training database. Apply the schema and procedures before startup; the API does not create or migrate tables.

## Architecture

- `DevTrack.Domain/Features/<Feature>/0X_*Action.cs` contains one UI-independent business operation per class, exposed through its feature ModuleService with an XML flow summary, with manual validation, mapping, structured logs, and Results.
- API controllers and MVC controllers/views are organized under their host's `Features/<Feature>/` folder. MVC calls the API through feature-local HTTP clients. Its authentication API calls also use separate actions.
- `DevTrack.Models` shares feature-specific requests and responses between API and MVC. `DevTrack.Shared` owns Result, pagination, and constants.
- `DevTrack.Database/Generated` contains only EF CLI-generated context and `Tbl*` entities. Schema/procedure scripts and scaffolding tooling live in `database/`.
- EF handles simple single-table CRUD. Dapper stored procedures handle joins, pagination, aggregates, reports, permissions, and complex writes. Attendance and roster writes are transactional.
- Both hosts write Serilog console and daily rolling file logs under `logs/`, flushing on shutdown. Credentials and session secrets are excluded.

See the [architecture guide](docs/architecture/development-guide.md), [database setup/scaffolding](database/README.md), and [documentation index](docs/README.md). The supplied [universal reference](docs/architecture/universal-feature-action-reference.md) is retained for context. Existing SQLite files and historical SQL Server tables are preserved; setup does not import their data.

## Authentication

`POST /api/auth/login` accepts username/password and returns only `accessToken`. JWT payloads contain exactly one random `sid` claim, signed using HS256. The server stores only SHA-256 hashes of complete tokens and enforces expiration, revocation, active users, and current permissions on each request. Session lifetime uses `AccessToken:ExpiresMinutes` (default 480).

Startup creates or reuses a random local `devtrack.key` when `AccessToken:SigningKey` is unset. A configured signing key must be at least 32 random bytes encoded as Base64. Preserve the key file across restarts, or supply a stable external key. Never commit keys or token values.

MVC retains the original access token inside its encrypted authentication cookie. Identity, roles, and permission grants are never stored in that cookie or JWT. The global permission filter loads protected `/me` once per authenticated request into a scoped `CurrentUser`, which drives server-side checks and visible actions. `/me` returns the current profile and grants; login and permission-check never return grant lists. On `/me` HTTP 401 MVC clears the cookie and challenges; other API/profile failures become server errors.

`POST /api/auth/logout` revokes the authenticated session; MVC revokes it before clearing its cookie. Role/grant changes and disabled users take effect on existing sessions. `/health` is public and reports API availability. In Development, use `/swagger` to log in and paste the returned token into Authorize without the Bearer prefix.

Permissions: `dashboard.read`, `batches.read`, `batches.write`, `developers.read`, `developers.write`, `training.read`, and `training.write`. Attendance screens also load batches and require `batches.read`. Manage users, roles, and grants in SQL Server; no management UI is included.

## Verify

```powershell
dotnet build DevTrack.slnx
dotnet test DevTrack.slnx
```

Tests run the real stored procedures in isolated SQL Server databases. Set `DEVTRACK_TEST_SQL` to a different test server connection if needed; the test login must be allowed to create/drop test databases. The suite covers MVC/API authentication, live grants, startup preservation, workflows, attendance calculations, and transactional writes.

## Containers

The Docker image runs API and MVC. Provision SQL Server separately and apply `database/schema.sql` and `database/queries.sql`. Set `ConnectionStrings__DefaultConnection` to that server, and persist `AccessToken__KeyFile` or configure `AccessToken__SigningKey`. The MVC API URL defaults to the API process inside the container. Logs are written under logs/ in the working directory.
