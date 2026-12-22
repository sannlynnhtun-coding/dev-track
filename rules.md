# Project rules

Follow [AGENTS.md](AGENTS.md) for global code formatting, naming, logging, error handling, and completion checks.
Follow [the feature/action architecture guide](docs/architecture/development-guide.md). Domain actions own validation, business flow, mapping, and Result outcomes; entry points call their feature ModuleService, which delegates to numbered actions. MVC actions use feature-local HTTP transport.

## Access tokens

- Issue signed HS256 JWT access tokens with exactly one payload claim: `sid`, generated from 32 cryptographically secure random bytes encoded as Base64URL. Do not add identity, permission, issuer, audience, or lifetime claims; expiry and session validity are enforced in the server database on every request.
- API session persistence stores only SHA-256 token hashes. Never log raw tokens or hashes. The client must retain the original credential for transport; MVC keeps it inside its encrypted authentication cookie, never in a session database or plaintext browser storage.
- Resolve user identity, roles, and permissions from current server data. Never encode them in access tokens. The protected `/me` endpoint may return the current user's profile and permissions, without password hashes, token hashes, or signing keys.
- Login responses must contain only `accessToken`. Never add user IDs, usernames, display names, roles, or permission lists to the login payload or MVC authentication claims. MVC loads current details and permissions from `/me` once per authenticated MVC request and checks endpoint requirements on the server; login and permission-check endpoints must never return grant lists; only protected `/me` returns the current user's grants for ordinary profile lookup. The protected administration feature may return managed users, roles, and grants to callers with `administration.manage`. An independent random MVC session nonce may be used for antiforgery binding; it must not contain or derive from user data.
- Verify the JWT signature, allowed algorithm, and exact single-claim payload before looking up the hash. Validate session expiration, revocation, and active user status on every authenticated request. Resolve current identity and permissions from server data.
- Revoke the API session on logout. Let cancellation propagate and log and rethrow unexpected authentication or permission failures.
- Keep database entities and mappings in Database, and shared session implementation in Domain.
- Build affected projects and run relevant security and action tests before completion.

## Simplicity and responsibility

- Apply SRP, KISS, and YAGNI: keep each component focused and make the normal flow easy to read.
- Use Result for expected failures and public action contracts. Private helpers that can only succeed or throw should return their value or Task directly; do not manufacture success-only Results or unreachable failure branches.
- Use one UI-independent action class per business operation. Each feature ModuleService is the required delegation-only front door with an XML workflow summary. Do not add other forwarding helpers, generic frameworks, interfaces, or extra layers without a concrete reuse or responsibility benefit.
- Log useful outcomes and unexpected failures; avoid narrating every assignment or repeating the same outcome at multiple layers.

## Easy-to-remember names

- Use short, familiar words for filenames and class names. Prefer clear action names such as `TokenCheckHandler`, `TokenSendHandler`, `SessionService`, and `LoginAction`.
- Keep filenames and class names aligned, allowing the required numbered action prefix. Avoid unfamiliar abbreviations and protocol terms when ordinary words describe the responsibility clearly.

## Database startup

- Use the local SQLite database configured by `ConnectionStrings:DefaultConnection`. Domain startup copies the development snapshot into a missing runtime database. Keep missing-account seeding in Domain `DatabaseSetup`; startup must not use EnsureCreated or alter the schema.
- Keep Database code CLI-generated. Use EF Core for simple single-table CRUD and Dapper SQL queries for joins, paging, aggregates, reports, and complex operations.
- Startup adds the requested admin and staff accounts only when missing. Never reset existing password hashes, account status, roles, or permission changes on restart.
- Use isolated SQLite files in integration tests. Keep runtime databases and logs out of Git; only the intentional development snapshot is tracked.

## JWT signing key

- Keep signing keys separate from session records. Startup creates a random local `devtrack.key` when no Base64 `AccessToken:SigningKey` is configured.
- Never commit or log signing keys. Keep the local key file across restarts; containers must persist the key file or configure a stable external key independently of the database.

## Web current user

- Keep current-user details in a scoped `CurrentUser` object for the current request only; never add them to cookies, JWT claims, or browser storage.
- Load `/me` through AuthModuleService, which delegates to `MeApiAction`. Use one global permission filter so metadata attributes never cause duplicate profile requests.
- Use the same current permissions for server-side page checks and visible actions. The API continues enforcing permissions independently.
- On `/me` HTTP 401, clear the MVC cookie and challenge. Other API failures or invalid profile payloads return a server error; never treat them as empty permissions or ordinary access denials. Let cancellation propagate.

## Training workflow policies

- Staff record submissions and leave for rostered developers on required class dates. Submissions also require assigned work, accept up to 4,000 characters, and cannot replace reviewed work. Review scores are 0–100; feedback is limited to 500 characters.
- Leave starts Pending and is reviewed once as Approved or Rejected. Only approved leave counts toward each developer's batch-specific monthly limit. Serialize quota checks and decisions in one transaction. Resolve the reviewer on the server; leave decisions do not rewrite attendance.
- Use dedicated recording/request and review permissions. Admins receive review and administration grants by default; staff receive recording/request grants. Provision new default grants only when their permission definitions are introduced; preserve subsequent grant changes.
- Calendar edits must preserve class eligibility when attendance or leave exists and preserve assignment titles when submissions exist. Assignment titles and due dates are supplied together.
- Administration writes recheck the actor's current grant inside their transaction, preserve at least one active administrator, and revoke existing sessions on password reset or disablement. Administration responses never include password hashes, raw tokens, or session hashes.
- Require schema version 2. Upgrade stopped databases explicitly with the numbered migration tool; startup must not migrate schemas. Verify backups and retain safety copies before upgrades or replacement restores.
- Keep `/health` as process liveness and `/ready` as a safe public database/schema readiness check. Never expose connection details in readiness responses.
