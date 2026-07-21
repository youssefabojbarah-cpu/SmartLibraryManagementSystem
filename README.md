# Smart Library Management System

A layered library management system built with C# and .NET, using Repository Pattern, Dependency Injection, and **SQL Server / ADO.NET** persistence.

## Features

- Book Management
- User Management
- Category Management
- Borrow & Return Books (transactional)
- SQL Server Persistence (ADO.NET)
- Console UI

## Architecture

```text
Presentation
    ↓
Application
    ↓
Infrastructure
    ↓
Domain
```

## Technologies

- C# / .NET 10
- SQL Server
- ADO.NET (Microsoft.Data.SqlClient)
- Repository Pattern
- Dependency Injection
- Git Flow

## Project Structure

```text
SmartLibraryManagementSystem
│
├── SmartLibraryManagementSystem.Domain
├── SmartLibraryManagementSystem.Application
├── SmartLibraryManagementSystem.Infrastructure
├── SmartLibraryManagementSystem.Presentation
├── Database
│   ├── 01_CreateDatabase.sql
│   ├── 02_CreateTables.sql
│   ├── 03_Constraints.sql
│   └── 04_SeedData.sql
└── docs
```

## Getting Started

1. Run the scripts inside `Database/` in order (01 → 04) against your local SQL Server instance.
2. Update the connection string in `Program.cs` if needed:
   ```
   Server=.;Database=SmartLibraryDB;Trusted_Connection=True;TrustServerCertificate=True;
   ```
3. Build and run `SmartLibraryManagementSystem.Presentation`.

## Documentation

See:

```text
docs/TechnicalDocumentation.md
```

## Future Improvements

- Entity Framework Core (as an alternative mapping layer)
- ASP.NET Core Web API
- JWT Authentication
- Unit Testing (repositories are interface-based and easily mockable)
- Swagger
- DI Container (Microsoft.Extensions.DependencyInjection)
