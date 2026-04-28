ARG DOTNET_ASPNET_IMAGE=mcr.microsoft.com/dotnet/aspnet:8.0
ARG DOTNET_SDK_IMAGE=mcr.microsoft.com/dotnet/sdk:8.0
FROM ${DOTNET_ASPNET_IMAGE} AS base
USER app
WORKDIR /app
EXPOSE 8080

FROM ${DOTNET_SDK_IMAGE} AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Geo.API/Geo.API.csproj", "Geo.API/"]
COPY ["Geo.BLL/Geo.BLL.csproj", "Geo.BLL/"]
COPY ["Geo.DAL/Geo.DAL.csproj", "Geo.DAL/"]
RUN dotnet restore "Geo.API/Geo.API.csproj"
COPY . .
WORKDIR "/src/Geo.API"
RUN dotnet build "Geo.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Geo.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Geo.API.dll"]
