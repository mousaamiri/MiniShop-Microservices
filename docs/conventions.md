<div dir="rtl">

# قرارداد مشترک سرویس‌ها

این سند مرجع واحد همه‌ی سرویس‌های مجموعه است. هر تغییری در نام‌ها، پورت‌ها، متغیرهای محیطی یا رویدادها ابتدا باید در این فایل ثبت شود.

</div>

## 1. Services, ports, databases

| Service | API port | Postgres port | Database | JWT issuer role |
| --- | --- | --- | --- | --- |
| Identity | 5101 | 5441 | identity_db | issues tokens |
| Catalog | 5102 | 5442 | catalog_db | validates tokens |
| Orders | 5103 | 5443 | orders_db | validates tokens |
| Payments | 5104 | 5444 | payments_db | validates tokens |

Each service owns exactly one database. No cross-service foreign keys, joins or navigation properties.

## 2. Environment variables

All configuration is read from environment variables. Double underscore `__` maps to `:` in `IConfiguration`.

| Variable | Required | Example | Notes |
| --- | --- | --- | --- |
| `ConnectionStrings__Default` | yes | `Host=localhost;Port=5442;Database=catalog_db;Username=postgres;Password=postgres` | Npgsql connection string |
| `Database__MigrateOnStartup` | no (default `false`) | `true` | Runs `MigrateAsync` at startup |
| `Cors__AllowedOrigins` | no | `http://localhost:3000,http://localhost:5173` | Comma separated |
| `Jwt__Issuer` | yes | `minishop-identity` | Same value in all services |
| `Jwt__Audience` | yes | `minishop-clients` | Same value in all services |
| `Jwt__SigningKey` | yes | 32+ characters | HS256, minimum 32 characters |
| `Seed__AdminEmail` | Identity only | `admin@minishop.local` | Development only |
| `Seed__AdminPassword` | Identity only | `Admin123!` | Development only |
| `Services__Catalog__BaseUrl` | Orders only | `http://catalog:8080` | Reserved, not used yet |
| `RabbitMq__HostName` | yes | `rabbitmq://localhost` | MassTransit host URI |
| `RabbitMq__Username` | yes | `guest` | RabbitMQ username |
| `RabbitMq__Password` | yes | `guest` | RabbitMQ password |
| `ASPNETCORE_URLS` | Docker | `http://+:8080` | Container listens on 8080 |

`.env` files are never committed. `.env.example` files contain development-only values and say so explicitly. Each API also ships an `appsettings.Development.json` with local debug defaults (Postgres on localhost, JWT, RabbitMQ on localhost); it is loaded automatically when `ASPNETCORE_ENVIRONMENT=Development`.

## 3. JWT contract

- Algorithm: `HS256`, signing key from `Jwt__SigningKey`.
- Access token lifetime: 15 minutes. Refresh token lifetime: 7 days.
- Claims: `sub` (user id, Guid), `email`, `role` (`Admin` or `Customer`), `jti` (unique token id).
- Token validation in every service:
  - `MapInboundClaims = false`
  - `NameClaimType = "sub"`
  - `RoleClaimType = "role"`
  - `ValidateIssuer`, `ValidateAudience`, `ValidateLifetime`, `ValidateIssuerSigningKey` all `true`
  - `ClockSkew = TimeSpan.Zero`
- Policies: `Admin` requires role `Admin`; `Customer` requires role `Customer`.
- User id is always read from the token (`sub`), never from a request body.
- Only Identity issues tokens. No service calls Identity over the network.

## 4. Routing

- Every API route is under `/api/v1`.
- `GET /health` is anonymous and returns `200` with `{ "status": "Healthy", "service": "<name>" }`.
- `POST /api/v1/auth/register` and `POST /api/v1/auth/login` are anonymous (Identity only).
- `POST /api/v1/auth/refresh` is also anonymous by design: the refresh token in the body is itself the credential, so no access token can be required.
- Every other endpoint requires a valid JWT.

## 5. Error format

All errors are returned as `ProblemDetails` (`application/problem+json`).

| Status | When |
| --- | --- |
| 400 | Validation failure (DataAnnotations / model state) |
| 401 | Missing or invalid token |
| 403 | Authenticated but wrong role or not the owner |
| 404 | Resource not found |
| 409 | Invalid state transition (e.g. cancelling a paid order, confirming an already failed payment) |

Validation errors use the standard `ValidationProblemDetails` shape with an `errors` dictionary.

## 6. Domain events

Integration events are `record` types with `EventId` (Guid) and `OccurredAtUtc` (DateTime) plus domain fields. They live in the shared project `shared/MiniShop.Contracts` under the `MiniShop.Contracts.<Area>` namespaces (`MiniShop.Contracts.Catalog`, `.Identity`, `.Orders`, `.Payments`).

Events are published only after a successful database save, through each service's `IEventPublisher`, whose implementation is `MassTransitEventPublisher` (`IPublishEndpoint.Publish`). The broker is RabbitMQ, configured with MassTransit (`RabbitMq__*` variables) and kebab-case endpoint names.

Consumers implement `IConsumer<TEvent>` and are registered in `Program.cs` with `AddConsumers(typeof(Program).Assembly)`. Each consumer dispatches its work through `IMediator.Send` and passes `context.CancellationToken`.

| Event | Service | Fields |
| --- | --- | --- |
| `UserRegistered` | Identity | `EventId`, `OccurredAtUtc`, `UserId`, `Email`, `FullName`, `Role` |
| `ProductCreated` | Catalog | `EventId`, `OccurredAtUtc`, `ProductId`, `Name`, `Price` |
| `ProductUpdated` | Catalog | `EventId`, `OccurredAtUtc`, `ProductId`, `Name`, `Price` |
| `ProductDeactivated` | Catalog | `EventId`, `OccurredAtUtc`, `ProductId` |
| `OrderPlaced` | Orders | `EventId`, `OccurredAtUtc`, `OrderId`, `UserId`, `TotalAmount`, `ItemCount` |
| `PaymentSucceeded` | Payments | `EventId`, `OccurredAtUtc`, `PaymentId`, `OrderId`, `UserId`, `Amount` |
| `PaymentFailed` | Payments | `EventId`, `OccurredAtUtc`, `PaymentId`, `OrderId`, `UserId`, `Amount`, `Reason` |

### Consumers

| Consumer | Service | Consumes | Action |
| --- | --- | --- | --- |
| `OrderPlacedConsumer` | Payments | `OrderPlaced` | Creates a pending payment (`CreatePaymentCommand`) |
| `PaymentSucceededConsumer` | Orders | `PaymentSucceeded` | Marks the order as `Paid` (`UpdateOrderStatusCommand`) |
| `PaymentFailedConsumer` | Orders | `PaymentFailed` | Cancels the order (`UpdateOrderStatusCommand`) |

`UserRegistered`, `ProductCreated`, `ProductUpdated` and `ProductDeactivated` are published but currently have no consumers.

## 7. Service folder structure

```
services/<name>/
  <Name>.sln
  README.md
  Dockerfile
  docker-compose.yml
  .env.example
  .dockerignore
  src/<Name>.Api/
    Controllers/
    Entities/
    Dtos/
    Services/
    Data/            (DbContext + Migrations)
    Abstractions/    (interfaces to the outside world)
    Infrastructure/  (Fake implementations, publishers)
    Consumers/       (MassTransit consumers, where the service consumes events)
    Features/        (MediatR requests and handlers, one folder per feature)
    Program.cs
    appsettings.Development.json
```

`Features/` holds the CQRS slice: one file per command or query containing the request record and its handler. `Services/` holds the plain business logic classes that handlers call. Controllers stay thin and only call `IMediator`.

## 8. Pinned package versions

All services use the same versions so restores stay reproducible.

| Package | Version |
| --- | --- |
| `MediatR` | `12.5.0` |
| `MassTransit.RabbitMQ` | `8.5.13` |
| `Microsoft.EntityFrameworkCore.Design` | `11.0.1` |
| `Npgsql.EntityFrameworkCore.PostgreSQL` | `11.0.0` |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | `11.0.1` |
| `Swashbuckle.AspNetCore` | `11.0.1` |

`MediatR` is pinned to 12.5.0 on purpose: 13 and later are commercial releases.

`dotnet-ef` 11.0.1 is installed globally, so migrations can be generated with `dotnet ef migrations add <Name> --project src/<Name>.Api`.

## 9. Cross-cutting implementation rules

- Ids are `Guid` created in the application with `Guid.CreateVersion7()`.
- All timestamps are UTC and come from `TimeProvider` (`TimeProvider.System` in production).
- Entity-to-DTO mapping is written by hand in a `static` mapper class per service. No AutoMapper.
- Correlation id: read `X-Correlation-Id` from the request; if absent, generate one; echo it on the response.
- Swagger UI is enabled with a Bearer security scheme so a token can be pasted in.
- `Guid` route parameters are validated; malformed ids return 404/400 via model binding.

## 10. Commit format

Conventional Commits, English, granular, scope = service name or `repo`/`docs`/`build`.

```
feat(catalog): add product entity and dbcontext
build(identity): add dockerfile
docs(payments): add readme
chore(repo): initialize repository with base configuration
```

`dotnet build` must pass before every backend commit. `bin/`, `obj/`, `.env` and secrets are never committed.
