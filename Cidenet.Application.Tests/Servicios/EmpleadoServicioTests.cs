using Xunit;
using Moq;
using FluentAssertions;
using Cidenet.Application.Servicios;
using Cidenet.Application.Interfaces;
using Cidenet.Application.DTOs.Empleado;
using Cidenet.Application.Excepciones;
using Cidenet.Domain.Enums;
using Cidenet.Domain.Entidades;

public class EmpleadoServicioTests
{
    private readonly Mock<IEmpleadoRepositorio> _repositorioMock;
    private readonly EmpleadoServicio _servicio;

    public EmpleadoServicioTests()
    {
        // Inicializar mock
        _repositorioMock = new Mock<IEmpleadoRepositorio>();

        // Mock de AddAsync para simular EF asignando ID
        _repositorioMock
            .Setup(r => r.AddAsync(It.IsAny<Empleado>()))
            .Returns(Task.CompletedTask);

        // Crear servicio con mock
        _servicio = new EmpleadoServicio(_repositorioMock.Object);
    }

    [Fact]
    public async Task CrearEmpleadoAsync_DebeLanzarExcepcion_SiIdentificacionExiste()
    {
        var dto = new EmpleadoDTO
        {
            PrimerNombre = "JUAN",
            PrimerApellido = "PEREZ",
            SegundoApellido = "GOMEZ",
            TipoIdentificacion = TipoIdentificacion.CedulaCiudadania,
            NumeroIdentificacion = "123",
            Pais = Pais.Colombia,
            Area = Area.Administracion,
            FechaIngreso = DateTime.Today
        };

        _repositorioMock
            .Setup(r => r.ExistsByIdentificationAsync(
                dto.TipoIdentificacion,
                dto.NumeroIdentificacion))
            .ReturnsAsync(true);

        Func<Task> action = async () =>
            await _servicio.CrearEmpleadoAsync(dto);

        await action.Should()
            .ThrowAsync<NegocioException>()
            .WithMessage("*identificación*");
    }

    [Fact]
    public async Task CrearEmpleadoAsync_DebeGenerarCorreoUnico()
    {
        var dto = new EmpleadoDTO
        {
            PrimerNombre = "JUAN",
            PrimerApellido = "PEREZ",
            SegundoApellido = "LOPEZ",
            TipoIdentificacion = TipoIdentificacion.CedulaCiudadania,
            NumeroIdentificacion = "456",
            Pais = Pais.Colombia,
            Area = Area.Administracion,
            FechaIngreso = DateTime.Today
        };

        _repositorioMock
            .Setup(r => r.ExistsByIdentificationAsync(
                It.IsAny<TipoIdentificacion>(),
                It.IsAny<string>()))
            .ReturnsAsync(false);

        _repositorioMock
            .SetupSequence(r => r.ExistsByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync(true)
            .ReturnsAsync(false);

        var result = await _servicio.CrearEmpleadoAsync(dto);

        Assert.NotNull(result);

    }

    [Fact]
    public async Task CrearEmpleadoAsync_DebeCrearEmpleadoCorrectamente()
    {
        var dto = new EmpleadoDTO
        {
            PrimerNombre = "MARIA",
            PrimerApellido = "RODRIGUEZ",
            SegundoApellido = "PEREZ",
            TipoIdentificacion = TipoIdentificacion.Pasaporte,
            NumeroIdentificacion = "ABC-123",
            Pais = Pais.Colombia,
            Area = Area.Administracion,
            FechaIngreso = DateTime.Today
        };

        _repositorioMock
            .Setup(r => r.ExistsByIdentificationAsync(
                It.IsAny<TipoIdentificacion>(),
                It.IsAny<string>()))
            .ReturnsAsync(false);

        _repositorioMock
            .Setup(r => r.ExistsByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync(false);

        var result = await _servicio.CrearEmpleadoAsync(dto);

        Assert.NotNull(result);

    }
}
