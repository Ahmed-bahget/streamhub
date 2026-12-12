# المرحلة 1 — Discovery / Business Understanding

## 1) Problem Statement
الفرق/المتدربون محتاجين منصة عملية لتطبيق مفاهيم **Networking + Testing** في مشروع واقعي. الحل المقترح هو **StreamHub**: منصة بث مباشر (Live) مع VOD وتعليقات لحظية ورفع ملفات، مبنية بـ ASP.NET Core وReact.

## 2) Business Goal
- بناء مشروع تعليمي-عملي يوضح مفاهيم الشبكات (TCP/UDP/HTTP/WebSocket/WebRTC/RTMP).
- توفير تجربة مستخدم كاملة: بث، مشاهدة، تفاعل، رفع ملفات.
- إنتاج نظام قابل للتوسع والصيانة والاختبار خلال وقت محدود (أسبوع).

## 3) Target Users (Personas)
- **Guest**: يشاهد المحتوى العام (حسب الإعداد).
- **Viewer/User**: يسجل دخول، يشاهد، يعلّق، يرد، يتفاعل، يرفع مرفقات مسموحة.
- **Streamer**: ينشئ البث، يبدأ/يوقف، يحصل على بيانات ingest، يدير تعليقات البث.
- **Admin**: يدير الأدوار، يحذف محتوى مخالف، يراجع logs/metrics.

## 4) Core Use Cases
1. مستخدم يسجل حساب ويسجل دخول.
2. Streamer ينشئ بثًا (WebRTC أو RTMP).
3. Streamer يبدأ البث ويشارك معلومات المصدر.
4. Viewer يشاهد البث المباشر.
5. Viewer يكتب تعليق/رد/Reaction ويظهر لحظيًا.
6. مستخدم يرفع thumbnail أو مرفق (صورة/PDF).
7. عند انتهاء البث يتحول التسجيل إلى VOD.
8. Admin/Streamer يدير المحتوى المخالف.

## 5) Scope
### In Scope (MVP)
- Auth + Roles.
- Live streaming (WebRTC + RTMP ingest).
- VOD بعد انتهاء البث.
- Chat realtime + replies + reactions.
- Uploads (images/PDF, 10MB).
- Basic moderation.
- Health checks, logs/metrics, automated tests.

### Out of Scope (Now)
- Monetization/subscriptions.
- Recommendations/feed ranking.
- Advanced ML moderation.
- Multi-region CDN production deployment.
- Full adaptive bitrate pipeline متقدم.

## 6) Constraints
- الوقت: أسبوع.
- فريق صغير/مشروع تعليمي.
- لازم يوضح مفاهيم Networking وTesting عمليًا.
- لازم يشتغل محليًا (Docker/local setup).

## 7) Success Criteria
- سيناريو Demo كامل يعمل: Register/Login -> Create Stream -> Go Live -> Watch -> Comment/Reply/React -> Upload -> End -> Watch VOD.
- وجود اختبارات Unit/Integration أساسية + سيناريو Load test.
- توثيق واضح يشرح قرارات الشبكات (TCP/UDP) والتصميم.