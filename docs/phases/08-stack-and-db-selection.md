# المرحلة 8 — اختيار Stack و DB (متى ولماذا)

## 1) متى نختار الـ Stack والـ DB؟
- بعد فهم الـ **Business + Requirements + NFRs + Data/Access patterns**.
- يمكن تحديد مبدئي مبكر بسبب قيود الفريق/الوقت، لكن القرار النهائي يتأكد بعد المرحلة 3 و5.

## 2) Stack المختار لهذا المشروع

### Frontend: React
**لماذا؟**
- مناسب لواجهات تفاعلية (chat realtime, stream page, uploads).
- سهل بناء components وstate management.
- دعم جيد لـ WebSocket/SignalR clients وHLS/WebRTC integration.

### Backend: ASP.NET Core
**لماذا؟**
- قوي في بناء REST APIs.
- دعم ممتاز لـ **SignalR** (realtime) وهو مناسب للـ chat/presence.
- مناسب للأمان (Identity/JWT/AuthZ) والـ middleware.
- أداء جيد وAsync I/O.

### Realtime: SignalR (WebSocket over TCP)
**لماذا؟**
- يبسط إدارة الاتصال، groups، reconnect.
- مناسب جدًا لمشروع workshop لإظهار realtime فوق TCP.

### Media Server: SRS (مقترح للـ MVP)
**لماذا؟**
- يدعم RTMP + HLS + WebRTC في نظام واحد (مناسب للمتطلبات المزدوجة).
- يسهل تشغيله محليًا بـ Docker.
- يقلل تعقيد الدمج مقارنة بتجميع أدوات متعددة.

## 3) اختيار قواعد البيانات والتخزين

### PostgreSQL (Primary Metadata DB)
**نستخدمه لـ:** users, streams, comments, reactions, uploads metadata, tokens.

**لماذا؟**
- Relational data واضحة (users/streams/comments).
- Transactions وconstraints (FK/unique) مهمة للسلامة.
- مناسب للـ pagination والاستعلامات.
- سهل مع EF Core.

**لماذا ليس NoSQL فقط؟**
- العلاقات والـ constraints مهمة (خصوصًا comments/replies/reactions/ownership).
- نحتاج consistency أوضح في عمليات moderation وlinking uploads.

### Redis
**نستخدمه لـ:** SignalR backplane, presence, rate limits, idempotency, cache بسيط.

**لماذا؟**
- سريع جدًا للبيانات المؤقتة.
- مناسب للـ counters وTTL.
- ضروري عمليًا للـ scale-out الخاص بـ SignalR.

### Object Storage (MinIO/S3)
**نستخدمه لـ:** thumbnails, attachments, avatars, VOD/HLS files.

**لماذا؟**
- DB ليست مكان مناسب للملفات الكبيرة.
- تخزين blobs أرخص وأسهل توسعة.
- يدعم signed URLs وintegration مع CDN.

## 4) بدائل وتم لماذا لم نخترها كخيار أساسي

| البديل | مناسب متى | لماذا ليس الأساسي هنا |
|---|---|---|
| SQL Server | بيئة Microsoft بالكامل | PostgreSQL أخف ومناسب للـ Docker/local |
| MongoDB | بيانات document مرنة جدًا | علاقات وتعليقات/تفاعلات تحتاج joins/constraints أوضح |
| Firebase فقط | MVP سريع جدًا | أقل مناسبة لهدف تعلم ASP.NET/Networking architecture |
| Kafka | event streaming ضخم | overkill لحجم المشروع والأسبوع |

## 5) قرار التخزين حسب نوع البيانات
- **Structured metadata** -> PostgreSQL
- **Temporary/realtime counters** -> Redis
- **Binary/media files** -> MinIO/S3
- **Media transport/packaging** -> Media Server (SRS)

## 6) Architecture Fit Summary
الاختيارات دي تخدم أهداف المشروع:
- **Networking learning:** TCP/HTTP/WebSocket/RTMP/UDP(WebRTC) كلها موجودة.
- **Maintainability:** ASP.NET layers + React feature structure.
- **Scalability path:** stateless API + Redis + object storage + separate media server.
- **Speed of delivery:** أدوات ناضجة وسهلة الدمج في أسبوع.