# .NET Observability API

A production-oriented ASP.NET Core Web API built with .NET 10, PostgreSQL, Serilog, and OpenTelemetry. Exploring structured logging, distributed tracing, metrics, and application monitoring.

## Tech Stack

- **Backend:** ASP.NET Core Web API, C#
- **Database:** PostgreSQL, Entity Framework Core
- **Logging:** Serilog
- **Observability:** OpenTelemetry
- **Monitoring:** Prometheus, Grafana (planned)
- **Tracing:** Jaeger (planned)
- **Infrastructure:** Docker

## Features

- RESTful CRUD operations.
- PostgreSQL integration with EF Core.
- Structured logging with Serilog.
- Automatic HTTP request logging.
- OpenTelemetry tracing and metrics instrumentation.
- Console and rolling file log outputs.

## Getting Started

**1. Clone the repository**

```bash
git clone https://github.com/Pratheesh18/dotnet-observability-api.git
cd dotnet-observability-api
```

**2. Configure database credentials**

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=products_db;Username=YOUR_USERNAME;Password=YOUR_PASSWORD"
```

**3. Apply migrations**

```bash
dotnet ef database update
```

**4. Run the application**

```bash
dotnet run
```

## Roadmap

- [ ] PostgreSQL distributed tracing.
- [ ] Jaeger integration.
- [ ] Prometheus metrics collection.
- [ ] Grafana monitoring dashboards.
- [ ] Docker Compose infrastructure.
- [ ] Health checks and centralized exception handling.
- [ ] Integration testing.
