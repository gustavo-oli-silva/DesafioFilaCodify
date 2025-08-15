FROM mcr.microsoft.com/dotnet/runtime:9.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["DesafioFilaInteligente/DesafioFilaInteligente.csproj", "DesafioFilaInteligente/"]
RUN dotnet restore "DesafioFilaInteligente/DesafioFilaInteligente.csproj"
COPY . .
WORKDIR "/src/DesafioFilaInteligente"
RUN dotnet build "./DesafioFilaInteligente.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./DesafioFilaInteligente.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DesafioFilaInteligente.dll"]
