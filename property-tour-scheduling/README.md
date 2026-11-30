# Property Tour Scheduling

A leasing agent schedules, reschedules, completes, cancels and deletes property tours for prospects,
without ever double-booking a property. Anyone can check open slots without an account.
Full story and acceptance criteria: [docs/user-story.md](docs/user-story.md) (8 points).

**Stack:** .NET 10 · ASP.NET Core controller Web APIs · Clean Architecture · EF Core 10 + SQL Server ·
JWT · xUnit (Assert) + NSubstitute · Angular 21 (signals, zoneless) + Vitest.

## Layout

```
property-tour-scheduling/
├── docs/                       user story
└── src/
    ├── backend/                Tours.sln
    │   ├── Tours.Domain/              entities + business rules
    │   ├── Tours.Application/         use cases, DTOs, ports
    │   ├── Tours.Infrastructure/      EF Core (ToursDbContext, Configurations/, Repositories/, Migrations/, Seeding/), security, web plumbing
    │   ├── Tours.Api/                 tours (JWT) + properties/slots (public)
    │   ├── Identity.Api/              register / login / me
    │   └── *.Tests                    one test project per layer + HTTP tests per API
    └── frontend/tours-web/     Angular 21 SPA
```

## Run locally

Prerequisites: .NET SDK 10.0.1xx+, SQL Server (LocalDB / Developer / Express), Node 22.12+ with npm 11.

```bash
# 1. Backend: build and test (tests use SQLite in memory, no SQL Server needed)
cd src/backend
dotnet restore
dotnet build
dotnet test

# 2. Point both APIs at your SQL Server if the default doesn't fit
#    default: Server=localhost;Database=ToursDb;Trusted_Connection=True;TrustServerCertificate=True
#    Put yours in Tours.Api/ and Identity.Api/appsettings.Development.local.json (git-ignored):
#    { "ConnectionStrings": { "ToursDb": "Server=localhost,1433;Database=ToursDb;User Id=...;Password=...;TrustServerCertificate=True" } }
#    (dotnet user-secrets works too.)

# 3. Start both APIs (two terminals). In Development, Tours.Api applies migrations and seeds demo data.
dotnet run --project Tours.Api        # http://localhost:5080  (API reference: /scalar)
dotnet run --project Identity.Api     # http://localhost:5090  (API reference: /scalar)

# 4. Frontend
cd ../frontend/tours-web
npm install
npm start                             # http://localhost:4200
```

### Demo credentials

| Agent | Email | Password |
|---|---|---|
| Dana Demo (has 5 seeded tours) | `demo.agent@toursdemo.dev` | `Demo1234!` |
| Sam Second (owns one tour; use it to show the 404 rule) | `second.agent@toursdemo.dev` | `Demo1234!` |

Seeded properties: 5 active, 1 inactive. Seeded tours are always on the next business days.

## API

| Method | Route | Auth | Notes |
|---|---|---|---|
| POST | `/api/auth/register` | public | 201 + JWT; 409 if the email exists; password ≥ 8 with a letter and a digit |
| POST | `/api/auth/login` | public | 200 + JWT; 401 on bad credentials (same message for unknown email) |
| GET | `/api/auth/me` | JWT | The signed-in agent |
| GET | `/api/properties` | public | Active properties |
| GET | `/api/properties/{id}/slots?date=yyyy-MM-dd` | public | 9 hourly slots (office time zone) with availability |
| GET | `/api/tours?status=Scheduled` | JWT | My tours ordered by date; optional status filter |
| GET | `/api/tours/{id}` | JWT | 404 if it isn't mine |
| POST | `/api/tours` | JWT | 201; prospect matched by email or created; 400 rule broken; 409 slot taken |
| PUT | `/api/tours/{id}` | JWT | Reschedule/edit a Scheduled tour; same rules |
| PATCH | `/api/tours/{id}/status` | JWT | `{ "status": "Completed" \| "Cancelled" }`; final tours are locked |
| DELETE | `/api/tours/{id}` | JWT | 204 |

Errors are `application/problem+json` with a `code` field (400 validation/business rule, 401, 404, 409).
Try the calls in `src/backend/Tours.Api/Tours.Api.http`.

## Configuration

| Key | Default | |
|---|---|---|
| `ConnectionStrings:ToursDb` | local SQL Server | both APIs |
| `Jwt:Issuer` / `Jwt:Audience` | `identity-api` / `tours-api` | both APIs, must match |
| `Jwt:SigningKey` | dev-only key in `appsettings.Development.json` | **set a secret in other environments** (32+ chars) |
| `BusinessHours:TimeZone` / `OpensAt` / `ClosesAt` | `America/Bogota` / `09:00` / `18:00` | Tours.Api |
| `Seed:DemoData` / `Seed:ApplyMigrations` | `true` / `true` in Development | Tours.Api |
| `Cors:AllowedOrigins` | `http://localhost:4200` | add the SPA origin when it is hosted elsewhere |
