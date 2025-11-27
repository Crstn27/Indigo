using Indigo.Domain.Entities;
using Indigo.Infrastructure.Persistence;

namespace Indigo.Infrastructure.Data;

public static class SeedData
{
    public static void Seed(AppDbContext context)
    {
        if (!context.TipoUsuarios.Any())
        {
            context.TipoUsuarios.AddRange(
                new TipoUsuario{ TipoUsuarioId = 1, Descripcion = "Estudiante"},
                new TipoUsuario{ TipoUsuarioId = 2, Descripcion = "Profesor"},
                new TipoUsuario{ TipoUsuarioId = 3, Descripcion = "Investigador"}
            );
            context.SaveChanges();
        }
    }
}
