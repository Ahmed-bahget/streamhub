# المرحلة 6 — API / Contracts Design

## 1) API Conventions
- Base URL: `/api/v1`
- Auth: `Authorization: Bearer <JWT>`
- JSON requests/responses.
- Errors: RFC7807 `ProblemDetails` + `code`.
- Pagination: cursor-based (`cursor`, `limit`).
- Idempotency for comments: `Idempotency-Key` header (or body `clientMessageId`).

## 2) REST Endpoints

### Auth
- `POST /api/v1/auth/register`
```json
{ "email": "user@mail.com", "password": "P@ssw0rd!", "displayName": "Ibrahim" }
```
- `POST /api/v1/auth/login`
```json
{ "email": "user@mail.com", "password": "P@ssw0rd!" }
```
Response:
```json
{ "accessToken": "...", "refreshToken": "...", "expiresIn": 900 }
```
- `POST /api/v1/auth/refresh`
- `POST /api/v1/auth/logout`
- `GET /api/v1/me`
- `PUT /api/v1/me`

### Streams
- `POST /api/v1/streams` (role: Streamer/Admin)
```json
{
  "title": "Networking Workshop",
  "description": "Live + VOD demo",
  "visibility": "public",
  "sourceType": "both",
  "thumbnailUploadId": "uuid"
}
```
- `GET /api/v1/streams?status=live&cursor=&limit=20`
- `GET /api/v1/streams/{id}`
- `POST /api/v1/streams/{id}/start`
- `POST /api/v1/streams/{id}/end`
- `POST /api/v1/streams/{id}/ingest/rtmp`
```json
{ "rtmpUrl": "rtmp://media/live", "streamKey": "one-time-key", "expiresAt": "..." }
```
- `POST /api/v1/streams/{id}/ingest/webrtc/token`

### Comments / Reactions
- `GET /api/v1/streams/{id}/comments?cursor=&limit=30`
- `POST /api/v1/streams/{id}/comments`
```json
{ "body": "Hello", "parentCommentId": null, "attachmentId": null, "clientMessageId": "uuid" }
```
- `DELETE /api/v1/comments/{commentId}`
- `POST /api/v1/streams/{id}/reactions`
```json
{ "targetType": "comment", "targetId": "uuid", "type": "like" }
```
- `DELETE /api/v1/streams/{id}/reactions?targetType=comment&targetId=uuid&type=like`

### Uploads
- `POST /api/v1/uploads` (multipart/form-data, MVP)
  - fields: `file`, `purpose`, `streamId?`
- `GET /api/v1/uploads/{id}`
- `DELETE /api/v1/uploads/{id}`

### Internal / System
- `POST /api/v1/internal/media/webhook` (signed by HMAC)
- `GET /health/live`
- `GET /health/ready`

## 3) SignalR Contract

### Hub
- `/hubs/stream` (WebSocket over TCP, negotiation via HTTP)

### Client -> Server
- `JoinStream(streamId: string)`
- `LeaveStream(streamId: string)`
- `SendComment(payload)`
```json
{ "streamId":"uuid","body":"hi","parentCommentId":null,"attachmentId":null,"clientMessageId":"uuid" }
```
- `ToggleReaction(payload)`
```json
{ "streamId":"uuid","targetType":"comment","targetId":"uuid","type":"like" }
```

### Server -> Client
- `commentCreated` (comment DTO)
- `commentDeleted` `{ "commentId":"uuid","streamId":"uuid" }`
- `reactionUpdated` `{ "targetType":"comment","targetId":"uuid","type":"like","count":10 }`
- `viewerCountUpdated` `{ "streamId":"uuid","count":120 }`
- `streamStatusChanged` `{ "streamId":"uuid","status":"live","playbackUrl":"...","vodUrl":null }`

## 4) DTO Examples

### StreamListItemDto
```json
{
  "id": "uuid",
  "title": "Networking Workshop",
  "ownerDisplayName": "Ibrahim",
  "thumbnailUrl": "...",
  "status": "live",
  "viewerCount": 42,
  "createdAt": "2026-12-12T10:00:00Z"
}
```

### CommentDto
```json
{
  "id": "uuid",
  "streamId": "uuid",
  "userId": "uuid",
  "displayName": "Ali",
  "parentCommentId": null,
  "body": "Hello",
  "attachment": { "id":"uuid", "url":"...", "contentType":"application/pdf" },
  "createdAt": "2026-12-12T10:05:00Z",
  "isDeleted": false
}
```

## 5) Error Codes (Examples)
- `auth.invalid_credentials`
- `auth.forbidden`
- `stream.not_found`
- `stream.invalid_state`
- `comment.rate_limited`
- `upload.invalid_type`
- `upload.too_large`
- `upload.invalid_signature` (magic bytes mismatch)
- `request.validation_failed`

## 6) Contract Rules
- Server validates all input (never trust client).
- All IDs are UUIDs.
- Timestamps are UTC ISO-8601.
- Comment/reaction events must be idempotent/deduplicated on client.