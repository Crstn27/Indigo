using Indigo.Application.DTOs;
using Indigo.Tests.TestHelpers;
using Xunit;

public class PrestamosControllerTests : IClassFixture<TestFixture>
{
    private readonly TestFixture _fixture;

    public PrestamosControllerTests(TestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task CrearPrestamo_DeberiaCrearYDisminuirCopias()
    {
        var libro = new LibroDto(Guid.NewGuid(), "Libro P", "Autor P", 2);
        var usuario = new UsuarioDto("P12345", "Usuario P", 1);

        await _fixture.LibroService.CreateAsync(libro);
        await _fixture.UsuarioService.CreateAsync(usuario);

        var prestamo = await _fixture.PrestamoService.CreateAsync(libro.ISBN, usuario.Identificacion);
        Assert.NotNull(prestamo);

        var updatedLibro = await _fixture.LibroService.GetByIdAsync(libro.ISBN);
        Assert.Equal(1, updatedLibro!.CopiasDisponibles);
    }

    [Fact]
    public async Task DevolverPrestamo_DeberiaAumentarCopias()
    {
        var libro = new LibroDto(Guid.NewGuid(), "Libro Q", "Autor Q", 1);
        var usuario = new UsuarioDto("P54321", "Usuario Q", 1);

        await _fixture.LibroService.CreateAsync(libro);
        await _fixture.UsuarioService.CreateAsync(usuario);

        var prestamo = await _fixture.PrestamoService.CreateAsync(libro.ISBN, usuario.Identificacion);
        var devolucion = await _fixture.PrestamoService.DevolverAsync(prestamo.PrestamoId);

        Assert.Equal("DEVUELTO", devolucion.Estado);

        var updatedLibro = await _fixture.LibroService.GetByIdAsync(libro.ISBN);
        Assert.Equal(1, updatedLibro!.CopiasDisponibles);
    }

    [Fact]
    public async Task CrearPrestamo_SinCopias_DeberiaRetornarError()
    {
        var libro = new LibroDto(Guid.NewGuid(), "Libro R", "Autor R", 0);
        var usuario = new UsuarioDto("P00001", "Usuario R", 1);

        await _fixture.LibroService.CreateAsync(libro);
        await _fixture.UsuarioService.CreateAsync(usuario);

        await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            await _fixture.PrestamoService.CreateAsync(libro.ISBN, usuario.Identificacion);
        });
    }
}
