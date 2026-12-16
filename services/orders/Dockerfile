FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY shared/MiniShop.Contracts/MiniShop.Contracts.csproj shared/MiniShop.Contracts/
COPY services/orders/src/Orders.Api/Orders.Api.csproj services/orders/src/Orders.Api/
RUN dotnet restore services/orders/src/Orders.Api/Orders.Api.csproj

COPY shared/ shared/
COPY services/orders/src/Orders.Api/ services/orders/src/Orders.Api/
RUN dotnet publish services/orders/src/Orders.Api/Orders.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Orders.Api.dll"]
