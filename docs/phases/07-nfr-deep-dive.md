# المرحلة 7 — Deep Dive (NFRs: Scalability, Security, Reliability, Observability)

## 1) Scalability

### API Layer
- ASP.NET Core API **stateless**.
- JWT auth (no server session dependency).
- Horizontal scaling behind load balancer.

### Realtime
- SignalR hubs with Redis backplane for multi-instance.
- Groups per stream: `stream:{streamId}`.
- Batch/limit reaction updates if needed.

### Media
- Media server منفصل عن API.
- HLS segments/VOD served via HTTP/object storage/CDN.
- WebRTC used for low-latency scenarios; HLS for broader audience.

### Data
- PostgreSQL indexes + cursor pagination.
- Object storage for blobs (not DB).
- Redis for hot/ephemeral data (presence, rate limits, idempotency).

## 2) Security

### Authentication & Authorization
- Password hashing (ASP.NET Identity hasher).
- Access token قصير العمر + refresh token hashed/revocable.
- RBAC roles: Viewer/Streamer/Admin.
- Owner checks للـ stream/comment/upload operations.

### Streaming Security
- Stream key generated randomly, stored hashed, shown once.
- Ingest endpoints protected by role/ownership.
- Media webhooks signed with HMAC secret.

### Upload Security
- Allowlist MIME/types: jpg/png/webp/pdf.
- Max size 10MB.
- Magic bytes verification (not extension only).
- Random storage keys (UUID).
- Private bucket + signed URLs / protected endpoint.
- File metadata stored in DB; no executable serving.

### App Security
- Input validation on all endpoints.
- Output encoding/default React escaping (prevent XSS).
- Rate limiting: login, comments, reactions, uploads.
- CORS allowlist for frontend origin only.
- HTTPS in production.

## 3) Reliability

### Message/Comment Reliability
- Save to DB before/with broadcast confirmation.
- Client retry with `clientMessageId` (idempotency).
- Server deduplicates by unique key.

### Realtime Reconnect
- SignalR auto-reconnect.
- On reconnect: re-join groups + fetch missed comments by cursor.

### Failure Handling
- Webhook retries from media side handled idempotently.
- Background jobs retry with backoff (VOD finalize).
- Graceful degradation: if WebRTC fails, fallback to HLS playback.

### Data Integrity
- DB constraints (FKs, unique indexes).
- Transactions where needed (e.g., create comment + attach upload).

## 4) Observability

### Logging
- Structured logs (Serilog JSON).
- Correlation ID middleware.
- Include `userId`, `streamId`, `uploadId`, `commentId` when available.

### Metrics
- HTTP: request count, latency, error rate.
- SignalR: active connections, joins/leaves, messages/sec.
- Chat: send failures, rate-limited count.
- Uploads: success/fail, size distribution, validation failures.
- Streams: live count, start/end events, webhook failures.

### Tracing
- OpenTelemetry for HTTP + EF Core + key background jobs.

### Health Checks
- `/health/live` (process alive)
- `/health/ready` (DB, Redis, Storage, Media server)

## 5) Performance Practices
- Async I/O end-to-end.
- No blocking calls in request path.
- Cursor pagination for comments.
- Limit payload sizes.
- Cache stream detail/list briefly (optional) in Redis.

## 6) Operational Controls
- Config via env vars/secrets.
- Docker Compose for local infra.
- Separate worker process for background jobs.
- Admin audit log for moderation and key rotation.