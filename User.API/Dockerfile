# Перевизначення: docker compose build --build-arg DOTNET_SDK_IMAGE=... (або змінні в docker-compose).
ARG DOTNET_ASPNET_IMAGE=mcr.microsoft.com/dotnet/aspnet:8.0
ARG DOTNET_SDK_IMAGE=mcr.microsoft.com/dotnet/sdk:8.0
FROM ${DOTNET_ASPNET_IMAGE} AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM ${DOTNET_SDK_IMAGE} AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["User.API/User.API.csproj", "User.API/"]
COPY ["User.BLL/User.BLL.csproj", "User.BLL/"]
COPY ["User.DAL/User.DAL.csproj", "User.DAL/"]
RUN dotnet restore "User.API/User.API.csproj"
COPY . .
WORKDIR "/src/User.API"
RUN dotnet build "User.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "User.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
USER root
RUN mkdir -p /app/keys && chown -R app:app /app/keys
USER app
ENTRYPOINT ["dotnet", "User.API.dll"]

