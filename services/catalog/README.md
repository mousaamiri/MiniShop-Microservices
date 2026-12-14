<div dir="rtl">

# سرویس Catalog

## درباره

سرویس Catalog مسئول نگهداری کاتالوگ محصولات است. این سرویس فقط محصول را می‌شناسد و هیچ اطلاعاتی از کاربران، سفارش‌ها یا پرداخت‌ها در خود نگه نمی‌دارد. تمام شناسه‌های کاربر فقط برای اعتبارسنجی توکن استفاده می‌شوند و در مدل داده‌ی این سرویس ذخیره نمی‌شوند.

## سناریو و پیاده‌سازی

### موجودیت

تنها موجودیت این سرویس `Product` است:

| فیلد | نوع | توضیح |
| --- | --- | --- |
| `Id` | `Guid` | با `Guid.CreateVersion7()` در خود برنامه ساخته می‌شود |
| `Name` | `string` | نام محصول |
| `Description` | `string?` | توضیح اختیاری |
| `Price` | `decimal` | قیمت واحد |
| `IsActive` | `bool` | وضعیت فعال بودن محصول |
| `CreatedAtUtc` | `DateTime` | زمان ایجاد (UTC) |
| `UpdatedAtUtc` | `DateTime` | زمان آخرین تغییر (UTC) |

### جدول Endpointها

همه‌ی مسیرها زیر `/api/v1` قرار دارند.

| متد | مسیر | نقش مجاز | توضیح |
| --- | --- | --- | --- |
| GET | `/products?page=&pageSize=` | هر کاربر احراز هویت‌شده | فهرست صفحه‌بندی‌شده‌ی محصولات فعال |
| GET | `/products/{id}` | هر کاربر احراز هویت‌شده | جزئیات یک محصول فعال |
| POST | `/products` | Admin | ساخت محصول |
| PUT | `/products/{id}` | Admin | ویرایش محصول |
| DELETE | `/products/{id}` | Admin | غیرفعال‌سازی محصول (حذف نرم) |
| GET | `/health` | عمومی | بررسی سلامت سرویس |

### قواعد بیزنس

- حذف محصول واقعی نیست؛ فقط `IsActive = false` می‌شود تا ارجاع سرویس‌های دیگر به شناسه‌ی محصول معلق نماند.
- `GET /products` فقط محصولات فعال را برمی‌گرداند و نتیجه شامل `items`، `page`، `pageSize` و `totalCount` است.
- `GET /products/{id}` برای محصول غیرفعال مقدار `404` برمی‌گرداند.
- صفحه‌بندی: `page` از ۱ شروع می‌شود، `pageSize` پیش‌فرض ۲۰ است و به بازه‌ی ۱ تا ۱۰۰ محدود می‌شود؛ مقدار نامعتبر با `400` رد می‌شود.
- `PUT /products/{id}` روی محصول غیرفعال هم کار می‌کند تا مدیر بتواند آن را دوباره فعال کند.
- نام محصول الزامی و حداکثر ۲۰۰ کاراکتر است و قیمت نمی‌تواند منفی باشد.
- رویدادهای `ProductCreated`، `ProductUpdated` و `ProductDeactivated` فقط پس از ذخیره‌ی موفق در دیتابیس منتشر می‌شوند.

### اجرای محلی

```bash
cd services/catalog
dotnet run --project src/Catalog.Api
```

پیش از اجرا باید متغیرهای محیطی بخش بعد تنظیم شوند و یک PostgreSQL روی پورت `5442` در دسترس باشد.

### اجرای با Docker

```bash
cd services/catalog
docker compose up --build
```

این فایل Compose فقط سرویس Catalog و دیتابیس اختصاصی آن را بالا می‌آورد. API روی پورت `5102` و PostgreSQL روی پورت `5442` در دسترس است.

### متغیرهای Environment

| متغیر | توضیح |
| --- | --- |
| `ConnectionStrings__Default` | رشته‌ی اتصال Npgsql به `catalog_db` |
| `Database__MigrateOnStartup` | در صورت `true` بودن، Migration در شروع اجرا می‌شود |
| `Cors__AllowedOrigins` | فهرست مبدأهای مجاز، جداشده با کاما |
| `Jwt__Issuer` | صادرکننده‌ی توکن |
| `Jwt__Audience` | مخاطب توکن |
| `Jwt__SigningKey` | کلید امضای HS256 (حداقل ۳۲ کاراکتر) |

## مفاهیم کلیدی

- **دیتابیس اختصاصی:** سرویس فقط به `catalog_db` دسترسی دارد و هیچ Join یا FK بین‌سرویسی وجود ندارد (`src/Catalog.Api/Data/CatalogDbContext.cs`).
- **اعتبارسنجی مستقل JWT:** توکن بدون تماس با سرویس Identity اعتبارسنجی می‌شود (`src/Catalog.Api/Program.cs`).
- **مرز Interface برای رویداد:** انتشار رویداد پشت `IEventPublisher` قرار دارد و پیاده‌سازی فعلی فقط لاگ می‌کند (`src/Catalog.Api/Abstractions/IEventPublisher.cs` و `src/Catalog.Api/Infrastructure/LoggingEventPublisher.cs`).
- **CQRS ساده با MediatR:** هر Command/Query با هندلر خودش در یک فایل قرار دارد (`src/Catalog.Api/Features/Products`).
- **حذف نرم:** حذف فقط وضعیت را تغییر می‌دهد تا ارجاع‌های آینده‌ی سرویس‌های دیگر معتبر بمانند (`src/Catalog.Api/Features/Products/DeleteProduct.cs`).
- **شناسه‌ی نسخه‌دار:** شناسه‌ها با `Guid.CreateVersion7()` ساخته می‌شوند (`src/Catalog.Api/Features/Products/CreateProduct.cs`).
- **زمان از TimeProvider:** همه‌ی زمان‌ها UTC و از `TimeProvider` گرفته می‌شوند (`src/Catalog.Api/Program.cs`).

## نتایج

- `dotnet build Catalog.sln` بدون خطا و بدون هشدار انجام شد.
- `dotnet test` با ۱۱ تست موفق و بدون شکست اجرا شد.
- Migration اولیه در `src/Catalog.Api/Data/Migrations` تولید و ثبت شده است.
- سرویس به‌صورت محلی و با اتصال به یک PostgreSQL واقعی اجرا شد؛ `GET /health` پاسخ ۲۰۰ داد و ساخت و خواندن محصول با توکن Admin و Customer به‌صورت واقعی آزموده شد.
- ساخت ایمیج با `docker compose build` در این محیط تأیید نشد: ایمیج پایه‌ی `mcr.microsoft.com/dotnet/sdk:11.0` هنگام دریافت از رجیستری ناقص دانلود شد و `dotnet restore` داخل کانتینر با خطای `file too short` شکست خورد. این مشکل مربوط به محیط است، نه Dockerfile؛ روی شبکه‌ی سالم باید با `docker compose up --build` بررسی شود.

محدودیت‌های شناخته‌شده:

- هیچ ارتباط شبکه‌ای با سایر سرویس‌ها وجود ندارد؛ رویدادها فقط لاگ می‌شوند.
- احراز هویت فقط بر اساس نقش است و مدل مجوز ریزدانه ندارد.

## یادداشت‌ها

- در فاز بعد، رویدادهای `ProductCreated`، `ProductUpdated` و `ProductDeactivated` باید به یک Message Broker متصل شوند تا سرویس Orders از تغییر قیمت و موجودی مطلع شود.
- سرویس Orders در فاز بعد اطلاعات محصول را از همین سرویس (HTTP یا رویداد) دریافت خواهد کرد؛ بنابراین شناسه‌ی محصول باید پایدار بماند و حذف واقعی انجام نشود.

</div>
