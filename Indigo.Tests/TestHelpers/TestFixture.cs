using AutoMapper;
using Indigo.Application.Mapping;
using Indigo.Application.Services;
using Indigo.Infrastructure.Persistence;
using Indigo.Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace Indigo.Tests.TestHelpers;

public class TestFixture : IDisposable
{
    public AppDbContext Context { get; }
    public UnitOfWork UnitOfWork { get; }
    public IMapper Mapper { get; }
    public UsuarioService UsuarioService { get; }
    public LibroService LibroService { get; }
    public PrestamoService PrestamoService { get; }

    public TestFixture()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        Context = new AppDbContext(options);
        // Seed TipoUsuario
        if (!Context.TipoUsuarios.Any())
        {
            Context.TipoUsuarios.AddRange(
                new Indigo.Domain.Entities.TipoUsuario { TipoUsuarioId = 1, Descripcion = "Estudiante" },
                new Indigo.Domain.Entities.TipoUsuario { TipoUsuarioId = 2, Descripcion = "Profesor" },
                new Indigo.Domain.Entities.TipoUsuario { TipoUsuarioId = 3, Descripcion = "Investigador" }
            );
            Context.SaveChanges();
        }

        UnitOfWork = new UnitOfWork(Context);

        var config = new MapperConfiguration(cfg => cfg.AddProfile<AutoMapperProfile>());
        Mapper = config.CreateMapper();

        UsuarioService = new UsuarioService(UnitOfWork, Mapper);
        LibroService = new LibroService(UnitOfWork, Mapper);
        PrestamoService = new PrestamoService(UnitOfWork, Mapper);
    }

    public void Dispose()
    {
        Context.Dispose();
    }
}
