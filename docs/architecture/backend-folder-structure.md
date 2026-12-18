# Backend Folder Structure (Pragmatic)

This document defines the **backend folder structure** for the adopted architecture: **Modular Monolith + Clean Architecture (pragmatic)**.

## Current (Scaffold)
The repository currently uses a single Clean Architecture solution:

```text
src/backend/
  StreamHub.Api/
  StreamHub.Application/
  StreamHub.Domain/
  StreamHub.Infrastructure/
  StreamHub.sln
```

This is acceptable for bootstrapping.

## Target (Now) — Module folders inside existing layer projects

We will keep the existing layer projects and organize code by **module inside each layer project**.

```text
src/backend/
  StreamHub.Api/
    Modules/
      Auth/
        Controllers/
      Streams/
        Controllers/
      Chat/
        Hubs/
      Uploads/
        Controllers/
      MediaIntegration/
        Controllers/        # webhooks/internal endpoints (if needed)

  StreamHub.Application/
    Common/
      Abstractions/
      Behaviors/
      Models/
    Modules/
      Auth/
        Contracts/
        UseCases/
      Streams/
        Contracts/
        UseCases/
      Chat/
        Contracts/
        UseCases/
      Uploads/
        Contracts/
        UseCases/
      MediaIntegration/
        Contracts/
        UseCases/

  StreamHub.Domain/
    Common/
    Modules/
      Auth/
        Entities/
        Rules/
      Streams/
        Entities/
        Rules/
      Chat/
        Entities/
        Rules/
      Uploads/
        Entities/
        Rules/
      MediaIntegration/
        Entities/
        Rules/

  StreamHub.Infrastructure/
    Persistence/
      AppDbContext.cs
      Migrations/
      Configurations/
    Services/                # shared technical services (if truly cross-cutting)
    Modules/
      Auth/
        Persistence/
        Services/
      Streams/
        Persistence/
        Services/
      Chat/
        Persistence/
        Services/
      Uploads/
        Persistence/
        Services/
      MediaIntegration/
        Persistence/
        Clients/
        Services/
```

> Note: folders are created only when needed. The tree above shows the intended shape, not a requirement to create empty folders now.

## Rules
- `Domain` does not reference EF Core, ASP.NET, SignalR, MinIO SDKs.
- `Application` defines interfaces (e.g., repositories/services) and use cases.
- `Infrastructure` implements interfaces and contains framework-specific code.
- `Api` maps HTTP/SignalR requests to Application use cases.
- Cross-module access goes through explicit contracts/interfaces (no direct cross-module data access shortcuts).

## Naming Guidance
- Use case names: `CreateStream`, `StartStream`, `SendComment`, `UploadFile`.
- Interfaces: `I*Service`, `I*Repository`, `I*Provider`.
- DTOs end with `Request`, `Response`, or `Dto` consistently (pick per endpoint type).

## Migration Plan (No Big Bang)
1. Keep current projects and solution.
2. Add module folders/namespaces for new features.
3. Move existing scaffolded entities/DTOs into module folders gradually.
4. Keep module boundaries clear before adding more features.

## Future Option (Only if needed later)
If the codebase grows and module isolation becomes painful, we may split into **separate projects per module** (e.g. `Auth.Domain`, `Auth.Application`, ...). This is **not** the current MVP structure.