# task-management-system

GenAI section of the Ballast Lane Applications technical exercise: a task-management REST API (title, description, status, due_date; each task belongs to a user) generated with Claude Code from a spec-style prompt, then validated and corrected.

| File | What |
|---|---|
| [`docs/prompt.md`](docs/prompt.md) | The context prompt given to Claude Code |
| `src/backend/` | The generated and corrected solution (`TaskManagement.sln`) |

## Planned solution layout

```
src/backend/
├── TaskManagement.sln
├── TaskManagement.Domain/                 TaskItem, User, TaskItemStatus enum, domain rules. No dependencies.
├── TaskManagement.Application/            services, DTOs, validators, repository/security interfaces
├── TaskManagement.Infrastructure/         EF Core DbContext, configurations, migrations, repositories, JWT, hashing
├── TaskManagement.Api/                    thin controllers (Auth, Tasks), ProblemDetails, JWT bearer, Swagger
├── TaskManagement.Domain.Tests/
├── TaskManagement.Application.Tests/
├── TaskManagement.Infrastructure.Tests/   repositories against a SQL Server test database
└── TaskManagement.Api.IntegrationTests/   WebApplicationFactory: auth, ownership, validation, status codes
```

Conventions match `property-tour-scheduling`: .NET 10, Clean Architecture, tests inside `src/backend`, EF Core migrations, SQL Server. Runs locally only; the connection string goes in a git-ignored `appsettings.Development.local.json`.

Setup and run instructions will be added once the solution is generated.
