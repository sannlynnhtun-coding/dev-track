# Universal workflow architecture review

The current implementation follows the revised module-first feature/action workflow:

- 19 business feature modules expose their flow through delegation-only ModuleService methods and numbered XML summaries.
- 62 action files use contiguous workflow numbers. API controllers share Domain modules; MVC controllers use screen modules. Permission filters use the Auth module.
- Every controller has one module dependency and no direct action/API-client dependencies. Automated boundary tests enforce this rule.
- Feature-specific row/helper/view-model classes live in Models folders. Shared HTTP contracts remain in DevTrack.Models, and reusable infrastructure stays in Shared.
- Module services contain no SQL, EF, validation, mapping, or orchestration. Those responsibilities remain in numbered actions and the existing parameterized SQL queries and explicit SQLite transactions.
- Both hosts use the shared Serilog console/daily-file setup and flush in finally. Optional database logging remains disabled.
- Existing response routes, cancellation propagation, database-first generated code, transactional writes, and server-backed authentication contracts are preserved.

Validation: solution build completed with zero warnings/errors; all 214 .NET tests and 5 database-tool tests passed. Source checks found no numbering gaps, controller action/client injection, or non-delegation module logic. See the [workflow index](../feature-workflows.md) for the complete module/action map.

Roadmap acceptance coverage includes rendered MVC forms and antiforgery, staff/admin boundaries, quota concurrency, schema refusal, last-administrator rollback, live grant updates, and session revocation on reset/disable.
