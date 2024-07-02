#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
ENV DOTNET_ENVIRONMENT=Production
USER app
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["HackerSpace.Bots.Sayen.DiscordUI/HackerSpace.Bots.Sayen.DiscordUI.csproj", "HackerSpace.Bots.Sayen.DiscordUI/"]
RUN dotnet restore "./HackerSpace.Bots.Sayen.DiscordUI/./HackerSpace.Bots.Sayen.DiscordUI.csproj"
COPY . .
WORKDIR "/src/HackerSpace.Bots.Sayen.DiscordUI"
RUN dotnet build "./HackerSpace.Bots.Sayen.DiscordUI.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./HackerSpace.Bots.Sayen.DiscordUI.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HackerSpace.Bots.Sayen.DiscordUI.dll"]