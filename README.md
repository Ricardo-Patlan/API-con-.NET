# Proyecto Final - API de Biblioteca

El tema que escogí es una biblioteca. La API sirve para registrar categorías, autores, libros y socios, y para llevar el control de los préstamos de libros.

Está hecha en ASP.NET Core (.NET 10) con Entity Framework Core y SQL Server.

## Tablas

La base se llama `BibliotecaDb` y tiene 5 tablas:

- **Categorias**: el género del libro (novela, poesía, historia...).
- **Autores**: quién escribió el libro.
- **Libros**: cada libro pertenece a una categoría y a un autor.
- **Socios**: las personas que piden libros prestados.
- **Prestamos**: qué libro se llevó qué socio, cuándo y si ya lo devolvió.

Relaciones (todas son 1 a N):

- Una categoría tiene muchos libros.
- Un autor tiene muchos libros.
- Un libro puede prestarse muchas veces.
- Un socio puede tener muchos préstamos.

```mermaid
erDiagram
    Categorias ||--o{ Libros : tiene
    Autores ||--o{ Libros : escribe
    Libros ||--o{ Prestamos : se_presta
    Socios ||--o{ Prestamos : pide

    Categorias {
        int CategoriaId PK
        varchar Nombre
        varchar Descripcion
    }
    Autores {
        int AutorId PK
        varchar Nombre
        varchar Nacionalidad
        date FechaNacimiento
    }
    Libros {
        int LibroId PK
        varchar Titulo
        varchar Isbn
        int AnioPublicacion
        int Paginas
        int CategoriaId FK
        int AutorId FK
    }
    Socios {
        int SocioId PK
        varchar Nombre
        varchar Email
        varchar Telefono
        date FechaRegistro
    }
    Prestamos {
        int PrestamoId PK
        int LibroId FK
        int SocioId FK
        date FechaPrestamo
        date FechaLimite
        bit Devuelto
    }
```

Si el diagrama no se ve, quedaría así:

```
Categorias 1 ──< Libros >── 1 Autores
                   1
                   │
                   ^
Socios 1 ──────< Prestamos
```

## Cómo correrlo

1. Tener SQL Server en `localhost,1433`. Yo lo uso con Docker:

   ```
   docker run -d --name sqlserver -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD=Password123 -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest
   ```

   Si usas otro servidor, cambia la cadena `BibliotecaConnection` en `appsettings.json`.

2. Crear la base con la migración:

   ```
   dotnet ef database update
   ```

3. Correr la API:

   ```
   dotnet run --launch-profile http
   ```

   Queda en `http://localhost:5044`. El OpenAPI está en `http://localhost:5044/openapi/v1.json`.

4. Para probar abrí `Backend.http`. Primero hay que hacer login y pegar el token en `@token` para poder usar los préstamos.

## Endpoints

Cada tabla tiene su CRUD: `GET`, `GET {id}`, `POST`, `PUT {id}` y `DELETE {id}`.

- `/api/categorias`
- `/api/autores`
- `/api/libros`
- `/api/socios`
- `/api/prestamos` (protegido, pide token)

Otros:

- `POST /api/auth/login`: regresa el JWT. Usuario `admin`, contraseña `12345` (vienen de `appsettings.json`).
- `GET /api/librosexternos?titulo=...`: busca libros en Open Library.

Códigos que regresa:

- 200 cuando todo sale bien.
- 201 cuando se crea algo (con `CreatedAtAction`).
- 400 si falla la validación, por ejemplo un campo vacío o un id de categoría que no existe.
- 401 si quieres entrar a préstamos sin token.
- 404 si el id no existe.

## Cómo está organizado

```
Controllers  ->  Services  ->  Repository  ->  BibliotecaContext
```

- **Models**: las 5 entidades y el `BibliotecaContext`.
- **DTOs**: por cada tabla hay un DTO de salida, uno para insertar y uno para actualizar. Las entidades nunca salen de la API.
- **Repository**: un repositorio genérico con `Get`, `GetById`, `Add`, `Update`, `Delete` y `Save`.
- **Services**: pasan de DTO a entidad y al revés. Aquí también están el servicio del token y el que consume Open Library.
- **Validators**: FluentValidation, uno para insertar y otro para actualizar por tabla. Revisan campos obligatorios, largos, rangos y que las llaves foráneas existan antes de guardar.
- **Controllers**: reciben la petición, validan y llaman al servicio.

## Inyección de dependencias

- **Singleton**: `TokenService`. Solo lee la configuración y arma el token, no guarda nada, así que basta con una instancia para toda la app.
- **Scoped**: el `BibliotecaContext`, el repositorio, los servicios de cada tabla y sus validadores. Así todos comparten el mismo contexto durante una petición.
- **Transient**: el `LoginValidator` y el `HttpClient` de Open Library (lo crea `AddHttpClient`).

Los servicios de cada tabla están registrados como **keyed services** (`categoria`, `autor`, `libro`, `socio`, `prestamo`) y en los controllers se piden con `[FromKeyedServices("...")]`.

## API externa

Uso la API pública de Open Library. En `Program.cs` está registrada con `AddHttpClient`, y la `BaseAddress` sale de `appsettings.json` (`OpenLibrary:BaseUrl`). La respuesta se convierte con `JsonSerializer`.

## Configuración

Todo lo que puede cambiar está en `appsettings.json` y nada está escrito en el código:

- `ConnectionStrings`: la conexión a SQL Server.
- `Jwt`: clave, issuer, audience y minutos que dura el token.
- `Auth`: usuario y contraseña del login.
- `Cors`: orígenes permitidos.
- `OpenLibrary`: URL de la API externa.

## CORS

La política se llama `FrontendPermitido`, usa `WithOrigins` con los orígenes de `appsettings.json` (solo `http://localhost:3000`) y `UseCors` está entre `UseHttpsRedirection` y `UseAuthorization`.

Para probarlo con el frontend de simulación:

1. Correr la API.
2. En la carpeta `frontend-cors`, ejecutar `python -m http.server 3000` y abrir `http://localhost:3000`. La URL de la API ya viene como `http://localhost:5044`.
3. Probar el botón de Login. Con CORS activo responde bien. Si comento `app.UseCors(...)`, la consola del navegador marca "blocked by CORS policy".
4. Con `python -m http.server 9999` el navegador también lo bloquea, porque ese puerto no está permitido.

En Postman o en `Backend.http`, si mandas el header `Origin: http://localhost:3000` la respuesta trae `Access-Control-Allow-Origin`, y con `Origin: http://localhost:9999` no lo trae.
