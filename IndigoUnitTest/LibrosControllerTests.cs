using Indigo.API.Controllers;
using Indigo.Application.DTOs;
using Indigo.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace IndigoUnitTest;

public class LibrosControllerTests
{
    private readonly Mock<ILibroService> _mockLibroService;
    private readonly LibrosController _controller;

    public LibrosControllerTests()
    {
        _mockLibroService = new Mock<ILibroService>();
        _controller = new LibrosController(_mockLibroService.Object);
    }

    #region GetAll Tests
    [Fact]
    public async Task GetAll_WithBooks_ReturnsOkResultWithBooks()
    {
        // Arrange
        var libros = new List<LibroDto>
        {
            new(Guid.NewGuid(), "Clean Code", "Robert C. Martin", 5),
            new(Guid.NewGuid(), "Design Patterns", "Gang of Four", 3)
        };
        _mockLibroService.Setup(s => s.GetAllAsync()).ReturnsAsync(libros);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedLibros = Assert.IsType<List<LibroDto>>(okResult.Value);
        Assert.Equal(2, returnedLibros.Count);
        _mockLibroService.Verify(s => s.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAll_WithNoBooks_ReturnsOkResultWithEmptyList()
    {
        // Arrange
        var libros = new List<LibroDto>();
        _mockLibroService.Setup(s => s.GetAllAsync()).ReturnsAsync(libros);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedLibros = Assert.IsType<List<LibroDto>>(okResult.Value);
        Assert.Empty(returnedLibros);
        _mockLibroService.Verify(s => s.GetAllAsync(), Times.Once);
    }
    #endregion

    #region Get Tests
    [Fact]
    public async Task Get_WithValidISBN_ReturnsOkResultWithBook()
    {
        // Arrange
        var isbn = Guid.NewGuid();
        var libro = new LibroDto(isbn, "Clean Code", "Robert C. Martin", 5);
        _mockLibroService.Setup(s => s.GetByIdAsync(isbn)).ReturnsAsync(libro);

        // Act
        var result = await _controller.Get(isbn);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedLibro = Assert.IsType<LibroDto>(okResult.Value);
        Assert.Equal(isbn, returnedLibro.ISBN);
        Assert.Equal("Clean Code", returnedLibro.Titulo);
        _mockLibroService.Verify(s => s.GetByIdAsync(isbn), Times.Once);
    }

    [Fact]
    public async Task Get_WithInvalidISBN_ReturnsNotFoundResult()
    {
        // Arrange
        var isbn = Guid.NewGuid();
        _mockLibroService.Setup(s => s.GetByIdAsync(isbn)).ReturnsAsync((LibroDto?)null);

        // Act
        var result = await _controller.Get(isbn);

        // Assert
        Assert.IsType<NotFoundResult>(result);
        _mockLibroService.Verify(s => s.GetByIdAsync(isbn), Times.Once);
    }

    [Fact]
    public async Task Get_WithDifferentBooks_ReturnsCorrectBook()
    {
        // Arrange
        var isbn1 = Guid.NewGuid();
        var isbn2 = Guid.NewGuid();
        var libro1 = new LibroDto(isbn1, "Clean Code", "Robert C. Martin", 5);
        var libro2 = new LibroDto(isbn2, "Design Patterns", "Gang of Four", 3);
        
        _mockLibroService.Setup(s => s.GetByIdAsync(isbn1)).ReturnsAsync(libro1);
        _mockLibroService.Setup(s => s.GetByIdAsync(isbn2)).ReturnsAsync(libro2);

        // Act
        var result1 = await _controller.Get(isbn1);
        var result2 = await _controller.Get(isbn2);

        // Assert
        var okResult1 = Assert.IsType<OkObjectResult>(result1);
        var returnedLibro1 = Assert.IsType<LibroDto>(okResult1.Value);
        Assert.Equal("Clean Code", returnedLibro1.Titulo);

        var okResult2 = Assert.IsType<OkObjectResult>(result2);
        var returnedLibro2 = Assert.IsType<LibroDto>(okResult2.Value);
        Assert.Equal("Design Patterns", returnedLibro2.Titulo);
    }
    #endregion

    #region Create Tests
    [Fact]
    public async Task Create_WithValidData_ReturnsCreatedAtActionResult()
    {
        // Arrange
        var isbn = Guid.NewGuid();
        var libroDto = new LibroDto(isbn, "Clean Code", "Robert C. Martin", 5);
        _mockLibroService.Setup(s => s.CreateAsync(libroDto)).ReturnsAsync(libroDto);

        // Act
        var result = await _controller.Create(libroDto);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(LibrosController.Get), createdResult.ActionName);
        Assert.Equal(isbn, createdResult.RouteValues!["isbn"]);
        var returnedLibro = Assert.IsType<LibroDto>(createdResult.Value);
        Assert.Equal("Clean Code", returnedLibro.Titulo);
        _mockLibroService.Verify(s => s.CreateAsync(libroDto), Times.Once);
    }

    [Fact]
    public async Task Create_WithMultipleBooks_ReturnsCreatedForEach()
    {
        // Arrange
        var isbn1 = Guid.NewGuid();
        var isbn2 = Guid.NewGuid();
        var libroDto1 = new LibroDto(isbn1, "Book 1", "Author 1", 5);
        var libroDto2 = new LibroDto(isbn2, "Book 2", "Author 2", 3);

        _mockLibroService.Setup(s => s.CreateAsync(libroDto1)).ReturnsAsync(libroDto1);
        _mockLibroService.Setup(s => s.CreateAsync(libroDto2)).ReturnsAsync(libroDto2);

        // Act
        var result1 = await _controller.Create(libroDto1);
        var result2 = await _controller.Create(libroDto2);

        // Assert
        var createdResult1 = Assert.IsType<CreatedAtActionResult>(result1);
        var createdResult2 = Assert.IsType<CreatedAtActionResult>(result2);
        Assert.NotNull(createdResult1);
        Assert.NotNull(createdResult2);
        _mockLibroService.Verify(s => s.CreateAsync(libroDto1), Times.Once);
        _mockLibroService.Verify(s => s.CreateAsync(libroDto2), Times.Once);
    }

    [Fact]
    public async Task Create_WithZeroCopies_ReturnsCreatedAtActionResult()
    {
        // Arrange
        var isbn = Guid.NewGuid();
        var libroDto = new LibroDto(isbn, "Rare Book", "Author", 0);
        _mockLibroService.Setup(s => s.CreateAsync(libroDto)).ReturnsAsync(libroDto);

        // Act
        var result = await _controller.Create(libroDto);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.NotNull(createdResult);
    }

    [Fact]
    public async Task Create_WithLargeCopiesNumber_ReturnsCreatedAtActionResult()
    {
        // Arrange
        var isbn = Guid.NewGuid();
        var libroDto = new LibroDto(isbn, "Popular Book", "Author", 1000);
        _mockLibroService.Setup(s => s.CreateAsync(libroDto)).ReturnsAsync(libroDto);

        // Act
        var result = await _controller.Create(libroDto);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.NotNull(createdResult);
    }
    #endregion

    #region Update Tests
    [Fact]
    public async Task Update_WithValidData_ReturnsNoContentResult()
    {
        // Arrange
        var isbn = Guid.NewGuid();
        var libroDto = new LibroDto(isbn, "Clean Code Updated", "Robert C. Martin", 10);
        _mockLibroService.Setup(s => s.UpdateAsync(isbn, libroDto)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.Update(isbn, libroDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
        _mockLibroService.Verify(s => s.UpdateAsync(isbn, libroDto), Times.Once);
    }

    [Fact]
    public async Task Update_WithDifferentCopies_ReturnsNoContentResult()
    {
        // Arrange
        var isbn = Guid.NewGuid();
        var libroDto = new LibroDto(isbn, "Book", "Author", 50);
        _mockLibroService.Setup(s => s.UpdateAsync(isbn, libroDto)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.Update(isbn, libroDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
        _mockLibroService.Verify(s => s.UpdateAsync(isbn, libroDto), Times.Once);
    }

    [Fact]
    public async Task Update_WithTitleChange_ReturnsNoContentResult()
    {
        // Arrange
        var isbn = Guid.NewGuid();
        var libroDto = new LibroDto(isbn, "New Title", "Author", 5);
        _mockLibroService.Setup(s => s.UpdateAsync(isbn, libroDto)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.Update(isbn, libroDto);

        // Assert
        Assert.IsType<NoContentResult>(result);
        _mockLibroService.Verify(s => s.UpdateAsync(isbn, libroDto), Times.Once);
    }
    #endregion

    #region Delete Tests
    [Fact]
    public async Task Delete_WithValidISBN_ReturnsNoContentResult()
    {
        // Arrange
        var isbn = Guid.NewGuid();
        _mockLibroService.Setup(s => s.DeleteAsync(isbn)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.Delete(isbn);

        // Assert
        Assert.IsType<NoContentResult>(result);
        _mockLibroService.Verify(s => s.DeleteAsync(isbn), Times.Once);
    }

    [Fact]
    public async Task Delete_WithMultipleBooks_DeletesCorrectBook()
    {
        // Arrange
        var isbn1 = Guid.NewGuid();
        var isbn2 = Guid.NewGuid();
        _mockLibroService.Setup(s => s.DeleteAsync(isbn1)).Returns(Task.CompletedTask);
        _mockLibroService.Setup(s => s.DeleteAsync(isbn2)).Returns(Task.CompletedTask);

        // Act
        await _controller.Delete(isbn1);
        await _controller.Delete(isbn2);

        // Assert
        _mockLibroService.Verify(s => s.DeleteAsync(isbn1), Times.Once);
        _mockLibroService.Verify(s => s.DeleteAsync(isbn2), Times.Once);
    }
    #endregion
}
