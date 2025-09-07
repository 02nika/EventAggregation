FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["EventAggregation.Api/EventAggregation.Api.csproj", "EventAggregation.Api/"]
COPY ["EventAggregation.Application/EventAggregation.Application.csproj", "EventAggregation.Application/"]
COPY ["EventAggregation.Infrastructure/EventAggregation.Infrastructure.csproj", "EventAggregation.Infrastructure/"]
COPY ["EventAggregation.Domain/EventAggregation.Domain.csproj", "EventAggregation.Domain/"]
COPY ["EventAggregation.Shared/EventAggregation.Shared.csproj", "EventAggregation.Shared/"]
RUN dotnet restore "EventAggregation.Api/EventAggregation.Api.csproj"
COPY . .
WORKDIR "/src/EventAggregation.Api"
RUN dotnet build "./EventAggregation.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./EventAggregation.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EventAggregation.Api.dll"]
