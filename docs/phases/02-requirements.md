# المرحلة 2 — Requirements

## 1) Functional Requirements

### FR-Auth
- FR-01: النظام يسمح بتسجيل حساب جديد (email/password/display name).
- FR-02: النظام يسمح بتسجيل الدخول والخروج.
- FR-03: النظام يستخدم JWT access token + refresh token.
- FR-04: النظام يدعم أدوار: Viewer, Streamer, Admin.
- FR-05: المستخدم يستطيع تعديل بيانات ملفه (display name, avatar).

### FR-Streams
- FR-06: Streamer يستطيع إنشاء بث (title, description, visibility, sourceType, thumbnail).
- FR-07: Streamer يستطيع بدء/إيقاف البث.
- FR-08: النظام يعرض قائمة البثوث حسب الحالة (live/ended/vod/all).
- FR-09: Viewer يستطيع مشاهدة البث المباشر.
- FR-10: النظام يعرض حالة البث وعدد المشاهدين الحالي.
- FR-11: Streamer يحصل على RTMP ingest info أو WebRTC token حسب المصدر.
- FR-12: النظام يحفظ التسجيل بعد انتهاء البث ويوفر VOD URL.

### FR-Chat
- FR-13: المستخدم المسجل يستطيع إرسال تعليق على البث.
- FR-14: المستخدم يستطيع الرد على تعليق (reply).
- FR-15: المستخدم يستطيع إضافة/إزالة reaction على stream/comment.
- FR-16: العملاء يستقبلون تحديثات التعليقات/الردود/reactions لحظيًا.
- FR-17: النظام يوفر history للتعليقات مع pagination.
- FR-18: Streamer/Admin يستطيع حذف تعليق أو mute مستخدم.

### FR-Uploads
- FR-19: المستخدم يستطيع رفع thumbnail (image) للبث.
- FR-20: المستخدم يستطيع رفع مرفق (image/PDF) بحد أقصى 10MB.
- FR-21: النظام يتحقق من نوع الملف والحجم ومحتواه (magic bytes).
- FR-22: المستخدم يستطيع عرض/تحميل المرفق المسموح له به.
- FR-23: Admin يستطيع حذف مرفق مخالف.

### FR-Observability/Testing
- FR-24: النظام يوفر health endpoints.
- FR-25: النظام يسجل logs ومقاييس أساسية.
- FR-26: المشروع يحتوي Unit/Integration/Load tests للسيناريوهات الحرجة.

## 2) Non-Functional Requirements (NFRs)

### Performance
- NFR-01: زمن تسليم رسالة chat داخل نفس البيئة أقل من 1 ثانية (هدف).
- NFR-02: تحميل صفحة قائمة البثوث أقل من 2 ثانية في بيئة محلية طبيعية.
- NFR-03: رفع ملف 10MB يتم ضمن حدود معقولة دون حظر الـ API threads.

### Scalability
- NFR-04: الـ API stateless لتمكين horizontal scaling.
- NFR-05: SignalR يدعم أكثر من instance عبر Redis backplane.
- NFR-06: الملفات/VOD خارج قاعدة البيانات (Object Storage).
- NFR-07: HLS playback قابل للتوسع عبر CDN لاحقًا.

### Security
- NFR-08: كلمات المرور تُخزن hashed.
- NFR-09: RBAC + owner checks على العمليات الحساسة.
- NFR-10: stream key لا يُخزن plain text.
- NFR-11: upload validation (size/type/magic bytes) + private storage.
- NFR-12: rate limiting على auth/chat/reactions/uploads.
- NFR-13: منع XSS في عرض التعليقات.

### Reliability
- NFR-14: لا يتم فقدان التعليقات المحفوظة بعد تأكيد الحفظ.
- NFR-15: دعم reconnect لـ SignalR مع إعادة تحميل الرسائل الفائتة.
- NFR-16: idempotency لمنع تكرار التعليقات عند retry.

### Maintainability
- NFR-17: فصل الطبقات (API/Application/Domain/Infrastructure).
- NFR-18: استخدام DTOs وعقود واضحة.
- NFR-19: إعدادات عبر environment variables.

### Observability
- NFR-20: structured logs مع correlationId/userId/streamId.
- NFR-21: metrics للاتصالات، الرسائل، الأخطاء، latency.
- NFR-22: health checks للـ DB/Redis/Storage/Media server.

## 3) Assumptions
- MVP يخدم حتى 500-1000 concurrent viewers في demo/load test (ليس إنتاج ضخم).
- عدد البثوث المتزامنة محدود (10-50 في بيئة الاختبار).
- الفيديو الفعلي يمر عبر Media Server وليس عبر ASP.NET.
- التخزين المحلي عبر MinIO ومحاكاة S3.

## 4) Out of Scope
- دفع/اشتراكات.
- تعدد مناطق جغرافية.
- Transcoding متعدد الجودات بشكل كامل (ABR متقدم).
- AI moderation.

## 5) Acceptance Criteria (MVP Demo)
- مستخدم يسجل/يدخل.
- Streamer ينشئ بث ويرفع thumbnail.
- بث Live يعمل (RTMP/HLS path على الأقل).
- Viewer يشاهد ويعلق ويرد ويتفاعل.
- رفع مرفق صورة/PDF يتم رفضه عند تجاوز القواعد.
- إنهاء البث ينتج VOD قابل للمشاهدة.
- وجود health checks واختبارات أساسية.