FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["RewardsCalculatorWorker/RewardsCalculatorWorker.csproj", "RewardsCalculatorWorker/"]
COPY ["EventAggregation.Domain/EventAggregation.Domain.csproj", "EventAggregation.Domain/"]
COPY ["EventAggregation.Infrastructure/EventAggregation.Infrastructure.csproj", "EventAggregation.Infrastructure/"]
COPY ["EventAggregation.Application/EventAggregation.Application.csproj", "EventAggregation.Application/"]
COPY ["EventAggregation.Shared/EventAggregation.Shared.csproj", "EventAggregation.Shared/"]
RUN dotnet restore "RewardsCalculatorWorker/RewardsCalculatorWorker.csproj"
COPY . .
WORKDIR "/src/RewardsCalculatorWorker"
RUN dotnet build "./RewardsCalculatorWorker.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./RewardsCalculatorWorker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "RewardsCalculatorWorker.dll"]
