FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY shared/MiniShop.Contracts/MiniShop.Contracts.csproj shared/MiniShop.Contracts/
COPY services/payments/src/Payments.Api/Payments.Api.csproj services/payments/src/Payments.Api/
RUN dotnet restore services/payments/src/Payments.Api/Payments.Api.csproj

COPY shared/ shared/
COPY services/payments/src/Payments.Api/ services/payments/src/Payments.Api/
RUN dotnet publish services/payments/src/Payments.Api/Payments.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Payments.Api.dll"]
