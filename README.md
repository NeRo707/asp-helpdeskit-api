# HelpdeskIT API

Backend API for a helpdesk and IT asset management system. This project handles authentication, user management, ticket workflows, asset inventory, and location tracking for internal support operations.

## Stack

- ASP.NET Core Web API on .NET 10
- Entity Framework Core for data access
- PostgreSQL via Npgsql
- JWT bearer authentication
- BCrypt.Net-Next for password hashing
- Scalar for API documentation in development
- CORS support for frontend apps running on localhost ports such as 3000 and 5173

## Features

- User registration and login
- JWT-based authentication and authorization
- User CRUD operations
- Ticket creation and updates
- Building and room management
- Computer, network device, and peripheral inventory tracking
- Asset history tracking
- API routes organized by domain area

## Project structure

- `Controllers/` — HTTP endpoints for auth, users, tickets, locations, and assets
- `Services/` — business logic layer
- `Interfaces/` — service contracts
- `Data/` — EF Core context and persistence setup
- `Models/` — domain entities and enums
- `DTO/` — request and response models
- `Migrations/` — EF Core migration files
- `Properties/` — launch settings
- `Program.cs` — application startup, authentication, CORS, and dependency injection

## Prerequisites

- .NET 10 SDK
- PostgreSQL database instance
- Optional: pgAdmin or another PostgreSQL client

## Configuration

This project expects a PostgreSQL connection string and a JWT secret.

Use .NET user secrets at development time:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=helpdeskit;Username=postgres;Password=postgres"
dotnet user-secrets set "JwtSettings:Secret" "replace-with-a-long-random-secret-key"
```

You can also set values in `appsettings.json` or environment variables, depending on your deployment setup.

## Database setup

Restore packages and apply migrations:

```bash
dotnet restore
dotnet ef database update
```

If `dotnet ef` is not available, install the EF Core CLI:

```bash
dotnet tool install --global dotnet-ef
```

## Run locally

```bash
dotnet run
```

The API will start using the configured ASP.NET Core settings. In development, OpenAPI and Scalar docs are exposed automatically.

## API docs

When running in development mode, the app exposes:

- OpenAPI JSON: `/openapi/v1.json`
- Scalar UI: `/scalar`

## Authentication

The backend uses JWT bearer authentication. Protected endpoints require a valid token issued by the auth flow in the API.

## Notes

This repository is structured as a backend-only solution. The application is designed to serve a frontend through CORS and expose domain-specific endpoints for helpdesk operations.
