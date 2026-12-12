# المرحلة 5 — Data Model / ERD / Storage Design

## 1) Entities
- **User**: حساب المستخدم والدور.
- **RefreshToken**: جلسات التجديد.
- **Stream**: بيانات البث.
- **StreamSession**: جلسة ingest/run فعلية.
- **Comment**: تعليق/رد.
- **Reaction**: تفاعل على stream أو comment.
- **Upload**: بيانات ملف مرفوع.
- **ModerationAction** (اختياري): سجل إجراءات الإدارة.

## 2) ERD (Logical)

```text
Users (1) ───────< Streams
Users (1) ───────< RefreshTokens
Users (1) ───────< Comments
Users (1) ───────< Reactions
Users (1) ───────< Uploads

Streams (1) ─────< StreamSessions
Streams (1) ─────< Comments
Streams (1) ─────< Reactions
Streams (1) ─────< Uploads

Comments (1) ────< Comments   (self-reference: replies)
Comments (1) ────o Uploads    (optional attachment)
```

## 3) Tables (Proposed)

### users
- `id` UUID PK
- `email` VARCHAR(255) UNIQUE NOT NULL
- `password_hash` TEXT NOT NULL
- `display_name` VARCHAR(100) NOT NULL
- `avatar_url` TEXT NULL
- `role` VARCHAR(20) NOT NULL (`viewer|streamer|admin`)
- `created_at` TIMESTAMPTZ NOT NULL

### refresh_tokens
- `id` UUID PK
- `user_id` UUID FK -> users.id
- `token_hash` TEXT UNIQUE NOT NULL
- `expires_at` TIMESTAMPTZ NOT NULL
- `revoked_at` TIMESTAMPTZ NULL
- `created_at` TIMESTAMPTZ NOT NULL
- Index: (`user_id`)

### streams
- `id` UUID PK
- `owner_id` UUID FK -> users.id
- `title` VARCHAR(200) NOT NULL
- `description` TEXT NULL
- `thumbnail_url` TEXT NULL
- `visibility` VARCHAR(20) NOT NULL (`public|private`)
- `source_type` VARCHAR(20) NOT NULL (`webrtc|rtmp|both`)
- `status` VARCHAR(20) NOT NULL (`draft|live|ended`)
- `stream_key_hash` TEXT NULL
- `playback_url` TEXT NULL
- `vod_url` TEXT NULL
- `started_at` TIMESTAMPTZ NULL
- `ended_at` TIMESTAMPTZ NULL
- `created_at` TIMESTAMPTZ NOT NULL
- Index: (`status`, `created_at` DESC), (`owner_id`)

### stream_sessions
- `id` UUID PK
- `stream_id` UUID FK -> streams.id
- `ingest_type` VARCHAR(20) NOT NULL (`webrtc|rtmp`)
- `started_at` TIMESTAMPTZ NOT NULL
- `ended_at` TIMESTAMPTZ NULL
- `viewer_peak` INT NOT NULL DEFAULT 0

### comments
- `id` UUID PK
- `stream_id` UUID FK -> streams.id
- `user_id` UUID FK -> users.id
- `parent_comment_id` UUID NULL FK -> comments.id
- `body` VARCHAR(1000) NOT NULL
- `attachment_id` UUID NULL FK -> uploads.id
- `is_deleted` BOOLEAN NOT NULL DEFAULT FALSE
- `client_message_id` VARCHAR(100) NULL
- `created_at` TIMESTAMPTZ NOT NULL
- Index: (`stream_id`, `created_at`, `id`)
- Unique (recommended): (`user_id`, `client_message_id`) WHERE `client_message_id` IS NOT NULL

### reactions
- `id` UUID PK
- `stream_id` UUID FK -> streams.id
- `user_id` UUID FK -> users.id
- `target_type` VARCHAR(20) NOT NULL (`stream|comment`)
- `target_id` UUID NOT NULL
- `type` VARCHAR(30) NOT NULL (`like`, etc.)
- `created_at` TIMESTAMPTZ NOT NULL
- Unique: (`user_id`, `target_type`, `target_id`, `type`)

### uploads
- `id` UUID PK
- `owner_id` UUID FK -> users.id
- `stream_id` UUID NULL FK -> streams.id
- `comment_id` UUID NULL FK -> comments.id
- `file_name` VARCHAR(255) NOT NULL
- `content_type` VARCHAR(100) NOT NULL
- `size_bytes` BIGINT NOT NULL
- `storage_key` TEXT UNIQUE NOT NULL
- `purpose` VARCHAR(30) NOT NULL (`avatar|thumbnail|attachment`)
- `status` VARCHAR(20) NOT NULL (`pending|ready|rejected|deleted`)
- `created_at` TIMESTAMPTZ NOT NULL

## 4) Storage Mapping

### PostgreSQL
- Metadata فقط (users, streams, comments, reactions, uploads metadata).
- السبب: علاقات، transactions، constraints، queries واضحة.

### Object Storage (MinIO/S3)
- الملفات الفعلية: avatars, thumbnails, attachments, VOD/HLS assets.
- السبب: blobs كبيرة، أرخص وأسهل توسعة من DB.
- الوصول: private bucket + signed URL أو API-protected download.

### Redis
- SignalR backplane (scale-out).
- Presence / viewer count: `presence:stream:{id}`.
- Rate limiting counters.
- Idempotency keys: `idem:{userId}:{clientMessageId}` TTL.

## 5) Data Rules / Validation
- Comment body max length 1000.
- Reply depth = 1 (MVP) لتبسيط UI/queries.
- Upload allowed types: `image/jpeg`, `image/png`, `image/webp`, `application/pdf`.
- Upload max size: 10MB.
- Stream key stored as hash only.
- Soft delete/comments moderation via `is_deleted`.

## 6) Main Access Patterns
- List streams by status/date.
- Get stream details by id.
- Get comments by stream (cursor pagination).
- Count/update reactions per target.
- Validate upload ownership before linking to comment/stream.