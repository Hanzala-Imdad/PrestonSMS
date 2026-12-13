# PrestonSMS — Student Management System

A C# console-based Student Management System built to practice maintainable application structure, SQL Server integration, and data-driven workflows.

![C#](https://img.shields.io/badge/C%23-.NET-512BD4?logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)

## Overview

PrestonSMS organizes common student-management operations behind a menu-driven console interface. The codebase separates models, DTOs, service and repository contracts, implementations, and application-facing workflows.

## Engineering concepts

- **Data access:** SQL Server with ADO.NET
- **Separation of concerns:** models, DTOs, interfaces, services, and repositories
- **Error handling:** domain-specific exceptions
- **Application workflows:** menus and reporting features
- **Configuration:** connection settings kept outside core business logic

## Architecture at a glance

```mermaid
flowchart TD
    UI[Console UI] --> Services[Service Layer]
    Services --> Contracts[Repository Interfaces]
    Contracts --> Data[SQL Server / ADO.NET]
    Services --> Models[Models and DTOs]
```

## Getting started

1. Clone the repository.
2. Open the solution in Visual Studio.
3. Configure your SQL Server connection using local configuration.
4. Apply the database setup required by the project.
5. Build and run the console application.

> **Configuration note:** Never commit real database credentials. Use local settings or environment variables for secrets.

## Project status

An educational application project that I continue to use to strengthen my C#, SQL Server, and application-architecture skills.

---

*Built as part of my .NET development portfolio.*
