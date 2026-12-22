# Feature and action architecture

DevTrack applies the [supplied universal .NET architecture](universal-feature-action-reference.md) to its API, Domain library, and ASP.NET Core MVC client. The feature/action migration replaces workflow/task services with numbered actions and delegation-only modules. The latest user instruction uses a local SQLite file compatible with Turso import; SQLite has no stored procedures, so actions use parameterized SQL and explicit transactions. Authentication contracts and existing user-facing routes remain stable.

```text
MVC controller -> MVC ModuleService -> numbered screen action -> HTTP client
                                                   |
                                           API feature/controller
                                                   |
                                      Domain ModuleService -> numbered *Action.ExecuteAsync
                                        |                       |
                               EF single-table CRUD      Dapper parameterized SQL
                                        |                       |
                                    DevTrack.Database / local SQLite
```

## Ownership

| Project | Responsibility |
| --- | --- |
| DevTrack.Api | Feature controllers, token/permission infrastructure, composition root |
| DevTrack.Domain | UI-independent feature actions, startup seeding, shared sessions and connection factory |
| DevTrack.Models | Feature-specific HTTP request/response models shared by API and MVC |
| DevTrack.Database | EF CLI-generated context and `Tbl*` entities only |
| DevTrack.Shared | Result, pagination, permission names, and session configuration |
| DevTrack.WebApp | Feature controllers/views, HTTP transport, authentication API actions, request-scoped current user |

A business operation lives in `DevTrack.Domain/Features/<Feature>/0X_<Operation>Action.cs`. Actions expose `ExecuteAsync` and take a cancellation token. Existing transport contracts remain in Models because MVC and API both consume them; do not duplicate these types inside each host. Each business feature has a `<Feature>ModuleService.cs` front door with a short XML flow summary. Its methods only await and delegate to the numbered actions; no validation, mapping, database queries, or orchestration lives there. API controllers inject the Domain feature module and preserve the existing response envelope. MVC controllers inject their screen feature module. API host feature folders reuse Domain modules rather than duplicating forwarding classes. MVC reaches those same actions through HTTP. Multi-step page loading and CSV generation live in feature-local Load/Download actions with typed requests and responses; controllers handle view rendering, form feedback, and redirects. Feature HTTP clients propagate cancellation and return safe Result failures for transport/server errors.

MVC feature views live under `Features/<Feature>/Views/<Controller>/`; the host registers these view locations. Shared layouts stay in `Views/Shared`. Login, profile retrieval, and logout have separate MVC API actions. Feature-local HTTP client interfaces provide the remote transport boundary for MVC actions. The feature ModuleService is the presentation front door; no other service/repository facades are introduced.

## Persistence

Local SQLite tables use `Tbl` prefixes. The checked-in `database/devtrack.seed.db` contains the migrated development data. Startup copies it to the configured runtime path only when that file is missing; `database/setup.ps1` can create that copy explicitly. See [database setup and scaffolding](../../database/README.md) for exact commands. Domain startup verifies connectivity and adds missing seed records. It does not migrate an existing schema.

Use EF for simple CRUD in one table. Use parameterized Dapper `CommandDefinition` calls with `CommandType.Text` for pagination, joins, aggregates, reports, live permission/profile reads, and complex writes. Pass cancellation tokens. Do not use Include, navigation joins, or reporting LINQ against EF. `Shared/Database/DbConnectionFactory` creates SQLite connections and owns date conversion for Dapper.

Batch creation writes the batch and its calendar in an explicit transaction, using separate single-table EF operations. Attendance and roster replacement use explicit SQLite write transactions. Attendance validates the date, class-day eligibility, statuses, and exact roster before writing; concurrent requests serialize before checking the calendar and roster. Expected rejection messages remain Results. SQL errors become safe action failures, while cancellation propagates. Developer reports aggregate counts and select the ten latest attendance records in SQL. Query rows are mapped explicitly into response models. The shared attendance calculator in Domain Shared/Attendance preserves the previous rounding and eligibility rules for summaries and developer details.

Database entities are generated, never edited. Change schema first and re-scaffold with the pinned EF CLI. SQL scripts and operational tooling live in `database/`, outside the generated-only library. The snapshot was imported from the existing development database, preserving all 69 original rows and adding the default permission/grant records for new workflows. Existing runtime files are never overwritten. Feature SQL files are embedded resources under each feature's `Sql/` directory. Microsoft.EntityFrameworkCore.Sqlite runs the local database; no hosted Turso service or auth token is required.

## Validation, mapping, and logs

Write ordinary if-checks and explicit response mapping. Do not add FluentValidation, AutoMapper, Mapster, MediatR dispatch for CRUD, repositories, or wrappers beyond the required feature module front door. Keep small operations in one numbered action file. Move row/helper/view-model types into the feature Models folder; shared contracts remain in the separate Models project. Number files in journey order, not alphabetically. Extract rules or mapping only when they are reused or the slice becomes hard to read.

Inject a non-null logger. Log `ExecuteAsync => <action> started`, expected validation failures as warnings, exceptions via the logger exception parameter, and completion with safe IDs/counts. Do not log credentials, tokens, hashes, signing keys, connection strings, or profile data. Both hosts configure Serilog console and daily file sinks and flush in a finally block. Optional DB logging is not enabled.

Authentication remains server-backed: signed JWTs have only a random sid; persistence stores only token hashes. Current identity and permissions come from the database. MVC loads `/me` once per authenticated request and keeps it only in scoped memory. Authentication, permission, and startup failures are logged and rethrown, and cancellation always propagates. See [rules.md](../../rules.md).

## Verification

Run `dotnet build DevTrack.slnx` and `dotnet test DevTrack.slnx`. Tests use isolated SQLite files and execute the production schema, queries, and transactions. Preserve existing response contracts, session privacy, MVC route/view discovery, failure precedence, transaction rollback, and attendance calculations. Review the diff and avoid manual changes to CLI output.

## Workflow extensions

Calendar, Assignments, Leaves, and Administration each have Domain and MVC modules with numbered actions. Calendar writes preserve existing records. Submission reviews and leave decisions use dedicated permissions. Leave approval serializes quota checks and writes in one transaction. Administration rechecks the actor's current grant inside write transactions, protects the last administrator, and revokes sessions on password reset or disablement.

Schema version 2 is required. Apply explicit numbered migrations with `database/manage.py upgrade` while the API is stopped; startup only verifies the version and seeds missing data. `/ready` checks database access and schema compatibility; `/health` remains a process liveness endpoint.
