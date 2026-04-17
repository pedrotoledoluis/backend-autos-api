# AutosApi — Backend (.NET 10)

API REST con CRUD sobre la tabla `Autos`, desarrollada en **.NET 10** con **Dapper** sobre **SQL Server** y organizada con una capa **Repository**. Forma parte del caso de uso técnico para INNOVA.

## Stack

- .NET 10 (ASP.NET Core Web API, controllers)
- [Dapper](https://github.com/DapperLib/Dapper) 2.x como micro-ORM (SQL explícito, sin magia)
- `Microsoft.Data.SqlClient` como proveedor SQL Server
- Swagger (Swashbuckle) para exploración de endpoints
- `Amazon.Lambda.AspNetCoreServer.Hosting` (configuración lista para AWS Lambda, no desplegado)

## Arquitectura

```
HTTP → Controller → Repository (Dapper + SqlConnection) → SQL Server
                       ↑
                    IAutoRepository (interfaz)
```

- **Controller** (`AutosController`): traduce HTTP ↔ DTO, delega al repositorio.
- **Repository** (`IAutoRepository` + `AutoRepository`): encapsula todo el acceso a datos y el SQL.
- **DTO** (`AutoDto`): contrato público del API (evita over-posting y desacopla el contrato de la tabla).
- **Entity** (`Auto`): POCO que se mapea 1-a-1 con la fila de la tabla.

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

### Contrato `AutoDto`

| Campo             | Tipo          | En POST        | En GET         | Restricciones                 |
|-------------------|---------------|----------------|----------------|-------------------------------|
| id                | int?          | ignorado       | siempre        | autogenerado                 |
| marca             | string(50)    | requerido      | siempre        |                              |
| modelo            | string(50)    | requerido      | siempre        |                              |
| anio              | int           | requerido      | siempre        | 1900–2100                   |
| tipoAuto          | string(30)    | requerido      | siempre        |                              |
| cantidadAsientos  | int           | requerido      | siempre        | 1–20                        |
| color             | string(30)    | requerido      | siempre        |                              |
| precio            | decimal       | requerido      | siempre        | ≥ 0                         |
| activo            | bool          | default true   | siempre        |                              |
| fechaCreacion     | DateTime?     | ignorado       | siempre        | generada por SQL Server       |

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
│   ├── Repositories/
│   │   ├── IAutoRepository.cs
│   │   └── AutoRepository.cs          (Dapper + SqlConnection)
│   ├── DTOs/AutoDto.cs                 (DTO único con Id? nullable)
│   ├── Models/Auto.cs                  (POCO de la entidad)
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

- [x] Código fuente del API (.NET 10 + Dapper)
- [x] Script de creación de BD (`scripts/create-database.sql`)
- [x] Postman Collection (`postman/AutosApi.postman_collection.json`)
- [x] Configuración AWS Lambda (deseable)
- [x] README
