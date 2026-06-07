# API RESTful

---

## English

A RESTful API built with **ASP.NET Core (.NET 10)** that provides JWT-based authentication, user registration and login, backed by **PostgreSQL** via Entity Framework Core. The project includes a unit test suite and is fully containerized with Docker.

---

### Features

- User registration with **BCrypt** password hashing
- User login returning a signed **JWT** token (HS256, 1-hour expiry)
- Protected endpoints using `[Authorize]` middleware
- **PostgreSQL** database with EF Core migrations applied automatically on startup
- **Swagger / OpenAPI** UI available at `/swagger`
- Multi-stage **Docker** build + `docker-compose` for the full stack
- Unit tests with **xUnit**, **Moq**, and **FluentAssertions**

---

### Requirements

| Tool | Version |
|------|---------|
| .NET SDK | 10.0 |
| PostgreSQL | 17 (or via Docker) |
| Docker & Docker Compose | any recent version |

---

### Installation

1. **Clone the repository**

   ```bash
   git clone <repository-url>
   cd APIRESTful
   ```

2. **Configure the connection string and JWT settings** in `API_RESTFulCSharp.api/appsettings.json`:

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=postgres;Port=5432;Database=apidemo;Username=postgres;Password=postgres"
     },
     "Jwt": {
       "Key": "YourSuperSecretKeyWithAtLeast32Chars",
       "Issuer": "ApiDemo",
       "Audience": "ApiDemo"
     }
   }
   ```

3. **Restore dependencies and run** (without Docker):

   ```bash
   cd API_RESTFulCSharp.api
   dotnet restore
   dotnet run
   ```

   The API will start on `http://localhost:5078`. Migrations are applied automatically on startup.

---

### Docker

Run the entire stack (API + PostgreSQL) with a single command from the `API_RESTFulCSharp.api/` directory:

```bash
docker compose up --build
```

| Service | Host port | Description |
|---------|-----------|-------------|
| api | 5078 | ASP.NET Core API |
| postgres | 5432 | PostgreSQL 17 |

Database credentials used by Docker Compose:

- **Database:** `apidemo`
- **User:** `postgres`
- **Password:** `postgres`

> To stop and remove containers: `docker compose down`  
> To also remove the persistent volume: `docker compose down -v`

---

### Running Tests

From the repository root:

```bash
dotnet test
```

The test project (`APIRESTful.Tests`) covers:

| Test class | What is tested |
|------------|----------------|
| `AuthControllerTests` | Register (success / duplicate username), Login (valid credentials / wrong password / unknown user) |
| `JwtServiceTests` | Token is non-empty, valid JWT format (3 parts), contains `userId` and `username` claims |

Technologies used in tests: **xUnit**, **Moq**, **FluentAssertions**, **EF Core InMemory**.

---

### Authentication

The API uses **Bearer token** authentication.

#### Register

```http
POST /api/auth/register
Content-Type: application/json

{
  "username": "alice",
  "password": "yourpassword"
}
```

**Response `201 Created`:**
```json
{
  "id": 1,
  "username": "alice"
}
```

#### Login

```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "alice",
  "password": "yourpassword"
}
```

**Response `200 OK`:**
```json
{
  "token": "<jwt-token>"
}
```

#### Using the token

Include the token in the `Authorization` header for protected endpoints:

```http
GET /api/protected-endpoint
Authorization: Bearer <jwt-token>
```

JWT claims included in the token:

| Claim | Value |
|-------|-------|
| `nameidentifier` | User ID |
| `name` | Username |
| `exp` | Expiry (1 hour from issuance) |

---

---

## Español

Una API RESTful construida con **ASP.NET Core (.NET 10)** que provee autenticación basada en JWT, registro e inicio de sesión de usuarios, respaldada por **PostgreSQL** mediante Entity Framework Core. El proyecto incluye una suite de pruebas unitarias y está completamente contenedorizado con Docker.

---

### Características

- Registro de usuarios con hash de contraseña mediante **BCrypt**
- Inicio de sesión que devuelve un token **JWT** firmado (HS256, expiración de 1 hora)
- Endpoints protegidos usando el middleware `[Authorize]`
- Base de datos **PostgreSQL** con migraciones de EF Core aplicadas automáticamente al iniciar
- Interfaz **Swagger / OpenAPI** disponible en `/swagger`
- Build multi-etapa con **Docker** + `docker-compose` para el stack completo
- Pruebas unitarias con **xUnit**, **Moq** y **FluentAssertions**

---

### Requisitos

| Herramienta | Versión |
|-------------|---------|
| .NET SDK | 10.0 |
| PostgreSQL | 17 (o vía Docker) |
| Docker y Docker Compose | cualquier versión reciente |

---

### Instalación

1. **Clonar el repositorio**

   ```bash
   git clone <repository-url>
   cd APIRESTful
   ```

2. **Configurar la cadena de conexión y los valores JWT** en `API_RESTFulCSharp.api/appsettings.json`:

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=postgres;Port=5432;Database=apidemo;Username=postgres;Password=postgres"
     },
     "Jwt": {
       "Key": "TuClaveSecretaConAlMenos32Caracteres",
       "Issuer": "ApiDemo",
       "Audience": "ApiDemo"
     }
   }
   ```

3. **Restaurar dependencias y ejecutar** (sin Docker):

   ```bash
   cd API_RESTFulCSharp.api
   dotnet restore
   dotnet run
   ```

   La API se iniciará en `http://localhost:5078`. Las migraciones se aplican automáticamente al arrancar.

---

### Docker

Ejecuta el stack completo (API + PostgreSQL) con un solo comando desde el directorio `API_RESTFulCSharp.api/`:

```bash
docker compose up --build
```

| Servicio | Puerto del host | Descripción |
|----------|-----------------|-------------|
| api | 5078 | API ASP.NET Core |
| postgres | 5432 | PostgreSQL 17 |

Credenciales de base de datos usadas por Docker Compose:

- **Base de datos:** `apidemo`
- **Usuario:** `postgres`
- **Contraseña:** `postgres`

> Para detener y eliminar los contenedores: `docker compose down`  
> Para eliminar también el volumen persistente: `docker compose down -v`

---

### Ejecución de Pruebas

Desde la raíz del repositorio:

```bash
dotnet test
```

El proyecto de pruebas (`APIRESTful.Tests`) cubre:

| Clase de prueba | Qué se prueba |
|-----------------|---------------|
| `AuthControllerTests` | Registro (exitoso / nombre de usuario duplicado), Login (credenciales válidas / contraseña incorrecta / usuario inexistente) |
| `JwtServiceTests` | El token no está vacío, formato JWT válido (3 partes), contiene los claims `userId` y `username` |

Tecnologías usadas en las pruebas: **xUnit**, **Moq**, **FluentAssertions**, **EF Core InMemory**.

---

### Autenticación

La API utiliza autenticación mediante **Bearer token**.

#### Registro

```http
POST /api/auth/register
Content-Type: application/json

{
  "username": "alice",
  "password": "tucontraseña"
}
```

**Respuesta `201 Created`:**
```json
{
  "id": 1,
  "username": "alice"
}
```

#### Inicio de sesión

```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "alice",
  "password": "tucontraseña"
}
```

**Respuesta `200 OK`:**
```json
{
  "token": "<jwt-token>"
}
```

#### Uso del token

Incluye el token en el encabezado `Authorization` para los endpoints protegidos:

```http
GET /api/endpoint-protegido
Authorization: Bearer <jwt-token>
```

Claims incluidos en el JWT:

| Claim | Valor |
|-------|-------|
| `nameidentifier` | ID del usuario |
| `name` | Nombre de usuario |
| `exp` | Expiración (1 hora desde la emisión) |
