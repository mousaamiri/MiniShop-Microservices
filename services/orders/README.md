<div dir="rtl">

# سرویس سفارش‌ها (Orders)

## درباره

این سرویس مسئول ثبت و مدیریت سفارش‌ها است. سفارش را می‌سازد، وضعیت آن را مدیریت می‌کند و اطلاعات محصول را در لحظه‌ی ثبت سفارش به‌صورت Snapshot نگه می‌دارد تا تغییرات بعدی کاتالوگ روی سفارش‌های گذشته اثر نگذارد. این سرویس مستقل از بقیه‌ی سرویس‌ها اجرا می‌شود و دیتابیس مخصوص خودش را دارد.

## سناریو و پیاده‌سازی

### موجودیت‌ها

- `Order`: شامل `Id`، `UserId`، `Status` (مقادیر `Pending`، `Paid`، `Cancelled`)، `TotalAmount` و `CreatedAtUtc`.
- `OrderItem`: شامل `Id`، `OrderId`، `ProductId`، `ProductName`، `UnitPrice` و `Quantity`. نام و قیمت محصول در لحظه‌ی سفارش کپی می‌شوند.

تعریف این موجودیت‌ها در مسیر `src/Orders.Api/Entities/` قرار دارد.

### جدول Endpointها

| متد و مسیر | نقش مجاز | توضیح |
| --- | --- | --- |
| `POST /api/v1/orders` | هر کاربر احراز هویت‌شده | ثبت سفارش جدید؛ `UserId` از توکن گرفته می‌شود |
| `GET /api/v1/orders/mine` | صاحب سفارش | فهرست سفارش‌های کاربر جاری |
| `GET /api/v1/orders/{id}` | صاحب سفارش یا Admin | مشاهده‌ی یک سفارش |
| `POST /api/v1/orders/{id}/cancel` | صاحب سفارش یا Admin | لغو سفارش در وضعیت `Pending` |
| `GET /api/v1/orders` | Admin | فهرست همه‌ی سفارش‌ها |
| `PUT /api/v1/orders/{id}/status` | Admin | تغییر وضعیت سفارش |
| `GET /health` | بدون احراز هویت | بررسی سلامت سرویس |

### قواعد بیزنس

- هنگام ثبت سفارش، نام و قیمت هر محصول از `IProductCatalogClient` خوانده و در `OrderItem` کپی می‌شود (Snapshot قیمت). `TotalAmount` از جمع `UnitPrice * Quantity` محاسبه می‌شود.
- اگر محصول ناشناخته یا ناموجود باشد، پاسخ `400` برگردانده می‌شود.
- انتقال وضعیت فقط از مسیرهای مجاز انجام می‌شود: `Pending` می‌تواند به `Paid` یا `Cancelled` برود. تلاش برای لغو سفارشِ غیر `Pending` (مثلاً پرداخت‌شده) پاسخ `409 Conflict` می‌دهد.
- `MarkAsPaid` در `OrderService` ایدمپوتنت است: فراخوانی دوباره روی سفارشِ از قبل `Paid` همان نتیجه را بدون خطا برمی‌گرداند، و روی سفارش `Cancelled` رد می‌شود.
- کاربر فقط به سفارش‌های خودش دسترسی دارد؛ دسترسی به سفارش دیگران `403` می‌دهد.

### اجرای محلی

```bash
# ابتدا یک PostgreSQL روی پورت 5443 با دیتابیس orders_db بالا بیاورید، سپس:
dotnet run --project src/Orders.Api
```

متغیرهای محیطی لازم (یا در `appsettings.Development.json`):

```bash
ConnectionStrings__Default="Host=localhost;Port=5443;Database=orders_db;Username=postgres;Password=postgres"
Jwt__Issuer=minishop-identity
Jwt__Audience=minishop-clients
Jwt__SigningKey=development-only-signing-key-change-me-32+
Database__MigrateOnStartup=true
RabbitMq__HostName=rabbitmq://localhost
RabbitMq__Username=guest
RabbitMq__Password=guest
```

### اجرای با Docker

```bash
docker compose up --build
```

این دستور خود سرویس، یک PostgreSQL اختصاصی (`orders_db`) و RabbitMQ را بالا می‌آورد. API روی پورت `5103` در دسترس است.

### متغیرهای محیطی

| متغیر | توضیح |
| --- | --- |
| `ConnectionStrings__Default` | رشته‌ی اتصال Npgsql |
| `Database__MigrateOnStartup` | اجرای Migration در شروع برنامه |
| `Cors__AllowedOrigins` | مبدأهای مجاز CORS (با کاما جدا می‌شوند) |
| `Jwt__Issuer` / `Jwt__Audience` / `Jwt__SigningKey` | تنظیمات مشترک اعتبارسنجی JWT |
| `Services__Catalog__BaseUrl` | آدرس آینده‌ی سرویس کاتالوگ (فعلاً استفاده نمی‌شود) |
| `RabbitMq__HostName` / `RabbitMq__Username` / `RabbitMq__Password` | اتصال به RabbitMQ |

## مفاهیم کلیدی

- **دیتابیس اختصاصی:** سرویس فقط با دیتابیس `orders_db` خودش کار می‌کند و هیچ Join یا Foreign Key به سرویس دیگری ندارد. تنظیمات در `src/Orders.Api/Data/OrdersDbContext.cs` و `src/Orders.Api/Data/OrdersDbContextFactory.cs`.
- **اعتبارسنجی مستقل JWT:** هر سرویس توکن را خودش اعتبارسنجی می‌کند (`MapInboundClaims = false`، `NameClaimType = "sub"`، `RoleClaimType = "role"`). پیکربندی در `src/Orders.Api/Program.cs`.
- **Interface و Fake برای ارتباط بیرونی:** دسترسی به اطلاعات محصول پشت `IProductCatalogClient` در `src/Orders.Api/Abstractions/IProductCatalogClient.cs` قرار دارد و پیاده‌سازی فعلی `FakeProductCatalogClient` در `src/Orders.Api/Infrastructure/FakeProductCatalogClient.cs` است؛ هیچ تماس شبکه‌ای به کاتالوگ انجام نمی‌شود.
- **رویداد:** رویداد `OrderPlaced` در `shared/MiniShop.Contracts/Orders/OrderPlaced.cs` (نیم‌اسپیس `MiniShop.Contracts.Orders`) تعریف شده و فقط پس از ذخیره‌ی موفق دیتابیس از طریق `IEventPublisher` (`src/Orders.Api/Abstractions/IEventPublisher.cs`) و پیاده‌سازی `MassTransitEventPublisher` روی RabbitMQ منتشر می‌شود.
- **مصرف‌کننده‌ها:** `PaymentSucceededConsumer` و `PaymentFailedConsumer` در `src/Orders.Api/Consumers` رویدادهای پرداخت را مصرف می‌کنند و از طریق `IMediator.Send` سفارش را به `Paid` یا `Cancelled` تغییر می‌دهند. ثبت کانزیومرها در `Program.cs` با `AddConsumers(typeof(Program).Assembly)` انجام شده است.
- **کنترل وضعیت و Idempotency:** منطق انتقال وضعیت و `MarkAsPaid` ایدمپوتنت در `src/Orders.Api/Services/OrderService.cs` پیاده‌سازی شده است.
- **UserId از توکن:** شناسه‌ی کاربر همیشه از Claim `sub` خوانده می‌شود (`src/Orders.Api/Controllers/ClaimsPrincipalExtensions.cs`) و هرگز از Body گرفته نمی‌شود.

## نتایج

- `dotnet build Orders.sln`: موفق، بدون هشدار و بدون خطا (0 Warning، 0 Error).
- Docker: ساخت ایمیج در این محیط تأیید نشد. تصویر پایه‌ی `mcr.microsoft.com/dotnet/sdk:11.0` در کش محلی Docker خراب بود (خطای `libdotnet-aot.so: file too short` هنگام اجرای `dotnet` داخل کانتینر) و با وجود حذف و دریافت مجدد تصویر، لایه‌ی خراب از کش لایه‌ها مجدداً استفاده شد. این مشکل مربوط به محیط است نه کد؛ نیاز به پاک‌سازی کامل کش Docker دارد.

## یادداشت‌ها

- کلید `Services:Catalog:BaseUrl` (متغیر `Services__Catalog__BaseUrl`) برای فاز بعد رزرو شده و در کد فعلی استفاده نمی‌شود؛ در آینده `IProductCatalogClient` با یک پیاده‌سازی HTTP جایگزین `FakeProductCatalogClient` خواهد شد.
- نتیجه‌ی پرداخت‌ها به‌صورت رویداد (`PaymentSucceeded`/`PaymentFailed`) از طریق RabbitMQ به این سرویس می‌رسد و در `OrderService` اعمال می‌شود.

</div>
