# Task Management System

**English** | [Türkçe](README.tr.md)

A RESTful task management API built with **ASP.NET Core 8** following **Clean Architecture** and **CQRS** principles.
Admins create projects and assign tasks; users track and update the tasks assigned to them and discuss them through comments.

> This is a learning and portfolio project, used to practise modern .NET patterns and tooling.

## Features

- **Authentication**: JWT access tokens with refresh token rotation, logout and token revocation
- **Token security**: refresh tokens are stored only as SHA-256 hashes; reusing an already rotated token revokes
  all of the user's sessions, and concurrent use of the same token is rejected with optimistic concurrency
- **Rate limiting**: login and refresh endpoints are limited per IP address (`429 Too Many Requests`)
- **Role-based authorization**: `Admin` and `User` roles, with resource-level checks (users only see their own tasks)
- **Projects, tasks and comments**: full CRUD, task status workflow (`Todo → InProgress ⇄ Completed`)
- **Filtering, sorting and pagination** on list endpoints
- **Validation** with FluentValidation in a MediatR pipeline behavior
- **Consistent error responses** using RFC 7807 `ProblemDetails`
- **Data integrity in the database**: case-insensitive (`citext`) unique e-mail, user name, project name and
  task title (per project); unique index violations are returned as `409 Conflict` instead of `500`
- **Auditing and soft delete**: `CreatedBy/At`, `UpdatedBy/At`, `DeletedBy/At` filled automatically by an EF Core interceptor; deleted records are hidden by a global query filter.
  Deleting a project also soft deletes its tasks and comments in the same transaction
- **Structured logging** with Serilog (console and rolling file)

## Tech Stack

| Area | Technology |
|---|---|
| Framework | .NET 8, ASP.NET Core Web API |
| Data access | Entity Framework Core 8, PostgreSQL 16 (Npgsql) |
| Application | MediatR (CQRS), FluentValidation |
| Security | JWT Bearer, BCrypt password hashing |
| Logging | Serilog |
| API docs | Swagger / OpenAPI |
| Testing | xUnit, Moq, FluentAssertions |
| Infrastructure | Docker Compose |

## Architecture

```mermaid
flowchart TD
    API[API<br/>Controllers, exception handling, current user]
    APP[Application<br/>Commands, queries, validators, abstractions]
    DOM[Domain<br/>Entities, enums, constants]
    PER[Persistence<br/>EF Core, repositories, migrations, seed]
    INF[Infrastructure<br/>JWT, refresh tokens, password hashing]

    API --> APP
    API --> PER
    API --> INF
    APP --> DOM
    PER --> APP
    INF --> APP
```

Dependencies point inwards: **Domain** depends on nothing, **Application** depends only on Domain and defines interfaces
(repositories, token services) that **Persistence** and **Infrastructure** implement. **API** wires everything together.

```
src/
  TaskManagementSystem.API/             # Controllers, middleware, Program.cs
  TaskManagementSystem.Application/     # Features/<Area>/{Commands,Queries}, behaviors, exceptions
  TaskManagementSystem.Domain/          # Entities, enums, constants
  TaskManagementSystem.Infrastructure/  # Authentication and security services
  TaskManagementSystem.Persistence/     # DbContext, configurations, repositories, migrations
tests/
  TaskManagementSystem.Application.Tests/
```

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker](https://www.docker.com/) (for PostgreSQL)

### 1. Start the database

```bash
cp .env.example .env        # then set POSTGRES_PASSWORD in .env
docker compose up -d
```

### 2. Configure secrets

Secrets are never stored in the repository. For local development they are kept in
[.NET User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets):

```bash
cd src/TaskManagementSystem.API

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=TaskManagementDB;Username=postgres;Password=<your-password>"
dotnet user-secrets set "Jwt:SecretKey" "$(openssl rand -base64 48)"
dotnet user-secrets set "Seed:AdminPassword" "<admin-password>"
```

On Windows (PowerShell), generate the JWT key with:

```powershell
dotnet user-secrets set "Jwt:SecretKey" ([Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(48)))
```

In other environments provide the same keys as environment variables
(for example `Jwt__SecretKey`, `ConnectionStrings__DefaultConnection`) or through a secret store such as Azure Key Vault.

### 3. Run the API

```bash
dotnet run --project src/TaskManagementSystem.API
```

In the `Development` environment the API applies pending migrations and seeds the `Admin` and `User` roles
plus an admin account on startup.

Swagger UI: <http://localhost:5052/swagger>

Sign in with `admin@test.com` and the password you set in `Seed:AdminPassword`, then use the access token
with the **Authorize** button in Swagger.

### 4. Run the tests

```bash
dotnet test
```

## API Overview

| Method | Endpoint | Access | Description |
|---|---|---|---|
| POST | `/api/auth/login` | Anonymous, rate limited | Get access and refresh tokens |
| POST | `/api/auth/refresh` | Anonymous, rate limited | Rotate the refresh token |
| POST | `/api/auth/logout` | Anonymous | Revoke a refresh token |
| POST | `/api/users` | Admin | Create a user |
| GET | `/api/projects` | Authenticated | List projects (paged, filterable) |
| GET | `/api/projects/{id}` | Authenticated | Get a project |
| POST | `/api/projects` | Admin | Create a project |
| PUT | `/api/projects/{id}` | Admin | Update a project |
| DELETE | `/api/projects/{id}` | Admin | Delete a project with its tasks and comments (soft delete) |
| GET | `/api/taskitems` | Authenticated | List tasks (paged, filterable) |
| GET | `/api/taskitems/{id}` | Authenticated | Get a task |
| POST | `/api/taskitems` | Admin | Create and assign a task |
| PUT | `/api/taskitems/{id}` | Admin | Update a task |
| PATCH | `/api/taskitems/{id}/status` | Assignee or Admin | Change task status |
| DELETE | `/api/taskitems/{id}` | Admin | Delete a task (soft delete) |
| GET | `/api/taskcomments?taskItemId={id}` | Assignee or Admin | List comments of a task |
| POST | `/api/taskcomments` | Assignee or Admin | Add a comment |
| DELETE | `/api/taskcomments/{id}` | Comment author | Delete a comment |

Non-admin users only see the projects and tasks that are assigned to them.

## Roadmap

- [x] Hashed refresh tokens and reuse detection, login rate limiting
- [x] Case-insensitive unique constraints enforced by the database
- [ ] CI pipeline with GitHub Actions
- [ ] Integration tests with Testcontainers
- [ ] Health checks
- [ ] Upgrade to .NET 10 with built-in OpenAPI and Scalar
- [ ] .NET Aspire for local orchestration and observability
