# المرحلة 3 — Estimation / Capacity Planning

> الأرقام تقديرية لأغراض التصميم والـ load testing (ليست أرقام إنتاج نهائية).

## 1) Traffic Assumptions
| البند | القيمة |
|---|---:|
| Registered users | 10,000 |
| DAU | 2,000 |
| Peak concurrent viewers | 1,000 |
| Concurrent live streams | 20 |
| Avg viewers per stream | 50 |
| Peak stream viewers (hot stream) | 300 |
| Avg stream duration | 60 min |
| Chat messages | 0.1 msg/user/min avg |
| Chat peak burst | 20 msg/sec (platform) |
| Reactions | 2x chat |
| Uploads/day | 500 |
| Avg upload size | 1.5 MB |

## 2) Request/Message Estimation

### Chat
- 1,000 viewers * 0.1 msg/min = 100 msg/min ≈ 1.67 msg/sec (متوسط).
- Burst design target: **20 msg/sec**.
- Message size (JSON + metadata): ~300 bytes.
- Ingress bandwidth (chat): 20 * 300B = 6 KB/s (صغير جدًا).

### Fan-out (الأهم)
- Hot stream: 300 viewers * 5 msg/sec = 1,500 deliveries/sec.
- Platform scenario: 1,000 viewers total * 2 msg/sec avg = 2,000 deliveries/sec.
- 2,000 deliveries * 300B = ~0.6 MB/s (مقبول، لكن spikes تحتاج batching/rate limits).

### API
- Browse/list/detail endpoints: 10-50 req/sec peak (MVP) سهلة على ASP.NET.
- Auth/uploads أقل معدلًا لكن أثقل (CPU/IO).

## 3) Storage Estimation

### Database (PostgreSQL)
- Users: 10,000 * 1 KB = ~10 MB.
- Streams: 20,000/year * 2 KB = ~40 MB/year.
- Comments: 100 msg/min avg active periods -> assume 200,000/day peak test/demo scenario? (educational) conservatively 100,000/day * 300B = 30 MB/day.
- Reactions/uploads metadata: small (MBs to GBs over time).

**الاستنتاج:** DB metadata صغيرة نسبيًا؛ المشكلة ليست الحجم بل الفهارس وpagination.

### Object Storage (MinIO/S3)
- Uploads: 500/day * 1.5 MB = 750 MB/day (~22.5 GB/month).
- Thumbnails/avatars: negligible مقارنة بالمرفقات/VOD.
- VOD recordings (estimate):
  - 1 stream hour at 2 Mbps recording ≈ 900 MB/hour.
  - 20 streams/day * 1 hour * 0.9 GB = 18 GB/day (~540 GB/month).

**الاستنتاج:** Object Storage إجباري للملفات وVOD.

## 4) Bandwidth / Egress (الفيديو)
- HLS viewer bitrate avg: 2.5 Mbps.
- 1,000 viewers * 2.5 Mbps = **2.5 Gbps** peak egress.
- هذا كبير لخادم واحد في بيئة حقيقية؛ لذلك:
  - MVP/local: عدد مشاهدين أقل.
  - Production design: CDN + origin shielding.

## 5) Capacity Decisions (مبنية على الحسابات)

| المشكلة | القرار |
|---|---|
| Egress الفيديو عالي | HLS عبر HTTP + CDN (تصميمًا)، Media server منفصل |
| Chat fan-out | SignalR + Redis backplane + rate limit + batching reactions |
| ملفات/VOD كبيرة | Object Storage (MinIO/S3) وليس DB |
| تعليقات كثيرة | Pagination + indexes على (stream_id, created_at, id) |
| تكرار الرسائل عند reconnect | Idempotency key |
| Viewer count متغير بسرعة | Redis presence/counters (approximate) |
| API تحت حمل | Stateless API + horizontal scaling لاحقًا |

## 6) MVP Sizing (Local/Workshop)
- 1 ASP.NET API instance
- 1 PostgreSQL
- 1 Redis
- 1 MinIO
- 1 Media Server (SRS)
- 1 React dev server
- Load test target: 100-300 concurrent viewers, 5-10 msg/sec, 10 concurrent uploads.

## 7) Cost Awareness (تقريبي)
- **أعلى تكلفة في الإنتاج:** Video egress/CDN.
- **متوسطة:** Media compute (transcoding/packaging), storage.
- **منخفضة نسبيًا:** API/DB للـ metadata في MVP.
- **قرار موفر:** HLS للجمهور العام، WebRTC للحالات low-latency فقط.