<div dir="rtl">

# MiniShop Microservices

## درباره

این مخزن مجموعه‌ای از چهار سرویس بک‌اند مستقل با ASP.NET Core است: Identity، Catalog، Orders و Payments. هر سرویس یک برنامه‌ی کامل و مستقل با سولوشن، دیتابیس و تنظیمات مخصوص خودش است و هیچ ارجاع کد یا وابستگی بین سرویس‌ها وجود ندارد.

هدف این پروژه تمرین معماری میکروسرویس است: چهار سرویس در ظاهر مونولیتیک و ساده، اما با مرزهایی که بعداً اجازه می‌دهد بدون بازنویسی منطق بیزنس به سیستم توزیع‌شده تبدیل شوند. پیچیدگی‌هایی مثل Message Broker، API Gateway، Saga و Outbox عمداً وارد نشده‌اند و در فاز بعد اضافه می‌شوند.

## سناریو و پیاده‌سازی

### جدول سرویس‌ها

| سرویس | مسئولیت | پورت API | پورت دیتابیس | نام دیتابیس |
| --- | --- | --- | --- | --- |
| Identity | کاربران، ثبت‌نام، ورود، توکن و نقش‌ها | 5101 | 5441 | identity_db |
| Catalog | کاتالوگ محصولات | 5102 | 5442 | catalog_db |
| Orders | ثبت سفارش و چرخه‌ی وضعیت سفارش | 5103 | 5443 | orders_db |
| Payments | پرداخت و تأیید بازگشت از درگاه | 5104 | 5444 | payments_db |

### نمودار سرویس‌ها

```mermaid
flowchart LR
    Client[Client] -->|JWT| Identity
    Client -->|JWT| Catalog
    Client -->|JWT| Orders
    Client -->|JWT| Payments

    Identity --- IdentityDb[(identity_db)]
    Catalog --- CatalogDb[(catalog_db)]
    Orders --- OrdersDb[(orders_db)]
    Payments --- PaymentsDb[(payments_db)]

    Orders -.->|Phase 2: HTTP| Catalog
    Orders -.->|Phase 2: event| Payments
    Payments -.->|Phase 2: event| Orders
```

خطوط نقطه‌چین ارتباطات فاز بعد را نشان می‌دهند و در نسخه‌ی فعلی پیاده‌سازی نشده‌اند.

### اجرای کل مجموعه

```bash
cp .env.example .env
docker compose up --build
```

پس از بالا آمدن، سرویس‌ها روی پورت‌های جدول بالا در دسترس هستند و هر سرویس مسیر `/health` دارد.

اجرای مستقل هر سرویس:

```bash
cd services/catalog
docker compose up --build
```

### تنظیمات مشترک JWT

هر چهار سرویس توکن را خودشان و بدون تماس با Identity اعتبارسنجی می‌کنند. مقادیر مشترک از Environment خوانده می‌شوند:

| متغیر | توضیح |
| --- | --- |
| `Jwt__Issuer` | صادرکننده‌ی توکن |
| `Jwt__Audience` | مخاطب توکن |
| `Jwt__SigningKey` | کلید امضای HS256 (حداقل ۳۲ کاراکتر) |

توکن دسترسی ۱۵ دقیقه اعتبار دارد و Claimهای آن `sub`، `email`، `role` و `jti` هستند. فقط سرویس Identity توکن صادر می‌کند.

### قرارداد مشترک

تمام نام‌ها، پورت‌ها، متغیرها، رویدادها و قالب خطا در `docs/conventions.md` تعریف شده‌اند. سناریوی تست دستی end-to-end در `docs/smoke-test.http` قرار دارد.

## مفاهیم کلیدی

- **مرز سرویس:** هیچ ProjectReference یا پکیج مشترکی بین سرویس‌ها وجود ندارد و تکرار کوچک کد عمدی است (`services/`).
- **دیتابیس اختصاصی:** هر سرویس فقط به دیتابیس خودش وصل می‌شود و هیچ Join یا FK بین‌سرویسی وجود ندارد (`docker-compose.yml`).
- **ارجاع با شناسه:** سرویس‌ها فقط شناسه‌ی همدیگر را نگه می‌دارند؛ مثلاً `OrderItem.ProductId` و `Payment.OrderId`.
- **ارتباط بیرونی پشت Interface:** `IProductCatalogClient` در Orders و `IPaymentGateway` در Payments با پیاده‌سازی Fake (`services/orders/src/Orders.Api/Abstractions/IProductCatalogClient.cs`، `services/payments/src/Payments.Api/Abstractions/IPaymentGateway.cs`).
- **رویداد:** `IEventPublisher` با پیاده‌سازی `LoggingEventPublisher` که فقط لاگ می‌کند؛ انتشار همیشه بعد از ذخیره‌ی موفق انجام می‌شود.
- **احراز هویت مستقل:** هر سرویس با `JwtBearer` توکن را اعتبارسنجی می‌کند و UserId همیشه از توکن خوانده می‌شود، نه از Body.
- **Idempotency:** تأیید پرداخت تکراری نتیجه‌ی قبلی را برمی‌گرداند و رویداد تکراری منتشر نمی‌کند (`services/payments/src/Payments.Api/Services/PaymentService.cs`).
- **زیرساخت مشترک:** Serilog با Correlation ID از هدر `X-Correlation-Id`، مسیر `/health` و Migration در شروع برنامه در هر چهار سرویس.

## نتایج

- هر چهار سرویس سولوشن مستقل خودشان را دارند: `services/identity/Identity.sln`، `services/catalog/Catalog.sln`، `services/orders/Orders.sln` و `services/payments/Payments.sln`.
- `dotnet build` برای هر چهار سرویس با صفر خطا و صفر هشدار اجرا شده است.
- `dotnet test` برای هر سرویس جداگانه اجرا شده است: Identity ۹ تست، Catalog ۱۱ تست، Orders ۱۰ تست و Payments ۱۰ تست؛ مجموعاً ۴۰ تست موفق و بدون شکست.
- Migration اولیه‌ی هر سرویس تولید و Commit شده است.
- فایل `docker-compose.yml` ریشه برای اجرای هم‌زمان چهار سرویس و چهار دیتابیس آماده است.
- سناریوی end-to-end روی هاست و در برابر چهار PostgreSQL کانتینری اجرا شد (خود سرویس‌ها با `dotnet run`، نه با ایمیج Docker): زنجیره‌ی ورود Admin، ساخت محصول، ثبت‌نام و ورود Customer، ثبت سفارش، ایجاد پرداخت و تأیید پرداخت (به‌همراه تأیید تکراری برای بررسی Idempotency) با فراخوانی HTTP واقعی انجام شد. بررسی‌های منفی هم تأیید شد: درخواست بدون توکن ۴۰۱، نقش Customer روی نوشتن محصول ۴۰۳، لغو سفارش لغوشده ۴۰۹ و فهرست همه‌ی سفارش‌ها برای Customer ۴۰۳. این اجرا در ریپو لاگ ذخیره نکرده و برای بازتولید باید دوباره اجرا شود.

محدودیت‌های شناخته‌شده:

- ساخت و اجرای ایمیج‌های Docker در محیط توسعه‌ی فعلی تأیید نشده است؛ ایمیج پایه‌ی `mcr.microsoft.com/dotnet/sdk:11.0` هنگام دانلود از CDN ناقص دریافت شد و `dotnet restore` داخل کانتینر با خطای `file too short` متوقف می‌شود. این مشکل مربوط به محیط است، نه Dockerfile؛ روی شبکه‌ی سالم باید با `docker compose up --build` بررسی شود.
- ارتباط بین سرویس‌ها هنوز پیاده‌سازی نشده است؛ کلاینت کاتالوگ و درگاه پرداخت Fake هستند و رویدادها فقط لاگ می‌شوند.
- مبلغ پرداخت از ورودی گرفته می‌شود و هنوز با سرویس Orders اعتبارسنجی نمی‌شود.
- Logout فقط RefreshToken را باطل می‌کند و AccessToken تا انقضا معتبر می‌ماند.

## یادداشت‌ها

### نقاط اتصال آینده

| از | به | Interface یا رویداد فعلی | مکانیزم پیشنهادی |
| --- | --- | --- | --- |
| Orders | Catalog | `IProductCatalogClient` در `services/orders/src/Orders.Api/Abstractions/IProductCatalogClient.cs` | فراخوانی HTTP همزمان برای دریافت قیمت و موجودی |
| Orders | Payments | رویداد `OrderPlaced` در `services/orders/src/Orders.Api/Events/OrderPlaced.cs` | رویداد ناهمزمان برای شروع پرداخت |
| Payments | Orders | رویدادهای `PaymentSucceeded` و `PaymentFailed` در `services/payments/src/Payments.Api/Events/` | رویداد ناهمزمان برای اعمال نتیجه‌ی پرداخت روی سفارش |
| Payments | Orders | اعتبارسنجی مبلغ (`services/payments/src/Payments.Api/Services/PaymentService.cs`) | فراخوانی HTTP همزمان یا داده‌ی رویداد سفارش |
| Identity | سایر سرویس‌ها | رویداد `UserRegistered` در `services/identity/src/Identity.Api/Events/UserRegistered.cs` | رویداد ناهمزمان برای ساخت پروفایل در سرویس‌های دیگر |

### فاز بعد

- کلاینت HTTP با Polly برای فراخوانی بین سرویس‌ها
- Message Broker برای رویدادها
- API Gateway
- الگوی Outbox برای تضمین انتشار رویداد
- Observability (Tracing و Metrics)

</div>
