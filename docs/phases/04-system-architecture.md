# المرحلة 4 — High-Level System Architecture

## 1) Architecture Style
- **Modular / Clean Architecture** داخل الـ backend.
- **Control Plane / Data Plane split**:
  - Control Plane: ASP.NET Core (Auth, Streams metadata, Chat, Uploads, Permissions).
  - Data Plane: Media Server (WebRTC/RTMP/HLS/VOD media handling).

## 2) Components

### Frontend (React)
- Auth pages
- Stream list/create/watch pages
- Chat panel (comments/replies/reactions)
- Upload UI
- SignalR client

### Backend (ASP.NET Core)
- REST API Controllers
- SignalR Hub (`/hubs/stream`)
- Application services (use cases)
- Domain entities/rules
- Infrastructure adapters (EF Core, Redis, S3/MinIO, Media provider)

### Data/Infra
- **PostgreSQL**: users, streams, comments, reactions, uploads metadata.
- **Redis**: SignalR backplane, presence/viewer counts, rate limiting, idempotency keys.
- **MinIO/S3**: thumbnails, attachments, avatars, VOD/HLS assets.
- **Media Server (SRS recommended for MVP)**: RTMP ingest, WebRTC, HLS output, recording hooks.
- **Background Worker**: VOD finalize, cleanup, async tasks.

## 3) High-Level Diagram

```text
                 +---------------------------+
                 |        React App          |
                 |  Watch / Chat / Upload   |
                 +-------------+-------------+
                               |
                 HTTPS (REST)  |  WSS (SignalR)
                     (TCP)     |    (TCP)
                               v
+-------------------+   +-------------------------------+   +------------------+
|  Object Storage   |<--| ASP.NET Core API + Hub        |-->| PostgreSQL       |
|  MinIO/S3         |   | Auth / RBAC / Chat / Uploads  |   | Metadata         |
| files + VOD       |   +---------------+---------------+   +------------------+
+---------+---------+                   |
          ^                             +-------------------> Redis
          |                                                 (backplane/presence/rate limit)
          | segments/recordings
+---------+------------------+        signed webhooks (HTTPS)
| Media Server (SRS)         |<----------------------------------+
| RTMP ingest (TCP)          |----------------------------------->
| WebRTC (UDP/SRTP/DTLS)     |      API (stream started/ended/recording ready)
| HLS output (HTTP)          |
+----+-------------------+---+
     ^                   |
     | RTMP (TCP)        | HLS/WebRTC playback
+----+---------+         v
| OBS / Browser|    Viewers (Browser)
+--------------+
```

## 4) Main Flows

### Flow A: RTMP Live
1. Streamer creates stream via API.
2. API returns RTMP URL + stream key (hashed in DB).
3. OBS pushes RTMP to media server.
4. Media server authenticates/starts and sends webhook to API.
5. API marks stream live and broadcasts `streamStatusChanged`.
6. Viewers fetch stream details and play HLS URL.

### Flow B: WebRTC Live
1. Streamer requests publish token.
2. Browser captures camera/mic and connects via WebRTC to media server.
3. Media flows over UDP (SRTP/DTLS); signaling/control via HTTPS.
4. Viewer requests play token and watches low-latency stream.

### Flow C: Chat/Replies/Reactions
1. Client connects to SignalR hub.
2. Client joins stream group.
3. Message/reaction validated and persisted.
4. API broadcasts event to group via SignalR (Redis backplane in scale-out).

### Flow D: Upload
1. Client uploads file (multipart MVP).
2. API validates type/size/magic bytes.
3. API stores file in MinIO and metadata in DB.
4. Client gets uploadId/url for use (thumbnail/attachment).

### Flow E: VOD
1. Stream ends.
2. Media server notifies API / recording finalized.
3. Worker finalizes VOD manifest/URL.
4. API marks VOD ready; viewers can watch recording.

## 5) Deployment View (MVP Local)
Docker Compose services:
- `frontend` (React)
- `api` (ASP.NET Core)
- `postgres`
- `redis`
- `minio`
- `media` (SRS)
- `worker` (optional separate process)

## 6) Key Architectural Decisions
- **No media bytes through ASP.NET**: avoids blocking/scaling issues.
- **SignalR for realtime**: fast to implement on .NET, supports groups/reconnect.
- **PostgreSQL for metadata**: relational + transactions + easy queries.
- **Redis for ephemeral realtime state**: presence/rate limits/idempotency.
- **Object storage for files/VOD**: scalable and cheap for blobs.