# Backend Folder Structure (Pragmatic)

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

## Target (Modular Monolith, Pragmatic)

We will organize code by **module first**, then by layer inside the module.

```text
src/backend/
  StreamHub.Api/
    Modules/
      Auth/
        AuthController.cs
      Streams/
        StreamsController.cs
      Chat/
        StreamHub.cs (SignalR Hub)
      Uploads/
        UploadsController.cs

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
      Chat/
      Uploads/
      MediaIntegration/

  StreamHub.Domain/
    Common/
    Modules/
      Auth/
        Entities/
        Rules/
      Streams/
      Chat/
      Uploads/

  StreamHub.Infrastructure/
    Persistence/
      AppDbContext.cs
      Migrations/
      Configurations/
    Modules/
      Auth/
      Streams/
      Chat/
      Uploads/
      MediaIntegration/
    Services/
      Storage/
      Media/
      Auth/
```

## Rules
- `Domain` does not reference EF Core, ASP.NET, SignalR, MinIO SDKs.
- `Application` defines interfaces (e.g., repositories/services) and use cases.
- `Infrastructure` implements interfaces and contains framework-specific code.
- `Api` maps HTTP/SignalR requests to Application use cases.

## Naming Guidance
- Use case names: `CreateStream`, `StartStream`, `SendComment`, `UploadFile`.
- Interfaces: `I*Service`, `I*Repository`, `I*Provider`.
- DTOs end with `Request`, `Response`, or `Dto` consistently (pick per endpoint type).

## Migration Plan (No Big Bang)
1. Keep current projects.
2. Add module folders/namespaces for new features.
3. Move existing scaffolded entities/DTOs into module folders gradually.
4. Split into per-module projects only if/when complexity justifies it.