# Build and publish the API using the .NET SDK.
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Restore dependencies separately so Docker can cache this layer.
COPY EmailService.Api/EmailService.Api.csproj EmailService.Api/
COPY EmailService.Application/EmailService.Application.csproj EmailService.Application/
COPY EmailService.Domain/EmailService.Domain.csproj EmailService.Domain/
COPY EmailService.Infrastructure/EmailService.Infrastructure.csproj EmailService.Infrastructure/
RUN dotnet restore EmailService.Api/EmailService.Api.csproj

COPY . .
RUN dotnet publish EmailService.Api/EmailService.Api.csproj \
    --configuration Release --no-restore --output /app/publish \
    /p:UseAppHost=false

# Fail the build if required email resources were not published.
RUN test -d /app/publish/Templates && test -d /app/publish/Localization

# Run the published app with the smaller ASP.NET runtime image.
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
USER $APP_UID

ENTRYPOINT ["dotnet", "EmailService.Api.dll"]
