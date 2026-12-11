# ProyectosApp — ASP.NET Core MVC (Gestión de Proyectos y Tareas)

Aplicación web completa en **ASP.NET Core 8 MVC** (Razor `.cshtml` + Bootstrap 5 + Entity Framework Core), con un dominio de **gestión de proyectos y tareas** (no bibliotecario), que integra los conceptos de las Rondas 1 a 3 y está lista para la evaluación de la Ronda 4/5.

> ⚠️ Este entorno de generación no tiene el SDK de .NET instalado ni acceso a NuGet, por lo que el código **no fue compilado aquí**. Está escrito siguiendo los patrones estándar de ASP.NET Core 8 / EF Core 8 / Identity, listo para restaurar y ejecutar en tu máquina con el SDK de .NET 8.

---

## 1. Dominio y relación entre entidades

| Entidad | Rol | Relación |
|---|---|---|
| `Proyecto` | Padre | Tiene muchas `Tarea` (1:N) |
| `Tarea` | Hija | Pertenece a un `Proyecto` (clave foránea `ProyectoId`) |

- `Proyecto`: `Nombre`, `Descripcion`, `FechaInicio`, `FechaFin`, `Estado` (enum), navegación `ICollection<Tarea>`.
- `Tarea`: `Titulo`, `Descripcion`, `Prioridad` (enum), `Estado` (enum), `FechaLimite`, `AsignadoA`, `ProyectoId` (FK), navegación `Proyecto`.
- Borrado en cascada: eliminar un `Proyecto` elimina sus `Tarea` asociadas (`OnDelete(DeleteBehavior.Cascade)`).

## 2. Estructura del proyecto (patrón MVC)

```
ProyectosApp-Solution/
├── ProyectosApp/                      # Proyecto web MVC
│   ├── Models/                        # Entidades de dominio (Proyecto, Tarea, ApplicationUser, Enums)
│   ├── ViewModels/                    # DTOs de formularios con Data Annotations (anti over-posting)
│   ├── Data/                          # ApplicationDbContext (EF Core + Identity) y SeedData
│   ├── Services/                      # Lógica de negocio/consultas (capa entre Controllers y EF Core)
│   ├── Controllers/                   # ProyectosController, TareasController, AccountController, HomeController
│   │   └── Api/                       # TareasApiController (endpoints JSON complementarios)
│   ├── Views/                         # Razor .cshtml: Shared/_Layout, Proyectos, Tareas, Account, Home
│   ├── wwwroot/                       # Archivos estáticos (css)
│   ├── Program.cs                     # Configuración de middlewares, Identity, EF Core, Health Checks
│   ├── appsettings.json / .Development.json
│   ├── Dockerfile
│   └── ProyectosApp.csproj
├── ProyectosApp.Tests/                # Pruebas unitarias (xUnit + EF Core InMemory)
├── docker-compose.yml                 # web + SQL Server
├── .github/workflows/ci-cd.yml        # Pipeline CI/CD (GitHub Actions)
├── .env.example                       # Plantilla de variables de entorno (sin secretos reales)
└── .gitignore
```

### Flujo de una petición (Request → Response)

```
Navegador (GET/POST) 
   → Routing (Program.cs: MapControllerRoute "{controller}/{action}/{id?}")
   → Middleware pipeline (HTTPS redirect → Static files → Authentication → Authorization)
   → Controller (ej. ProyectosController.Index)
   → Services (ProyectoService: construye la consulta LINQ con filtros/orden/paginación)
   → Model/DbContext (EF Core traduce LINQ a SQL contra SQL Server)
   → Controller mapea entidades a ViewModel
   → View (Proyectos/Index.cshtml, motor Razor genera HTML)
   → Response (HTML + código de estado HTTP) al navegador
```

Para un **POST** (Create/Edit/Delete) el flujo agrega el patrón **PRG**: el Controller valida `ModelState`, persiste con el Service, y en caso de éxito responde `302 Redirect` hacia un `GET` (en vez de devolver HTML directamente), evitando el reenvío accidental del formulario al refrescar la página.

---

## 3. Ronda 1 — HTTP, rutas y representación

- **Rutas semánticas**: `/Proyectos`, `/Proyectos/Details/5`, `/Proyectos/Create`, `/Tareas?proyectoId=1&estado=Pendiente`, vía la ruta convencional `{controller}/{action}/{id?}`.
- **Verbos HTTP diferenciados**: `[HttpGet]` para mostrar formularios/listados (operación segura e idempotente), `[HttpPost]` para mutaciones. La API complementaria (`/api/tareas`) añade `PUT` (reemplazo completo), `PATCH` (actualización parcial del estado) y `DELETE`.
- **Códigos de estado**:
  - `200 OK` — vistas y `Get`/`GetById` de la API.
  - `201 Created` — `POST /api/tareas` (con cabecera `Location`).
  - `204 No Content` — `PUT`/`DELETE` exitosos en la API.
  - `302 Redirect` — patrón PRG tras un `POST` MVC exitoso.
  - `400 Bad Request` — `ModelState` inválido o inconsistencia `id` vs. cuerpo.
  - `401/403` — ver sección de autenticación.
  - `404 Not Found` — recurso inexistente (`Details/Edit/Delete` con `id` inválido).
- **Query params** (`[FromQuery]`): `search`, `estado`, `prioridad`, `proyectoId`, `sortOrder`, `page` en las acciones `Index`, para búsqueda, filtrado, ordenamiento y paginación sin recargar toda la lista.
- **Body y formatos de representación**:
  - Las vistas MVC usan formularios HTML (`application/x-www-form-urlencoded`, o `multipart/form-data` si hubiera subida de archivos) — el *model binder* de MVC los mapea al ViewModel.
  - La API JSON (`/api/tareas`) consume/produce `application/json` vía `[FromBody]` y serialización automática de `ControllerBase`.
- **Cabeceras HTTP** relevantes: `Content-Type` (indica el formato del cuerpo), `Location` (en `201 Created`, apunta al nuevo recurso), `Set-Cookie`/`Cookie` (sesión de autenticación), y las de caché (`Cache-Control`, usada en `Error()` para no cachear errores).

## 4. Ronda 2 — Autenticación y autorización

- **ASP.NET Core Identity** con cookies (`AddDefaultIdentity<ApplicationUser>().AddRoles<IdentityRole>()`), roles `Admin` y `Usuario`.
- `[Authorize]` a nivel de controlador (requiere sesión iniciada) y `[Authorize(Roles = "Admin")]` en las acciones `Delete` de `Proyectos`/`Tareas` y en el `DELETE` de la API.
- **CSRF**: todo formulario `POST` incluye `@Html.AntiForgeryToken()` y la acción correspondiente tiene `[ValidateAntiForgeryToken]`.
- **Sin secretos hardcodeados**: la cadena de conexión y la contraseña del admin se leen de `appsettings`, `dotnet user-secrets` o variables de entorno (`ConnectionStrings__DefaultConnection`, `ADMIN_PASSWORD`, `DB_PASSWORD`).
- **Cookies/Sesión vs. JWT vs. OAuth** (ver guía de defensa, punto 7, para la explicación completa que pide la consigna).

## 5. Ronda 3 — Nube, contenedores y CI/CD

- **Dockerfile multi-stage**: build (SDK) → publish → runtime (`aspnet:8.0`, imagen liviana sin SDK).
- **docker-compose.yml**: servicio `web` + `db` (SQL Server 2022), con `healthcheck` en la base y `depends_on: condition: service_healthy`.
- **GitHub Actions** (`.github/workflows/ci-cd.yml`): `dotnet restore` → `dotnet build` → `dotnet test`, y un job adicional que construye la imagen Docker.
- **Health check** expuesto en `/health` (`AddHealthChecks().AddDbContextCheck<ApplicationDbContext>()`), usado por Kubernetes como *liveness/readiness probe*.
- Estrategias de despliegue: ver guía de defensa, punto 8.

## 6. Vistas Razor

- `_Layout.cshtml`: navegación con estado de autenticación (`SignInManager.IsSignedIn`), rol visible, y alertas de `TempData` para feedback CRUD.
- `Index` de Proyectos/Tareas: barra de búsqueda/filtros vía query params + tabla + paginación.
- `Create`/`Edit`: `SelectList` para elegir el `Proyecto` al crear/editar una `Tarea` (relación N:1 visible en el formulario).
- `Details`: muestra los datos relacionados (ej. cantidad de tareas de un proyecto, nombre del proyecto en una tarea).
- `Delete`: vista de confirmación antes del `POST` destructivo.

---

## 7. Comandos paso a paso

### 7.1 Crear el proyecto desde cero (referencia; el código ya está generado en este repo)

```bash
dotnet new mvc -n ProyectosApp
cd ProyectosApp
dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore
dotnet add package Microsoft.AspNetCore.Identity.UI
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package AspNetCore.HealthChecks.SqlServer

cd ..
dotnet new xunit -n ProyectosApp.Tests
cd ProyectosApp.Tests
dotnet add package Microsoft.EntityFrameworkCore.InMemory
dotnet add reference ../ProyectosApp/ProyectosApp.csproj

cd ..
dotnet new sln -n ProyectosApp
dotnet sln add ProyectosApp/ProyectosApp.csproj ProyectosApp.Tests/ProyectosApp.Tests.csproj
```

### 7.2 Restaurar, migrar y ejecutar en local

```bash
cd ProyectosApp-Solution

# Restaurar dependencias (requiere acceso a nuget.org)
dotnet restore

# (Opcional, recomendado) Definir secretos de desarrollo en vez de usar appsettings:
dotnet user-secrets init --project ProyectosApp
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\mssqllocaldb;Database=ProyectosAppDb;Trusted_Connection=True;TrustServerCertificate=True" --project ProyectosApp

# Crear la migración inicial de EF Core
dotnet ef migrations add InitialCreate --project ProyectosApp --startup-project ProyectosApp

# Aplicar la migración (crea la base de datos)
dotnet ef database update --project ProyectosApp --startup-project ProyectosApp

# Ejecutar la aplicación (también aplica migraciones pendientes al iniciar vía SeedData)
dotnet run --project ProyectosApp
```

La app queda disponible en `https://localhost:xxxx`. Usuario admin sembrado automáticamente: `admin@proyectosapp.com` / `Admin#2026!` (o el valor de `ADMIN_PASSWORD` si lo definiste).

### 7.3 Ejecutar las pruebas unitarias

```bash
dotnet test
```

### 7.4 Ejecutar con Docker / docker-compose

```bash
cp .env.example .env
# Edita .env y define DB_PASSWORD y ADMIN_PASSWORD con valores reales

docker compose up --build
```

La app queda expuesta en `http://localhost:8080`, con SQL Server en el contenedor `db`. Las migraciones se aplican automáticamente al iniciar (`SeedData.InitializeAsync`).

---

## 8. Guía rápida de defensa técnica (Ronda 4/5)

**1. Modelo de datos y relaciones**
"`Proyecto` y `Tarea` tienen una relación 1:N: un proyecto agrupa varias tareas, y cada tarea pertenece a un único proyecto mediante la clave foránea `ProyectoId`. Configuré el borrado en cascada en `OnModelCreating` para mantener la integridad referencial: si se elimina un proyecto, se eliminan sus tareas."

**2. ViewModels y validaciones**
"No expongo las entidades de EF Core directamente en los formularios para evitar *over-posting* (que alguien envíe campos que no debería poder modificar, como el `Id` de otro registro). Cada ViewModel usa Data Annotations (`[Required]`, `[StringLength]`, `[Range]`) que generan validación tanto en servidor (`ModelState.IsValid`) como en cliente (jQuery Unobtrusive Validation, vía `_ValidationScriptsPartial`)."

**3. Rutas, métodos HTTP y PRG**
"Uso `[HttpGet]` para operaciones de lectura (idempotentes y sin efectos secundarios) y `[HttpPost]` para mutaciones. Tras un `POST` exitoso respondo con `RedirectToAction` (302) en vez de una vista directa — es el patrón Post-Redirect-Get, que evita que un refresh del navegador reenvíe el formulario."

**4. Cabeceras, body y query params**
"Los formularios Razor envían el cuerpo como `application/x-www-form-urlencoded`; la API complementaria en `/api/tareas` consume y produce `application/json`. Los filtros de búsqueda, estado y paginación van en la *query string* (`[FromQuery]`) porque no modifican estado del servidor y así las URLs son compartibles/bookmarkeables."

**5. Códigos de estado**
"Devuelvo `404` cuando el recurso no existe, `400` cuando el `ModelState` es inválido o hay inconsistencia de datos, `401/403` para problemas de autenticación/autorización, `201` al crear un recurso vía API (con `Location`), y `204` cuando una actualización/eliminación no necesita devolver contenido."

**6. Autenticación y autorización**
"Uso ASP.NET Core Identity con autenticación basada en cookies, que es el mecanismo nativo y recomendado para aplicaciones MVC renderizadas en servidor (a diferencia de JWT, pensado para APIs *stateless* consumidas por SPAs o apps móviles). Protejo acciones con `[Authorize]` y restrinjo operaciones destructivas a `[Authorize(Roles = "Admin")]`. Todo formulario `POST` lleva un token anti-falsificación (`[ValidateAntiForgeryToken]`) para mitigar CSRF."

**7. Cookies/Sesión vs. JWT vs. OAuth**
- *Cookies/Sesión* (usado aquí): el servidor mantiene el estado de la sesión; el navegador reenvía automáticamente la cookie firmada/encriptada en cada petición. Ideal para apps MVC renderizadas en servidor, mismo dominio.
- *JWT*: token *stateless* autocontenido, el servidor no guarda sesión; típico en APIs consumidas por SPAs o móviles, y en escenarios multi-dominio/microservicios.
- *OAuth*: protocolo de **delegación de autorización** (no de autenticación por sí mismo) — permite, por ejemplo, "iniciar sesión con Google/GitHub" sin compartir la contraseña; en MVC normalmente se combina con cookies para la sesión local tras el *login* externo.
- En todos los casos, el transporte debe ser sobre **HTTPS/TLS** para que la cookie o el token no viajen en texto plano.

**8. Nube y despliegue**
- El `Dockerfile` multi-stage separa compilación de runtime, reduciendo el tamaño de la imagen final y la superficie de ataque.
- El endpoint `/health` permite a un orquestador (Kubernetes) saber si el pod está vivo (*liveness probe*) y listo para recibir tráfico (*readiness probe*, ya que valida la conexión a la base de datos).
- Estrategias de despliegue:
  - **Rolling Update**: reemplaza instancias viejas por nuevas de forma gradual; es el default de Kubernetes Deployments. Bajo riesgo, sin downtime, pero ambas versiones coexisten brevemente.
  - **Blue/Green**: se despliega la versión nueva ("green") en paralelo a la actual ("blue") y se cambia el tráfico de un entorno al otro de forma instantánea (ideal para rollback inmediato).
  - **Canary**: se enruta un pequeño porcentaje del tráfico real a la nueva versión antes de liberarla al 100%, permitiendo detectar errores con impacto limitado.
- El pipeline de CI/CD (`dotnet restore/build/test` + build de imagen Docker) es la base sobre la que se añadiría `docker push` a un *registry* y el `kubectl apply`/`helm upgrade` correspondiente para completar el CD.

---

## Notas finales

- El dominio elegido (**Proyectos y Tareas**) es intencionalmente distinto al de un sistema de biblioteca, pero sigue exactamente los mismos principios de MVC, CRUD, relaciones 1:N y las demás consignas pedidas — por lo que la estructura es directamente adaptable a cualquier otro dominio (inventario, pedidos, citas médicas, etc.) cambiando únicamente `Models`, `ViewModels`, `Services`, `Controllers` y `Views` específicos.
- Como el entorno de generación no tiene el SDK de .NET ni acceso a NuGet, no se ejecutó `dotnet build`/`dotnet test` aquí. Antes de la entrega final, ejecútalos localmente (sección 7.2–7.3) para confirmar que compila y las pruebas pasan.
