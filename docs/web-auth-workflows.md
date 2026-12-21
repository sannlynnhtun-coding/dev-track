# MVC authentication actions

The Auth feature owns `LoginApiAction`, `MeApiAction`, `LogoutApiAction`, `AccountController`, login models, and views. Shared response validation preserves HTTP 401, API failures, invalid payloads, and cancellation. The controller creates and clears the protected cookie; it never persists current identity or grants in it.

`Shared/Auth/TokenSendHandler` forwards the credential from the encrypted authentication ticket. The global `PermissionFilter` loads `/me` through `MeApiAction` once per authenticated MVC request and stores it only in scoped `CurrentUser`. The same profile/grants drive endpoint checks and navigation. HTTP 401 clears the cookie and challenges; other API or malformed-profile responses become server errors. Unexpected failures are logged and rethrown.

There are no permission lookups during login or duplicate lookups from metadata attributes. See [the architecture guide](architecture/development-guide.md) and [project rules](../rules.md).

AccountController and the permission filter both use AuthModuleService. The module delegates login, current-user retrieval, and logout to the numbered API actions, without containing cookie, validation, mapping, or HTTP logic.
