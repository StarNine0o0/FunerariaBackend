using FunerariaBackend.DTOs.Reportes;

namespace FunerariaBackend.Services.Interfaces;

public interface IReporteService
{
    Task<ReporteFinancieroDto> ObtenerReporteFinancieroAsync(DateTime? fechaInicio, DateTime? fechaFin, int? sucursalId);
    Task<List<SucursalComparativoDto>> ObtenerComparativoSucursalesAsync();
    Task<List<TopProductoDto>> ObtenerTopProductosAsync(int limit);
    Task<List<KardexMovimientoDto>> ObtenerKardexAsync(int? sucursalId, int? productoId);
}