# ProyectosApp - Gestión de Proyectos y Tareas

Aplicación web ASP.NET Core MVC para la gestión de proyectos, tareas, entregas de deberes y calificaciones. Incluye autenticación con roles (Admin y Usuario), carga de archivos (PDF, DOCX, PPTX, ZIP), y un panel de revisión para el administrador.

## 🚀 Tecnologías

- **Framework:** ASP.NET Core 8 MVC
- **Base de datos:** SQL Server 2022 (Docker)
- **Autenticación:** ASP.NET Core Identity
- **ORM:** Entity Framework Core
- **Frontend:** Bootstrap 5.3, Bootstrap Icons, tema oscuro personalizado
- **Contenedores:** Docker y Docker Compose
- **CI/CD:** GitHub Actions

## 📋 Funcionalidades

### Para el Administrador
- Gestión completa de proyectos y tareas (CRUD).
- Asignación de tareas a usuarios por correo electrónico.
- Definición del "Tema a desarrollar" para cada tarea.
- Revisión de entregas: descarga de archivos y calificación con nota y feedback.
- Panel de control con estadísticas.

### Para el Usuario (Estudiante)
- Visualización de sus tareas asignadas.
- Subida de archivos en formato `.pdf`, `.docx`, `.pptx` o `.zip` (máx. 50 MB).
- Consulta de la nota y el feedback del administrador.
- Seguridad: solo puede ver y editar sus propias entregas.

## 🛠️ Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (para la base de datos y la app)
- Git

## ⚙️ Configuración del entorno

1. **Clona el repositorio:**
   ```bash
   git clone https://github.com/jesusriofrio/ProyectosApp-Solution.git
   cd ProyectosApp-Solution