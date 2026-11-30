Act as a Senior .NET Engineer. Help me build a REST API for task management.
Work in small steps. Before writing any code, restate the plan in your own words
and list any questions or assumptions. Wait for my confirmation.

## Stack
- .NET 10, ASP.NET Core controller-based Web API (not minimal APIs)
- EF Core 10 with SQL Server, code-first migrations (no hand-written SQL scripts)
- xUnit, FluentAssertions, NSubstitute; WebApplicationFactory for integration tests
- FluentValidation for request validation

## Architecture (Clean Architecture)
Solution TaskManagement.sln under task-management-system/src/backend with these projects:
- TaskManagement.Domain: entities, enums, domain rules, domain exceptions. No package references.
- TaskManagement.Application: use-case services, DTOs, validators, and the interfaces. References Domain only.
- TaskManagement.Infrastructure: DbContext, entity configurations, migrations,
  repository implementations, password hashing, JWT generation.
- TaskManagement.Api: thin controllers, DI wiring, authentication, error handling.
- One test project per layer, inside src/backend.
Dependencies point inward only. Controllers contain no business logic.

## Domain
Do not name anything `Task` or `Tasks`; that collides with System.Threading.Tasks.Task.
Use `TaskItem` for the entity.

TaskItem
- Each task has a title, description, status, and due_date

User
- Id, Email, Password (stores a hash, never plain text), FullName

## Business rules
1. A user can only see, change or delete their own tasks. A task owned by someone else
   must behave exactly like a task that does not exist: return 404, not 403.
2. UserId always comes from the authenticated token, never from the request body or query.
3. DueDate cannot be earlier than today (UTC) when creating a task, or when changing the
   due date on update. Updating other fields of a task whose due date is already past is allowed.
4. Status must be one of the enum values. Reject unknown numbers and unknown names.
5. Concurrent updates: if RowVersion does not match, return 409 Conflict.

## Contract and errors
- JSON uses snake_case to match the brief (title, description, status, due_date).
  Configure JsonNamingPolicy.SnakeCaseLower globally; status is serialized as a string.
- Request and response DTOs only. Never expose EF entities from controllers.

## Security
- Passwords hashed with ASP.NET Core PasswordHasher<T>. Minimum 8 characters.
- JWT: HMAC-SHA256, 60-minute lifetime, validate lifetime with small clock skew.
  The signing key is read from configuration (user-secrets locally, environment variables
  elsewhere). Never put a real key in appsettings.json.
- CORS: no AllowAnyOrigin. HTTPS redirection on.

## Code quality
- async/await all the way down, CancellationToken on every async method and endpoint.
- No .Result or .Wait(). AsNoTracking for reads.
- Small classes, no dead code, no commented-out code, no TODOs left behind.

## Tests (write them before the implementation)
- Domain: every business rule above, including the boundaries.
- Application: ownership, due-date rule, validators.
- Infrastructure: repositories against a real SQL Server test database, not a mocked DbContext.
- API integration: 401 without token, 401 with an expired or tampered token, 404 for another
  user's task, 400 for each validation rule, 201 with Location, 409 on a stale RowVersion.

## Do not
- Do not add features I did not ask for (comments, file uploads, roles).
- Do not invent package versions; use the current stable versions and tell me which.
- Do not mark a step done until its tests pass.

Start with step 0: restate the plan and ask your questions.
