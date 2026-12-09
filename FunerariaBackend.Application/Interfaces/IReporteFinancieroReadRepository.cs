using FunerariaBackend.Application.DTOs;

namespace FunerariaBackend.Application.Interfaces;

public interface IReporteFinancieroReadRepository
{
    Task<IReadOnlyList<ServicioFinancieroProyeccionDto>> ObtenerServiciosParaReporteAsync(
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        int? sucursalId,
        CancellationToken ct = default);
}