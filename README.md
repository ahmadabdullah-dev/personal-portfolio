# Personal Brand Portfolio

ASP.NET Core 10 Web API and React portfolio platform to show skills, blog posts, translation services, translation samples, and contact inquiries.

## Features

- Password + one-time email verification code login with ASP.NET Core Identity, account lockout (10 attempts / 3 minutes), and fixed-window rate limiting (`5` requests per `10` seconds)
- Role and admin account seeding (`Admin`) on application startup
- Blog CRUD with pagination, slug lookup, and Cloudinary image upload/cleanup
- Translation services and translation sample case studies with pagination, slug/ID lookup, and Cloudinary image/document uploads
- Skills catalog grouped and sorted by category and name
- Contact form persistence with SMTP email notifications
- OpenAPI specification and Scalar API reference UI in Development
- `/health` endpoint checking application liveness and PostgreSQL readiness
- React + TypeScript + Material UI frontend in `WEB/`

## Tech Stack

- **Backend:** ASP.NET Core on `.NET 10` (`net10.0`)
- **Database & Auth:** PostgreSQL, Entity Framework Core 10 (`Npgsql.EntityFrameworkCore.PostgreSQL`), ASP.NET Core Identity
- **API Docs:** `Microsoft.AspNetCore.OpenApi`, `Scalar.AspNetCore`
- **Health Checks:** `Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore`, `AspNetCore.HealthChecks.NpgSql`
- **Email & Media:** `MailKit` / `MimeKit` (SMTP), `CloudinaryDotNet`
- **Testing:** `xUnit`, `NSubstitute`, `coverlet.collector`
- **Frontend (`WEB/`):** React 19, TypeScript, Vite, Material UI, TanStack React Query, React Router, Axios

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- PostgreSQL
- EF Core CLI (`dotnet tool install --global dotnet-ef`)
- Cloudinary account and SMTP credentials
- Node.js and npm (only if running the `WEB/` frontend)

### Clone

```bash
git clone https://github.com/ahmadabdullah-dev/personal-portfolio.git
cd personal-portfolio
```

### Configuration

`API/API.csproj` is already configured with a `UserSecretsId`. Set all required secret values from the repository root using `dotnet user-secrets` (non-secret SMTP defaults `smtpServer: smtp.gmail.com`, `Port: 465`, and `EnableSsl: true` are in `API/appsettings.json`):

```bash
dotnet user-secrets --project API set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=portfolio_db;Username=postgres;Password=YOUR_DB_PASSWORD"

dotnet user-secrets --project API set "CloudinaryConfigurations:CloudName" "YOUR_CLOUD_NAME"
dotnet user-secrets --project API set "CloudinaryConfigurations:ApiKey" "YOUR_API_KEY"
dotnet user-secrets --project API set "CloudinaryConfigurations:ApiSecret" "YOUR_API_SECRET"

dotnet user-secrets --project API set "EmailConfiguration:From" "noreply@example.com"
dotnet user-secrets --project API set "EmailConfiguration:UserName" "YOUR_SMTP_USERNAME"
dotnet user-secrets --project API set "EmailConfiguration:Password" "YOUR_SMTP_PASSWORD"

dotnet user-secrets --project API set "ReceiverConfiguration:Email" "owner@example.com"

dotnet user-secrets --project API set "Seed:Admin:Email" "admin@example.com"
dotnet user-secrets --project API set "Seed:Admin:Password" "ChangeMe123!"
```

> The seeded admin password must satisfy Identity policy: at least 8 characters, with uppercase, lowercase, and a digit.

### Database Setup

Apply the EF Core migrations from the repository root:

```bash
dotnet ef database update --project API
```

### Run

Start the API with the HTTPS launch profile (`https://localhost:7000` and `http://localhost:5000`):

```bash
dotnet run --project API --launch-profile https
```

The CORS policy (`AllowWeb`) permits `https://localhost:3000`. To run the frontend separately:

```bash
cd WEB
npm install
npm run dev
```

## Monitoring

The API exposes Prometheus metrics at `/metrics` using `prometheus-net.AspNetCore`, reporting request counts, durations, and app/database health status.

```bash
dotnet run --project API --urls "https://0.0.0.0:7123"
```

Open `https://localhost:7123/metrics` to view raw metrics. Prometheus and Grafana configuration lives in `API/Monitoring/`.

## API Overview

In `Development`, OpenAPI JSON is served at `/openapi/v1.json` and interactive Scalar docs are available at `https://localhost:7000/scalar` (or `http://localhost:5000/scalar`).

| Method | Route | Auth | Description |
| --- | --- | --- | --- |
| `POST` | `/api/auth/request-login` | No (rate-limited) | Validates credentials and emails login code |
| `POST` | `/api/auth/login` | No (rate-limited) | Verifies login code and signs in via cookie |
| `POST` | `/api/auth/logout` | Yes | Signs out the current user |
| `GET` | `/api/user/current` | Yes | Returns current user email and role |
| `GET` | `/api/blogs/get-all` | No | Returns paginated blogs |
| `GET` | `/api/blogs/get-by-slug/{slug}` | No | Returns a blog by slug |
| `POST` | `/api/blogs/add` | No (`[Authorize]` commented out) | Adds a blog (`multipart/form-data`) |
| `PUT` | `/api/blogs/update` | No (`[Authorize]` commented out) | Updates a blog (`multipart/form-data`) |
| `DELETE` | `/api/blogs/delete/{id}` | No (`[Authorize]` commented out) | Deletes a blog |
| `GET` | `/api/skills/all` | No | Returns all skills sorted by category and name |
| `POST` | `/api/skills/add` | Yes | Adds a skill |
| `DELETE` | `/api/skills/delete` | Yes | Deletes a skill |
| `GET` | `/api/contact/get-contacts` | No | Returns paginated contact messages |
| `POST` | `/api/contact/create` | No | Saves a contact message and sends email |
| `GET` | `/api/translation/get-translations` | No | Returns paginated translations |
| `GET` | `/api/translation/get-translation/{id}` | No | Returns a translation by ID |
| `GET` | `/api/translation/get-translation-by-slug/{slug}` | No | Returns a translation by slug |
| `POST` | `/api/translation/add-translation` | No (`Admin` auth commented out) | Adds a translation (`multipart/form-data`) |
| `PUT` | `/api/translation/update-translation/{id}` | No (`Admin` auth commented out) | Updates a translation (`multipart/form-data`) |
| `DELETE` | `/api/translation/delete-translation/{id}` | No (`Admin` auth commented out) | Deletes a translation |
| `GET` | `/api/translation/get-translation-samples` | No | Returns paginated translation samples |
| `GET` | `/api/translation/get-translation-sample-by-slug/{slug}` | No | Returns a translation sample by slug |
| `POST` | `/api/translation/add-translation-sample` | No (`Admin` auth commented out) | Adds a translation sample (`multipart/form-data`) |
| `PUT` | `/api/translation/update-translation-sample` | No (`Admin` auth commented out) | Updates a translation sample (`multipart/form-data`) |
| `DELETE` | `/api/translation/delete-translation-sample/{id}` | No (`Admin` auth commented out) | Deletes a translation sample |
| `GET` | `/api/system/is-db-connected` | No | Returns `true` or `false` for DB connectivity |

## Health Check

`GET /health` is anonymous and runs two checks: `self` (liveness) and `postgres` (EF Core `ApplicationDbContext` readiness).

- **200 OK:** Both `self` and `postgres` report `Healthy`.
- **503 Service Unavailable:** `postgres` reports `Unhealthy` (for example, when PostgreSQL is unreachable).

Example response:

```json
{
  "status": "Healthy",
  "checks": {
    "self": "Healthy",
    "postgres": "Healthy"
  },
  "timestamp": "2026-12-12T13:30:00.0000000Z"
}
```

## Logging

Serilog (`WriteTo.Console()` and `WriteTo.GrafanaLoki("http://localhost:3100")`) sends structured logs labeled `app="portfolio-api"` to Loki. `API/appsettings.json` sets the default level to `Information` and overrides `Microsoft.AspNetCore`, `Microsoft.EntityFrameworkCore`, and `System` to `Warning`. Services (`AuthService`, `EmailService`) do not log passwords, verification codes, or full email addresses.

Start the monitoring stack (Prometheus, Loki, Grafana):

```bash
cd API/Monitoring
docker compose up -d
```

Start the API from the repository root:

```bash
dotnet run --project API --urls "https://0.0.0.0:7123"
```

Open Grafana at `http://localhost:3001` and navigate to the pre-provisioned **API Logs** dashboard (`http://localhost:3001/d/api-logs/api-logs`).

Example LogQL queries:

```logql
{app="portfolio-api"}
{app="portfolio-api", level="error"}
{app="portfolio-api"} |= "login"
```

## Tests and CI

Run the unit test suite from the repository root:

```bash
dotnet test
```

The `API_Test` project uses xUnit and NSubstitute mocks across 8 tests:

- `EmailServiceTests` (4 tests): invalid recipient parsing, SMTP failure propagation, token generation for `LoginConfirmation`, and alternate recipient handling for `ChangeEmail`.
- `SkillsServiceTests` (4 tests): skill creation success, database exception handling without leaking internal errors, missing-skill deletion failure, and sorting by category then name.

GitHub Actions (`.github/workflows/ci.yml`) runs on every `push` to `master` and on every `pull_request` using `ubuntu-latest` and `.NET 10.0.x` to execute `dotnet restore`, `dotnet build --no-restore -c Release`, and `dotnet test --no-build -c Release`.


## Project Structure

```text
personal-portfolio/
├── API/                        # ASP.NET Core 10 Web API (Controllers, Services, Infrastructure, Entities, Dtos, Common)
│   └── Monitoring/             # Docker Compose, Prometheus config, and Grafana provisioning
├── API_Test/                   # xUnit unit tests for API services
├── WEB/                        # React + TypeScript + Vite frontend
├── .github/workflows/ci.yml    # GitHub Actions CI pipeline
└── personal-brand-portfolio.slnx
```
