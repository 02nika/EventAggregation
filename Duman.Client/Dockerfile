FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Duman.Client/Duman.Client.csproj", "Duman.Client/"]
COPY ["Duman.Application/Duman.Application.csproj", "Duman.Application/"]
COPY ["Duman.Infrastructure/Duman.Infrastructure.csproj", "Duman.Infrastructure/"]
COPY ["Duman.Domain/Duman.Domain.csproj", "Duman.Domain/"]
RUN dotnet restore "Duman.Client/Duman.Client.csproj"
COPY . .
WORKDIR "/src/Duman.Client"
RUN dotnet build "./Duman.Client.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Duman.Client.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Duman.Client.dll"]
