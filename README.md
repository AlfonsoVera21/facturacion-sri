# facturacion-sri - Facturacion Electronica SRI

Backend .NET 10 reestructurado en capas con enfoque Clean Architecture.

## Estructura

- `FacturacionSri.Domain`: entidades y enums del negocio. No depende de ningun proyecto.
- `FacturacionSri.Application`: DTOs y abstracciones de aplicacion (`Repository`, `UnitOfWork`, servicios).
- `FacturacionSri.Infrastructure`: EF Core, SQL Server, migraciones, servicios SRI, email, PDF y workers.
- `FacturacionSri.Api`: API ASP.NET Core, controllers y composition root.

## Base de datos con Docker

Levantar SQL Server:

```bash
docker compose up -d
```

Aplicar migraciones:

```bash
dotnet tool restore
dotnet tool run dotnet-ef database update \
  --project FacturacionSri.Infrastructure/FacturacionSri.Infrastructure.csproj \
  --startup-project FacturacionSri.Api/FacturacionSri.Api.csproj
```

Connection string usada por defecto:

```txt
Server=localhost,1433;Database=FacturacionSriDb;User Id=sa;Password=FacturacionSri_2026!;TrustServerCertificate=True;
```

## Ejecutar API

```bash
dotnet run --project FacturacionSri.Api/FacturacionSri.Api.csproj
```

Health check:

```txt
GET http://localhost:5165/api/health
```
