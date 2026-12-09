using FunerariaBackend.Application.DTOs;

namespace FunerariaBackend.Application.Interfaces;

public interface IReporteService
{
    Task<ReporteFinancieroDto> ObtenerReporteFinancieroAsync(ObtenerReporteFinancieroQuery query, CancellationToken ct = default);
    Task<IReadOnlyList<SucursalComparativoDto>> ObtenerComparativoSucursalesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<TopProductoDto>> ObtenerTopProductosAsync(int limite, CancellationToken ct = default);
    Task<IReadOnlyList<KardexMovimientoDto>> ObtenerKardexAsync(int? sucursalId, int? productoId, CancellationToken ct = default);
}