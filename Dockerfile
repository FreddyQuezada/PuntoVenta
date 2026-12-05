
# ==========================================
# BUILD
# ==========================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copiar todos los proyectos
COPY src/ .

# Restaurar dependencias y referencias
RUN dotnet restore PuntoVenta.MVC/PuntoVenta.MVC.csproj

# Publicar aplicación
RUN dotnet publish PuntoVenta.MVC/PuntoVenta.MVC.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# ==========================================
# RUNTIME
# ==========================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "PuntoVenta.MVC.dll"]
