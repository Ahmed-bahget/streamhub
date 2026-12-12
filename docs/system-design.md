# StreamHub — System Design (Senior-Engineer Style)

> هدف المشروع: تطبيق عملي لمفاهيم **Networking + Testing** عبر منصة بث مباشر (Live) مع VOD وتعليقات لحظية ورفع ملفات.  
> Stack: **ASP.NET Core (Backend)** + **React (Frontend)**.

---

## 1) Problem Statement

نبني منصة اسمها **StreamHub** تتيح لـ Streamer إنشاء بث مباشر، والمشاهدين يشاهدون البث ويتفاعلون بتعليقات/ردود/Reactions لحظيًا، مع إمكانية رفع صور وPDF. بعد انتهاء البث يتحول التسجيل إلى **VOD**. النظام يجب أن يخدم عددًا كبيرًا من المستخدمين بدون انهيار، مع أمان وقابلية صيانة واختبار.

---

## 2) Requirements

### 2.1 Functional Requirements (MVP)
- **Auth:** تسجيل/دخول/خروج، JWT + refresh، أدوار (Viewer/Streamer/Admin).
- **Profile:** تعديل الاسم والصورة الشخصية.
- **Live Streams:** إنشاء بث (عنوان/وصف/خصوصية/thumbnail/نوع المصدر)، بدء/إيقاف، قائمة البثوث، صفحة مشاهدة.
- **Broadcast sources (both):**
  - WebRTC من المتصفح (camera/mic).
  - RTMP ingest من OBS/أداة خارجية.
- **VOD:** عند انتهاء البث يتم حفظ التسجيل وإتاحته للمشاهدة.
- **Realtime chat:** تعليقات لحظية + replies + reactions + history + حذف/إدارة.
- **Uploads:** رفع صور/PDF (max 10MB) لـ thumbnails والمرفقات، مع تحقق أمني.
- **Observability/Testing:** health checks, logs/metrics, unit/integration/load tests.

### 2.2 Non-Functional Requirements
- **Scalability:** دعم نمو المشاهدين/التعليقات أفقيًا (horizontal scaling).
- **Low latency:** التعليقات لحظية (< 1s داخل نفس المنطقة غالبًا)؛ WebRTC low-latency للبث.
- **Availability/Reliability:** لا فقدان للتعليقات المحفوظة، reconnect آمن، graceful degradation.
- **Security:** AuthN/AuthZ، حماية stream keys، validation للملفات، rate limiting، منع XSS.
- **Maintainability:** modular/clean architecture، فصل control plane عن media plane.
- **Observability:** structured logs, metrics, tracing, health checks.
- **Testability:** APIs/Hubs قابلة للاختبار آليًا.

### 2.3 Out of Scope (later)
- Monetization, subscriptions, recommendations, advanced moderation ML.
- Multi-bitrate ABR transcoding pipeline متقدم (يمكن إضافته لاحقًا).
- Full CDN multi-region deployment (نصمم له).

---

## 3) Back-of-the-Envelope Estimation (للتصميم والـ load tests)

> الأرقام افتراضية للتعلّم وضبط التصميم.

- DAU: 50,000
- Concurrent viewers (peak): 5,000
- Concurrent live streams: 50
- Avg viewers per live stream: 100 (峰 some streams larger)
- Chat messages: 0.05 msg/user/min => 250 msg/min peak (≈ 4 msg/sec)؛ bursts أعلى.
- Reactions: 2x chat rate (bursty).
- Uploads: 5% users upload/day, avg 2MB => ~5GB/day.
- VOD: 1 hour stream @ ~2 Mbps recording ≈ 0.9 GB/hour (قبل تحسين/تحويل).

**Implications**
- Chat يحتاج WebSocket fanout + backplane.
- Media يجب ألا يمر داخل ASP.NET app servers.
- الملفات/VOD تذهب إلى object storage، مع metadata في DB.
- نحتاج pagination + rate limits + idempotency.

---

## 4) High-Level Architecture

```text
+---------------------+           HTTPS / WSS (TCP)            +------------------------------+
|   React Web App     | <------------------------------------> | ASP.NET Core API + SignalR   |
| - Watch page        |                                        | (Control Plane)              |
| - Chat UI           |                                        | - Auth/RBAC                  |
| - Upload UI         |                                        | - Streams/Comments/Uploads   |
| - WebRTC publish    |                                        | - Presence/Rate limit        |
+----------+----------+                                        +---+-----------+------+------+
           |                                                       |           |      |
           | WebRTC (UDP, SRTP/DTLS)                               |           |      |
           v                                                       |           |      |
+------------------------------+      Webhooks (HTTPS)             |           |      |
| Media Server (Data Plane)    | ---------------------------------+           |      |
| e.g. SRS / LiveKit+Ingress   |  (stream started/ended, recording ready)     |      |
| - WebRTC ingest/play         |                                              |      |
| - RTMP ingest                |                                              |      |
| - HLS packaging              |                                              |      |
+----------+-------------------+                                              |      |
           | RTMP (TCP) ingest from OBS                                        |      |
           | HLS segments/recordings                                          |      |
           v                                                                  v      v
+-------------------+     +---------------------+                  +-----------+  +-------------------+
| OBS / Browser Cam |     | Object Storage      |                  | PostgreSQL|  | Redis             |
+-------------------+     | (MinIO/S3: HLS/VOD, |                  | metadata  |  | backplane/presence|
                          | thumbnails, files)  |                  +-----------+  | rate-limit/cache  |
                          +----------+----------+                                 +-------------------+
                                     |
                                     v
                              +-------------+
                              | CDN / HTTP  |
                              | (VOD/HLS)   |
                              +-------------+
```

### Why this split?
- **ASP.NET** يدير الهوية، الصلاحيات، البيانات، وـ realtime events.
- **Media Server** مُحسّن لنقل الوسائط (UDP/WebRTC/RTMP/HLS).
- **Object Storage/CDN** يخدم الملفات والـ VOD بكفاءة.

---

## 5) Core Flows

### 5.1 Create Stream
1. Streamer يسجل دخول (JWT).
2. `POST /api/streams` لإنشاء stream (metadata + sourceType).
3. لو فيه thumbnail: يرفعها أولًا عبر Upload API ثم يربط `thumbnailUrl`.
4. API يرجع `streamId` + ingest info حسب النوع.

### 5.2 Live via RTMP (OBS) + HLS Playback (TCP/HTTP)
1. Streamer يطلب `POST /api/streams/{id}/ingest/rtmp`.
2. API يولّد `streamKey` (يعرض مرة واحدة) ويخزن hash فقط.
3. OBS يدفع RTMP إلى Media Server (TCP).
4. Media Server يبدأ HLS segments ويستدعي webhook `stream.started`.
5. API يحدّث الحالة إلى `live` ويبث `streamStatusChanged` عبر SignalR.
6. Viewer يطلب تفاصيل البث ويحصل على `playbackUrl` (HLS) ويشغل الفيديو عبر HTTP.
7. عند stop/end: webhook `stream.ended` -> API يحدّث الحالة ويطلق VOD finalize.

### 5.3 Live via WebRTC (Browser Camera/Mic) — UDP
1. Streamer يطلب publish token من API.
2. React يحصل على camera/mic (`getUserMedia`).
3. Browser ينشئ WebRTC connection (ICE/DTLS/SRTP) مع Media Server.
4. Media packets تنتقل غالبًا عبر **UDP** (low latency).
5. Viewer يحصل على play token ويشاهد عبر WebRTC.
6. Signaling/control (tokens, room state, permissions) عبر HTTPS/SignalR (TCP).

**Fallback:** إذا UDP/WebRTC غير متاح، يمكن المشاهدة عبر HLS (TCP/HTTP).

### 5.4 Realtime Comments / Replies / Reactions (SignalR over TCP)
1. Client يفتح اتصال SignalR بـ `/hubs/stream` (WebSocket over TCP).
2. `JoinStream(streamId)` -> server يتحقق من الصلاحية ويضيفه للمجموعة.
3. `SendComment` -> API/Hub تتحقق (auth, rate limit, moderation, payload).
4. يُحفظ التعليق في DB ثم يُبث `commentCreated` للمجموعة.
5. replies تستخدم `parentCommentId`.
6. reactions تستخدم toggle مع unique constraint وتبث `reactionUpdated`.
7. عند reconnect: العميل يعيد join ويطلب comments منذ آخر `cursor`.

### 5.5 Upload Flow (Images/PDF)
1. Client يطلب رفع (multipart MVP أو presigned URL).
2. API يتحقق: auth, size <= 10MB, MIME whitelist, magic bytes.
3. الملف يُخزن في Object Storage بمفتاح عشوائي.
4. API يحفظ metadata في DB ويرجع `uploadId/url`.
5. للعرض/التحميل: API يرجع signed URL أو stream آمن بعد authz.

### 5.6 VOD Flow
1. Media server يسجل/يحفظ segments أثناء البث.
2. عند النهاية: job “finalize VOD” يثبت الـ manifest/metadata.
3. API يحدّث `VodUrl` و`Status=ended` + `VOD ready`.
4. نفس صفحة البث تستخدم VOD player عند عدم وجود live.

---

## 6) API Design (Selected)

### Auth
- `POST /api/auth/register` `{ email, password, displayName }`
- `POST /api/auth/login` `{ email, password }` -> `{ accessToken, refreshToken }`
- `POST /api/auth/refresh`
- `POST /api/auth/logout`
- `GET /api/me`, `PUT /api/me`

### Streams
- `POST /api/streams`
  ```json
  { "title":"My Live", "description":"...", "visibility":"public", "sourceType":"both", "thumbnailUploadId":"..." }
  ```
- `GET /api/streams?status=live|ended|all&cursor=...`
- `GET /api/streams/{id}`
- `POST /api/streams/{id}/start`
- `POST /api/streams/{id}/end`
- `POST /api/streams/{id}/ingest/rtmp` -> `{ rtmpUrl, streamKey, expiresAt }`
- `POST /api/streams/{id}/ingest/webrtc/token` -> `{ publishToken, playToken, roomId, expiresAt }`

### Comments/Reactions
- `GET /api/streams/{id}/comments?cursor=&limit=30`
- `POST /api/streams/{id}/comments`
  ```json
  { "body":"hello", "parentCommentId": null, "attachmentId": null, "clientMessageId":"uuid" }
  ```
- `DELETE /api/comments/{id}`
- `POST /api/streams/{id}/reactions` `{ "targetType":"comment", "targetId":"...", "type":"like" }`
- `DELETE /api/streams/{id}/reactions?targetType=...&targetId=...&type=...`

### Uploads
- `POST /api/uploads` (multipart, MVP) `purpose=thumbnail|attachment|avatar`
- `GET /api/uploads/{id}`
- `DELETE /api/uploads/{id}` (admin/owner)

### Webhooks (from Media Server)
- `POST /api/webhooks/media` (signed) events: `stream.started`, `stream.ended`, `recording.ready`

**Errors:** RFC7807 `ProblemDetails` + stable error codes.

---

## 7) Realtime Contract (SignalR)

**Hub:** `/hubs/stream` (WebSocket preferred, negotiation over HTTP)

### Client -> Server
- `JoinStream(streamId)`
- `LeaveStream(streamId)`
- `SendComment({ streamId, body, parentCommentId, attachmentId, clientMessageId })`
- `ToggleReaction({ targetType, targetId, type })`

### Server -> Client
- `commentCreated(comment)`
- `commentDeleted({ commentId, streamId })`
- `reactionUpdated({ targetType, targetId, type, count, actedByUserId, action })`
- `viewerCountUpdated({ streamId, count })`
- `streamStatusChanged({ streamId, status, playbackUrl, vodUrl })`

### Reliability rules
- Server is source of truth (DB write before/with broadcast strategy).
- `clientMessageId` for idempotent comment creation.
- Reconnect with automatic rejoin; client refetches missed comments by cursor.
- Rate limit: e.g. 5 comments/10s/user, reactions 20/10s/user.

---

## 8) Data Model (Logical)

```text
Users (1) ---- (N) Streams
Users (1) ---- (N) Comments
Streams (1) -- (N) Comments
Comments (1) - (N) Comments (replies, ParentCommentId)
Users (1) ---- (N) Reactions
Users (1) ---- (N) Uploads
Streams (1) -- (N) Uploads (optional)
Comments (1) - (0..1) Uploads (attachment)
```

### Key constraints/indexes
- `Users.Email` unique.
- `RefreshTokens.TokenHash` unique, index `UserId`.
- `Streams(Status, CreatedAt desc)` for listing.
- `Comments(StreamId, CreatedAt, Id)` for pagination.
- `Reactions` unique `(UserId, TargetType, TargetId, Type)`.
- `Uploads.StorageKey` unique.

---

## 9) Media & Storage Design

### Media Server choice (pragmatic for workshop)
Use a media server that supports **RTMP ingest + HLS + WebRTC** (e.g. SRS) to reduce integration complexity.
- RTMP ingest for OBS (TCP).
- WebRTC for browser publish/play (UDP).
- HLS output for stable playback/VOD (HTTP/TCP).

### Storage
- **DB:** metadata only.
- **Object storage (MinIO/S3):**
  - `thumbnails/`
  - `attachments/`
  - `avatars/`
  - `vod/{streamId}/...` (HLS segments/manifests or MP4)

### VOD packaging
- MVP: record HLS/segments and serve as VOD manifest.
- Later: transcode to MP4 / multi-bitrate HLS.

---

## 10) Scalability & Reliability

- **Stateless API** behind load balancer.
- **SignalR Redis backplane** for multi-instance fanout.
- **Redis** for presence (`stream:{id}:viewers`), rate limits, short-lived cache.
- **DB**: indexes + pagination; read replicas later.
- **Object storage + CDN** for HLS/VOD/attachments.
- **Background worker** (Hangfire/Quartz/HostedService) for VOD finalize, cleanup, async tasks.
- **Idempotency** for comments/uploads webhooks.
- **Backpressure**: message size limits, rate limiting, batching reaction updates if needed.
- **Failure handling**:
  - media webhook retry with signature verification.
  - client reconnect + state resync.
  - if WebRTC fails -> fallback to HLS playback.

---

## 11) Security

- Password hashing (ASP.NET Identity password hasher).
- JWT short TTL + refresh token rotation/revocation.
- RBAC + owner checks (stream control, delete, ingest info).
- Stream key hashed at rest; shown once; rotatable.
- Signed media webhooks (HMAC secret).
- Upload validation: whitelist + magic bytes + size + random storage keys.
- Signed/authorized download URLs.
- Rate limiting on auth/chat/reaction/upload endpoints.
- CORS allowlist, HTTPS only.
- XSS-safe rendering (no raw HTML), input length limits.
- Audit logs for moderation and key actions.

---

## 12) Observability

- **Logs:** structured (Serilog) with `correlationId`, `userId`, `streamId`.
- **Metrics:** request latency, error rate, SignalR connections, msg/sec, upload failures, viewer count, stream start/end.
- **Tracing:** OpenTelemetry (HTTP, DB, key operations).
- **Health:** `/health/live`, `/health/ready` (DB/Redis/storage/media).

---

## 13) Testing Strategy

### Unit Tests
- Auth/password/token logic.
- Stream state transitions (draft->live->ended).
- Comment/reply validation, moderation permissions.
- Reaction toggle/idempotency.
- File validation (type/size/magic bytes).

### Integration Tests
- API endpoints with real test DB (Testcontainers).
- SignalR hub: join/send/broadcast/reconnect behavior.
- Upload endpoint -> storage metadata flow.
- Webhook signature validation.

### E2E (Playwright)
- Register/login.
- Create stream + upload thumbnail.
- Viewer joins, sends comment/reply/reaction.
- Stream ends -> VOD visible.

### Load/Network Tests (workshop focus)
- k6: concurrent SignalR connections + comment bursts.
- Upload concurrency and large-file rejection.
- Measure latency/error rates and resource usage.
- Compare behavior: TCP/WebSocket realtime vs HTTP request/response; WebRTC UDP vs HLS TCP.

---

## 14) Tradeoffs

- **WebRTC vs HLS:** WebRTC = lower latency but harder scaling; HLS = higher latency but simpler/scales well via HTTP/CDN. (We support both.)
- **RTMP ingest:** very compatible with OBS (TCP) but not browser-native.
- **SignalR vs raw WebSocket:** SignalR speeds development (reconnect/groups) but adds abstraction.
- **Multipart upload vs presigned:** multipart simpler for MVP; presigned scales better for large traffic.
- **Single media server (SRS) vs separate services:** simpler ops for workshop; less flexible than specialized stack.

---

## 15) 1-Week Delivery Plan (Aggressive)

- **Day 1:** Project scaffold, Docker (Postgres/Redis/MinIO/Media), Auth, DB schema.
- **Day 2:** Streams CRUD, uploads (thumbnail/attachment), basic React pages.
- **Day 3:** SignalR chat/replies/reactions + viewer presence.
- **Day 4:** RTMP ingest + HLS live playback + webhooks.
- **Day 5:** VOD finalize/playback + WebRTC path (MVP level).
- **Day 6:** Security hardening, logs/metrics, unit/integration tests.
- **Day 7:** Load tests, bug fixes, demo.

**Must-have:** Auth, Stream CRUD, RTMP+HLS live, chat/replies/reactions, uploads, basic VOD, tests.  
**Stretch:** full WebRTC polish, UDP heartbeat PoC, CDN-grade tuning.
