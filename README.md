# DevTrack

A training management application for organizing developer cohorts, planning class schedules, recording attendance, and reviewing progress.

DevTrack combines an ASP.NET Core MVC interface with a separate Web API and a feature/action Domain library. It runs on .NET 10 with a populated local SQLite database compatible with Turso import.

[Getting started](#getting-started) · [Architecture](#architecture) · [Training workflow](#training-workflow) · [Completed roadmap](#completed-roadmap) · [Documentation](#documentation)

## What the application does

| Area | Available functionality |
| --- | --- |
| Dashboard | Batch and developer totals, active batches, overall attendance, recent batches, attendance trends, and CSV reporting |
| Batches | Create batches, generate calendars from selected weekdays, view batch details, and manage developer rosters |
| Developers | Create and browse developer profiles; review a developer's latest batch and attendance history |
| Training | Edit calendars, record bulk attendance, review summaries, and export attendance to CSV |
| Assignments and leave | Record submissions, score and review work, request leave, and approve or reject requests within monthly limits |
| Access control | User/role administration, server-enforced permissions, session revocation, and current-user profile retrieval |
| Operations | Public liveness and database readiness endpoints, development Swagger UI, structured console logs, and daily rolling log files |

The main experience supports training administrators and mentors. Staff can read training data and record submissions and leave requests for rostered developers. Admins review work, decide leave requests, and manage access. A developer self-service portal is not included.

## Getting started

### Prerequisites

- .NET 10 SDK compatible with [global.json](global.json), which pins SDK `10.0.404` with `latestFeature` roll-forward.
- A trusted ASP.NET Core development certificate for the HTTPS launch profiles.
- PowerShell if using the optional database setup and scaffolding scripts.
- Python 3 for explicit schema upgrades, backup/restore commands, and database-tool tests.

No SQL Server installation, hosted Turso account, or database auth token is required. Persistence uses `Microsoft.EntityFrameworkCore.Sqlite`; the application does not run the native Turso engine or connect to Turso Cloud.

### Start the application

From the repository root:

```powershell
dotnet restore DevTrack.slnx
dotnet dev-certs https --trust

# Optional: startup creates the same database copy automatically when missing.
./database/setup.ps1
```

Start the API:

```powershell
dotnet run --project DevTrack.Api --launch-profile https
```

In a second terminal, start the MVC application:

```powershell
dotnet run --project DevTrack.WebApp --launch-profile https
```

| Entry point | Local address |
| --- | --- |
| MVC application | https://localhost:7063 |
| API Swagger UI | https://localhost:7267/swagger |
| API health check | https://localhost:7267/health |

Existing runtime databases must be upgraded with the API stopped: `python database/manage.py upgrade DevTrack.Api/Data/devtrack.db`. New databases copied from the supplied snapshot already use schema version 2.

These addresses come from the checked-in HTTPS launch profiles. MVC's configured API base URL matches the API profile. When changing API ports or schemes, also update `ApiSettings:BaseUrl` in MVC configuration.

### Development accounts

| Username | Password | Initial access |
| --- | --- | --- |
| `admin` | `admin@123` | Read and write access to all implemented features |
| `staff` | `staff@123` | Training read access, submission recording, and leave requests |

These are development accounts. Provision deployment credentials separately. Startup creates missing accounts and sample records while preserving existing passwords, account status, roles, and permission changes.

## Architecture

Application code is organized around features and numbered actions. Controllers call a feature module; the module delegates to an action; the action owns validation, business decisions, persistence, mapping, and its Result response.

```mermaid
flowchart TD
    Browser[Browser] --> WebController[MVC feature controller]
    WebController --> WebModule[MVC ModuleService]
    WebModule --> WebAction[Numbered screen action]
    WebAction --> HttpClient[Feature HTTP client]
    HttpClient --> ApiController[API feature controller]
    ApiController --> DomainModule[Domain ModuleService]
    DomainModule --> DomainAction[Numbered business action]
    DomainAction --> EF[EF Core: simple CRUD]
    DomainAction --> SQL[Dapper: parameterized queries and transactions]
    EF --> Database[(Local SQLite database)]
    SQL --> Database
    WebController --> Views[Feature Razor views]
    Views --> Browser
```

Authentication and permission checks run before protected controller operations. MVC communicates with the API over HTTP; it has no direct database access. Domain actions can be tested independently of either host.

### Project responsibilities

| Project or directory | Responsibility |
| --- | --- |
| `DevTrack.WebApp` | MVC controllers, feature views, screen actions, HTTP clients, and request-scoped current-user data |
| `DevTrack.Api` | HTTP endpoints, authentication and permission enforcement, Swagger, and application startup |
| `DevTrack.Domain` | Reusable business actions, feature modules, startup seeding, sessions, and database query infrastructure |
| `DevTrack.Models` | Feature-specific request and response contracts shared by API and MVC |
| `DevTrack.Database` | EF CLI-generated context, entities, and persistence mappings |
| `DevTrack.Shared` | Result types, pagination, permission constants, session options, and shared logging setup |
| `DevTrack.Domain.Tests` | Business, architecture, persistence, API, and MVC regression tests |
| `database/` | SQLite schema, populated development snapshot, setup/scaffolding tools, and historical SQL scripts |
| `docs/` | Architecture, workflow indexes, authentication details, requirements, and reviews |

Each business feature has a `<Feature>ModuleService.cs` front door and numbered files such as `01_GetBatchesAction.cs`. Modules only await and delegate; they contain no validation, SQL, mapping, or orchestration. Feature-specific row and view models stay in their feature's `Models/` folder. Shared transport contracts remain in `DevTrack.Models`.

EF Core handles simple single-table CRUD. Dapper handles joins, paging, reports, aggregates, and complex reads and writes. Feature SQL lives in embedded `Features/<Feature>/Sql/` resources. Batch/calendar creation, attendance updates, and roster replacement use explicit transactions.

See the [development guide](docs/architecture/development-guide.md) and [complete module/action index](docs/feature-workflows.md).

## Training workflow

```mermaid
flowchart TD
    Login[Sign in] --> Developers[Create developer profiles]
    Developers --> Batch[Create a training batch]
    Batch --> Calendar[Generate calendar from selected weekdays]
    Calendar --> Roster[Assign developers to the batch]
    Roster --> Date[Choose a class date]
    Date --> Marks[Submit Present, Absent, Leave, or Late marks]
    Marks --> Validate{Valid class date, statuses, and exact roster?}
    Validate -->|No| Feedback[Return validation feedback]
    Feedback --> Marks
    Validate -->|Yes| Save[Save attendance in one transaction]
    Save --> Summary[Review attendance and eligibility]
    Summary --> Export[Export CSV reports]
    Summary --> Date
```

1. **Create the batch.** Set its date range, mentor, selected teaching weekdays, and attendance settings. The action creates the batch and calendar together; other dates become holidays.
2. **Build the roster.** Select existing developers. Roster replacement validates that submitted IDs are distinct and exist before committing changes.
3. **Record attendance.** Choose a date marked as requiring attendance and submit exactly one valid mark for every assigned developer. Invalid requests leave existing records unchanged.
4. **Review progress.** Batch summaries calculate attendance against required calendar days. Developer details show the latest assigned batch and recent attendance. Existing attendance records are updated without replacing their IDs or creation timestamps.
5. **Export results.** Download batch attendance and dashboard reports as CSV for review outside the application.

Attendance percentage uses `Present / required class days × 100`; `Late` is recorded separately and does not count as present. Displayed percentages use the shared rounding logic, while eligibility uses the unrounded value and the configured batch threshold. Per-batch dashboard averages use present marks for the current roster on required class dates, divided by all required roster/date slots; unmarked slots count as zero. The overall dashboard rate uses present marks divided by recorded attendance rows, so its denominator differs.

## Assignments, leave, and administration

Open a batch schedule to reach **Edit calendar**, **Assignments**, and **Leave requests**. Admins can open **Administration** from the main navigation.

- **Calendar:** class and replacement days require attendance. Holidays, close days, and assignment-only days do not. Assignment titles and due dates must be supplied together; due dates cannot precede the calendar date. Existing attendance/leave records prevent conversion to a non-class day, and submissions protect the assigned title.
- **Submissions:** staff record text or references of up to 4,000 characters for a rostered developer on a required class date with assigned work. Pending submissions can be updated; reviewed submissions cannot be replaced. Admins record scores from 0 to 100 and feedback. Binary file uploads are not included.
- **Leave:** staff record one request per developer, batch, and required class date. Requests start pending. Admins approve or reject them once; only approved requests count toward that developer's batch-specific limit for the calendar month. Concurrent approvals cannot exceed the limit. Decisions record the server-resolved reviewer and do not rewrite attendance marks.
- **Access:** admins create users and roles, set grants, reset passwords, and disable accounts. Changes cannot remove the last active administrator. Password resets and disabling revoke existing sessions; role changes affect current sessions through live permission lookup. Password hashes and session hashes never appear in administration responses.

Startup provisions newly introduced default permissions once, without restoring previously removed grants on later restarts. Existing approved leave is preserved by the schema upgrade.

## Authentication and authorization

```mermaid
sequenceDiagram
    actor User
    participant MVC as MVC application
    participant API as Web API
    participant DB as Local database
    User->>MVC: Submit username and password
    MVC->>API: POST /api/auth/login
    API->>DB: Validate active account and store token hash
    API-->>MVC: accessToken only
    MVC-->>User: Encrypted authentication cookie
    User->>MVC: Request a protected page
    MVC->>API: GET /me with bearer token
    API->>DB: Check session, active user, and current grants
    API-->>MVC: Current profile and permissions
    MVC->>MVC: Populate scoped CurrentUser and check page access
    MVC->>API: Request feature data with bearer token
    API->>DB: Validate session and enforce feature permissions
    API-->>MVC: Feature response
    MVC-->>User: Render page
```

Access tokens are HS256-signed JWTs containing only a random `sid` claim. The server stores SHA-256 hashes of complete tokens and resolves identity, permissions, expiration, and revocation from current database records.

MVC keeps the token inside its encrypted authentication cookie. User identity, roles, and permission grants are excluded from cookie claims and JWT payloads. Protected `/me` loads the current profile once per authenticated MVC request into a scoped `CurrentUser`. The API independently enforces permissions on feature requests.

Logout revokes the API session before MVC clears its cookie. Disabled users and grant changes affect existing sessions. An HTTP 401 from `/me` clears the MVC session and challenges the user; other profile or API failures are surfaced as errors.

| Endpoint | Purpose |
| --- | --- |
| `POST /api/auth/login` | Authenticate and return only `accessToken` |
| `GET /me` | Return the authenticated user's current profile and permissions |
| `POST /api/auth/permission-check` | Evaluate requested permissions without returning the grant list |
| `POST /api/auth/logout` | Revoke the authenticated session |
| `GET /health` | Report API availability without authentication |
| `GET /ready` | Check database access and schema compatibility; return 503 when unavailable |

Feature endpoints are grouped under `/api/batches`, `/api/developers`, `/api/training`, `/api/dashboard`, `/api/calendar`, `/api/assignments`, `/api/leaves`, and `/api/administration`. Use Swagger in Development to inspect their contracts. Paste the login response's token into **Authorize** without the `Bearer` prefix.

Permissions are `dashboard.read`, `batches.read`, `batches.write`, `developers.read`, `developers.write`, `training.read`, and `training.write`. Attendance screens also load batches and require `batches.read`. Additional grants are `assignments.record`, `assignments.review`, `leaves.request`, `leaves.review`, and `administration.manage`. The administration API and screen require `administration.manage`.

## Database and configuration

The tracked [development snapshot](database/devtrack.seed.db) contains 81 rows across 12 `Tbl*` tables: developer and batch data, rosters, calendars, attendance, submissions, leaves, accounts, roles, grants, and one hash-only session record. The original 69 rows are preserved; 12 new permission/grant records support the implemented workflows. It contains password hashes but no raw access tokens or signing keys.

On first startup, Domain copies this snapshot to `DevTrack.Api/Data/devtrack.db`. Existing runtime files are preserved. Runtime changes remain in that ignored file; they do not update the Git snapshot. Startup verifies schema version 2 and seeds missing data. It does not migrate an existing schema or call `EnsureCreated`. Use the explicit upgrade tool while the API is stopped; it creates a safety backup and preserves existing rows.

| Setting | Host | Default or behavior |
| --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | API | `Data Source=Data/devtrack.db;Foreign Keys=True;Default Timeout=30`; relative paths resolve against the API content root |
| `ApiSettings:BaseUrl` | MVC | `https://localhost:7267`; must match the API address |
| `AccessToken:ExpiresMinutes` | API | `480`; session lifetime is enforced on the server |
| `AccessToken:SigningKey` | API | Optional Base64 value containing at least 32 random bytes |
| `AccessToken:KeyFile` | API | Local `devtrack.key` is generated and reused when no signing key is configured |

Environment variables use double underscores, for example `ConnectionStrings__DefaultConnection` and `ApiSettings__BaseUrl`. Keep signing keys stable across restarts and separate from database records. Runtime database files, sidecars, keys, and logs are excluded from Git; the intentional seed snapshot is tracked.

For schema changes, update the database and schema script, then run `database/scaffold.ps1`. Never edit `DevTrack.Database/Generated` by hand. Use SQLite's online backup API for a consistent backup of a running database. See [database setup, backups, and scaffolding](database/README.md) for details.

## Build and verification

```powershell
dotnet build DevTrack.slnx
dotnet test DevTrack.slnx
python -m unittest discover -s database -p test_manage.py -v
```

Tests create isolated temporary SQLite files using the production schema and execute real queries and transactions. Coverage includes authentication privacy, current permissions, startup preservation, snapshot copying, module/controller boundaries, attendance calculations, concurrent writes, cancellation, and rollback after write failures.

The verified baseline has **214 passing .NET tests** and **5 passing database-tool tests** and a solution build with **zero warnings and errors**. API and MVC smoke checks also covered seeded data, schedules, attendance summaries, forms, and CSV downloads.

## Deployment and logging

The [Dockerfile](Dockerfile) publishes API and MVC into one image. The startup script runs the API internally on port `5000` and exposes MVC on `PORT` or `8080`. The image includes the development snapshot; runtime databases and local signing keys are excluded from the build context.

For persistent deployments, mount the API database directory at `/app/api/Data` and preserve the signing key or configure `AccessToken__SigningKey` externally. Provision deployment data and credentials separately from the development snapshot. MVC authentication cookies also require stable ASP.NET Core Data Protection keys across replacement instances.

Both hosts use Serilog console output and daily rolling files under their working directory's `logs/`. Application logs identify their emitting methods and exclude passwords, token values, hashes, and signing keys. Use `/health` for process liveness and `/ready` for database readiness. Readiness returns only a safe status, never internal connection details.

## Completed roadmap

All six suggested improvements are implemented:

| Task | Delivered behavior | Reference |
| --- | --- | --- |
| CI | Release builds with warnings treated as errors, regression tests, database-tool tests, and publish-content validation | [GitHub Actions workflow](.github/workflows/ci.yml) |
| Database upgrades and recovery | Numbered transactional migrations, schema checks, consistent WAL-aware backups, explicit restore protection, and safety backups | [Database operations](database/README.md#versioned-upgrades-and-recovery) |
| Dashboard metrics | Per-batch attendance averages based on required roster/date slots | [Dashboard queries](DevTrack.Domain/Features/Dashboard/Sql/GetDashboardReport.sql) |
| Calendar editing | Editable day types and assignment dates with guards for existing training records | [Calendar module](DevTrack.Domain/Features/Calendar/CalendarModuleService.cs) |
| Assignments and leave | Staff recording, admin reviews, score validation, pending/approved/rejected leave, and monthly quota enforcement | [Workflow index](docs/feature-workflows.md) |
| Administration and readiness | User/role/grant management, last-administrator protection, session revocation, and database readiness checks | [Administration module](DevTrack.Domain/Features/Administration/AdministrationModuleService.cs) |

The implementation follows the existing feature/module/action structure. Business rules and acceptance tests cover the new workflows. A hosted Turso deployment remains a separate option; the current application uses local SQLite.

## Documentation

- [Documentation index](docs/README.md)
- [Development and architecture guide](docs/architecture/development-guide.md)
- [Feature module and action workflows](docs/feature-workflows.md)
- [API authentication workflows](docs/auth-workflows.md)
- [MVC authentication workflows](docs/web-auth-workflows.md)
- [Database setup and snapshot maintenance](database/README.md)
- [User stories](docs/requirements/user-stories.md)
- [Architecture review](docs/reviews/feature-action-review.md)
- [Repository rules](rules.md) and [contribution instructions](AGENTS.md)

The [supplied universal architecture reference](docs/architecture/universal-feature-action-reference.md) is retained as background. Current repository rules use local SQLite and parameterized SQL in place of its SQL Server stored procedures. Historical scripts and reviews are labeled accordingly.
