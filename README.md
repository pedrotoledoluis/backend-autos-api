# AutosApi — Backend (.NET 10)

API REST con CRUD sobre la tabla `Autos`, desarrollada en **.NET 10** con **Entity Framework Core** y **SQL Server**. Forma parte del caso de uso técnico para INNOVA.

## Stack

- .NET 10 (ASP.NET Core Web API, controllers)
- Entity Framework Core 10 + `Microsoft.EntityFrameworkCore.SqlServer`
- Swagger (Swashbuckle) para exploración de endpoints
- `Amazon.Lambda.AspNetCoreServer.Hosting` (configuración lista para AWS Lambda, no desplegado)

## Requisitos previos

- SDK de [.NET 10](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server local (en este caso, instancia `localhost\MSSQLSERVER04`)
- Herramienta SQL (SSMS, Azure Data Studio o `sqlcmd`)

## Puesta en marcha local

### 1. Crear la base de datos

Ejecutar el script contra tu instancia de SQL Server:

```powershell
sqlcmd -S "localhost\MSSQLSERVER04" -E -i ".\scripts\create-database.sql"
```

O bien abrirlo desde SSMS y ejecutarlo. Esto crea la base `AutosDb`, la tabla `Autos` e inserta 5 registros de prueba.

### 2. Ajustar cadena de conexión (si es necesario)

`AutosApi/appsettings.json` trae por defecto:

```
Data Source=localhost\MSSQLSERVER04;Initial Catalog=AutosDb;Integrated Security=True;TrustServerCertificate=True;Encrypt=False
```

Si tu instancia/credenciales son distintas, editar este valor o crear un `appsettings.Local.json` con la cadena correcta.

### 3. Ejecutar la API

```powershell
cd AutosApi
dotnet run
```

Por defecto escucha en:

- HTTP: `http://localhost:5086`
- HTTPS: `https://localhost:7096`

Al arrancar en Development se abre **Swagger UI** en `/swagger`.

## Endpoints

Todos bajo `/api/autos`:

| Método | Ruta                 | Descripción                     | Respuesta OK |
|--------|----------------------|----------------------------------|--------------|
| GET    | `/api/autos`         | Lista todos los autos           | 200          |
| GET    | `/api/autos/{id}`    | Obtiene un auto por id          | 200 / 404    |
| POST   | `/api/autos`         | Crea un auto                    | 201          |
| PUT    | `/api/autos/{id}`    | Actualiza un auto existente     | 204 / 404    |
| DELETE | `/api/autos/{id}`    | Elimina un auto                 | 204 / 404    |

### Modelo `Auto`

| Campo             | Tipo          | Restricciones                  |
|-------------------|---------------|---------------------------------|
| Id                | int (PK)      | autogenerado                   |
| Marca             | string(50)    | requerido                      |
| Modelo            | string(50)    | requerido                      |
| Anio              | int           | 1900–2100                      |
| TipoAuto          | string(30)    | requerido                      |
| CantidadAsientos  | int           | 1–20                           |
| Color             | string(30)    | requerido                      |
| Precio            | decimal(18,2) | ≥ 0                            |
| Activo            | bool          | default true                   |
| FechaCreacion     | datetime2     | default `SYSUTCDATETIME()`     |

## Postman Collection

Ubicación: `postman/AutosApi.postman_collection.json`

Variables:

- `baseUrl` → `http://localhost:5086`
- `autoId`  → `1`

Importar en Postman con **Import → File**.

## AWS Lambda (deseable)

La API ya está preparada para correr en Lambda usando un API Gateway (REST). La configuración está en `AutosApi/aws-lambda-tools-defaults.json` y la línea clave es:

```csharp
builder.Services.AddAWSLambdaHosting(LambdaEventSource.RestApi);
```

Para desplegar (requiere credenciales AWS):

```powershell
dotnet tool install -g Amazon.Lambda.Tools
cd AutosApi
dotnet lambda deploy-function AutosApi
```

## Estructura del proyecto

```
backend-autos-api/
├── AutosApi/
│   ├── Controllers/AutosController.cs
│   ├── Data/AutosDbContext.cs
│   ├── DTOs/AutoDtos.cs
│   ├── Models/Auto.cs
│   ├── Properties/launchSettings.json
│   ├── Program.cs
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   ├── aws-lambda-tools-defaults.json
│   └── AutosApi.csproj
├── scripts/create-database.sql
├── postman/AutosApi.postman_collection.json
└── README.md
```

## Entregables

- [x] Código fuente del API
- [x] Script de creación de BD (`scripts/create-database.sql`)
- [x] Postman Collection (`postman/AutosApi.postman_collection.json`)
- [x] Configuración AWS Lambda (deseable)
- [x] README
