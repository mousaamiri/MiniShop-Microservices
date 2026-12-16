FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY shared/MiniShop.Contracts/MiniShop.Contracts.csproj shared/MiniShop.Contracts/
COPY services/catalog/src/Catalog.Api/Catalog.Api.csproj services/catalog/src/Catalog.Api/
RUN dotnet restore services/catalog/src/Catalog.Api/Catalog.Api.csproj

COPY shared/ shared/
COPY services/catalog/src/Catalog.Api/ services/catalog/src/Catalog.Api/
RUN dotnet publish services/catalog/src/Catalog.Api/Catalog.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Catalog.Api.dll"]
