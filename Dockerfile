# ===============================
# BUILD
# ===============================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

# Copiar todo el proyecto
COPY . .

# Restaurar dependencias
RUN dotnet restore "tienda.Solution.sln"

# Publicar la API
WORKDIR "/src/tiendaApi"

RUN dotnet publish "tienda.Api.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# ===============================
# RUNTIME
# ===============================
FROM mcr.microsoft.com/dotnet/aspnet:8.0

WORKDIR /app

# Librerías necesarias para PostgreSQL
RUN apt-get update && \
    apt-get install -y libgssapi-krb5-2 && \
    rm -rf /var/lib/apt/lists/*

# Copiar la app publicada
COPY --from=build /app/publish .

# Puerto dinámico para Render
ENV ASPNETCORE_URLS=http://+:${PORT}

# Puerto referencial
EXPOSE 8080

# Ejecutar la API
ENTRYPOINT ["dotnet", "tienda.Api.dll"]