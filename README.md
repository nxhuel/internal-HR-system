# Customers API

API RESTful para la gestión de clientes, construida con **ASP.NET Core (.NET 10)** y **Entity Framework Core**.

## Requisitos previos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server (local o en contenedor)

## Configuración

1. Configura la cadena de conexión en `appsettings.json` (o en `appsettings.Development.json`):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CustomerDb;User Id=tu_usuario;Password=tu_contraseña;TrustServerCertificate=True;"
  }
}
```

## Puesta en marcha

Desde la raíz del proyecto `CustomersApi/CustomersApi`:

```bash
# 1. Aplicar las migraciones a la base de datos
dotnet ef database update

# 2. Ejecutar la API
dotnet run
```

La API quedará disponible en `http://localhost:5273` (el puerto puede variar según tu configuración de `launchSettings.json`).

## Documentación interactiva (Swagger)

Con la API corriendo en modo **Development**, abre en el navegador:

```
http://localhost:5273/swagger
```

Ahí podés probar cada endpoint directamente desde la interfaz.

## Estructura del proyecto

```
CustomersApi/
├── Controllers/   → Endpoints HTTP (rutas, verbos, respuestas)
├── Services/      → Lógica de negocio (ICustomerService / CustomerService)
├── Entities/      → Modelos de dominio
├── Data/          → AppDbContext (clase de contexto de EF Core)
├── DTOs/          → Objetos de transferencia de datos (si aplica)
├── Migrations/    → Migraciones de EF Core
└── Program.cs     → Configuración y arranque de la aplicación
```

## Endpoints

Base URL: `http://localhost:5273/api/v1/customer`

### Crear un cliente

| Método | Ruta               | Descripción                |
|--------|--------------------|----------------------------|
| `POST` | `/api/v1/customer` | Registra un nuevo cliente  |

Cuerpo (`application/json`):

```json
{
  "firstName": "Juan",
  "lastName": "Pérez",
  "email": "juan.perez@example.com",
  "phone": "+5491112345678"
}
```

Respuestas:

- `201 Created` → devuelve el cliente creado (incluye `id` y `createdAt`)
- `400 Bad Request` → datos inválidos

### Listar todos los clientes

| Método | Ruta               | Descripción            |
|--------|--------------------|------------------------|
| `GET`  | `/api/v1/customer` | Obtiene todos los clientes |

Respuestas:

- `200 OK` → lista de clientes

### Obtener un cliente por id

| Método | Ruta                    | Descripción              |
|--------|-------------------------|--------------------------|
| `GET`  | `/api/v1/customer/{id}` | Obtiene un cliente por id |

- `200 OK` → el cliente encontrado
- `404 Not Found` → no existe un cliente con ese id

### Actualizar un cliente

| Método | Ruta                    | Descripción            |
|--------|-------------------------|------------------------|
| `PUT`  | `/api/v1/customer/{id}` | Actualiza un cliente existente |

Cuerpo (`application/json`):

```json
{
  "firstName": "María",
  "lastName": "García",
  "email": "maria.garcia@example.com",
  "phone": "+5491112345679"
}
```

Respuestas:

- `200 OK` → el cliente actualizado
- `404 Not Found` → no existe un cliente con ese id
- `400 Bad Request` → datos inválidos

### Eliminar un cliente

| Método   | Ruta                    | Descripción        |
|----------|-------------------------|--------------------|
| `DELETE` | `/api/v1/customer/{id}` | Elimina un cliente |

Respuestas:

- `204 No Content` → eliminado correctamente
- `404 Not Found` → no existe un cliente con ese id

## Modelo de datos `Customer`

| Campo       | Tipo      | Descripción                      |
|-------------|-----------|----------------------------------|
| `id`        | `long`    | Identificador único (PK)         |
| `firstName` | `string`  | Nombre (obligatorio)             |
| `lastName`  | `string`  | Apellido (obligatorio)           |
| `email`     | `string`  | Correo electrónico (obligatorio) |
| `phone`     | `string?` | Teléfono (opcional)              |
| `createdAt` | `DateTime`| Fecha de creación (automática)   |

## Probar la API con el archivo `.http`

En el proyecto `CustomersApi/` hay un archivo `CustomersApi.http`. Podés usarlo desde **VS Code** (extensión REST Client) o desde **Rider** para enviar requests directamente, sin salir del editor.

> Nota: el archivo inicial apunta a `weatherforecast` por defecto de la plantilla. Cambiá las rutas a las de `/api/v1/customer` para probar los endpoints reales.

## Tecnologías usadas

- ASP.NET Core (.NET 10)
- Entity Framework Core 10 + SQL Server
- Swashbuckle.AspNetCore (Swagger / OpenAPI)
- Microsoft.AspNetCore.OpenApi

## Arquitectura

                 CLIENTE (Frontend / Postman / Swagger)
                               │
                    POST /api/customer
                               │
                               ▼
                        CustomerController
                               │
                               ▼
                        CustomerService
                               │
             ┌─────────────────┴─────────────────┐
             │                                   │
      Todo OK                           Ocurre un problema
             │                                   │
             ▼                                   ▼
      Devuelve CustomerResponse      throw NotFoundException
                                              │
                                              ▼
                               GlobalExceptionMiddleware
                    ┌────────────────────┴────────────────────┐
                    │                                         │
              ILogger                               Response HTTP
         (para desarrolladores)                 (para el cliente)
                    │                                         │
        "Customer 15 not found"                  404 Not Found
        StackTrace completo                      JSON ProblemDetails