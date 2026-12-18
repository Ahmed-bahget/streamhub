# ADR 0001: Adopt Modular Monolith + Clean Architecture (Pragmatic)

- **Status:** Accepted
- **Date:** 2026-12-19
- **Deciders:** StreamHub team
- **Related:** `docs/phases/04-system-architecture.md`, `docs/working-agreement.md`

## Context

StreamHub is a workshop project (short timeline, small team) that still includes multiple real concerns:
- Auth and roles
- Stream lifecycle and metadata
- Realtime chat/reactions (SignalR)
- Uploads (images/PDF)
- Live streaming integration (WebRTC/RTMP/HLS/VOD) via a media server

We need an architecture that is:
- simple enough to deliver quickly,
- structured enough to avoid spaghetti code,
- aligned with common industry practice,
- flexible for future growth.

## Decision

We will use a **Modular Monolith** backend with **Clean Architecture (pragmatic)**.

### What this means
- One backend deployable (ASP.NET Core API).
- Code organized by business modules:
  - `Auth`
  - `Streams`
  - `Chat`
  - `Uploads`
  - `MediaIntegration`
- Each module follows Clean Architecture boundaries:
  - `Domain` (entities/rules)
  - `Application` (use cases/interfaces/DTOs)
  - `Infrastructure` (EF Core, Redis, storage, media clients)
  - `Api`/Presentation (controllers/hubs)

### Deployment note
The **media server** (e.g., SRS) remains a separate runtime component because it handles media transport/processing (data plane), while ASP.NET Core remains the control plane.

## Why this decision

### Pros
- Faster delivery than microservices for a small team.
- Clear boundaries (modules) reduce coupling.
- Clean Architecture protects business logic from framework/storage details.
- Easier testing (Domain/Application can be tested with fewer dependencies).
- Future path: a module can be extracted later if needed.

### Cons / Tradeoffs
- Requires discipline to enforce boundaries (otherwise it becomes a "messy monolith").
- Slightly more initial structure than a simple CRUD project.
- Some cross-module coordination still exists in one deployable.

## Alternatives considered

### 1) Simple Layered Monolith (Controllers -> Services -> EF)
- **Pros:** fastest to start.
- **Cons:** business rules often leak into controllers/services; weaker boundaries.

### 2) Microservices
- **Pros:** independent scaling/deployment boundaries.
- **Cons:** too much operational complexity for project size/time (networking, observability, deployments, distributed failures).

### 3) Pure Clean Architecture (single global layers, no explicit modules)
- **Pros:** clean dependency direction.
- **Cons:** feature code can become scattered across layers without module ownership.

## Consequences

### Positive
- Better maintainability and onboarding.
- Supports vertical-slice delivery inside a stable structure.
- Fits the workshop goal (clear architecture + networking/testing focus).

### Negative / Risks
- We may over-structure early if we are not pragmatic.
- Module boundaries may need adjustment as we learn.

## Guardrails (to stay pragmatic)
- Do not create abstractions without a real need.
- Keep controllers/hubs thin.
- Start with one DbContext in Infrastructure (MVP), but keep module ownership clear.
- Allow simple solutions first; refactor when duplication/pain appears.
- Use ADRs for major changes (e.g., split media integration, add outbox, etc.).