# Universidad Tecnológica XYZ

Backend académico implementado únicamente con la **opción 3: ASP.NET Core Web API, SQL Server y xUnit**. Incluye microservicios independientes de estudiantes y cursos, cada uno con su propia base de datos, y un API Gateway .NET opcional.

## Requisitos

- .NET 10 SDK.
- Docker Desktop con soporte para contenedores Linux, o SQL Server instalado localmente.

## Ejecutar todo con Docker

1. Copia `.env.example` a `.env` y, si quieres, cambia `MSSQL_SA_PASSWORD` por una contraseña fuerte.
2. Desde la raíz del proyecto ejecuta:

```powershell
docker compose up --build
```

Los servicios quedan disponibles en el gateway `http://localhost:3000`, estudiantes `http://localhost:3001` y cursos `http://localhost:3002`. SQL Server se publica en el puerto `1433`. Al iniciar, cada microservicio crea su base (`db_estudiantes` o `db_cursos`) y sus tablas si todavía no existen. Los datos persisten en un volumen de Docker.

Para apagar los servicios sin borrar los datos: `docker compose down`. Para borrar también la base persistida: `docker compose down -v`.

## Ejecutar localmente

Los perfiles locales ya apuntan a la instancia `DESKTOP-AS45JIE\SQLEXPRESS` y a las bases `db_estudiantes` y `db_cursos` que creaste en SSMS, usando autenticación de Windows. Ejecuta cada servicio en una terminal independiente:

```powershell
dotnet run --project src\Estudiantes.Api
```

En otra terminal, ejecuta `dotnet run --project src\Cursos.Api`. En una tercera terminal, ejecuta `dotnet run --project src\Gateway.Api` para habilitar el acceso centralizado. Las APIs crearán las tablas al iniciar si las bases están vacías. Si tu instancia o autenticación difieren, actualiza las cadenas en los `appsettings.Development.json` correspondientes. Las rutas directas se sirven en `localhost:3001` y `localhost:3002`; el gateway usa `localhost:3000`.

## Endpoints

Las rutas directas y las del gateway son iguales:

| Método | Ruta | Acción |
| --- | --- | --- |
| GET | `/health` | Estado del servicio |
| GET | `/api/estudiantes` | Listar estudiantes |
| GET | `/api/estudiantes/{id}` | Consultar estudiante |
| POST | `/api/estudiantes` | Registrar estudiante |
| PUT | `/api/estudiantes/{id}` | Actualizar estudiante |
| DELETE | `/api/estudiantes/{id}` | Eliminar estudiante |
| GET | `/api/cursos` | Listar cursos |
| GET | `/api/cursos/{id}` | Consultar curso |
| POST | `/api/cursos` | Registrar curso |
| PUT | `/api/cursos/{id}` | Actualizar curso |
| DELETE | `/api/cursos/{id}` | Eliminar curso |

Ejemplo de estudiante:

```json
{
  "codigo": "EST-001",
  "nombres": "Ana",
  "apellidos": "Pérez",
  "correo": "ana@example.edu",
  "carrera": "Ingeniería de Sistemas"
}
```

Ejemplo de curso:

```json
{
  "codigo": "CUR-001",
  "nombre": "Bases de datos",
  "creditos": 4,
  "docente": "Luis Gómez"
}
```

Los códigos deben ser únicos y el correo de estudiante también. Las solicitudes inválidas responden `400`, los recursos inexistentes `404` y los duplicados `409`.

## Páginas web

Cada microservicio también sirve una interfaz web para crear, consultar, editar y eliminar sus registros:

- Estudiantes: `http://localhost:3001/`
- Cursos: `http://localhost:3002/`

## Pruebas

Las pruebas xUnit usan una base EF Core en memoria; no requieren una instancia SQL Server:

```powershell
dotnet test
```
