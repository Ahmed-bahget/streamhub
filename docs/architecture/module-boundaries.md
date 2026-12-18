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

## 3) Folder Structure (Target Now)

Use the existing layer projects and place module code inside each one. (Full tree: `docs/architecture/backend-folder-structure.md`)

```text
src/backend/
  StreamHub.Api/
    Modules/
      Auth/
      Streams/
      Chat/
      Uploads/
      MediaIntegration/
  StreamHub.Application/
    Common/
    Modules/
      Auth/
      Streams/
      Chat/
      Uploads/
      MediaIntegration/
  StreamHub.Domain/
    Common/
    Modules/
      Auth/
      Streams/
      Chat/
      Uploads/
      MediaIntegration/
  StreamHub.Infrastructure/
    Persistence/
    Services/
    Modules/
      Auth/
      Streams/
      Chat/
      Uploads/
      MediaIntegration/
  StreamHub.sln
```

## 4) MVP Pragmatic Compromise

For the first implementation steps (to move fast):
- Keep the existing single-project solution structure.
- Add module folders/namespaces first (e.g., `StreamHub.Domain/Modules/Auth/...`, `StreamHub.Application/Modules/Auth/...`).
- Keep boundaries clear (ownership + no direct cross-module data access shortcuts).
- Move existing scaffolded code gradually; no big-bang refactor.

## 5) Future Option (Only if needed later)
If module isolation becomes painful at scale, we may split into separate projects per module. This is **not** the MVP structure and should be revisited only with a clear need (and a new ADR).