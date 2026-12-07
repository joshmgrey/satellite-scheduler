# Build stage: uses the full SDK to restore and publish
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/SatelliteScheduler.Api/SatelliteScheduler.Api.csproj src/SatelliteScheduler.Api/
RUN dotnet restore src/SatelliteScheduler.Api/SatelliteScheduler.Api.csproj

COPY src/SatelliteScheduler.Api/ src/SatelliteScheduler.Api/
RUN dotnet publish src/SatelliteScheduler.Api/SatelliteScheduler.Api.csproj -c Release -o /app/publish --no-restore

# Runtime stage: smaller image with only the ASP.NET runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

USER app
EXPOSE 8080
ENTRYPOINT ["dotnet", "SatelliteScheduler.Api.dll"]