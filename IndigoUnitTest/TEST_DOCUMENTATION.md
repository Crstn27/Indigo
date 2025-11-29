# Documentación de Pruebas Unitarias - Indigo API

## Descripción General

Este documento describe el conjunto de pruebas unitarias desarrolladas para validar los controladores de la API Indigo. Las pruebas se han implementado utilizando **xUnit** como framework de testing y **Moq** para la creación de mocks.

## Estructura de las Pruebas

Las pruebas se organizan en tres archivos principales, uno para cada controlador:

### 1. **UsuariosControllerTests.cs**
Pruebas para el controlador de Usuarios (CRUD completo)

#### Pruebas incluidas:
- **GetAll Tests** (2 pruebas)
  - `GetAll_WithUsers_ReturnsOkResultWithUsers`: Verifica que se retornan usuarios correctamente
  - `GetAll_WithNoUsers_ReturnsOkResultWithEmptyList`: Verifica manejo de lista vacía

- **Get Tests** (2 pruebas)
  - `Get_WithValidIdentificacion_ReturnsOkResultWithUsuario`: Obtiene usuario existente
  - `Get_WithInvalidIdentificacion_ReturnsNotFoundResult`: Maneja usuario no encontrado

- **Create Tests** (4 pruebas)
  - `Create_WithValidData_ReturnsCreatedAtActionResult`: Creación exitosa de usuario
  - `Create_WithAfiliadoType_ReturnsCreatedAtActionResult`: Creación con tipo Afiliado (1)
  - `Create_WithEmpleadoType_ReturnsCreatedAtActionResult`: Creación con tipo Empleado (2)
  - `Create_WithInvitadoType_ReturnsCreatedAtActionResult`: Creación con tipo Invitado (3)

- **Update Tests** (2 pruebas)
  - `Update_WithValidData_ReturnsNoContentResult`: Actualización exitosa
  - `Update_WithDifferentIdentificacion_ReturnsNoContentResult`: Actualización con diferentes datos

- **Delete Tests** (2 pruebas)
  - `Delete_WithValidIdentificacion_ReturnsNoContentResult`: Eliminación exitosa
  - `Delete_WithMultipleUsers_DeletesCorrectUser`: Verifica eliminación selectiva

**Total: 12 pruebas**

---

### 2. **LibrosControllerTests.cs**
Pruebas para el controlador de Libros (CRUD completo)

#### Pruebas incluidas:
- **GetAll Tests** (2 pruebas)
  - `GetAll_WithBooks_ReturnsOkResultWithBooks`: Obtiene lista de libros
  - `GetAll_WithNoBooks_ReturnsOkResultWithEmptyList`: Maneja lista vacía

- **Get Tests** (3 pruebas)
  - `Get_WithValidISBN_ReturnsOkResultWithBook`: Obtiene libro por ISBN
  - `Get_WithInvalidISBN_ReturnsNotFoundResult`: Maneja ISBN no encontrado
  - `Get_WithDifferentBooks_ReturnsCorrectBook`: Verifica retorno correcto entre múltiples libros

- **Create Tests** (4 pruebas)
  - `Create_WithValidData_ReturnsCreatedAtActionResult`: Creación básica de libro
  - `Create_WithMultipleBooks_ReturnsCreatedForEach`: Crea múltiples libros
  - `Create_WithZeroCopies_ReturnsCreatedAtActionResult`: Crea libro sin copias disponibles
  - `Create_WithLargeCopiesNumber_ReturnsCreatedAtActionResult`: Crea libro con muchas copias

- **Update Tests** (3 pruebas)
  - `Update_WithValidData_ReturnsNoContentResult`: Actualización básica
  - `Update_WithDifferentCopies_ReturnsNoContentResult`: Actualiza cantidad de copias
  - `Update_WithTitleChange_ReturnsNoContentResult`: Actualiza título del libro

- **Delete Tests** (2 pruebas)
  - `Delete_WithValidISBN_ReturnsNoContentResult`: Eliminación exitosa
  - `Delete_WithMultipleBooks_DeletesCorrectBook`: Verifica eliminación selectiva

**Total: 14 pruebas**

---

### 3. **PrestamosControllerTests.cs**
Pruebas para el controlador de Préstamos (enfoque especial en tipos de usuario)

#### Pruebas incluidas:

- **GetAll Tests** (2 pruebas)
  - `GetAll_WithPrestamos_ReturnsOkResultWithPrestamos`: Obtiene lista de préstamos
  - `GetAll_WithNoPrestamos_ReturnsOkResultWithEmptyList`: Maneja lista vacía

- **Get Tests** (3 pruebas)
  - `Get_WithValidId_ReturnsOkResultWithPrestamo`: Obtiene préstamo por ID
  - `Get_WithInvalidId_ReturnsNotFoundResult`: Maneja préstamo no encontrado
  - `Get_WithDevolvedPrestamo_ReturnsOkResultWithDevueltoStatus`: Obtiene préstamo devuelto

#### **TIPO USUARIO 1 - AFILIADO (6 pruebas)**
- `Create_WithTipoUsuario1_Afiliado_ReturnsCreatedAtActionResult`: Creación de préstamo para afiliado
- `Create_TipoUsuario1_Afiliado_CanBorrowMultipleBooks`: Afiliado puede tomar múltiples libros
- `Create_TipoUsuario1_Afiliado_HasTenDaysLoan`: Verifica que el afiliado tiene 10 días para devolución

#### **TIPO USUARIO 2 - EMPLEADO (6 pruebas)**
- `Create_WithTipoUsuario2_Empleado_ReturnsCreatedAtActionResult`: Creación de préstamo para empleado
- `Create_TipoUsuario2_Empleado_CanBorrowMultipleBooks`: Empleado puede tomar múltiples libros
- `Create_TipoUsuario2_Empleado_HasEightDaysLoan`: Verifica que el empleado tiene 8 días para devolución

#### **TIPO USUARIO 3 - INVITADO (6 pruebas)**
- `Create_WithTipoUsuario3_Invitado_ReturnsCreatedAtActionResult`: Creación de préstamo para invitado
- `Create_TipoUsuario3_Invitado_CanBorrowOnlyOneBook`: Invitado solo puede tener un préstamo activo
- `Create_TipoUsuario3_Invitado_HasSevenDaysLoan`: Verifica que el invitado tiene 7 días para devolución
- `Create_TipoUsuario3_Invitado_CannotBorrowWhenAlreadyHasActiveLoan`: Invitado con préstamo activo no puede tomar otro
- `Create_TipoUsuario3_Invitado_AfterReturningCanBorrowAgain`: Invitado puede tomar otro libro después de devolver

- **Devolver Tests** (4 pruebas)
  - `Devolver_WithValidId_ReturnsOkResultWithDevueltoStatus`: Devolución exitosa
  - `Devolver_WithMultiplePrestamos_ReturnsOkForEach`: Devuelve múltiples préstamos
  - `Devolver_WithInvalidId_ThrowsException`: Maneja préstamo no encontrado
  - `Devolver_WithAlreadyDevolvedPrestamo_ThrowsException`: Previene devolución duplicada

- **Integration Test** (1 prueba)
  - `Create_CompareLoanDaysAcrossUserTypes`: Compara períodos de préstamo: Afiliado (10) > Empleado (8) > Invitado (7)

**Total: 21 pruebas**

---

## Resumen de Ejecución

```
Total de pruebas: 47
Exitosas: 47
Fallidas: 0
Omitidas: 0
```

## Cómo Ejecutar las Pruebas

### Ejecutar todas las pruebas:
```bash
dotnet test IndigoUnitTest
```

### Ejecutar solo las pruebas de un controlador específico:
```bash
dotnet test IndigoUnitTest --filter "UsuariosControllerTests"
dotnet test IndigoUnitTest --filter "LibrosControllerTests"
dotnet test IndigoUnitTest --filter "PrestamosControllerTests"
```

### Ejecutar una prueba específica:
```bash
dotnet test IndigoUnitTest --filter "FullyQualifiedName~Create_WithTipoUsuario1_Afiliado_ReturnsCreatedAtActionResult"
```

### Ejecutar con cobertura de código:
```bash
dotnet test IndigoUnitTest /p:CollectCoverage=true /p:CoverageFormat=lcov
```

## Tecnologías Utilizadas

- **Framework de Testing**: xUnit 2.5.3
- **Mocking**: Moq 4.18.4
- **SDK de Pruebas**: Microsoft.NET.Test.Sdk 17.8.0
- **Runner de Pruebas**: xunit.runner.visualstudio 2.5.3

## Notas Importantes

### Enfoque de Testing para Prestamos por Tipo de Usuario:

1. **Afiliado (Tipo 1)**
   - Período de préstamo: 10 días hábiles
   - Puede tomar múltiples libros simultáneamente
   - Sin restricciones especiales

2. **Empleado (Tipo 2)**
   - Período de préstamo: 8 días hábiles
   - Puede tomar múltiples libros simultáneamente
   - Período más corto que afiliado

3. **Invitado (Tipo 3)**
   - Período de préstamo: 7 días hábiles
   - **Solo puede tener 1 préstamo activo a la vez**
   - Debe devolver el libro antes de tomar otro
   - Período más restrictivo

## Estructura de Código

Cada clase de test sigue el patrón **AAA (Arrange-Act-Assert)**:
- **Arrange**: Preparación de datos y mocks
- **Act**: Ejecución de la acción bajo prueba
- **Assert**: Verificación de resultados

Los mocks se crean usando Moq, permitiendo:
- Aislamiento completo del controlador bajo prueba
- Control total sobre el comportamiento de las dependencias
- Verificación de llamadas a métodos específicos

## Próximos Pasos

Para una cobertura más completa, se pueden agregar:
- Pruebas de integración con base de datos en memoria
- Pruebas de validación con FluentValidation
- Pruebas de middleware de manejo de excepciones
- Pruebas de rendimiento
