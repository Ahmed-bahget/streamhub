# StreamHub Working Agreement

This document defines how we work on StreamHub (process + engineering conventions). The goal is to keep the project organized, reviewable, and easy to evolve.

## 1) Workflow (GitHub)

### Branching
- `main` is the stable branch.
- No direct pushes to `main` (use Pull Requests).
- Create a branch per task/slice.

**Branch naming**
- `feature/<short-name>` — product/code feature
- `fix/<short-name>` — bug fix
- `docs/<short-name>` — documentation
- `chore/<short-name>` — tooling/config/cleanup

### Commits
- Small, focused commits.
- Prefer clear messages:
  - `feat: ...`
  - `fix: ...`
  - `docs: ...`
  - `chore: ...`
  - `refactor: ...`
  - `test: ...`

### Pull Requests
- One PR = one task/slice.
- Keep PRs small and reviewable.
- Use the PR template.
- Merge on GitHub after review (preferred over local merge to `main`).
- Delete branch after merge.

## 2) Definition of Ready (before coding)
A task is ready when:
- The goal is clear.
- Acceptance criteria are written.
- Scope is small enough for one PR/slice.
- Dependencies are known (DB, API, UI, external service).

## 3) Definition of Done (before merge)
A task is done when:
- Code/docs match the task scope.
- Build passes locally.
- Tests added/updated when applicable.
- Manual test steps are included in PR.
- No secrets committed.
- Docs updated (if behavior/architecture changed).

## 4) Architecture Agreement (Adopted)

**Adopted:** `Modular Monolith + Clean Architecture (Pragmatic)`

- Single deployable backend (ASP.NET Core) with clear module boundaries.
- Modules (initial): `Auth`, `Streams`, `Chat`, `Uploads`, `MediaIntegration`.
- Clean Architecture dependency direction inside modules:
  - `Domain` has no dependency on frameworks/infrastructure.
  - `Application` depends on `Domain`.
  - `Infrastructure` implements `Application` interfaces.
  - `API/Presentation` depends on `Application` (and wiring uses Infrastructure).

**Important:** Media server (SRS/LiveKit) is a separate runtime component (data plane), even if backend code is a monolith.

## 5) Code Organization Rules (Pragmatic)

- Controllers/Hubs should be thin (validate input, call use case/service, map response).
- Business rules go in Domain/Application, not in controllers.
- Infrastructure details (EF, Redis, MinIO, HTTP clients) stay in Infrastructure.
- Cross-module calls should go through explicit interfaces/contracts (avoid reaching into another module's DbContext/entities directly).
- Prefer vertical slices for delivery (UI + API + DB + tests for one feature).

## 6) API & Contract Conventions

- Base path: `/api/v1`
- JSON over HTTPS.
- Auth: JWT Bearer (access token) + refresh token.
- Errors: RFC7807 `ProblemDetails` + stable `code` field.
- Pagination: cursor-based for lists/comments.
- Timestamps: UTC ISO-8601.
- Realtime: SignalR hub at `/hubs/stream`.

## 7) Data & Storage Conventions

- PostgreSQL: metadata (users, streams, comments, reactions, uploads metadata).
- Redis: presence, rate limits, idempotency keys, SignalR backplane (later/when needed).
- Object Storage (MinIO/S3): thumbnails, attachments, VOD/HLS assets.
- No binary media/files stored in PostgreSQL.
- Use EF Core migrations for schema changes.

## 8) Security & Config Conventions

- Never commit secrets.
- Use `.env` / user-secrets for local config.
- Validate uploads server-side (size, MIME whitelist, magic bytes).
- Apply RBAC/owner checks on protected actions.
- Rate limit sensitive/high-frequency endpoints (auth, chat, uploads).
- Log safely (no passwords, tokens, secrets).

## 9) Testing Conventions

- Unit tests for Domain/Application rules.
- Integration tests for API/DB and hub flows (critical paths).
- E2E/Load tests added progressively for networking/realtime scenarios.
- Every PR should include "How to Test" steps.

## 10) Documentation Conventions

- Update docs when architecture/contracts change.
- Use ADRs for important architecture decisions (`docs/adr/`).
- Keep phase docs in `docs/phases/` as the design history.

## 11) Terminology (to avoid confusion)

- **Domain Rule**: business rule (e.g., only owner can start stream).
- **Authorization Policy**: permission rule (e.g., role must be Streamer/Admin).
- **Validation/Rate-Limit Policy**: input or traffic control rule.
- **Use Case / Application Service**: orchestration of a business action.

## 12) Initial Delivery Strategy

1. Lock high-level architecture and conventions.
2. Build a walking skeleton (API + DB + frontend shell).
3. Deliver vertical slices in order:
   - Auth
   - Streams
   - Uploads
   - Chat/Realtime
   - Live ingest/playback
   - VOD + hardening/tests
