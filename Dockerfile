FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore host/CareerPilot.HttpApi.Host/CareerPilot.HttpApi.Host.csproj
RUN dotnet publish host/CareerPilot.HttpApi.Host/CareerPilot.HttpApi.Host.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_RUNNING_IN_CONTAINER=true
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CareerPilot.HttpApi.Host.dll"]
