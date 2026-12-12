# المرحلة 9 — Implementation Plan + Testing + Delivery

## 1) MVP Scope (1 Week)
**Must-have**
- Auth + Roles
- Stream create/list/start/end
- RTMP ingest + HLS playback
- Realtime chat (comments/replies/reactions)
- Uploads (image/PDF, 10MB)
- Basic VOD after stream end
- Health checks + basic tests

**Stretch**
- Full WebRTC browser publish/play polish
- Advanced metrics dashboards
- UDP heartbeat PoC service (networking lab)

## 2) Sprint/Day Plan

### Day 1 — Foundation
- Repo structure (backend/frontend/docs)
- Docker Compose: Postgres, Redis, MinIO, SRS
- ASP.NET solution setup (Api/Application/Domain/Infrastructure)
- Auth (register/login/refresh) + roles
- DB migrations

### Day 2 — Streams + Uploads
- Stream CRUD + status endpoints
- Upload endpoint + validation + MinIO integration
- React pages: login, stream list, create stream
- Thumbnail upload UI

### Day 3 — Realtime Chat
- SignalR hub + groups
- Comments/replies/reactions endpoints/events
- Viewer count presence
- React chat UI + optimistic updates/retry

### Day 4 — Live (RTMP/HLS)
- RTMP ingest endpoint (stream key)
- Media server webhook integration
- Live playback page (HLS player)
- Status updates realtime

### Day 5 — VOD + WebRTC (MVP)
- Stream end -> VOD finalize flow
- VOD playback on same page
- Basic WebRTC token/publish/play flow (if time)

### Day 6 — Security + Observability + Tests
- Rate limiting, validation hardening
- Logs/metrics/health checks
- Unit + integration tests

### Day 7 — Load Test + Demo
- k6 scenarios
- Bug fixes
- Demo script and documentation

## 3) Testing Strategy

### Unit Tests (xUnit)
- Auth/password/token logic
- Stream state transitions
- Comment/reaction validation and permissions
- Upload validator (size/type/magic bytes)

### Integration Tests (WebApplicationFactory + Testcontainers)
- Auth endpoints
- Stream CRUD/start/end
- Comments/reactions persistence
- Upload API with storage integration
- Webhook signature validation

### Realtime Tests
- SignalR join/leave
- commentCreated/reactionUpdated broadcast
- reconnect/resync scenario

### E2E (Playwright)
- Register/login
- Create stream + upload thumbnail
- Join stream page
- Send comment/reply/reaction
- End stream and open VOD

### Load Tests (k6)
- 100-300 concurrent SignalR connections
- comment burst (5-20 msg/sec)
- concurrent uploads (valid/invalid cases)

## 4) CI/CD (Basic)
- CI pipeline steps:
  - restore/build backend
  - run unit/integration tests
  - build frontend
  - lint/type check frontend
- Optional: docker image build on main branch

## 5) Delivery Checklist
- [ ] Docker compose up works
- [ ] `.env.example` documented
- [ ] API Swagger available
- [ ] Demo flow passes end-to-end
- [ ] Tests passing
- [ ] Load test report saved
- [ ] Security checks (authz, upload validation, rate limits) verified
- [ ] Docs updated (architecture + phases + runbook)

## 6) Demo Script (Suggested)
1. Register/login as Streamer.
2. Create stream and upload thumbnail.
3. Start stream (RTMP via OBS or configured source).
4. Open viewer page in another browser/session.
5. Send comments/replies/reactions and show realtime updates.
6. Upload PDF/image attachment.
7. End stream and show VOD playback.
8. Show health checks/logs/test results.