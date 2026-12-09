using FunerariaBackend.Application.DTOs;

namespace FunerariaBackend.Application.Interfaces;

public interface IServicioCargoExtraService
{
    Task<IReadOnlyList<CargoExtraResponseDto>> ListarPorServicioAsync(int servicioFunerarioId, CancellationToken ct = default);
    Task<CargoExtraResponseDto> AgregarAsync(int servicioFunerarioId, CrearCargoExtraDto dto, CancellationToken ct = default);
    Task EliminarAsync(int servicioFunerarioId, int extraId, CancellationToken ct = default);
}