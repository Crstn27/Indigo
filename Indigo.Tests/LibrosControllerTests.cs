using Indigo.Application.DTOs;
using Indigo.Tests.TestHelpers;
using Xunit;

public class LibrosControllerTests : IClassFixture<TestFixture>
{
    private readonly TestFixture _fixture;

    public LibrosControllerTests(TestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task CrearLibro_DeberiaCrearLibro()
    {
        var libro = new LibroDto(Guid.NewGuid(), "Libro A", "Autor", 3);
        var created = await _fixture.LibroService.CreateAsync(libro);
        Assert.Equal(libro.ISBN, created.ISBN);
    }

    [Fact]
    public async Task GetLibros_DeberiaListarLibros()
    {
        var libro = new LibroDto(Guid.NewGuid(), "Libro B", "Autor B", 2);
        await _fixture.LibroService.CreateAsync(libro);

        var list = await _fixture.LibroService.GetAllAsync();
        Assert.Contains(list, l => l.ISBN == libro.ISBN);
    }

    [Fact]
    public async Task DeleteLibro_DeberiaEliminarLibro()
    {
        var libro = new LibroDto(Guid.NewGuid(), "Libro C", "Autor C", 1);
        await _fixture.LibroService.CreateAsync(libro);

        await _fixture.LibroService.DeleteAsync(libro.ISBN);

        var found = await _fixture.LibroService.GetByIdAsync(libro.ISBN);
        Assert.Null(found);
    }
}
