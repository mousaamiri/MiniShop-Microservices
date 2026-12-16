FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY shared/MiniShop.Contracts/MiniShop.Contracts.csproj shared/MiniShop.Contracts/
COPY services/identity/src/Identity.Api/Identity.Api.csproj services/identity/src/Identity.Api/
RUN dotnet restore services/identity/src/Identity.Api/Identity.Api.csproj

COPY shared/ shared/
COPY services/identity/src/Identity.Api/ services/identity/src/Identity.Api/
RUN dotnet publish services/identity/src/Identity.Api/Identity.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Identity.Api.dll"]
