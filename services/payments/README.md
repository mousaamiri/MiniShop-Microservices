<div dir="rtl">

# سرویس Payments

## درباره

این سرویس مسئول ثبت و مدیریت پرداخت‌های مربوط به سفارش‌ها است. هر پرداخت با شناسه‌ی سفارش و شناسه‌ی کاربر ساخته می‌شود، در وضعیت Pending قرار می‌گیرد و پس از تأیید، وضعیت آن به Succeeded یا Failed تغییر می‌کند. این سرویس فقط شناسه‌ی سفارش را نگه می‌دارد و هیچ ارجاع مستقیمی به مدل سفارش ندارد.

## سناریو و پیاده‌سازی

### موجودیت‌ها

جدول Payments با موجودیت Payment و فیلدهای زیر:

| فیلد | نوع | توضیح |
|---|---|---|
| Id | Guid | شناسه‌ی پرداخت، در برنامه با Guid.CreateVersion7 ساخته می‌شود |
| OrderId | Guid | شناسه‌ی سفارش مرتبط (فقط شناسه، بدون Navigation Property) |
| UserId | Guid | شناسه‌ی کاربر پرداخت‌کننده، از توکن گرفته می‌شود |
| Amount | decimal | مبلغ پرداخت (precision 18,2) |
| Status | PaymentStatus | یکی از مقادیر Pending، Succeeded یا Failed (به صورت رشته ذخیره می‌شود) |
| CreatedAtUtc | DateTime | زمان ایجاد به وقت UTC |
| UpdatedAtUtc | DateTime | زمان آخرین تغییر به وقت UTC |

### Endpointها

همه‌ی مسیرها زیر /api/v1 هستند.

| متد | مسیر | نقش مجاز | توضیح |
|---|---|---|---|
| POST | /api/v1/payments | هر کاربر احراز هویت‌شده | ایجاد پرداخت در وضعیت Pending؛ UserId از توکن خوانده می‌شود |
| POST | /api/v1/payments/{id}/confirm?simulateFailure=false | صاحب پرداخت یا Admin | شبیه‌سازی بازگشت از درگاه و نهایی‌سازی پرداخت |
| GET | /api/v1/payments/{id} | صاحب پرداخت یا Admin | دریافت یک پرداخت |
| GET | /api/v1/payments/mine | هر کاربر احراز هویت‌شده | فهرست پرداخت‌های کاربر جاری |
| GET | /api/v1/payments | فقط Admin | فهرست همه‌ی پرداخت‌ها |
| GET | /health | بدون احراز هویت | بررسی سلامت سرویس |

### قواعد بیزنس

- مبلغ باید بزرگ‌تر از صفر باشد و OrderId نباید خالی باشد؛ اعتبارسنجی با DataAnnotations انجام می‌شود.
- تأیید پرداخت Idempotent است: اگر پرداخت قبلاً نتیجه گرفته باشد (وضعیت Succeeded یا Failed)، همان نتیجه بدون فراخوانی مجدد درگاه و بدون انتشار رویداد تکراری برگردانده می‌شود.
- درگاه پرداخت واقعی وجود ندارد؛ پیاده‌سازی فعلی FakePaymentGateway است و با پارامتر simulateFailure می‌توان شکست را شبیه‌سازی کرد.
- رویداد PaymentSucceeded یا PaymentFailed فقط پس از ذخیره‌ی موفق وضعیت جدید در دیتابیس منتشر می‌شود.
- خطاها با ProblemDetails برگردانده می‌شوند (۴۰۰ اعتبارسنجی، ۴۰۱ بدون توکن، ۴۰۳ عدم دسترسی، ۴۰۴ یافت نشدن پرداخت).
- زمان‌ها از TimeProvider و به وقت UTC خوانده می‌شوند.

### اجرا

اجرای محلی (نیازمند PostgreSQL روی پورت 5444):

```
docker compose up -d payments-db
dotnet run --project src/Payments.Api
```

سرویس روی http://localhost:5104 بالا می‌آید و رابط Swagger در مسیر /swagger در دسترس است. مقادیر پیش‌فرض اتصال، JWT و RabbitMQ در `src/Payments.Api/appsettings.Development.json` (و پروفایل `http` در `Properties/launchSettings.json`) تنظیم شده‌اند.

اجرای مستقل با Docker:

```
copy .env.example .env
docker compose up --build
```

این فایل Compose سرویس Payments، دیتابیس اختصاصی آن و RabbitMQ را اجرا می‌کند. API روی پورت 5104، دیتابیس روی پورت 5444 و RabbitMQ روی پورت 5672 در دسترس هستند و Migration در شروع برنامه (با Database__MigrateOnStartup=true) اجرا می‌شود.

### متغیرهای Environment

| متغیر | توضیح |
|---|---|
| ConnectionStrings__Default | رشته‌ی اتصال PostgreSQL |
| Database__MigrateOnStartup | اجرای Migration در شروع برنامه |
| Cors__AllowedOrigins | فهرست مبدأهای مجاز CORS با جداکننده‌ی ویرگول |
| Jwt__Issuer | صادرکننده‌ی توکن (minishop-identity) |
| Jwt__Audience | مخاطب توکن (minishop-clients) |
| Jwt__SigningKey | کلید امضای HS256، حداقل ۳۲ کاراکتر |
| RabbitMq__HostName / RabbitMq__Username / RabbitMq__Password | اتصال به RabbitMQ |
| POSTGRES_PASSWORD | رمز کاربر postgres در فایل Compose |

## مفاهیم کلیدی

- **دیتابیس اختصاصی:** این سرویس فقط به دیتابیس payments_db متصل می‌شود و هیچ Join یا FK با سرویس‌های دیگر ندارد. تعریف مدل در src/Payments.Api/Data/PaymentsDbContext.cs و Migration اولیه در src/Payments.Api/Data/Migrations قرار دارد.
- **اعتبارسنجی مستقل JWT:** توکن به صورت محلی با JwtBearer و تنظیمات مشترک Environment اعتبارسنجی می‌شود و هیچ تماسی با سرویس Identity وجود ندارد. تنظیمات در src/Payments.Api/Program.cs است.
- **Interface و Fake برای ارتباط بیرونی:** قرارداد درگاه در src/Payments.Api/Abstractions/IPaymentGateway.cs و پیاده‌سازی موقت در src/Payments.Api/Infrastructure/FakePaymentGateway.cs قرار دارد؛ جایگزینی با درگاه واقعی نیازی به تغییر منطق بیزنس ندارد.
- **رویداد:** قرارداد انتشار در src/Payments.Api/Abstractions/IEventPublisher.cs و پیاده‌سازی آن `MassTransitEventPublisher` در src/Payments.Api/Infrastructure/MassTransitEventPublisher.cs است. تعریف رویدادها در `shared/MiniShop.Contracts/Payments` (نیم‌اسپیس `MiniShop.Contracts.Payments`) و محل انتشار آن‌ها در src/Payments.Api/Services/PaymentService.cs است.
- **مصرف‌کننده:** `OrderPlacedConsumer` در `src/Payments.Api/Consumers/OrderPlacedConsumer.cs` رویداد `OrderPlaced` را مصرف می‌کند و با `IMediator.Send` یک پرداخت Pending می‌سازد. ثبت کانزیومر در `Program.cs` با `AddConsumers(typeof(Program).Assembly)` انجام شده است.
- **Idempotency:** منطق بازگشت زودهنگام برای پرداخت‌های نهایی‌شده در src/Payments.Api/Services/PaymentService.cs پیاده‌سازی شده است.
- **Correlation ID:** هدر X-Correlation-Id در src/Payments.Api/Infrastructure/CorrelationIdMiddleware.cs خوانده یا ساخته و در پاسخ برگردانده می‌شود.
- **CQRS سبک با MediatR:** هر عملیات در پوشه‌ی src/Payments.Api/Features به صورت Command یا Query جدا تعریف شده و Controller فقط پیام را به MediatR می‌سپارد.

## نتایج

- dotnet build: بدون هشدار و بدون خطا (0 Warning, 0 Error).
- Migration اولیه با نام 20261214160442_InitialCreate در مخزن ثبت شده است.
- وضعیت Docker: فایل Dockerfile، .dockerignore و docker-compose.yml ساخته شده‌اند، اما اجرای docker compose build در این محیط تأیید نشد. تصویر mcr.microsoft.com/dotnet/sdk:11.0 در Docker محلی لایه‌ی خراب دارد و مرحله‌ی dotnet restore با خطای «file too short» و کد خروج 147 شکست می‌خورد؛ بنابراین build و اجرای کانتینری این سرویس تست نشده است.

### محدودیت‌های شناخته‌شده

- مبلغ پرداخت از بدنه‌ی درخواست گرفته می‌شود و در فاز بعد باید با سرویس Orders اعتبارسنجی شود.
- درگاه پرداخت Fake است و هیچ تراکنش واقعی انجام نمی‌شود.
- رویدادهای پرداخت روی RabbitMQ منتشر می‌شوند و `OrderPlaced` توسط `OrderPlacedConsumer` مصرف می‌شود.
- Logout معادلی در این سرویس ندارد؛ ابطال توکن در سرویس Identity انجام می‌شود.

## یادداشت‌ها

- در فاز بعد، نتیجه‌ی پرداخت باید از طریق رویداد PaymentSucceeded به سرویس Orders منتقل شود تا سفارش به وضعیت Paid برود.
- اعتبارسنجی مبلغ باید با فراخوانی سرویس Orders (HTTP یا پیام) انجام شود تا مبلغ ورودی قابل اعتماد نباشد.
- پیاده‌سازی واقعی IPaymentGateway در فازهای بعدی اضافه می‌شود.

</div>
