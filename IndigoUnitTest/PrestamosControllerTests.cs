using Indigo.API.Controllers;
using Indigo.Application.DTOs;
using Indigo.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace IndigoUnitTest;

public class PrestamosControllerTests
{
    private readonly Mock<IPrestamoService> _mockPrestamoService;
    private readonly PrestamosController _controller;

    public PrestamosControllerTests()
    {
        _mockPrestamoService = new Mock<IPrestamoService>();
        _controller = new PrestamosController(_mockPrestamoService.Object);
    }

    #region GetAll Tests
    [Fact]
    public async Task GetAll_WithPrestamos_ReturnsOkResultWithPrestamos()
    {
        // Arrange
        var prestamos = new List<PrestamoDto>
        {
            new(1, Guid.NewGuid(), "12345", DateOnly.FromDateTime(DateTime.UtcNow), 
                DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)), null, "ACTIVO"),
            new(2, Guid.NewGuid(), "67890", DateOnly.FromDateTime(DateTime.UtcNow), 
                DateOnly.FromDateTime(DateTime.UtcNow.AddDays(8)), null, "ACTIVO")
        };
        _mockPrestamoService.Setup(s => s.GetAllAsync()).ReturnsAsync(prestamos);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedPrestamos = Assert.IsType<List<PrestamoDto>>(okResult.Value);
        Assert.Equal(2, returnedPrestamos.Count);
        _mockPrestamoService.Verify(s => s.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAll_WithNoPrestamos_ReturnsOkResultWithEmptyList()
    {
        // Arrange
        var prestamos = new List<PrestamoDto>();
        _mockPrestamoService.Setup(s => s.GetAllAsync()).ReturnsAsync(prestamos);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedPrestamos = Assert.IsType<List<PrestamoDto>>(okResult.Value);
        Assert.Empty(returnedPrestamos);
        _mockPrestamoService.Verify(s => s.GetAllAsync(), Times.Once);
    }
    #endregion

    #region Get Tests
    [Fact]
    public async Task Get_WithValidId_ReturnsOkResultWithPrestamo()
    {
        // Arrange
        int prestamoId = 1;
        var isbn = Guid.NewGuid();
        var prestamo = new PrestamoDto(prestamoId, isbn, "12345", DateOnly.FromDateTime(DateTime.UtcNow), 
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)), null, "ACTIVO");
        _mockPrestamoService.Setup(s => s.GetByIdAsync(prestamoId)).ReturnsAsync(prestamo);

        // Act
        var result = await _controller.Get(prestamoId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedPrestamo = Assert.IsType<PrestamoDto>(okResult.Value);
        Assert.Equal(prestamoId, returnedPrestamo.PrestamoId);
        Assert.Equal("ACTIVO", returnedPrestamo.Estado);
        _mockPrestamoService.Verify(s => s.GetByIdAsync(prestamoId), Times.Once);
    }

    [Fact]
    public async Task Get_WithInvalidId_ReturnsNotFoundResult()
    {
        // Arrange
        int prestamoId = 999;
        _mockPrestamoService.Setup(s => s.GetByIdAsync(prestamoId)).ReturnsAsync((PrestamoDto?)null);

        // Act
        var result = await _controller.Get(prestamoId);

        // Assert
        Assert.IsType<NotFoundResult>(result);
        _mockPrestamoService.Verify(s => s.GetByIdAsync(prestamoId), Times.Once);
    }

    [Fact]
    public async Task Get_WithDevolvedPrestamo_ReturnsOkResultWithDevueltoStatus()
    {
        // Arrange
        int prestamoId = 1;
        var isbn = Guid.NewGuid();
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        var prestamo = new PrestamoDto(prestamoId, isbn, "12345", hoy.AddDays(-5), 
            hoy.AddDays(5), hoy, "DEVUELTO");
        _mockPrestamoService.Setup(s => s.GetByIdAsync(prestamoId)).ReturnsAsync(prestamo);

        // Act
        var result = await _controller.Get(prestamoId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedPrestamo = Assert.IsType<PrestamoDto>(okResult.Value);
        Assert.Equal("DEVUELTO", returnedPrestamo.Estado);
        Assert.NotNull(returnedPrestamo.FechaDevolucion);
    }
    #endregion

    #region Create Tests - Tipo Usuario 1 (Afiliado)
    [Fact]
    public async Task Create_WithTipoUsuario1_Afiliado_ReturnsCreatedAtActionResult()
    {
        // Arrange
        var isbn = Guid.NewGuid();
        var identificacionUsuario = "12345";
        var request = new PrestamosController.CreatePrestamoRequest(isbn, identificacionUsuario);
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        var prestamo = new PrestamoDto(1, isbn, identificacionUsuario, hoy, 
            hoy.AddDays(10), null, "ACTIVO");
        
        _mockPrestamoService.Setup(s => s.CreateAsync(isbn, identificacionUsuario)).ReturnsAsync(prestamo);

        // Act
        var result = await _controller.Create(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(PrestamosController.Get), createdResult.ActionName);
        Assert.Equal(1, createdResult.RouteValues!["id"]);
        var returnedPrestamo = Assert.IsType<PrestamoDto>(createdResult.Value);
        Assert.Equal("ACTIVO", returnedPrestamo.Estado);
        _mockPrestamoService.Verify(s => s.CreateAsync(isbn, identificacionUsuario), Times.Once);
    }

    [Fact]
    public async Task Create_TipoUsuario1_Afiliado_CanBorrowMultipleBooks()
    {
        // Arrange
        var isbn1 = Guid.NewGuid();
        var isbn2 = Guid.NewGuid();
        var identificacionUsuario = "12345"; // Afiliado (tipo 1)
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        
        var prestamo1 = new PrestamoDto(1, isbn1, identificacionUsuario, hoy, 
            hoy.AddDays(10), null, "ACTIVO");
        var prestamo2 = new PrestamoDto(2, isbn2, identificacionUsuario, hoy, 
            hoy.AddDays(10), null, "ACTIVO");
        
        _mockPrestamoService.Setup(s => s.CreateAsync(isbn1, identificacionUsuario)).ReturnsAsync(prestamo1);
        _mockPrestamoService.Setup(s => s.CreateAsync(isbn2, identificacionUsuario)).ReturnsAsync(prestamo2);

        // Act
        var request1 = new PrestamosController.CreatePrestamoRequest(isbn1, identificacionUsuario);
        var request2 = new PrestamosController.CreatePrestamoRequest(isbn2, identificacionUsuario);
        var result1 = await _controller.Create(request1);
        var result2 = await _controller.Create(request2);

        // Assert
        var createdResult1 = Assert.IsType<CreatedAtActionResult>(result1);
        var createdResult2 = Assert.IsType<CreatedAtActionResult>(result2);
        Assert.NotNull(createdResult1);
        Assert.NotNull(createdResult2);
        _mockPrestamoService.Verify(s => s.CreateAsync(isbn1, identificacionUsuario), Times.Once);
        _mockPrestamoService.Verify(s => s.CreateAsync(isbn2, identificacionUsuario), Times.Once);
    }

    [Fact]
    public async Task Create_TipoUsuario1_Afiliado_HasTenDaysLoan()
    {
        // Arrange
        var isbn = Guid.NewGuid();
        var identificacionUsuario = "12345"; // Afiliado (tipo 1)
        var request = new PrestamosController.CreatePrestamoRequest(isbn, identificacionUsuario);
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        var prestamoFechaDevolucion = hoy.AddDays(10);
        
        var prestamo = new PrestamoDto(1, isbn, identificacionUsuario, hoy, 
            prestamoFechaDevolucion, null, "ACTIVO");
        
        _mockPrestamoService.Setup(s => s.CreateAsync(isbn, identificacionUsuario)).ReturnsAsync(prestamo);

        // Act
        var result = await _controller.Create(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        var returnedPrestamo = Assert.IsType<PrestamoDto>(createdResult.Value);
        // Afiliado debe tener 10 días de préstamo
        Assert.True(returnedPrestamo.FechaDevolucionMaxima >= hoy.AddDays(10));
    }
    #endregion

    #region Create Tests - Tipo Usuario 2 (Empleado)
    [Fact]
    public async Task Create_WithTipoUsuario2_Empleado_ReturnsCreatedAtActionResult()
    {
        // Arrange
        var isbn = Guid.NewGuid();
        var identificacionUsuario = "67890";
        var request = new PrestamosController.CreatePrestamoRequest(isbn, identificacionUsuario);
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        var prestamo = new PrestamoDto(1, isbn, identificacionUsuario, hoy, 
            hoy.AddDays(8), null, "ACTIVO");
        
        _mockPrestamoService.Setup(s => s.CreateAsync(isbn, identificacionUsuario)).ReturnsAsync(prestamo);

        // Act
        var result = await _controller.Create(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(PrestamosController.Get), createdResult.ActionName);
        var returnedPrestamo = Assert.IsType<PrestamoDto>(createdResult.Value);
        Assert.Equal("ACTIVO", returnedPrestamo.Estado);
        _mockPrestamoService.Verify(s => s.CreateAsync(isbn, identificacionUsuario), Times.Once);
    }

    [Fact]
    public async Task Create_TipoUsuario2_Empleado_CanBorrowMultipleBooks()
    {
        // Arrange
        var isbn1 = Guid.NewGuid();
        var isbn2 = Guid.NewGuid();
        var identificacionUsuario = "67890"; // Empleado (tipo 2)
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        
        var prestamo1 = new PrestamoDto(1, isbn1, identificacionUsuario, hoy, 
            hoy.AddDays(8), null, "ACTIVO");
        var prestamo2 = new PrestamoDto(2, isbn2, identificacionUsuario, hoy, 
            hoy.AddDays(8), null, "ACTIVO");
        
        _mockPrestamoService.Setup(s => s.CreateAsync(isbn1, identificacionUsuario)).ReturnsAsync(prestamo1);
        _mockPrestamoService.Setup(s => s.CreateAsync(isbn2, identificacionUsuario)).ReturnsAsync(prestamo2);

        // Act
        var request1 = new PrestamosController.CreatePrestamoRequest(isbn1, identificacionUsuario);
        var request2 = new PrestamosController.CreatePrestamoRequest(isbn2, identificacionUsuario);
        var result1 = await _controller.Create(request1);
        var result2 = await _controller.Create(request2);

        // Assert
        var createdResult1 = Assert.IsType<CreatedAtActionResult>(result1);
        var createdResult2 = Assert.IsType<CreatedAtActionResult>(result2);
        Assert.NotNull(createdResult1);
        Assert.NotNull(createdResult2);
        _mockPrestamoService.Verify(s => s.CreateAsync(isbn1, identificacionUsuario), Times.Once);
        _mockPrestamoService.Verify(s => s.CreateAsync(isbn2, identificacionUsuario), Times.Once);
    }

    [Fact]
    public async Task Create_TipoUsuario2_Empleado_HasEightDaysLoan()
    {
        // Arrange
        var isbn = Guid.NewGuid();
        var identificacionUsuario = "67890"; // Empleado (tipo 2)
        var request = new PrestamosController.CreatePrestamoRequest(isbn, identificacionUsuario);
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        var prestamoFechaDevolucion = hoy.AddDays(8);
        
        var prestamo = new PrestamoDto(1, isbn, identificacionUsuario, hoy, 
            prestamoFechaDevolucion, null, "ACTIVO");
        
        _mockPrestamoService.Setup(s => s.CreateAsync(isbn, identificacionUsuario)).ReturnsAsync(prestamo);

        // Act
        var result = await _controller.Create(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        var returnedPrestamo = Assert.IsType<PrestamoDto>(createdResult.Value);
        // Empleado debe tener 8 días de préstamo
        Assert.True(returnedPrestamo.FechaDevolucionMaxima >= hoy.AddDays(8));
    }
    #endregion

    #region Create Tests - Tipo Usuario 3 (Invitado)
    [Fact]
    public async Task Create_WithTipoUsuario3_Invitado_ReturnsCreatedAtActionResult()
    {
        // Arrange
        var isbn = Guid.NewGuid();
        var identificacionUsuario = "11111";
        var request = new PrestamosController.CreatePrestamoRequest(isbn, identificacionUsuario);
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        var prestamo = new PrestamoDto(1, isbn, identificacionUsuario, hoy, 
            hoy.AddDays(7), null, "ACTIVO");
        
        _mockPrestamoService.Setup(s => s.CreateAsync(isbn, identificacionUsuario)).ReturnsAsync(prestamo);

        // Act
        var result = await _controller.Create(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(PrestamosController.Get), createdResult.ActionName);
        var returnedPrestamo = Assert.IsType<PrestamoDto>(createdResult.Value);
        Assert.Equal("ACTIVO", returnedPrestamo.Estado);
        _mockPrestamoService.Verify(s => s.CreateAsync(isbn, identificacionUsuario), Times.Once);
    }

    [Fact]
    public async Task Create_TipoUsuario3_Invitado_CanBorrowOnlyOneBook()
    {
        // Arrange
        var isbn1 = Guid.NewGuid();
        var identificacionUsuario = "11111"; // Invitado (tipo 3)
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        
        var prestamo1 = new PrestamoDto(1, isbn1, identificacionUsuario, hoy, 
            hoy.AddDays(7), null, "ACTIVO");
        
        _mockPrestamoService.Setup(s => s.CreateAsync(isbn1, identificacionUsuario)).ReturnsAsync(prestamo1);

        // Act
        var request1 = new PrestamosController.CreatePrestamoRequest(isbn1, identificacionUsuario);
        var result1 = await _controller.Create(request1);

        // Assert
        var createdResult1 = Assert.IsType<CreatedAtActionResult>(result1);
        Assert.NotNull(createdResult1);
        _mockPrestamoService.Verify(s => s.CreateAsync(isbn1, identificacionUsuario), Times.Once);
    }

    [Fact]
    public async Task Create_TipoUsuario3_Invitado_HasSevenDaysLoan()
    {
        // Arrange
        var isbn = Guid.NewGuid();
        var identificacionUsuario = "11111"; // Invitado (tipo 3)
        var request = new PrestamosController.CreatePrestamoRequest(isbn, identificacionUsuario);
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        var prestamoFechaDevolucion = hoy.AddDays(7);
        
        var prestamo = new PrestamoDto(1, isbn, identificacionUsuario, hoy, 
            prestamoFechaDevolucion, null, "ACTIVO");
        
        _mockPrestamoService.Setup(s => s.CreateAsync(isbn, identificacionUsuario)).ReturnsAsync(prestamo);

        // Act
        var result = await _controller.Create(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        var returnedPrestamo = Assert.IsType<PrestamoDto>(createdResult.Value);
        // Invitado debe tener 7 días de préstamo
        Assert.True(returnedPrestamo.FechaDevolucionMaxima >= hoy.AddDays(7));
    }

    [Fact]
    public async Task Create_TipoUsuario3_Invitado_CannotBorrowWhenAlreadyHasActiveLoan()
    {
        // Arrange
        var isbn1 = Guid.NewGuid();
        var isbn2 = Guid.NewGuid();
        var identificacionUsuario = "11111"; // Invitado (tipo 3)
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        
        var prestamo1 = new PrestamoDto(1, isbn1, identificacionUsuario, hoy, 
            hoy.AddDays(7), null, "ACTIVO");
        
        _mockPrestamoService.Setup(s => s.CreateAsync(isbn1, identificacionUsuario)).ReturnsAsync(prestamo1);
        _mockPrestamoService.Setup(s => s.CreateAsync(isbn2, identificacionUsuario))
            .ThrowsAsync(new ArgumentException("El usuario ya tiene un libro prestado"));

        // Act
        var request1 = new PrestamosController.CreatePrestamoRequest(isbn1, identificacionUsuario);
        var request2 = new PrestamosController.CreatePrestamoRequest(isbn2, identificacionUsuario);
        
        var result1 = await _controller.Create(request1);
        
        // Assert first loan
        var createdResult1 = Assert.IsType<CreatedAtActionResult>(result1);
        Assert.NotNull(createdResult1);

        // Act - Try to borrow second book
        await Assert.ThrowsAsync<ArgumentException>(async () => await _controller.Create(request2));

        // Assert
        _mockPrestamoService.Verify(s => s.CreateAsync(isbn1, identificacionUsuario), Times.Once);
        _mockPrestamoService.Verify(s => s.CreateAsync(isbn2, identificacionUsuario), Times.Once);
    }

    [Fact]
    public async Task Create_TipoUsuario3_Invitado_AfterReturningCanBorrowAgain()
    {
        // Arrange
        var isbn1 = Guid.NewGuid();
        var isbn2 = Guid.NewGuid();
        var identificacionUsuario = "11111"; // Invitado (tipo 3)
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        
        var prestamo1 = new PrestamoDto(1, isbn1, identificacionUsuario, hoy, 
            hoy.AddDays(7), null, "ACTIVO");
        var prestamoDevuelto = new PrestamoDto(1, isbn1, identificacionUsuario, hoy, 
            hoy.AddDays(7), hoy, "DEVUELTO");
        var prestamo2 = new PrestamoDto(2, isbn2, identificacionUsuario, hoy, 
            hoy.AddDays(7), null, "ACTIVO");
        
        _mockPrestamoService.Setup(s => s.CreateAsync(isbn1, identificacionUsuario)).ReturnsAsync(prestamo1);
        _mockPrestamoService.Setup(s => s.DevolverAsync(1)).ReturnsAsync(prestamoDevuelto);
        _mockPrestamoService.Setup(s => s.CreateAsync(isbn2, identificacionUsuario)).ReturnsAsync(prestamo2);

        // Act
        var request1 = new PrestamosController.CreatePrestamoRequest(isbn1, identificacionUsuario);
        var result1 = await _controller.Create(request1);
        var devolverResult = await _controller.Devolver(1);
        
        var request2 = new PrestamosController.CreatePrestamoRequest(isbn2, identificacionUsuario);
        var result2 = await _controller.Create(request2);

        // Assert
        var createdResult1 = Assert.IsType<CreatedAtActionResult>(result1);
        var devolverOkResult = Assert.IsType<OkObjectResult>(devolverResult);
        var createdResult2 = Assert.IsType<CreatedAtActionResult>(result2);
        Assert.NotNull(createdResult1);
        Assert.NotNull(createdResult2);
        _mockPrestamoService.Verify(s => s.CreateAsync(isbn1, identificacionUsuario), Times.Once);
        _mockPrestamoService.Verify(s => s.DevolverAsync(1), Times.Once);
        _mockPrestamoService.Verify(s => s.CreateAsync(isbn2, identificacionUsuario), Times.Once);
    }
    #endregion

    #region Devolver Tests
    [Fact]
    public async Task Devolver_WithValidId_ReturnsOkResultWithDevueltoStatus()
    {
        // Arrange
        int prestamoId = 1;
        var isbn = Guid.NewGuid();
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        var prestamoDevuelto = new PrestamoDto(prestamoId, isbn, "12345", hoy.AddDays(-5), 
            hoy.AddDays(5), hoy, "DEVUELTO");
        
        _mockPrestamoService.Setup(s => s.DevolverAsync(prestamoId)).ReturnsAsync(prestamoDevuelto);

        // Act
        var result = await _controller.Devolver(prestamoId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedPrestamo = Assert.IsType<PrestamoDto>(okResult.Value);
        Assert.Equal("DEVUELTO", returnedPrestamo.Estado);
        Assert.NotNull(returnedPrestamo.FechaDevolucion);
        _mockPrestamoService.Verify(s => s.DevolverAsync(prestamoId), Times.Once);
    }

    [Fact]
    public async Task Devolver_WithMultiplePrestamos_ReturnsOkForEach()
    {
        // Arrange
        var isbn1 = Guid.NewGuid();
        var isbn2 = Guid.NewGuid();
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        
        var prestamoDevuelto1 = new PrestamoDto(1, isbn1, "12345", hoy.AddDays(-5), 
            hoy.AddDays(5), hoy, "DEVUELTO");
        var prestamoDevuelto2 = new PrestamoDto(2, isbn2, "67890", hoy.AddDays(-3), 
            hoy.AddDays(5), hoy, "DEVUELTO");
        
        _mockPrestamoService.Setup(s => s.DevolverAsync(1)).ReturnsAsync(prestamoDevuelto1);
        _mockPrestamoService.Setup(s => s.DevolverAsync(2)).ReturnsAsync(prestamoDevuelto2);

        // Act
        var result1 = await _controller.Devolver(1);
        var result2 = await _controller.Devolver(2);

        // Assert
        var okResult1 = Assert.IsType<OkObjectResult>(result1);
        var okResult2 = Assert.IsType<OkObjectResult>(result2);
        Assert.NotNull(okResult1);
        Assert.NotNull(okResult2);
        _mockPrestamoService.Verify(s => s.DevolverAsync(1), Times.Once);
        _mockPrestamoService.Verify(s => s.DevolverAsync(2), Times.Once);
    }

    [Fact]
    public async Task Devolver_WithInvalidId_ThrowsException()
    {
        // Arrange
        int prestamoId = 999;
        _mockPrestamoService.Setup(s => s.DevolverAsync(prestamoId))
            .ThrowsAsync(new KeyNotFoundException("Prestamo no encontrado"));

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(async () => await _controller.Devolver(prestamoId));
        _mockPrestamoService.Verify(s => s.DevolverAsync(prestamoId), Times.Once);
    }

    [Fact]
    public async Task Devolver_WithAlreadyDevolvedPrestamo_ThrowsException()
    {
        // Arrange
        int prestamoId = 1;
        _mockPrestamoService.Setup(s => s.DevolverAsync(prestamoId))
            .ThrowsAsync(new InvalidOperationException("Prestamo ya devuelto"));

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(async () => await _controller.Devolver(prestamoId));
        _mockPrestamoService.Verify(s => s.DevolverAsync(prestamoId), Times.Once);
    }
    #endregion

    #region Integration Tests - User Type Comparisons
    [Fact]
    public async Task Create_CompareLoanDaysAcrossUserTypes()
    {
        // Arrange - Afiliado (tipo 1): 10 días
        var isbn1 = Guid.NewGuid();
        var afiliadoId = "12345";
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        var prestamoAfiliado = new PrestamoDto(1, isbn1, afiliadoId, hoy, 
            hoy.AddDays(10), null, "ACTIVO");
        
        // Arrange - Empleado (tipo 2): 8 días
        var isbn2 = Guid.NewGuid();
        var empleadoId = "67890";
        var prestamoEmpleado = new PrestamoDto(2, isbn2, empleadoId, hoy, 
            hoy.AddDays(8), null, "ACTIVO");
        
        // Arrange - Invitado (tipo 3): 7 días
        var isbn3 = Guid.NewGuid();
        var invitadoId = "11111";
        var prestamoInvitado = new PrestamoDto(3, isbn3, invitadoId, hoy, 
            hoy.AddDays(7), null, "ACTIVO");
        
        _mockPrestamoService.Setup(s => s.CreateAsync(isbn1, afiliadoId)).ReturnsAsync(prestamoAfiliado);
        _mockPrestamoService.Setup(s => s.CreateAsync(isbn2, empleadoId)).ReturnsAsync(prestamoEmpleado);
        _mockPrestamoService.Setup(s => s.CreateAsync(isbn3, invitadoId)).ReturnsAsync(prestamoInvitado);

        // Act
        var requestAfiliado = new PrestamosController.CreatePrestamoRequest(isbn1, afiliadoId);
        var requestEmpleado = new PrestamosController.CreatePrestamoRequest(isbn2, empleadoId);
        var requestInvitado = new PrestamosController.CreatePrestamoRequest(isbn3, invitadoId);
        
        var resultAfiliado = await _controller.Create(requestAfiliado);
        var resultEmpleado = await _controller.Create(requestEmpleado);
        var resultInvitado = await _controller.Create(requestInvitado);

        // Assert
        var createdAfiliado = Assert.IsType<CreatedAtActionResult>(resultAfiliado);
        var createdEmpleado = Assert.IsType<CreatedAtActionResult>(resultEmpleado);
        var createdInvitado = Assert.IsType<CreatedAtActionResult>(resultInvitado);
        
        var prestamoAfiliadoResult = Assert.IsType<PrestamoDto>(createdAfiliado.Value);
        var prestamoEmpleadoResult = Assert.IsType<PrestamoDto>(createdEmpleado.Value);
        var prestamoInvitadoResult = Assert.IsType<PrestamoDto>(createdInvitado.Value);
        
        // Verify loan periods: Afiliado (10) > Empleado (8) > Invitado (7)
        Assert.True(prestamoAfiliadoResult.FechaDevolucionMaxima > prestamoEmpleadoResult.FechaDevolucionMaxima);
        Assert.True(prestamoEmpleadoResult.FechaDevolucionMaxima > prestamoInvitadoResult.FechaDevolucionMaxima);
    }
    #endregion
}
