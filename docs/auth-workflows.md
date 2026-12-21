# API authentication actions

`Features/Auth/AuthController` calls Domain `AuthModuleService.LoginAsync`, which delegates to `LoginAction`, which validates credentials with the established password hash implementation, issues a session through shared `SessionService`, and returns only `accessToken`. `CheckPermissionsAction` returns only an allow/deny response.

`Features/Auth/MeController` delegates to `GetMeAction`; SQL Server procedures load the current active user's profile and role grants. `GetPermissionsAction` supplies authorization checks. Infrastructure in `Shared/Auth` verifies bearer tokens and endpoint requirements. The session service verifies the signed, sid-only JWT before the stored procedure resolves a valid, active session user. Session rows contain hashes only. Logout revokes the session.

Unexpected authentication and permission errors are logged and rethrown; cancellation propagates. See [the project rules](../rules.md) for the complete security contract and [the SQL procedures](../database/queries.sql) for current-data lookups.
