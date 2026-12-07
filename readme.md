# Restaurant Management System (ASP.NET Core & EF Core)

![.NET](https://img.shields.io/badge/.NET-512BD4?style=flat&logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Web%20API-blue?style=flat)
![Entity Framework Core](https://img.shields.io/badge/EF%20Core-Code--First-green?style=flat)
![JWT](https://img.shields.io/badge/Auth-JWT%20Bearer-black?style=flat)
![Mapster](https://img.shields.io/badge/Mapping-Mapster-orange?style=flat)

A layered, RESTful restaurant order and table management backend built with **ASP.NET Core Web API** and **Entity Framework Core**. Designed with clean separation of concerns, interface-driven business services, JWT Bearer authentication, Mapster DTO mapping, centralized `ProblemDetails` exception handling, and comprehensive XML/OpenAPI documentation.

> 🚧 **Project Status:** Active Development — The database layer, domain services, and RESTful Web API are complete. A client frontend application is currently in progress.

<!-- Uncomment once you add a Swagger/OpenAPI UI screenshot to docs/swagger.png -->
<!-- ![Swagger UI](docs/swagger.png) -->

---

## 🏗️ Solution Architecture

The solution (`Restaurant.slnx`) is organized into four decoupled projects following a clean layered architecture:

```text
Restaurant.slnx
├── Restaurant.WebApi/       # REST API controllers, JWT auth, global exception handling, OpenAPI
├── Restaurant.DataAccess/   # EF Core DbContext, domain models, migrations, business services
├── Restaurant.Shared/       # Shared Request/Response DTOs
└── Restaurant.Console/      # Console testing client
```

## 📄 Documentation

Detailed system documentation (in Hungarian) — including the **database ER diagram**, **order lifecycle state machine**, user roles, and architectural decisions — is available here:

👉 **[Read Full Documentation (PDF)](docs/Dokumentacio.pdf)**