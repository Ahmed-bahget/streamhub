# Module Boundaries (Modular Monolith)

This document defines the initial backend module boundaries for StreamHub.

## 1) Modules (Initial)

### Auth
**Responsibility**
- User registration/login/logout
- JWT + refresh token flow
- Current user profile (`/me`)
- Role management (admin actions)

**Owns data**
- `users`
- `refresh_tokens`

**Publishes/Provides**
- AuthN/AuthZ context (user identity, roles)
- User profile lookups (limited contract)

---

### Streams
**Responsibility**
- Stream CRUD
- Stream lifecycle (draft/live/ended)
- Stream metadata (title, description, visibility, playback/vod URLs)
- Stream listing/details

**Owns data**
- `streams`
- `stream_sessions`

**Depends on**
- Auth (owner identity/roles)
- Uploads (thumbnail reference)
- MediaIntegration (ingest info / playback state)

---

### Chat
**Responsibility**
- Comments, replies
- Reactions
- Realtime hub events (SignalR)
- Moderation actions (delete comment, mute/ban policy hooks)

**Owns data**
- `comments`
- `reactions`
- moderation-related tables (if added)

**Depends on**
- Auth (user identity/roles)
- Streams (stream existence/status/permissions)

---

### Uploads
**Responsibility**
- Upload validation and storage
- Attachment metadata
- Secure file access URLs

**Owns data**
- `uploads`

**Depends on**
- Auth (owner identity)
- Streams/Chat (optional linking rules)

---

### MediaIntegration
**Responsibility**
- Integration with media server (SRS/LiveKit/etc.)
- RTMP ingest info / WebRTC tokens
- Webhook handling (stream started/ended, recording ready)
- Mapping provider events to stream/VOD status updates

**Owns data**
- Provider-specific metadata (can start inside `streams`/`stream_sessions`, then split if needed)

**Depends on**
- Streams (state transitions)
- Auth (permission checks for ingest/token requests)

## 2) Dependency Rules (Practical)

- A module can **read/write its own tables**.
- A module should **not directly modify another module's tables** except through an explicit service/contract.
- Cross-module synchronous calls go through interfaces in `Application` (e.g., `IStreamAccessService`, `IUserContext`).
- Realtime events are published from application/use-case logic, not directly from EF entities.

## 3) Suggested Folder Structure (Backend)

```text
src/backend/
  StreamHub.Api/                 # Host, controllers, hubs, DI setup
  StreamHub.Application/         # Shared abstractions (optional) / composition
  StreamHub.Domain/              # Shared primitives only (or minimal)
  StreamHub.Infrastructure/      # Shared infra wiring (DbContext, providers)

  (Target structure as code grows)
  Modules/
    Auth/
      Auth.Domain/
      Auth.Application/
      Auth.Infrastructure/
      Auth.Api/
    Streams/
      Streams.Domain/
      Streams.Application/
      Streams.Infrastructure/
      Streams.Api/
    Chat/
    Uploads
    MediaIntegration
```

## 4) MVP Pragmatic Compromise

For the first implementation steps (to move fast):
- Keep the existing single-project solution structure.
- Introduce module folders/namespaces first:
  - `StreamHub.Domain/Modules/Auth/...`
  - `StreamHub.Application/Modules/Auth/...`
  - etc.
- Extract to separate projects per module only when the codebase grows enough to justify it.

This keeps the monolith simple now while preserving clean boundaries.