FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/SistemaCuentas.Api/SistemaCuentas.Api.csproj src/SistemaCuentas.Api/
RUN dotnet restore src/SistemaCuentas.Api/SistemaCuentas.Api.csproj

COPY src/ src/
RUN dotnet publish src/SistemaCuentas.Api/SistemaCuentas.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .

USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "SistemaCuentas.Api.dll"]
