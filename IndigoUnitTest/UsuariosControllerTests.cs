using Indigo.API.Controllers;
using Indigo.Application.DTOs;
using Indigo.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace IndigoUnitTest;

public class UsuariosControllerTests
{
    private readonly Mock<IUsuarioService> _mockUsuarioService;
    private readonly UsuariosController _controller;

    public UsuariosControllerTests()
    {
        _mockUsuarioService = new Mock<IUsuarioService>();
        _controller = new UsuariosController(_mockUsuarioService.Object);
    }

    #region GetAll Tests
    [Fact]
    public async Task GetAll_WithUsers_ReturnsOkResultWithUsers()
    {
        // Arrange
        var usuarios = new List<UsuarioDto>
        {
            new("12345", "Juan Pérez", 1),
            new("67890", "María García", 2)
        };
        _mockUsuarioService.Setup(s => s.GetAllAsync()).ReturnsAsync(usuarios);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedUsuarios = Assert.IsType<List<UsuarioDto>>(okResult.Value);
        Assert.Equal(2, returnedUsuarios.Count);
        _mockUsuarioService.Verify(s => s.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAll_WithNoUsers_ReturnsOkResultWithEmptyList()
    {
        // Arrange
        var usuarios = new List<UsuarioDto>();
        _mockUsuarioService.Setup(s => s.GetAllAsync()).ReturnsAsync(usuarios);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedUsuarios = Assert.IsType<List<UsuarioDto>>(okResult.Value);
        Assert.Empty(returnedUsuarios);
        _mockUsuarioService.Verify(s => s.GetAllAsync(), Times.Once);
    }
    #endregion

    #region Get Tests
    [Fact]
    public async Task Get_WithValidIdentificacion_ReturnsOkResultWithUsuario()
    {
        // Arrange
        string identificacion = "12345";
        var usuario = new UsuarioDto(identificacion, "Juan Pérez", 1);
        _mockUsuarioService.Setup(s => s.GetByIdAsync(identificacion)).ReturnsAsync(usuario);

        // Act
        var result = await _controller.Get(identificacion);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedUsuario = Assert.IsType<UsuarioDto>(okResult.Value);
        Assert.Equal(identificacion, returnedUsuario.Identificacion);
        Assert.Equal("Juan Pérez", returnedUsuario.Nombre);
        _mockUsuarioService.Verify(s => s.GetByIdAsync(identificacion), Times.Once);
    }

    [Fact]
    public async Task Get_WithInvalidIdentificacion_ReturnsNotFoundResult()
    {
        // Arrange
        string identificacion = "99999";
        _mockUsuarioService.Setup(s => s.GetByIdAsync(identificacion)).ReturnsAsync((UsuarioDto?)null);

        // Act
        var result = await _controller.Get(identificacion);

        // Assert
        Assert.IsType<NotFoundResult>(result);
        _mockUsuarioService.Verify(s => s.GetByIdAsync(identificacion), Times.Once);
    }
    #endregion

    #region Create Tests
    [Fact]
    public async Task Create_WithValidData_ReturnsCreatedAtActionResult()
    {
        // Arrange
        var usuarioDto = new UsuarioDto("12345", "Juan Pérez", 1);
        var createdUsuario = new UsuarioDto("12345", "Juan Pérez", 1);
        _mockUsuarioService.Setup(s => s.CreateAsync(usuarioDto)).ReturnsAsync(createdUsuario);

        // Act
        var result = await _controller.Create(usuarioDto);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(UsuariosController.Get), createdResult.ActionName);
        Assert.Equal("12345", createdResult.RouteValues!["identificacion"]);
        var returnedUsuario = Assert.IsType<UsuarioDto>(createdResult.Value);
        Assert.Equal("Juan Pérez", returnedUsuario.Nombre);
        _mockUsuarioService.Verify(s => s.CreateAsync(usuarioDto), Times.Once);
    }

    [Fact]
    public async Task Create_WithAfiliadoType_ReturnsCreatedAtActionResult()
    {
        // Arrange
        var usuarioDto = new UsuarioDto("11111", "Usuario Afiliado", 1);
        _mockUsuarioService.Setup(s => s.CreateAsync(usuarioDto)).ReturnsAsync(usuarioDto);

        // Act
        var result = await _controller.Create(usuarioDto);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.NotNull(createdResult);
        _mockUsuarioService.Verify(s => s.CreateAsync(usuarioDto), Times.Once);
    }

    [Fact]
    public async Task Create_WithEmpleadoType_ReturnsCreatedAtActionResult()
    {
        // Arrange
        var usuarioDto = new UsuarioDto("22222", "Usuario Empleado", 2);
        _mockUsuarioService.Setup(s => s.CreateAsync(usuarioDto)).ReturnsAsync(usuarioDto);

        // Act
        var result = await _controller.Create(usuarioDto);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.NotNull(createdResult);
        _mockUsuarioService.Verify(s => s.CreateAsync(usuarioDto), Times.Once);
    }

    [Fact]
    public async Task Create_WithInvitadoType_ReturnsCreatedAtActionResult()
    {
        // Arrange
        var usuarioDto = new UsuarioDto("33333", "Usuario Invitado", 3);
        _mockUsuarioService.Setup(s => s.CreateAsync(usuarioDto)).ReturnsAsync(usuarioDto);

        // Act
        var result = await _controller.Create(usuarioDto);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.NotNull(createdResult);
        _mockUsuarioService.Verify(s => s.CreateAsync(usuarioDto), Times.Once);
    }
    #endregion

    #region Update Tests
    [Fact]
    public async Task Update_WithValidData_ReturnsNoContentResult()
    {
        // Arrange
        string identificacion = "12345";
        var usuarioDto = new UsuarioDto(identificacion, "Juan Pérez Actualizado", 1);
        _mockUsuarioService.Setup(s => s.UpdateAsync(identificacion, usuarioDto)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.Update(identificacion, usuarioDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
        _mockUsuarioService.Verify(s => s.UpdateAsync(identificacion, usuarioDto), Times.Once);
    }

    [Fact]
    public async Task Update_WithDifferentIdentificacion_ReturnsNoContentResult()
    {
        // Arrange
        string identificacion = "12345";
        var usuarioDto = new UsuarioDto("12345", "Usuario", 2);
        _mockUsuarioService.Setup(s => s.UpdateAsync(identificacion, usuarioDto)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.Update(identificacion, usuarioDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
        _mockUsuarioService.Verify(s => s.UpdateAsync(identificacion, usuarioDto), Times.Once);
    }
    #endregion

    #region Delete Tests
    [Fact]
    public async Task Delete_WithValidIdentificacion_ReturnsNoContentResult()
    {
        // Arrange
        string identificacion = "12345";
        _mockUsuarioService.Setup(s => s.DeleteAsync(identificacion)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.Delete(identificacion);

        // Assert
        Assert.IsType<NoContentResult>(result);
        _mockUsuarioService.Verify(s => s.DeleteAsync(identificacion), Times.Once);
    }

    [Fact]
    public async Task Delete_WithMultipleUsers_DeletesCorrectUser()
    {
        // Arrange
        string identificacion1 = "12345";
        string identificacion2 = "67890";
        _mockUsuarioService.Setup(s => s.DeleteAsync(identificacion1)).Returns(Task.CompletedTask);
        _mockUsuarioService.Setup(s => s.DeleteAsync(identificacion2)).Returns(Task.CompletedTask);

        // Act
        await _controller.Delete(identificacion1);
        await _controller.Delete(identificacion2);

        // Assert
        _mockUsuarioService.Verify(s => s.DeleteAsync(identificacion1), Times.Once);
        _mockUsuarioService.Verify(s => s.DeleteAsync(identificacion2), Times.Once);
    }
    #endregion
}
