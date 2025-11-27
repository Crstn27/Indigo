# Indigo — Biblioteca API (.NET 8)

Resumen rápido
- API REST para gestión de Usuarios, Libros y Préstamos.
- Implementación con Clean Architecture: Domain, Application, Infrastructure, API (Presentation) y Tests.
- Persistencia: EF Core InMemory.
- Patrones: Repository genérico + Unit of Work.
- Mapeo: AutoMapper. Validación: FluentValidation.
- Tests: xUnit (opciones con fixtures InMemory o WebApplicationFactory).

Estructura de proyectos
- Indigo.Domain — Entidades del dominio (Usuario, TipoUsuario, Libro, Prestamo).
- Indigo.Application — DTOs, servicios / casos de uso, interfaces, AutoMapper, validadores.
- Indigo.Infrastructure — AppDbContext (EF InMemory), repositorios, UnitOfWork, seed.
- Indigo.API — Controllers, middleware global de errores, Program.cs, Swagger, DI.
- Indigo.Tests — Pruebas xUnit (fixtures InMemory / integración ligera).

Cómo ejecutar (PowerShell, desde la raíz del repo)
```powershell
dotnet restore
dotnet build

# Ejecutar API (Indigo.API)
dotnet run --project [Indigo.API.csproj](http://_vscodecontentref_/0)

# Abrir Swagger UI
# Usualmente: https://localhost:5001/swagger/index.html