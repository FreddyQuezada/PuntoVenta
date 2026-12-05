# PuntoVenta

Sistema de punto de venta desarrollado con **.NET 10 ASP.NET Core MVC**, SQL Server 2025 y Docker.

## Ambientes

El proyecto cuenta con tres formas de ejecución:

| Ambiente | Uso |
|---|---|
| Desarrollo | Para programar, realizar cambios y probar funcionalidades. Incluye Hot Reload. |
| Producción | Para ejecutar la aplicación utilizando una imagen compilada y optimizada. |
| Solo Base de Datos | Para levantar únicamente SQL Server, sin iniciar la aplicación. |

## Levantar únicamente la base de datos

Utiliza este comando cuando necesites trabajar directamente con SQL Server sin ejecutar la aplicación MVC.

Desde la raíz del proyecto, ejecuta:

```powershell
docker compose -f docker-compose.sql.yaml up -d
```

SQL Server estará disponible en:

```text
localhost,1433
```

Para visualizar los logs:

```powershell
docker compose -f docker-compose.sql.yaml logs -f
```

Para detener el servicio:

```powershell
docker compose -f docker-compose.sql.yaml down
```

## Levantar ambiente de desarrollo

Utiliza este ambiente mientras estés desarrollando. Los cambios realizados en el código se reflejan automáticamente mediante Hot Reload.

Desde la raíz del proyecto, ejecuta:

```powershell
docker compose -f docker-compose.sql.yaml -f docker-compose.dev.yaml up -d --build
```

La aplicación estará disponible en:

http://localhost:8080

Para visualizar los logs:

```powershell
docker compose -f docker-compose.sql.yaml -f docker-compose.dev.yaml logs -f
```

Para detener los contenedores:

```powershell
docker compose -f docker-compose.sql.yaml -f docker-compose.dev.yaml down
```

## Levantar ambiente de producción

Utiliza este ambiente cuando quieras probar o ejecutar una versión compilada de la aplicación.

Primero, construye la imagen:

```powershell
docker build -t puntoventa:1.0 .
```

Luego, levanta los servicios:

```powershell
docker compose -f docker-compose.sql.yaml -f docker-compose.prod.yaml up -d
```

La aplicación estará disponible en:

http://localhost:8080

Para detener los servicios:

```powershell
docker compose -f docker-compose.sql.yaml -f docker-compose.prod.yaml down
```

## Base de datos

SQL Server 2025 se ejecuta en un contenedor independiente.

- Servidor desde el equipo local: `localhost,1433`
- Servidor desde otros contenedores: `sqlserver,1433`
- Usuario: `sa`
- Base de datos: `PuntoDeVenta`

Los scripts iniciales se encuentran en:

```text
database/seed/
```

La información de SQL Server se conserva mediante un volumen de Docker, por lo que detener los contenedores no elimina los datos.

## Estructura del proyecto

```text
PuntoVenta/
├── database/
│   ├── seed/
│   ├── Dockerfile
│   └── entrypoint.sh
├── src/
│   ├── PuntoVenta.Domain/
│   ├── PuntoVenta.Application/
│   ├── PuntoVenta.Infrastructure/
│   └── PuntoVenta.MVC/
├── Dockerfile
├── docker-compose.sql.yaml
├── docker-compose.dev.yaml
└── docker-compose.prod.yaml
```

## Notas

- Utiliza **Solo Base de Datos** cuando únicamente necesites SQL Server.
- Utiliza **Desarrollo** para trabajar en el código.
- Utiliza **Producción** para probar la versión publicada de la aplicación.
- No elimines el volumen `sqlserver-data` si deseas conservar la información de la base de datos.
- Evita subir contraseñas y credenciales reales a repositorios públicos.