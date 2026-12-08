# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore first so the package layer is cached until a project file changes.
COPY common.props ./
COPY src/CareerPilot.Domain.Shared/CareerPilot.Domain.Shared.csproj src/CareerPilot.Domain.Shared/
COPY src/CareerPilot.Domain/CareerPilot.Domain.csproj src/CareerPilot.Domain/
COPY src/CareerPilot.Application.Contracts/CareerPilot.Application.Contracts.csproj src/CareerPilot.Application.Contracts/
COPY src/CareerPilot.Application/CareerPilot.Application.csproj src/CareerPilot.Application/
COPY src/CareerPilot.EntityFrameworkCore/CareerPilot.EntityFrameworkCore.csproj src/CareerPilot.EntityFrameworkCore/
COPY src/CareerPilot.HttpApi/CareerPilot.HttpApi.csproj src/CareerPilot.HttpApi/
COPY host/CareerPilot.HttpApi.Host/CareerPilot.HttpApi.Host.csproj host/CareerPilot.HttpApi.Host/
RUN dotnet restore host/CareerPilot.HttpApi.Host/CareerPilot.HttpApi.Host.csproj

COPY . .
RUN dotnet publish host/CareerPilot.HttpApi.Host/CareerPilot.HttpApi.Host.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
# Mount points for resumes and data-protection keys; a fresh named volume takes over this ownership.
RUN mkdir -p /app/data/blobs /app/data/keys && chown -R "$APP_UID" /app/data
# The image's built-in unprivileged user; it writes only to the mounted blob and data-protection directories.
USER $APP_UID
ENTRYPOINT ["dotnet", "CareerPilot.HttpApi.Host.dll"]
