<div dir="rtl">

# سرویس Identity

## درباره

سرویس Identity مسئول مدیریت کاربران و احراز هویت در مجموعه‌ی MiniShop است. این سرویس ثبت‌نام، ورود، تازه‌سازی توکن، خروج و مدیریت نقش‌ها را بر عهده دارد و تنها سرویسی است که توکن JWT صادر می‌کند. سایر سرویس‌ها توکن صادرشده توسط این سرویس را به‌صورت مستقل اعتبارسنجی می‌کنند و هیچ تماس شبکه‌ای به این سرویس ندارند.

## سناریو و پیاده‌سازی

### موجودیت‌ها

- `User`: شامل `Id` (Guid)، `Email` (یکتا)، `PasswordHash`، `FullName`، `Role` (Admin یا Customer)، `IsActive` و `CreatedAtUtc`.
- `RefreshToken`: شامل `Id`، `UserId`، `TokenHash`، `ExpiresAtUtc` و `RevokedAtUtc`.

شناسه‌ها در خود برنامه با `Guid.CreateVersion7()` ساخته می‌شوند و زمان‌ها همه UTC و از طریق `TimeProvider` خوانده می‌شوند.

### جدول Endpointها

| متد | مسیر | نقش مجاز |
|---|---|---|
| POST | `/api/v1/auth/register` | عمومی |
| POST | `/api/v1/auth/login` | عمومی |
| POST | `/api/v1/auth/refresh` | عمومی |
| POST | `/api/v1/auth/logout` | کاربر احراز هویت‌شده |
| GET | `/api/v1/users/me` | کاربر احراز هویت‌شده |
| GET | `/api/v1/users` | Admin |
| GET | `/api/v1/users/{id}` | Admin |
| PUT | `/api/v1/users/{id}/role` | Admin |
| PUT | `/api/v1/users/{id}/active` | Admin |
| GET | `/health` | عمومی |

### قواعد کسب‌وکار

- رمز عبور با `PasswordHasher<User>` از ASP.NET Core هش می‌شود و جدول‌های کامل ASP.NET Identity استفاده نمی‌شوند.
- RefreshToken به‌صورت خام ذخیره نمی‌شود؛ هش SHA-256 آن (به‌صورت رشته‌ی Hex) در ستون `TokenHash` نگه‌داری می‌شود.
- در هر بار `refresh`، توکن قبلی باطل و توکن جدید صادر می‌شود (چرخش توکن). استفاده‌ی مجدد از توکن قدیمی با خطای ۴۰۱ رد می‌شود.
- در `logout` توکن Refresh ارسالی باطل می‌شود.
- در شروع برنامه، اگر هیچ کاربری با نقش Admin وجود نداشته باشد و مقادیر `Seed__AdminEmail` و `Seed__AdminPassword` تنظیم شده باشند، یک مدیر اولیه ساخته می‌شود.
- خطاها با `ProblemDetails` برگردانده می‌شوند: ۴۰۰ برای اعتبارسنجی، ۴۰۱ برای احراز هویت ناموفق، ۴۰۳ برای نداشتن دسترسی، ۴۰۴ برای یافت‌نشدن و ۴۰۹ برای تعارض (مثلاً ایمیل تکراری).

### اجرای محلی

پیش‌نیاز: یک نمونه‌ی PostgreSQL روی پورت `5441` با دیتابیس `identity_db`. متغیرهای محیطی لازم را تنظیم کرده و سپس سرویس را اجرا کنید:

```bash
dotnet run --project src/Identity.Api
```

پروفایل `http` در `src/Identity.Api/Properties/launchSettings.json` مقادیر توسعه‌ی متغیرها را برای اجرای محلی فراهم می‌کند.

### اجرا با Docker

این سرویس به‌همراه دیتابیس اختصاصی خود به‌صورت مستقل بالا می‌آید:

```bash
docker compose up --build
```

سرویس روی پورت `5101` و دیتابیس روی پورت `5441` در دسترس خواهند بود. Migration در شروع برنامه (وقتی `Database__MigrateOnStartup=true` باشد) اجرا می‌شود.

### متغیرهای Environment

| متغیر | توضیح |
|---|---|
| `ConnectionStrings__Default` | رشته‌ی اتصال PostgreSQL |
| `Database__MigrateOnStartup` | اجرای Migration در شروع برنامه |
| `Cors__AllowedOrigins` | فهرست مبدأهای مجاز CORS (با کاما جدا می‌شوند) |
| `Jwt__Issuer` | صادرکننده‌ی توکن |
| `Jwt__Audience` | مخاطب توکن |
| `Jwt__SigningKey` | کلید امضای HS256 (حداقل ۳۲ کاراکتر) |
| `Seed__AdminEmail` | ایمیل مدیر اولیه |
| `Seed__AdminPassword` | رمز مدیر اولیه |

## مفاهیم کلیدی

- **دیتابیس اختصاصی و مستقل:** سرویس فقط به دیتابیس خودش (`identity_db`) دسترسی دارد و هیچ Join یا FK بین‌سرویسی وجود ندارد. تعریف در `src/Identity.Api/Data/IdentityDbContext.cs`.
- **اعتبارسنجی مستقل JWT:** هر سرویس توکن را خودش اعتبارسنجی می‌کند. تنظیمات `JwtBearer`، `MapInboundClaims=false`، `NameClaimType="sub"` و `RoleClaimType="role"` در `src/Identity.Api/Program.cs` قرار دارند. Claimهای توکن (`sub`، `email`، `role`، `jti`) در `src/Identity.Api/Services/TokenService.cs` ساخته می‌شوند؛ الگوریتم HS256، عمر AccessToken پانزده دقیقه و عمر RefreshToken هفت روز است.
- **هش و چرخش RefreshToken:** منطق هش در `src/Identity.Api/Services/TokenService.cs` و چرخش توکن در `src/Identity.Api/Features/Refresh/RefreshCommand.cs` پیاده‌سازی شده است.
- **باطل‌سازی در خروج:** `src/Identity.Api/Features/Logout/LogoutCommand.cs` توکن Refresh را باطل می‌کند و عملیات تکراری بی‌خطر است.
- **ارتباط بیرونی پشت Interface:** انتشار رویداد از طریق `src/Identity.Api/Abstractions/IEventPublisher.cs` انجام می‌شود و پیاده‌سازی فعلی `src/Identity.Api/Infrastructure/LoggingEventPublisher.cs` فقط لاگ می‌کند.
- **رویداد دامنه:** رویداد `UserRegistered` در `src/Identity.Api/Events/UserRegistered.cs` تعریف شده و تنها پس از ذخیره‌ی موفق در دیتابیس منتشر می‌شود.
- **Correlation ID:** هدر `X-Correlation-Id` در `src/Identity.Api/Infrastructure/CorrelationIdMiddleware.cs` مدیریت و به لاگ و پاسخ اضافه می‌شود.
- **خطای ساختاریافته:** تبدیل استثناها به `ProblemDetails` در `src/Identity.Api/Infrastructure/AppExceptionHandler.cs` انجام می‌شود.

## نتایج

- `dotnet build Identity.sln`: موفق، بدون هشدار و بدون خطا.
- `dotnet test Identity.sln`: ۹ تست، همه پاس‌شده (۰ ناموفق). تست‌ها شامل ثبت‌نام، رد ایمیل تکراری، ورود با رمز اشتباه، بازگشت توکن‌های Access و Refresh، چرخش توکن و رد توکن قدیمی، باطل‌سازی در خروج، بازگشت ۴۰۱ برای درخواست بدون توکن، و ۴۰۳ برای Customer در برابر ۲۰۰ برای Admin هستند.
- **وضعیت Docker:** ساخت ایمیج با `docker compose build` تلاش شد، اما ایمیج پایه‌ی `mcr.microsoft.com/dotnet/sdk:11.0` که از رجیستری دریافت شد ناقص/خراب بود (خطای `file too short`) و مرحله‌ی `dotnet restore` شکست خورد. این مشکل مربوط به محیط دریافت ایمیج است، نه Dockerfile؛ بنابراین اجرای کانتینری در این محیط تأیید نشد.
- **محدودیت شناخته‌شده:** عملیات `logout` فقط RefreshToken را باطل می‌کند؛ AccessToken صادرشده تا زمان انقضای خود (حداکثر پانزده دقیقه) معتبر باقی می‌ماند.

## یادداشت‌ها

- در فاز بعد، `LoggingEventPublisher` با یک Publisher واقعی (مثلاً Message Broker) جایگزین می‌شود تا رویداد `UserRegistered` به سرویس‌های دیگر برسد.
- در صورت نیاز به باطل‌سازی فوری AccessTokenها، می‌توان یک فهرست باطل‌سازی یا عمر کوتاه‌تر توکن را در فاز بعد اضافه کرد.
- این سرویس تنها منبع صدور توکن است؛ سایر سرویس‌ها فقط با کلید و تنظیمات مشترک JWT توکن را اعتبارسنجی می‌کنند.

</div>
