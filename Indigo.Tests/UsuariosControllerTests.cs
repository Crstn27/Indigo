using Indigo.Application.DTOs;
using Indigo.Tests.TestHelpers;
using Xunit;

public class UsuariosControllerTests : IClassFixture<TestFixture>
{
    private readonly TestFixture _fixture;

    public UsuariosControllerTests(TestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task CrearUsuario_DeberiaCrearUsuario()
    {
        var usuario = new UsuarioDto("12345", "Juan Perez", 1);
        var created = await _fixture.UsuarioService.CreateAsync(usuario);

        Assert.Equal(usuario.Identificacion, created.Identificacion);
        Assert.Equal(usuario.Nombre, created.Nombre);
    }

    [Fact]
    public async Task GetUsuario_DeberiaDevolverUsuarioExistente()
    {
        var usuario = new UsuarioDto("54321", "Ana", 2);
        await _fixture.UsuarioService.CreateAsync(usuario);

        var found = await _fixture.UsuarioService.GetByIdAsync(usuario.Identificacion);
        Assert.NotNull(found);
        Assert.Equal(usuario.Nombre, found!.Nombre);
    }

    [Fact]
    public async Task DeleteUsuario_DeberiaEliminarUsuario()
    {
        var usuario = new UsuarioDto("99999", "Borrar", 1);
        await _fixture.UsuarioService.CreateAsync(usuario);

        await _fixture.UsuarioService.DeleteAsync(usuario.Identificacion);

        var found = await _fixture.UsuarioService.GetByIdAsync(usuario.Identificacion);
        Assert.Null(found);
    }
}
