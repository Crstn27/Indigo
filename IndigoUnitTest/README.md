# Pruebas Unitarias - Indigo API

## 📋 Descripción

Este proyecto contiene **47 pruebas unitarias** para los tres controladores principales de la API Indigo:
- **UsuariosController** (12 pruebas)
- **LibrosController** (14 pruebas) 
- **PrestamosController** (21 pruebas)

Las pruebas se enfocan en validar el flujo completo desde los controladores como punto de entrada, usando mocks para aislar las dependencias.

## 🎯 Alcance de las Pruebas

### Controladores Testeados

#### 1️⃣ UsuariosController
- `GET /api/usuarios` - Obtener todos los usuarios
- `GET /api/usuarios/{identificacion}` - Obtener usuario específico
- `POST /api/usuarios` - Crear nuevo usuario (con 3 tipos diferentes)
- `PUT /api/usuarios/{identificacion}` - Actualizar usuario
- `DELETE /api/usuarios/{identificacion}` - Eliminar usuario

#### 2️⃣ LibrosController  
- `GET /api/libros` - Obtener todos los libros
- `GET /api/libros/{isbn}` - Obtener libro específico
- `POST /api/libros` - Crear nuevo libro (con diferentes cantidades de copias)
- `PUT /api/libros/{isbn}` - Actualizar libro
- `DELETE /api/libros/{isbn}` - Eliminar libro

#### 3️⃣ PrestamosController
- `GET /api/prestamos` - Obtener todos los préstamos
- `GET /api/prestamos/{id}` - Obtener préstamo específico
- `POST /api/prestamos` - Crear préstamo (✨ **3 pruebas por cada tipo de usuario**)
- `PATCH /api/prestamos/{id}/devolver` - Devolver préstamo

## ⭐ Énfasis en Tipos de Usuario

Las pruebas del endpoint `POST /api/prestamos` incluyen **casos de prueba específicos para cada tipo de usuario**:

### 👤 Tipo 1 - AFILIADO
```csharp
// 3 pruebas dedicadas:
- Create_WithTipoUsuario1_Afiliado_ReturnsCreatedAtActionResult
- Create_TipoUsuario1_Afiliado_CanBorrowMultipleBooks  
- Create_TipoUsuario1_Afiliado_HasTenDaysLoan  // 10 días de préstamo
```

**Características:**
- Período de préstamo: **10 días hábiles**
- Puede tomar **múltiples libros** simultáneamente
- Mayor flexibilidad

### 💼 Tipo 2 - EMPLEADO
```csharp
// 3 pruebas dedicadas:
- Create_WithTipoUsuario2_Empleado_ReturnsCreatedAtActionResult
- Create_TipoUsuario2_Empleado_CanBorrowMultipleBooks
- Create_TipoUsuario2_Empleado_HasEightDaysLoan  // 8 días de préstamo
```

**Características:**
- Período de préstamo: **8 días hábiles**
- Puede tomar **múltiples libros** simultáneamente
- Período intermedio

### 🔗 Tipo 3 - INVITADO  
```csharp
// 5 pruebas dedicadas (más restrictivas):
- Create_WithTipoUsuario3_Invitado_ReturnsCreatedAtActionResult
- Create_TipoUsuario3_Invitado_CanBorrowOnlyOneBook  // ⚠️ Solo 1 activo
- Create_TipoUsuario3_Invitado_HasSevenDaysLoan  // 7 días de préstamo
- Create_TipoUsuario3_Invitado_CannotBorrowWhenAlreadyHasActiveLoan  // Validación
- Create_TipoUsuario3_Invitado_AfterReturningCanBorrowAgain  // Reintentos
```

**Características:**
- Período de préstamo: **7 días hábiles**
- **Solo puede tener 1 préstamo activo** a la vez ⚠️
- Mayor control y restricciones
- Test de flujo completo: préstamo → devolución → nuevo préstamo

### 📊 Test de Comparación
```csharp
Create_CompareLoanDaysAcrossUserTypes
// Verifica: Afiliado (10 días) > Empleado (8 días) > Invitado (7 días)
```

## 🚀 Ejecución de Pruebas

### Ejecutar todas las pruebas
```bash
dotnet test IndigoUnitTest
```

### Ejecutar solo pruebas de Préstamos (tipos de usuario)
```bash
dotnet test IndigoUnitTest --filter "PrestamosControllerTests"
```

### Ejecutar pruebas de un tipo específico
```bash
# Solo Afiliado
dotnet test IndigoUnitTest --filter "TipoUsuario1_Afiliado"

# Solo Empleado
dotnet test IndigoUnitTest --filter "TipoUsuario2_Empleado"

# Solo Invitado
dotnet test IndigoUnitTest --filter "TipoUsuario3_Invitado"
```

### Ejecutar una prueba específica
```bash
dotnet test IndigoUnitTest --filter "FullyQualifiedName~Create_TipoUsuario3_Invitado_CannotBorrowWhenAlreadyHasActiveLoan"
```

## 📊 Resultados

```
✅ Total de pruebas: 47
✅ Exitosas: 47
❌ Fallidas: 0
⏭️  Omitidas: 0
⏱️  Duración: ~1.2s
```

## 🏗️ Estructura del Proyecto

```
IndigoUnitTest/
├── IndigoUnitTest.csproj          # Configuración del proyecto de pruebas
├── UsuariosControllerTests.cs     # 12 pruebas para UsuariosController
├── LibrosControllerTests.cs       # 14 pruebas para LibrosController
├── PrestamosControllerTests.cs    # 21 pruebas para PrestamosController
├── TEST_DOCUMENTATION.md          # Documentación detallada
└── README.md                      # Este archivo
```

## 🔧 Tecnologías

| Paquete | Versión | Propósito |
|---------|---------|----------|
| xUnit | 2.5.3 | Framework de testing |
| Moq | 4.18.4 | Creación de mocks |
| Microsoft.AspNetCore.Mvc.Testing | 8.0.0 | Testing de controladores |
| Microsoft.NET.Test.Sdk | 17.8.0 | SDK de pruebas |

## 📝 Patrón de Pruebas

Todas las pruebas siguen el patrón **AAA**:

```csharp
[Fact]
public async Task Get_WithValidIdentificacion_ReturnsOkResultWithUsuario()
{
    // Arrange - Preparar datos y mocks
    string identificacion = "12345";
    var usuario = new UsuarioDto(identificacion, "Juan Pérez", 1);
    _mockUsuarioService.Setup(s => s.GetByIdAsync(identificacion)).ReturnsAsync(usuario);

    // Act - Ejecutar la acción
    var result = await _controller.Get(identificacion);

    // Assert - Verificar resultados
    var okResult = Assert.IsType<OkObjectResult>(result);
    var returnedUsuario = Assert.IsType<UsuarioDto>(okResult.Value);
    Assert.Equal(identificacion, returnedUsuario.Identificacion);
}
```

## 🎓 Aprendizajes Clave

1. **Aislamiento**: Las pruebas usan Moq para aislar completamente el controlador
2. **Cobertura**: Cada endpoint tiene múltiples casos de prueba
3. **Flujos Complejos**: Las pruebas de invitados demuestran flujos multi-paso
4. **Comparativas**: Se incluyen pruebas que comparan comportamiento entre tipos
5. **Edge Cases**: Se prueban límites y excepciones

## 📚 Documentación Completa

Para documentación más detallada, consulta `TEST_DOCUMENTATION.md`

## ✨ Casos Destacados

### 🔄 Flujo Completo de Invitado
La prueba `Create_TipoUsuario3_Invitado_AfterReturningCanBorrowAgain` demuestra:
```
1. Invitado toma prestado libro 1 ✓
2. Invitado intenta tomar libro 2 ✗ (Error: ya tiene uno activo)
3. Invitado devuelve libro 1 ✓
4. Invitado toma prestado libro 2 ✓
```

Este es un flujo realista que prueba la restricción más importante del tipo Invitado.

## 🐛 Solución de Problemas

Si una prueba falla:

1. **Verificar referencias de proyecto**: Las pruebas necesitan referencias a todos los proyectos
2. **Limpiar y reconstruir**: `dotnet clean && dotnet build`
3. **Restaurar paquetes**: `dotnet restore`
4. **Ver detalles**: `dotnet test IndigoUnitTest -v detailed`

---

**Última actualización**: Noviembre 2025
