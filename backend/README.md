# Chronos Atelier Backend

Backend .NET por capas para la tienda online de relojes de alta gama.

## Arquitectura

- `ChronosAtelier.Api`: capa HTTP y configuracion
- `ChronosAtelier.Application`: contratos, casos de uso y servicios
- `ChronosAtelier.Domain`: entidades y reglas base
- `ChronosAtelier.Infrastructure`: EF Core, SQL Server, repositorios y seeding

## Endpoints iniciales

- `GET /api/catalog/home`
- `GET /api/catalog/brands`
- `GET /api/catalog/watches`
- `GET /api/catalog/watches/{slug}`
- `POST /api/orders/checkout`
- `GET /api/orders/{id}`

## Conexion SQL Server

Por defecto usa:

`Server=(localdb)\\MSSQLLocalDB;Database=ChronosAtelierDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True`

Si vas a usar otro SQL Server, cambia `ConnectionStrings:SqlServer` en `src/ChronosAtelier.Api/appsettings.json`.

## Ejecucion

```bash
dotnet restore backend/ChronosAtelier.slnx
dotnet run --project backend/src/ChronosAtelier.Api/ChronosAtelier.Api.csproj
```

## Notas

- El esquema se crea automaticamente en el arranque con `EnsureCreated()`
- La base se siembra con marcas y relojes iniciales
- Esta base ya esta preparada para agregar autenticacion, pagos, inventario y CQRS mas adelante
