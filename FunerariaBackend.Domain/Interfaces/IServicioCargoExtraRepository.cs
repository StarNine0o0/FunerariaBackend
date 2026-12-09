using FunerariaBackend.Domain.Entities;

namespace FunerariaBackend.Domain.Interfaces;

public interface IServicioCargoExtraRepository
{
    Task<ServicioFunerario?> ObtenerServicioConExtrasAsync(int servicioFunerarioId, CancellationToken ct = default);
    Task<IReadOnlyList<ServicioCargoExtra>> ObtenerPorServicioIdAsync(int servicioFunerarioId, CancellationToken ct = default);
    Task GuardarCambiosAsync(CancellationToken ct = default);
}